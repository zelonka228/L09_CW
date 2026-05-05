# Структура проєкту для generated/handwritten межі

```text
self_study_l09_student/
├── task1/
│   ├── warehouse_flow_fsm.json
│   ├── Codegen.cs
│   └── GeneratedWarehouseRuntime.cs
├── task2/
│   ├── support_ticket_fsm.json
│   ├── TestCodegen.cs
│   └── GeneratedSupportTests.cs
├── task3/
│   ├── payment_retry_fsm_v1.json
│   ├── payment_retry_fsm_v2.json
│   ├── generated_before/
│   │   ├── GeneratedPaymentRetryRuntime.cs
│   │   └── GeneratedPaymentRetryTests.cs
│   ├── generated_after/
│   │   ├── GeneratedPaymentRetryRuntime.cs
│   │   └── GeneratedPaymentRetryTests.cs
│   └── regeneration_report.md
├── task4/
│   ├── project_tree.md
│   ├── boundary_rules.md
│   └── example_files/
│       ├── generated/
│       │   └── GeneratedWarehouseRuntime.cs
│       └── runtime/
│           └── WarehouseRuntimeExtensions.cs
└── task5/
    ├── FsmGenCli.csproj
    ├── Program.cs
    ├── models/
    ├── generated/
    └── README.md
```

Папка `generated/` містить тільки файли, які перезаписуються генератором. Папка `runtime/` містить ручні розширення, які можуть використовувати generated API, але не дублюють transition map.
