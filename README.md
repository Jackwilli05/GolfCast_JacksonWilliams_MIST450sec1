# GolfCast

## Project Overview

GolfCast is an ASP.NET Core MVC web application that combines a golf course directory with live NOAA weather forecasts. The application helps golfers discover courses and make informed decisions about when and where to play.

## Features

- Create, read, update, and delete golf course records.
- Search courses by name, location, or course type.
- 24 initial golf course records across three regions.
- Live NOAA weather forecasts for Morgantown, Pittsburgh, and Washington DC.
- Weather-based golf ratings and recommendations.
- Dynamic product and service suggestions.

## Technologies Used

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- Microsoft SQL Server
- Docker
- Bootstrap
- NOAA National Weather Service API
- Visual Studio Code
- GitHub

## NOAA Weather Data

GolfCast retrieves live regional forecasts from the National Weather Service API.

API: https://api.weather.gov

The application uses temperature, precipitation probability, wind conditions, and weather descriptions to generate golf recommendations.

## Entrepreneurial Opportunities

GolfCast identifies potential business opportunities by recommending products and services based on weather conditions, including golf apparel, waterproof equipment, indoor golf simulators, and tee time reservations.

## Setup Instructions

1. Clone the repository.
2. Install the .NET 10 SDK.
3. Start a Microsoft SQL Server instance.
4. Configure the DefaultConnection connection string using .NET User Secrets.
5. Run dotnet restore.
6. Run dotnet ef database update -- --environment Development.
7. Run dotnet run.
8. Open the localhost URL displayed in the terminal.

The SeedData.cs file contains 24 initial golf course records. Automatic seeding is disabled to preserve user changes and deletions. To populate a new database, temporarily call SeedData.Initialize using a scoped GolfDbContext after building the application, then remove the call after the first successful run.

## Documentation

The accompanying GolfCast.docx document explains the NOAA dataset, lessons learned, and entrepreneurial opportunities.

## Author

Jackson Williams

West Virginia University

MIST 450 - Section 1