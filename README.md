# WebformsAuthExposed

A migration project demonstrating how to transition from **ASP.NET WebForms** to modern frontend frameworks (like React) while preserving existing Forms Authentication. Using **YARP reverse proxy**, you can incrementally migrate pages—routing new pages to a modern frontend cluster while legacy pages remain on WebForms. The **.NET REST API** enables shared authentication across all applications through cookie-based authentication.

## 🏗️ Architecture

```
┌─────────────┐
│    YARP     │  Reverse Proxy (Entry Point)
│   Proxy     │  Routes traffic to WebForms, API & React
└──────┬──────┘
       │
       ├──────────────┬───────────────┐
       │              │               │
┌──────▼──────┐ ┌─────▼─────┐   ┌─────▼─────┐
│  WebForms   │ │ REST API  │   │   React   │
│   (Legacy)  │ │ (.NET 6+) │<──│  (Modern) │
│    (.NET    │ │           │──>│  Frontend │
│  Framework) │ │           │   │           │
└──────┬──────┘ └─────┬─────┘   └───────────┘
       │              │
       └──────────────┤
                      │
               ┌──────▼──────┐
               │   SQL DB    │
               │  (aspnetdb) │
               └─────────────┘
```

## 🔄 Migration Strategy

This project demonstrates an **incremental migration approach**:

1. **Legacy pages** remain on WebForms (fallback route: `{**legacy-catch}`)
2. **New pages** can be built with modern frameworks (React, Vue, Angular, etc.)
3. **YARP routes by path** to determine which application serves each page
4. **Shared authentication** ensures seamless user experience across old and new pages

### Example: YARP Routing Configuration

In `YARP/appsettings.json`, routes are prioritized from top to bottom:

```json
"Routes": {
  "react-home": {
    "ClusterId": "react",
    "Match": { "Path": "/" }  // React handles homepage
  },
  "react-profile": {
    "ClusterId": "react",
    "Match": { "Path": "/profile/{**catch-all}" }  // React handles profile pages
  },
  "api-route": {
    "ClusterId": "api-cluster",
    "Match": { "Path": "/api/{**catch-all}" }  // API handles all /api/* routes
  },
  "legacy-fallback": {
    "ClusterId": "legacy",
    "Match": { "Path": "{**legacy-catch}" }  // WebForms handles everything else
  }
}
```

**Migration workflow:**

-   Start with all routes going to WebForms (legacy cluster)
-   Migrate one page at a time to React
-   Add specific routes in YARP for migrated pages
-   Legacy fallback catches unmigrated pages
-   Eventually remove legacy cluster when migration is complete

### [Sample React Frontend](https://github.com/Aucheri/webforms-react-integration)

---

## 🚀 Quick Start

### Prerequisites

-   **.NET 6 SDK** or higher
-   **.NET Framework 4.8** (for WebForms)
-   **SQL Server** (LocalDB, Express, or full version)
-   **Visual Studio 2022** (recommended) or IIS Express
-   **Windows** (for aspnet_regsql.exe)

### 1. Database Setup

The application uses ASP.NET Membership database for authentication. Initialize it using the Windows tool:

```cmd
aspnet_regsql.exe -S localhost -E -A all -d aspnetdb
```

**Options explained:**

-   `-S localhost` — SQL Server instance
-   `-E` — Use Windows Authentication
-   `-A all` — Add all ASP.NET features (membership, roles, etc.)
-   `-d aspnetdb` — Database name

> **Note:** `aspnet_regsql.exe` is located in your .NET Framework installation directory:  
> `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\aspnet_regsql.exe`

### 2. Configuration

#### WebForms (`WebformsAuthExposed/Web.config`)

Update the connection string to match your SQL Server setup:

```xml
<connectionStrings>
  <add name="ASPNETDB"
       connectionString="Server=localhost;Database=aspnetdb;Trusted_Connection=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Configure shared cookie settings:

```xml
<appSettings>
  <add key="SharedKeyFileLocation" value="C:\\Temp\\Web\\Shared\\" />
  <add key="CookieName" value=".SharedCookie" />
  <add key="DomainName" value="localhost" />
  <add key="ApplicationName" value="WebFormsAuthForReact" />
</appSettings>
```

#### API (`API/appsettings.json`)

Ensure the API can decrypt Forms Authentication cookies by sharing the same machine keys and configuration.

#### YARP (`YARP/appsettings.json`)

Configure routing rules in the `ReverseProxy` section to route traffic between WebForms and API endpoints.

### 3. Run the Projects

#### Option A: Visual Studio (Recommended)

1. Open `WebformsAuthExposed.sln`
2. Set multiple startup projects:
    - `WebformsAuthExposed` (WebForms)
    - `API`
    - `YARP`
3. Press **F5** to run all projects

#### Option B: Command Line

**Terminal 1 - API:**

```cmd
cd API
dotnet run
```

**Terminal 2 - YARP:**

```cmd
cd YARP
dotnet run
```

**Terminal 3 - WebForms:**

-   Use IIS Express or configure in Visual Studio
-   WebForms requires IIS/IIS Express (cannot use `dotnet run`)

## 📁 Project Structure

```
WebformsAuthExposed/
├── API/                      # REST API (.NET 6+)
│   ├── Program.cs           # API endpoints & configuration
│   ├── FormsAuthService.cs  # Forms Authentication handling
│   └── appsettings.json     # API configuration
│
├── YARP/                     # Reverse Proxy
│   ├── Program.cs           # YARP configuration
│   └── appsettings.json     # Routing rules
│
└── WebformsAuthExposed/      # ASP.NET WebForms
    ├── Web.config           # Authentication & DB config
    ├── Default.aspx         # Main page
    └── Login.aspx           # Login page
```

## 🔐 Authentication Flow

1. User authenticates via WebForms login page (`Login.aspx`)
2. Forms Authentication cookie is created and encrypted
3. Cookie is shared across applications via machine key encryption
4. YARP routes requests to appropriate backend
5. API validates the Forms Authentication cookie and extracts user claims

## 🛠️ Key Features

-   **Forms Authentication** with SQL Server membership provider
-   **Shared authentication** across WebForms and modern .NET API
-   **YARP reverse proxy** for unified routing
-   **Cookie-based authentication** with machine key encryption
-   **Role-based authorization** support

## 📝 Default Ports

-   **YARP Proxy:** Check `YARP/Properties/launchSettings.json`
-   **API:** Check `API/Properties/launchSettings.json`
-   **WebForms:** Configured via IIS Express / Visual Studio

## ⚙️ Troubleshooting

### Authentication Issues

-   Verify `aspnetdb` database exists and has proper schema
-   Ensure connection strings match across all projects
-   Check that `SharedKeyFileLocation` path exists and is accessible
-   Verify machine keys match between WebForms and API

### Database Connection Errors

-   Test SQL Server connection: `sqlcmd -S localhost -E`
-   Ensure SQL Server is running
-   Verify Windows Authentication or update connection string for SQL Auth

### YARP Routing Issues

-   Check `appsettings.json` in YARP project for correct routes
-   Verify backend services are running on expected ports
-   Review YARP logs for routing errors

## 📚 Technologies Used

-   **ASP.NET WebForms** (.NET Framework 4.8)
-   **ASP.NET Core** (.NET 6+)
-   **YARP** (Yet Another Reverse Proxy)
-   **SQL Server** (ASP.NET Membership Database)
-   **Forms Authentication**
-   **Bootstrap 5.2.3**
-   **jQuery 3.7.0**

## 📖 Learn More

-   [YARP Documentation](https://microsoft.github.io/reverse-proxy/)
-   [ASP.NET Forms Authentication](https://docs.microsoft.com/en-us/aspnet/web-forms/overview/older-versions-security/introduction/an-overview-of-forms-authentication-cs)
-   [ASP.NET Membership Provider](<https://docs.microsoft.com/en-us/previous-versions/aspnet/yh26yfzy(v=vs.100)>)
-   [Sample React Frontend](https://github.com/Aucheri/webforms-react-integration/blob/main/README.md)
