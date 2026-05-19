# ABC Pharmacy Management

A small inventory + sales system for the interview assessment.

## Tech Stack
- Backend: ASP.NET Core Web API (.NET 8)
- Frontend: React + Vite
- Persistence: JSON file storage (file-based)
- API Docs: Swagger (enabled in dev)

## Features
### Medicines
- Add medicine
- List medicines
- Search medicines by name

### Grid rules
- **Red**: expiry < 30 days
- **Yellow**: quantity < 10
- Priority: Red first, then Yellow

### Sales
- Sell medicine (reduces quantity)
- Maintains sale history

## Run Backend
```bash
dotnet run --project Backend
```

Backend listens on:
- http://localhost:5000
- https://localhost:5001

## Run Frontend
```bash
cd Frontend
npm install
npm run dev
```

Frontend expects API at `http://localhost:5000` by default.

## Notes / Assumptions
- This is a lightweight assessment project using JSON file persistence (as required).
- No authentication/authorization is implemented (kept focused for the time-boxed task).

## Future Improvements
- Add proper validation and error messages for all endpoints
- Introduce database + EF Core
- Add integration tests
- Add Dockerfile and CI pipeline
- Add authentication and RBAC

