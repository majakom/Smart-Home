# SmartHome.TelemetryWorker

Hosts the MQTT telemetry receiver. It manages the broker connection and routes incoming messages to Application use cases.

## Configuration

Required settings:

- `ConnectionStrings__SmartHome` for PostgreSQL.
- `Mqtt__Host`, `Mqtt__Port`, `Mqtt__Credentials__Username`, and `Mqtt__Credentials__Password` for the broker.
- `Mqtt__Tls__CaCertificatePath`, `Mqtt__Tls__ClientCertificatePath`, and `Mqtt__Tls__ClientKeyPath` for TLS.

`appsettings.json` contains non-secret defaults. Supply settings through environment variables or a root `.env` file. Relative certificate paths resolve from the application output directory.

**Minimal requirements** for local and docker development with the default MQTT settings:

- Set `Mqtt__Credentials__Password` in the root `.env` file; the default `Mqtt__Credentials__Username` is `dotnet-client`.
- Follow the [Mosquitto guide](../../../infrastructure/mosquitto/README.md) to configure the broker credentials and generate the certificates for `dotnet-client`.
- Add generated `ca.crt`, `client.crt`, and `client.key` to `dotnet/src/SmartHome.TelemetryWorker/certificates/`.

## Run locally

Prerequisites: .NET 10 SDK, PostgreSQL with migrations applied, a reachable MQTT broker, and the required TLS files. Devices and sensors referenced by incoming topics must already exist in the database.

From the repository root:

```powershell
dotnet run --project .\dotnet\src\SmartHome.TelemetryWorker\SmartHome.TelemetryWorker.csproj
```

## Run in a container

Run the Compose service:

```powershell
docker compose up --build -d telemetry-worker
```

This service depends on `postgres`, `mosquitto` and `db-migrator` containers, so the command above starts all of them automatically.
Compose mounts the Worker certificate directory read-only at `/app/certificates/`.

## Structure and responsibilities

```text
SmartHome.TelemetryWorker/
├── Configuration/  # MQTT options and validation
├── HostedServices/ # MQTT client lifecycle
├── Mqtt/
│   ├── Connection/ # Client setup and TLS certificates
│   ├── Contracts/  # Incoming payload models
│   ├── Receiving/  # Subscribers, dispatch, and handlers
│   └── Topics/     # Topic filters and parsing
└── certificates/   # Local TLS files
```

The worker receives MQTT messages and routes them to handlers, which map payloads into Application requests. For supported message topics and their handling, see the [MQTT Topics guide](Mqtt/Topics/README.md).

## Message flow

The flow has two parts: the hosted service connects and subscribes to MQTT, then each received message is routed to an Application use case.

### Connect and subscribe

1. `HostedServices/MqttHostedService.cs` loads the TLS certificates, creates the MQTT client, and registers message handlers through `MqttMessageProcessor` before connecting to the broker.
2. After connecting, it calls `MqttMessageProcessor.SubscribeAsync`.
3. `Mqtt/Receiving/MqttMessageProcessor.cs` asks each registered `IMqttMessageSubscriber` to subscribe. `Mqtt/Receiving/Telemetry/TelemetrySubscriber.cs` subscribes to the telemetry topic filters for air-quality, climate, light, and soil messages.
4. If the connection or subscription fails, `MqttHostedService` waits for the configured reconnect delay and tries again.

### Handle a message

1. `TelemetrySubscriber` receives the MQTT message and passes its topic and payload to `TelemetryMessageDispatcher`.
2. `Mqtt/Receiving/Telemetry/TelemetryMessageDispatcher.cs` uses `Mqtt/Topics/Telemetry/TelemetryTopicParser.cs` to validate the topic and extract the device ID, sensor ID, and measurement category. It creates a dependency-injection scope and selects the handler registered for that category.
3. The category handler under `Mqtt/Receiving/Telemetry/Handlers/` deserializes the payload using its contract under `Mqtt/Contracts/Incoming/Telemetry/`. For example, `LightMeasurementMessageHandler.cs` reads `LightMeasurementMessage.cs` and creates a `RecordLightMeasurementRequest` from the payload and IDs in the topic.
4. The handler calls the matching Application use case, such as `RecordLightMeasurementUseCase.ExecuteAsync`. The use case performs request and telemetry-source validation, creates the Domain measurement, and uses Application abstractions to save it. Business validation and persistence do not belong in the MQTT handler.
5. The handler logs whether the use case recorded, rejected, or identified the message as a duplicate.

The same routing pattern is used for all supported measurement categories. Their topic names and payload fields are listed in the [MQTT Topics guide](Mqtt/Topics/README.md).
