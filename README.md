# AI Email Generator

![CI](https://github.com/<username>/<repo>/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-9.0-purple)
![Angular](https://img.shields.io/badge/Angular-20-red)
![Docker](https://img.shields.io/badge/Docker-ready-blue)
![License](https://img.shields.io/badge/license-MIT-green)

A full-stack web application for generating AI-powered emails with JWT authentication, user profiles, email history, Docker support and automated CI.

## Highlights

- JWT Authentication
- AI-powered email generation
- Email history
- Unit tested
- Docker support
- GitHub Actions CI

## Project Structure
```text
.
├── AiEmailGenerator.Api
├── AiEmailGenerator.Api.Tests
├── ai-email-generator-ui
├── .github
├── docker-compose.yml
├── README.md
└── AI_DEVELOPMENT.md
```

## Features

### Authentication

* User registration and login
* JWT authentication
* Protected routes
* Guest-only routes (Login/Register)
* Logout flow
* User profile

### Email Generation

* Generate emails from a topic
* Multiple tones

  * Professional
  * Friendly
  * Persuasive
  * Casual
* Multiple lengths

  * Short
  * Medium
  * Long
* Copy generated email
* Saved generation history

### UI

* Responsive landing page
* Dashboard
* Pricing page
* Profile page
* Loading spinner
* Toast notifications
* Error handling

### Backend

* ASP.NET Core 9 Web API
* Entity Framework Core
* ASP.NET Identity
* JWT authentication
* SQLite database
* AI Provider abstraction
* REST API

### Frontend

* Angular 20
* Standalone Components
* Angular Router
* HTTP Interceptor
* Route Guards
* Angular Material

### Quality

* Unit tests
* Docker support
* GitHub Actions CI


## Tech Stack

### Backend

* ASP.NET Core 9
* Entity Framework Core
* ASP.NET Identity
* SQLite
* JWT

### Frontend

* Angular
* TypeScript
* SCSS
* Angular Material

### DevOps

* Docker
* Docker Compose
* GitHub Actions


## Architecture

### Backend

```
Controllers
    ↓
Services
    ↓
AI Provider
    ↓
Database
```

### Frontend

```
Pages
    ↓
Shared Components
    ↓
Services
    ↓
REST API
```

## Running Locally

### Backend

```bash
cd AiEmailGenerator.Api

dotnet restore
dotnet ef database update
dotnet run
```

Runs on:

`http://localhost:5030`


### Frontend

```bash
cd ai-email-generator-ui

npm install
ng serve
```

Runs on:

`http://localhost:4200`


## Docker

Run the whole application:

```bash
docker compose up --build
```

Frontend:

`http://localhost:4200`

Backend Swagger:

`http://localhost:8080/swagger`


## Testing

Backend

```bash
dotnet test
```

Frontend

```bash
ng test --watch=false
```


## Continuous Integration

GitHub Actions automatically:

* Restore dependencies
* Build backend
* Run backend tests
* Build frontend
* Run frontend tests

## Future Improvements

- Refresh Tokens
- Email Templates
- Prompt Library
- OpenAI / Anthropic / Homebrew LLM integration
- Role-based authorization
- Admin dashboard
- Redis caching
- Rate limiting
- Localization
- Dark mode


## Project Status

This project was built as a portfolio project to demonstrate modern full-stack development practices using ASP.NET Core, Angular, Docker, automated testing and CI/CD.
