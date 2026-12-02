# Application Use Cases

Use cases coordinate workflows using Domain types and Application abstractions. Transport hosts map incoming data to use-case requests; Infrastructure provides persistence.

## Devices

### Get devices

**Location:** `Devices/GetDevices/`

Returns all registered devices.

1. Ask `IDeviceReader` to retrieve all devices.
2. Return the devices.

### Get device by ID

**Location:** `Devices/GetDeviceById/`

Retrieves a device by its ID.

1. Ask `IDeviceReader` to retrieve the device with the supplied ID.
2. Return the device, or `null` if it does not exist.

## Sensors

### Get sensors

**Location:** `Sensors/GetSensors/`

Returns all registered sensors.

1. Ask `ISensorReader` to retrieve all sensors.
2. Return the sensors.

### Get sensor by ID

**Location:** `Sensors/GetSensorById/`

Retrieves a sensor by its ID.

1. Ask `ISensorReader` to retrieve the sensor with the supplied ID.
2. Return the sensor, or `null` if it does not exist.

## Telemetry

### Record air-quality measurement

**Location:** `Telemetry/RecordAirQualityMeasurement/`

Records an air-quality reading received from a telemetry source.

1. Validate the source message ID, device and sensor IDs, UTC timestamp, and PM2.5 and PM10 concentration values (0.0–999.9 µg/m³ when supplied).
2. Verify that the sensor exists, belongs to the supplied device, both are enabled, and the sensor category is AirQuality.
3. Create a Domain `AirQualityMeasurement`, timestamp it with the current receive time, and ask `IAirQualityMeasurementWriter` to store it.
4. Mark the device as seen with the same receive timestamp, including when the measurement is a duplicate.
5. Return `Recorded` with the measurement ID, `Duplicate`, or `Rejected` with a rejection reason.

### Get air-quality measurements for a sensor

**Location:** `Telemetry/GetSensorAirQualityMeasurements/`

Retrieves air-quality measurements for one sensor within an inclusive UTC time range.

1. Validate the UTC time range and the requested limit (default 100, maximum 500).
2. Verify that the sensor ID is valid, the sensor exists, and it measures air-quality data.
3. Ask `IAirQualityMeasurementReader` to retrieve the latest measurements in the range, ordered by measurement time descending and then ID descending, up to the requested count.
4. Return the measurements or a query failure reason.

### Record climate measurement

**Location:** `Telemetry/RecordClimateMeasurement/`

Records a climate reading received from a telemetry source.

1. Validate the source message ID, device and sensor IDs, and UTC timestamp. Temperature and relative humidity may be omitted; when supplied, relative humidity must be between 0 and 100%.
2. Verify that the sensor exists, belongs to the supplied device, both are enabled, and the sensor category is Climate.
3. Create a Domain `ClimateMeasurement`, timestamp it with the current receive time, and ask `IClimateMeasurementWriter` to store it.
4. Mark the device as seen with the same receive timestamp, including when the measurement is a duplicate.
5. Return `Recorded` with the measurement ID, `Duplicate`, or `Rejected` with a rejection reason.

### Get climate measurements for a sensor

**Location:** `Telemetry/GetSensorClimateMeasurements/`

Retrieves climate measurements for one sensor within an inclusive UTC time range.

1. Validate the UTC time range and the requested limit (default 100, maximum 500).
2. Verify that the sensor ID is valid, the sensor exists, and it measures climate data.
3. Ask `IClimateMeasurementReader` to retrieve the latest measurements in the range, ordered by measurement time descending and then ID descending, up to the requested count.
4. Return the measurements or a query failure reason.

### Record light measurement

**Location:** `Telemetry/RecordLightMeasurement/`

Records a light reading received from a telemetry source.

1. Validate the source message ID, device and sensor IDs, UTC timestamp, and illuminance (0–120,000 lux when supplied).
2. Verify that the sensor exists, belongs to the supplied device, both are enabled, and the sensor category is Light.
3. Create a Domain `LightMeasurement`, timestamp it with the current receive time, and ask `ILightMeasurementWriter` to store it.
4. Mark the device as seen with the same receive timestamp, including when the measurement is a duplicate.
5. Return `Recorded` with the measurement ID, `Duplicate`, or `Rejected` with a rejection reason.

### Get light measurements for a sensor

**Location:** `Telemetry/GetSensorLightMeasurements/`

Retrieves light measurements for one sensor within an inclusive UTC time range.

1. Validate the UTC time range and the requested limit (default 100, maximum 500).
2. Verify that the sensor ID is valid, the sensor exists, and it measures light data.
3. Ask `ILightMeasurementReader` to retrieve the latest measurements in the range, ordered by measurement time descending and then ID descending, up to the requested count.
4. Return the measurements or a query failure reason.

### Record soil measurement

**Location:** `Telemetry/RecordSoilMeasurement/`

Records a soil reading received from a telemetry source.

1. Validate the source message ID, device and sensor IDs, and UTC timestamp. Temperature and soil moisture may be omitted; when supplied, soil moisture must be between 0 and 100%.
2. Verify that the sensor exists, belongs to the supplied device, both are enabled, and the sensor category is Soil.
3. Create a Domain `SoilMeasurement`, timestamp it with the current receive time, and ask `ISoilMeasurementWriter` to store it.
4. Mark the device as seen with the same receive timestamp, including when the measurement is a duplicate.
5. Return `Recorded` with the measurement ID, `Duplicate`, or `Rejected` with a rejection reason.

### Get soil measurements for a sensor

**Location:** `Telemetry/GetSensorSoilMeasurements/`

Retrieves soil measurements for one sensor within an inclusive UTC time range.

1. Validate the UTC time range and the requested limit (default 100, maximum 500).
2. Verify that the sensor ID is valid, the sensor exists, and it measures soil data.
3. Ask `ISoilMeasurementReader` to retrieve the latest measurements in the range, ordered by measurement time descending and then ID descending, up to the requested count.
4. Return the measurements or a query failure reason.

Shared telemetry checks and outcome types are in `Telemetry/Shared/Validation/` and `Telemetry/Shared/Results/`. Add future telemetry workflow descriptions under this section.
