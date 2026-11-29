# Traceability Matrix

| Requirement | Use Case / UML | Component | ADR | Interface | Як перевіряється |
|---|---|---|---|---|---|
| FR-01 | UC-02 View Current Readings | Presentation, Application, Infrastructure | ADR-002 | IMonitoringService, IMeasurementRepository | test getLatestForAll |
| FR-02 | UC-01 Collect Measurements; Collect Measurements Sequence | Presentation (Scheduler), Application, Infrastructure | ADR-002, ADR-003 | IIngestionService, IMeasurementSource, IMeasurementRepository | integration test з fake-джерелом |
| FR-03 | UC-03 View History | Application, Infrastructure | ADR-002 | IMonitoringService, IMeasurementRepository | test listBySensor |
| FR-04 | UC-04 Filter Readings by Date | Application, Infrastructure | ADR-002 | IMonitoringService, IMeasurementRepository | test фільтра та from > to |
| FR-05 | UC-07 Handle Source Failure; Sequence (alt) | Application, Infrastructure | ADR-003 | IIngestionService, IMeasurementSource, IDataSourceRepository | test: 3 збої → OFFLINE |
| FR-06 | UC-02 View Current Readings | Domain, Application | ADR-001 | IMonitoringService | domain rule test (застарілість) |
| FR-07 | UC-06 Validate Reading; Sequence (Rejected) | Domain, Application | ADR-001 | IIngestionService | test значення поза діапазоном |
| FR-08 | UC-05 Manage Sensors | Presentation, Application, Infrastructure | ADR-002 | IDataSourceRepository | test вимкнений сенсор не опитується |
| NFR-01 | Component Diagram | Application, Domain, Infrastructure | ADR-001, ADR-002 | IMeasurementRepository | unit tests без SQLite |
| NFR-02 | Architecture / Configuration; .gitignore | Infrastructure | – | IMeasurementSource | repository audit |
| NFR-03 | Sequence (alt branch) | Application, Infrastructure | ADR-003 | IMeasurementSource | тест відмови одного джерела |
| NFR-04 | Component Diagram | Infrastructure | ADR-002 | IMeasurementRepository | вимірювання на тестових даних |
| NFR-05 | Component Diagram | Infrastructure | ADR-003 | IMeasurementSource | code review адаптерів |


## Реалізація ЛР3-ЛР4

| Вимога | UML / ADR | Компонент | Файл коду | Перевірка |
|---|---|---|---|---|
| FR-02 | UC-01 / ADR-002 | Application, Infrastructure, Presentation | RecordMeasurementService.cs, SqliteMeasurementRepository.cs, Program.cs (POST /api/measurements) | Record_Saves_Measurement_In_Repository, сценарій 1 |
| FR-03 | UC-03 / ADR-002 | Application, Infrastructure, Presentation | GetHistoryService.cs, GetMeasurementByIdService.cs, SqliteMeasurementRepository.cs | GetHistory_Returns_Only_Measurements_In_Period, сценарій 2 |
| FR-04 | UC-04 | Application | GetHistoryService.cs | GetHistory_Throws_When_Period_Is_Invalid |
| FR-07 | UC-06 | Domain | Measurement.cs, MeasurementRanges.cs | Measurement_Throws_When_Value_Is_Out_Of_Range, сценарій 3 |
| FR-08 | UC-05 | Domain | Sensor.cs, Station.cs (правила перевірки) | Sensor_Throws_When_Name_Is_Empty |
| NFR-01 | Component Diagram / ADR-001 | Domain, Application | WeatherDashboard.Domain, WeatherDashboard.Application | unit tests з fake-репозиторієм без SQLite |
| NFR-02 | ADR-003 | Infrastructure, Presentation | .gitignore (*.db), appsettings.json (без секретів) | repository audit |
| NFR-04 | Component Diagram / ADR-002 | Infrastructure | індекс ix_measurements_sensor_timestamp | вимірювання (наступні роботи) |