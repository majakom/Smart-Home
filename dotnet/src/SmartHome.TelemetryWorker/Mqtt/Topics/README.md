# MQTT Telemetry Topics

Each telemetry category has a topic format and maps to a Domain `SensorCategory`. The worker parses the device and sensor IDs from the topic, then routes the message to the corresponding handler.

## Shared format

```text
smarthome/devices/{deviceId}/sensors/{sensorId}/telemetry/{category}
```

IDs must be non-empty GUIDs in `D` format. Category names are explicit MQTT wire names, not values derived from Domain enum names.

## Supported categories

### Air quality

**Topic:**

```text
smarthome/devices/{deviceId}/sensors/{sensorId}/telemetry/air-quality
```

`air-quality` maps to `SensorCategory.AirQuality`. The worker deserializes this payload and passes it with the parsed device and sensor IDs to the Application air-quality measurement use case:

```json
{
  "sourceMessageId": 42,
  "measuredAtUtc": "2026-06-06T12:00:00Z",
  "pm25MicrogramsPerCubicMeter": 12.3,
  "pm10MicrogramsPerCubicMeter": 24.6
}
```

The PM2.5 and PM10 values are optional and, when supplied, must be between 0.0 and 999.9 µg/m³.

### Climate

**Topic:**

```text
smarthome/devices/{deviceId}/sensors/{sensorId}/telemetry/climate
```

`climate` maps to `SensorCategory.Climate`. The worker deserializes this payload and passes it with the parsed device and sensor IDs to the Application climate-measurement use case:

```json
{
  "sourceMessageId": 42,
  "measuredAtUtc": "2026-06-06T12:00:00Z",
  "temperatureCelsius": 21.5,
  "relativeHumidityPercent": 40
}
```

The temperature and humidity values are optional and, when supplied, humidity must be between 0 and 100%.

### Light

**Topic:**

```text
smarthome/devices/{deviceId}/sensors/{sensorId}/telemetry/light
```

`light` maps to `SensorCategory.Light`. The worker deserializes this payload and passes it with the parsed device and sensor IDs to the Application light-measurement use case:

```json
{
  "sourceMessageId": 42,
  "measuredAtUtc": "2026-06-06T12:00:00Z",
  "illuminanceLux": 450.0036
}
```

`illuminanceLux` is optional and, when supplied, must be between 0 and 120,000 lux.

### Soil

**Topic:**

```text
smarthome/devices/{deviceId}/sensors/{sensorId}/telemetry/soil
```

`soil` maps to `SensorCategory.Soil`. The worker deserializes this payload and passes it with the parsed device and sensor IDs to the Application soil-measurement use case:

```json
{
  "sourceMessageId": 42,
  "measuredAtUtc": "2026-06-06T12:00:00Z",
  "temperatureCelsius": 21.5,
  "moisturePercent": 40
}
```

The temperature and moisture values are optional and, when supplied, moisture must be between 0 and 100%.

For each new category, add a matching subsection here with its topic, Domain category, and handler behavior. Update `MqttTelemetryCategories` and the topic filters/parser to support its explicit wire name.
