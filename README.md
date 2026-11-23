# 🎿 SnowGoat API

A C# ASP.NET Core Minimal API that helps skiers find the best resort for their day on the slopes by providing comprehensive information about ski resorts, snow conditions, weather forecasts, lift operations, trail status, and more.

## 📌 Overview

**SnowGoat** is a RESTful API designed to simplify ski day planning. It brings together resort and mountain conditions to help users make informed decisions about where to ski.

Built with C#, ASP.NET Core Minimal APIs, and .NET, the application aims to provide a central source of information for comparing ski resorts and finding the best conditions for the day.

## ✨ Features

- **Resort Information** — Resort names, locations, elevations, and facilities.
- **Snow Conditions** — Snow depth, recent snowfall, and snow quality.
- **Weather Forecasts** — Temperature, wind speed, visibility, and forecasts.
- **Lift Status** — Open lifts, total lifts, operating hours, and closures.
- **Trail Status** — Open trails, difficulty levels, and trail closures.
- **Mountain Conditions** — Grooming reports and relevant mountain safety updates.
- **Resort Comparison** — Compare resorts based on snow, weather, and terrain availability.
- **Daily Recommendations** — Identify the best resorts based on current conditions and user preferences.

> Feature availability depends on the data sources integrated into the application.

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Minimal API
- **Runtime:** .NET
- **API Documentation:** Scalar
- **Database:** NeonDB
- **External APIs:** Weather and ski condition data providers
- **Testing:** xUnit / NUnit
- **Version Control:** Git and GitHub

## 🚀 Getting Started

### Prerequisites

Ensure you have installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/downloads)
- An IDE such as [Visual Studio](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/kngovand/SnowGoat.git
   ```

2. Navigate to the project directory:

   ```bash
   cd SnowGoat
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Configure the database connection:

   ```bash
   dotnet user-secrets set "ConnectionStrings:NeonDb" "<your-postgresql-connection-string>" --project src/SnowGoat.Web
   ```

5. Run the application:

   ```bash
   dotnet run --project src/SnowGoat.Web
   ```

6. Open the local URL displayed in the terminal to access Scalar and the API.

### Configuration

Configure external API keys, database connections, and service URLs using `appsettings.json`, environment variables, or .NET User Secrets.

Example configuration:

```json
{
  "ExternalApis": {
    "WeatherApiKey": "",
    "SkiConditionsBaseUrl": ""
  },
  "ConnectionStrings": {
    "NeonDb": ""
  }
}
```

**Security:** NeonDB credentials are currently saved in user secrets. Will be moved later on to Azure Key Vault.

## 📡 API Endpoints

The following endpoints represent the proposed API structure. Update this section as endpoints are implemented.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/` | API welcome message |
| GET | `/health` | Application health check |
| GET | `/scalar/v1` | Scalar UI |
| GET | `/api/resort` | Retrieve all ski resorts |
| POST | `/api/resort` | Create a ski resort |
| GET | `/api/resort/{id}` | Retrieve a ski resort by ID |
| PUT | `/api/resort/{id}` | Update a ski resort by ID |
| DELETE | `/api/resort/{id}` | Delete a ski resort by ID |
| GET | `/api/resort/{resortId}/weatherconditions` | Retrieve weather conditions for a resort |
| POST | `/api/resort/{resortId}/weatherconditions` | Create weather conditions for a resort |
| GET | `/api/resort/{resortId}/weatherconditions/latest` | Retrieve the latest weather conditions for a resort |
| GET | `/api/resort/{resortId}/weatherconditions/{id}` | Retrieve a specific weather condition record for a resort |
| GET | `/api/resort/{resortId}/liftdetails` | Retrieve lift details for a resort |
| POST | `/api/resort/{resortId}/liftdetails` | Create lift details for a resort |
| GET | `/api/resort/{resortId}/liftdetails/latest` | Retrieve the latest lift details for a resort |
| GET | `/api/resort/{resortId}/liftdetails/{id}` | Retrieve a specific lift details record for a resort |


### Scalar UI

To test API endpoints, go to `https://localhost:[YOUR_PORT_HERE]/scalar/v1`.

### Example Request

```http
GET /api/resorts/1/conditions
```

### Example Response

```json
{
  "resortId": 1,
  "resortName": "Example Mountain",
  "lastUpdated": "2026-10-23T08:00:00Z",
  "snowConditions": {
    "baseDepthCm": 120,
    "newSnow24HoursCm": 15,
    "newSnow48HoursCm": 25
  },
  "lifts": {
    "open": 8,
    "total": 10
  },
  "trails": {
    "open": 42,
    "total": 55
  },
  "weather": {
    "temperatureCelsius": -5,
    "windSpeedKph": 12,
    "visibilityKm": 8
  }
}
```

*The response above is illustrative sample data, not a live resort report.*

## 🧭 Daily Ski Recommendations

The recommendation engine will help users choose a resort based on the factors that matter most to them.

Potential ranking factors include:

- Recent snowfall and snow depth.
- Percentage of lifts and trails open.
- Weather conditions and visibility.
- Wind speeds and potential lift restrictions.
- Resort distance and estimated travel time.
- Ski ability level and preferred terrain.
- Ticket prices and operating hours, where available.

Future iterations may support custom user preferences and a weighted scoring system to rank resorts for the day.

## 🏗️ Project Structure

Project layout:

```text
snowgoat-api/
├── Endpoints/
│   ├── ResortEndpoints.cs
│   ├── WeatherConditionsEndpoints.cs
│   ├── LiftDetails.cs
│   └── RecommendationEndpoints.cs
├── Models/
│   ├── Resort.cs
│   ├── SnowConditions.cs
│   ├── WeatherConditions.cs
│   └── LiftDetails.cs
├── Services/
│   ├── ResortService.cs
│   ├── WeatherConditionsService.cs
│   └── LiftDetailsService.cs
│   └── RecommendationService.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Tests/
├── Extensions/
│   └── ApplicationExtensions.cs
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── README.md
```

## 🧪 Testing

Run automated tests from the repository root:

```bash
dotnet test
```

Recommended test coverage includes:

- Valid and invalid resort lookups.
- Query parameter validation.
- Missing or unavailable weather and snow data.
- Recommendation ranking logic.
- External API failures and timeouts.
- HTTP status codes and response formats.

## 🔄 Data Sources and Freshness

The API may integrate external providers for weather forecasts, snowfall reports, lift operations, and trail status.

For each provider, document:

- Provider name and API documentation.
- Available data fields and units.
- Update frequency and timestamps.
- Rate limits and authentication requirements.
- Attribution, licensing, and usage restrictions.
- Fallback behaviour when data is unavailable.

Ski conditions can change rapidly. Responses should include timestamps and distinguish stale or unavailable data from confirmed current conditions.

## ⚠️ Error Handling

The API should return appropriate HTTP status codes and consistent error responses.

| Status Code | Meaning |
|---|---|
| `200 OK` | Request completed successfully |
| `400 Bad Request` | Invalid request parameters |
| `404 Not Found` | Resort or resource not found |
| `429 Too Many Requests` | Rate limit exceeded |
| `500 Internal Server Error` | Unexpected server error |
| `503 Service Unavailable` | Required upstream service unavailable |

## 🗺️ Roadmap

- [x] Implement core resort endpoints.
- [ ] Integrate weather data.
- [ ] Integrate snowfall and snow-depth reports.
- [ ] Add lift and trail status tracking.
- [ ] Connect a persistent database.
- [ ] Implement resort comparison.
- [ ] Develop a daily recommendation engine.
- [ ] Add location-based resort discovery.
- [ ] Implement caching and API resilience.
- [ ] Expand automated tests and CI/CD.
- [ ] Deploy the API to a cloud platform.

## 🤝 Contributing

Contributions, bug reports, and feature suggestions are welcome.

1. Fork the repository.
2. Create a feature branch.
3. Make and test your changes.
4. Submit a pull request describing your changes.

## 📄 License

TBD: This project will be licensed under the [MIT License](LICENSE).

## ⚠️ Disclaimer

Weather, snow conditions, lift operations, and avalanche risks can change rapidly. Information provided by this API should not replace official resort announcements, local mountain safety guidance, or official avalanche forecasts.

Always verify critical conditions with the relevant authorities before travelling or skiing.

---

**Built with C# and ASP.NET Core Minimal APIs.**
