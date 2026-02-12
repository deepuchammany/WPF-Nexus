# Project Structure

## Complete Directory Layout

```
WPF-Nexus/                                          ← Solution root
│
├── WPF-Nexus.sln                                   ← Solution file
│
├── 📄 INDEX.md                                     ← Start here! Navigation guide
├── 📄 QUICKSTART.md                                ← 5-minute setup
├── 📄 README.md                                    ← Full documentation
├── 📄 ARCHITECTURE.md                              ← Design patterns & system design
├── 📄 COMPLETION_SUMMARY.md                        ← Project achievements
│
├── 📁 BookDashboard.API/                           ← Web API Project
│   ├── BookDashboard.API.csproj                    ← Project file
│   ├── Program.cs                                  ← API endpoints & config (191 lines)
│   ├── BookService.cs                             ← Business logic (149 lines)
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Properties/
│   │   └── launchSettings.json                     ← API runs on port 7131
│   ├── bin/
│   │   ├── Debug/net9.0/
│   │   └── Release/net9.0/
│   └── obj/
│       ├── Debug/
│       └── Release/
│
├── 📁 BookDashboard.WPF/                           ← WPF Desktop App
│   ├── BookDashboard.WPF.csproj                    ← Project file
│   ├── App.xaml                                    ← Application xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml                             ← Main UI (XAML)
│   ├── MainWindow.xaml.cs                          ← Code-behind
│   │
│   ├── 📁 ViewModels/                              ← MVVM View Models
│   │   ├── MainViewModel.cs                        ← Main logic (241 lines)
│   │   ├── ViewModelBase.cs                        ← MVVM base class
│   │   └── RelayCommand.cs                         ← Command implementation
│   │
│   ├── 📁 Services/                                ← Business Services
│   │   └── BookApiService.cs                       ← HTTP API client (135 lines)
│   │
│   ├── 📁 Converters/                              ← XAML Value Converters
│   │   └── BoolToVisibilityConverter.cs            ← UI binding converters
│   │
│   ├── 📁 Views/                                   ← Additional Views (empty)
│   │
│   ├── AssemblyInfo.cs
│   ├── bin/
│   │   ├── Debug/net9.0-windows/
│   │   └── Release/net9.0-windows/
│   └── obj/
│       ├── Debug/
│       └── Release/
│
├── 📁 BookDashboard.Shared/                        ← Shared Models Library
│   ├── BookDashboard.Shared.csproj                 ← Project file
│   ├── Book.cs                                     ← Book entity model
│   ├── ApiResponse.cs                              ← Generic API response
│   ├── bin/
│   │   ├── Debug/net9.0/
│   │   └── Release/net9.0/
│   └── obj/
│       ├── Debug/
│       └── Release/
│
└── 📁 WPF Nexus/                                   ← Old folder (deprecated)
    └── [original project files]
```

## File Statistics

### Implementation Files
```
BookDashboard.API/
├── Program.cs                    191 lines
├── BookService.cs               149 lines
└── Total API                    ~340 lines

BookDashboard.WPF/
├── ViewModels/
│   ├── MainViewModel.cs         241 lines
│   ├── ViewModelBase.cs          20 lines
│   └── RelayCommand.cs           20 lines
├── Services/
│   └── BookApiService.cs        135 lines
├── Converters/
│   └── BoolToVisibilityConverter  55 lines
├── MainWindow.xaml              151 lines
└── Total WPF                    ~620 lines

BookDashboard.Shared/
├── Book.cs                       16 lines
└── ApiResponse.cs               10 lines
└── Total Shared                  ~26 lines

DOCUMENTATION
├── INDEX.md                     170+ lines
├── QUICKSTART.md                200+ lines
├── README.md                    400+ lines
├── ARCHITECTURE.md              500+ lines
└── COMPLETION_SUMMARY.md        300+ lines
└── Total Docs                  1570+ lines

TOTAL PROJECT              ~2500+ lines of code & docs
```

## Project File Structure

### BookDashboard.API.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <RootNamespace>BookDashboard.API</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.10" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="../BookDashboard.Shared/BookDashboard.Shared.csproj" />
  </ItemGroup>
</Project>
```

### BookDashboard.WPF.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net9.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.Http" Version="9.0.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="../BookDashboard.Shared/BookDashboard.Shared.csproj" />
  </ItemGroup>
</Project>
```

### BookDashboard.Shared.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
  </PropertyGroup>
</Project>
```

## Build Output

### Debug Build
```
BookDashboard.Shared/bin/Debug/net9.0/
├── BookDashboard.Shared.dll
├── BookDashboard.Shared.pdb
└── BookDashboard.Shared.deps.json

BookDashboard.API/bin/Debug/net9.0/
├── BookDashboard.API.exe
├── BookDashboard.API.dll
└── [dependencies]

BookDashboard.WPF/bin/Debug/net9.0-windows/
├── BookDashboard.WPF.exe
├── BookDashboard.WPF.dll
└── [dependencies]
```

### Release Build
```
BookDashboard.Shared/bin/Release/net9.0/
├── BookDashboard.Shared.dll
└── BookDashboard.Shared.deps.json

BookDashboard.API/bin/Release/net9.0/
├── BookDashboard.API.exe
├── BookDashboard.API.dll
└── [dependencies - optimized]

BookDashboard.WPF/bin/Release/net9.0-windows/
├── BookDashboard.WPF.exe
├── BookDashboard.WPF.dll
└── [dependencies - optimized]
```

## Dependencies

### API Project
```
Microsoft.AspNetCore.OpenApi              v9.0.10
Microsoft.AspNetCore.App (implicit)       v9.0.0
```

### WPF Project
```
Microsoft.Extensions.Http                 v9.0.0
System.Net.Http.Json (implicit)          included
System.Windows (implicit)                 included
```

### Shared Project
```
(No external dependencies - pure .NET classes)
```

## Key Files Overview

### Application Entry Points

#### API
- **Program.cs** - Configures ASP.NET Core, maps endpoints, starts server
- **Listen Port**: 7131 (HTTPS) / 5165 (HTTP)
- **Launch Command**: `dotnet run`

#### WPF
- **App.xaml.cs** - Application startup and initialization
- **MainWindow.xaml.cs** - Main window code-behind, ViewModel binding
- **Launch Command**: `dotnet run`

### Core Business Logic

#### Book Management (API)
- **BookService.cs** - CRUD operations, search, sort
- **In-Memory Storage**: List<Book>
- **Sample Data**: 5 books pre-loaded
- **No Database**: Data exists during runtime only

#### Client Communication (WPF)
- **BookApiService.cs** - HTTP client for API calls
- **Certificate Validation**: Disabled for development
- **Async Operations**: All calls use async/await
- **Error Handling**: Try-catch with user messages

### UI & MVVM (WPF)

#### View Layer
- **MainWindow.xaml** - XAML UI definition
  - DataGrid for books
  - Search and sort controls
  - Action buttons
  - Modal dialog for editing
  - Loading indicator
  - Error banner

#### ViewModel Layer
- **MainViewModel.cs** - Orchestrates WPF logic
  - Property bindings
  - Command handlers
  - State management
  - API orchestration
  - Search/sort logic

#### Supporting Classes
- **ViewModelBase.cs** - INotifyPropertyChanged implementation
- **RelayCommand.cs** - ICommand implementation
- **Converters** - XAML value conversion

### Data Models (Shared)

#### Book.cs
```csharp
- int Id
- string Title (required)
- string Author (required)
- string Description (optional)
- decimal Price
- int YearPublished
- string ISBN (optional)
```

#### ApiResponse.cs
```csharp
- T Data (generic)
- bool Success
- string Message
- string Error
```

## Configuration Files

### API Configuration (launchSettings.json)
```json
{
  "https": {
    "applicationUrl": "https://localhost:7131;http://localhost:5165"
  }
}
```

### Application Settings (appsettings.json)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## Solution File

### WPF-Nexus.sln
```
Microsoft Visual Studio Solution File, Format Version 12.00

Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BookDashboard.API"
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BookDashboard.Shared"
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "BookDashboard.WPF"

GlobalSection(ProjectConfigurationPlatforms)
  BookDashboard.API ... Debug|Any CPU
  BookDashboard.API ... Release|Any CPU
  BookDashboard.Shared ... Debug|Any CPU
  BookDashboard.Shared ... Release|Any CPU
  BookDashboard.WPF ... Debug|Any CPU
  BookDashboard.WPF ... Release|Any CPU
EndGlobalSection
```

## Documentation Files

| File | Purpose | Audience |
|------|---------|----------|
| INDEX.md | Navigation & overview | Everyone (start here) |
| QUICKSTART.md | Quick setup guide | Developers ready to run |
| README.md | Complete docs | Power users & maintainers |
| ARCHITECTURE.md | System design | Architects & advanced developers |
| COMPLETION_SUMMARY.md | Achievements | Project managers & stakeholders |

## Build Process

### Restore Dependencies
```
dotnet restore
→ Downloads NuGet packages
→ Creates obj/project.assets.json
```

### Compile Projects
```
dotnet build
→ Compiles all 3 projects
→ Creates bin/Debug or bin/Release
→ Generates .dll and .exe files
```

### Run Applications
```
API:  dotnet run --project BookDashboard.API
WPF:  dotnet run --project BookDashboard.WPF
```

## Project Dependencies

```
BookDashboard.Shared          (no dependencies)
    ↑                              ↑
    │ references                   │
    │                              │
BookDashboard.API          BookDashboard.WPF
    ↓ (HTTP)                   ↓ (local)
  REST Endpoints          In-Memory Service
```

## Deployment Artifacts

### After Build
```
bin/Debug/   or   bin/Release/
    ├── BookDashboard.API.exe        (standalone API server)
    ├── BookDashboard.API.dll
    ├── BookDashboard.WPF.exe        (Windows desktop app)
    ├── BookDashboard.WPF.dll
    ├── BookDashboard.Shared.dll
    └── dependencies/
        ├── Microsoft.AspNetCore.* (.dlls)
        └── System.* (.dlls)
```

## Summary

**Total Solution:**
- 3 Projects
- 7 C# Classes
- 1 XAML UI File
- 1 Solution File
- 5 Documentation Files
- ~2500 lines of code & documentation
- Production-ready architecture
