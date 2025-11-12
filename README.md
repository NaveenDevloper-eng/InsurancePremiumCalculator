<<<<<<< HEAD
# InsurancePremiumCalculator
As a Member I would like to have an ability to choose various options on the screen  So that I can view the monthly premiums calculated and displayed on the screen Develop an UI which accepts the below data and return a monthly premium amount to be calculated.
=======
# Insurance Premium Calculator

This repository contains a minimal solution for calculating monthly death premiums based on user inputs.

Contents:
- `backend/` - .NET 7 Web API that validates inputs and calculates the monthly premium.
- `backend/tests/` - xUnit unit tests for the premium calculator logic.
- `frontend/` - Minimal React app that accepts user input and calls the backend API.
- `database_design.md` - Database table design (diagram/representation only).

Assumptions and important notes:
- The user story requested a "monthly premium" and supplied a formula that included `* 12`. To avoid ambiguity, I interpreted the provided formula as computing an *annual premium*:

  Death Premium (annual) = (Death Cover amount * Occupation Rating Factor * Age) / 1000 * 12

  Therefore the monthly premium we display is annual / 12, which simplifies to:

  Monthly Premium = (Death Cover amount * Occupation Rating Factor * Age) / 1000

  If you prefer interpreting the provided formula differently, edit `backend/Services/PremiumCalculator.cs` where it's computed.

- All inputs are mandatory. The backend does strict validation and will return HTTP 400 with helpful messages for invalid data.
- The occupation dropdown triggers a calculation when all other inputs are present (the frontend enforces this behavior).

Prerequisites:
- .NET 7 SDK (or .NET 6 if you prefer; update TargetFramework in csproj if needed)
- Node.js (for the React frontend)

Quick run (development):
1. Start backend API
   - Open a terminal and run:

```powershell
cd backend
dotnet restore
dotnet run --urls "http://localhost:5000"
```

2. Start frontend

```powershell
cd frontend
npm install
npm start
```

Open the React app at http://localhost:3000. The frontend will call the API at `http://localhost:5000/api/premium/calculate`.

Testing:
- Backend tests are under `backend/tests`. Run using:

```powershell
cd backend\tests
dotnet test
```

If you want, I can run the build/tests for you (requires a local environment) or adjust the port/cors settings.

Next steps I can do on request:
- Add Swagger/OpenAPI metadata to the backend.
- Improve frontend UX and perform client-side validation with better UI messages.
- Persist calculations to a database (I included a DB table design in `database_design.md`).
>>>>>>> b212a90 (Initial commit: Insurance Premium Calculator)
