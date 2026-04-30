# Web development — Projekt assesment

> **Name:** Zsolt Zimmermann 
> **Project temathics:** Online gas meter report system
> **Framework:** Blazor, .NET 10

---

## 🚀 Local run

```bash
git clone https://github.com/webfejlesztesi-keretrendszerek-2026/projektmunka-zzsoltg.git
cd src/SmartGasApp
dotnet restore
dotnet run --project SmartGasApp.Blazor/SmartGasApp.Blazor.csproj
```

---

## 🌐 Public URL

> https://smartgasapp-d9a3ddf7ebgvahes.centralus-01.azurewebsites.net/

---

## 📁 Project structure

```
├── .gitignore
├── docs/                    # Documentation
│   ├── SPECIFICATION.md     # Requirements
│   ├── DATAMODEL.md         # Datamodel (entities, connections)
│   └── COMPONENTS.md        # Component plan
└── src/SmartGasApp          # Sourcecode   
    ├── SmarGasApp.slnx      # Project solution
    ├── SmartGasApp.Blazor/  # Blazor WebServer projekt
	│	├── Components/		 # Razor components
	│	├── Data/			 # Entities
	│	├── Migrations/      # Db migratuibs
	│	├── Properties/		 # Project JSONs
	│	├── Repository/ 	 # Db communication trough repository layer
	│	├── Shared/			 # Dtos and models
	│	├── Utility/		 # Static details
	│	├── wwwroot/		 # Images, CSS and JS
	│	├── appsettings.json # JSON
	│	├── Program.cs		 # Main class
	│	└── SmartGasApp.Blazor.csproj
	└── SmartGasApp.Test/    # Test project
		├── AppE2ETests.cs	 # Main happy path test
		├── RepositoryTests.cs # Repo layer tests
		├── TestDbContextFactory.cs # Mocked Db, for testing
		└── SmartGasApp.Blazor.csproj
```

---

## 📅 Milestones

| # | Content | Deadline | State |
|---|----------|----------|---------|
| 1 | Specs, UI and appereance | 03/29/2026 23:59 | ✅ |
| 2 | Backend and data | 04/26/2026 23:59 | ✅ |
| 3 | Security and testing | 05/10/2026 23:59 | ✅ |