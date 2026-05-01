# Mobile Wallet

A simple mobile wallet web app built with ASP.NET Core (.NET 10) Minimal APIs and a static HTML frontend. Users can register, log in, add money, send money to other users, and pay merchants — all backed by an in-memory store.

## Tech stack

- **Backend:** ASP.NET Core Minimal APIs (`net10.0`)
- **Frontend:** Static HTML in `wwwroot/`
- **Storage:** In-memory `Dictionary` (data resets on restart)

## Running locally

```powershell
dotnet run
```

The app starts on `http://localhost:5000` and opens in your default browser automatically.

## API endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/register` | Create a new account (`Name`, `Phone`, `Password`) |
| POST | `/api/login` | Log in with phone + password |
| POST | `/api/add-money` | Add money to a user's balance |
| POST | `/api/send-money` | Transfer money to another user |
| POST | `/api/pay-merchant` | Pay a merchant |
| GET  | `/api/transactions/{phone}` | List transactions for a user |

## Project structure

```
.net project/
├── program.cs              # API routes + models
├── MobileWalletWeb.csproj  # .NET project file
├── wwwroot/index.html      # Frontend
└── .net project.sln        # Solution file
```

## Notes

This is a learning project — passwords are stored in plain text and data lives only in memory. Don't use it as-is for anything real.
