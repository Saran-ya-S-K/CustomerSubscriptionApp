# CustomerSubscriptionApp Server Side

A simple Blazor Server application with login, password reset, and Customer Subscription management.

---

## Features
- Login, Register, Logout (ASP.NET Core Identity).
- Customer Subscription page (Blazor UI).
- APIs:
  - Get subscriptions (with filters) – EF Core.
  - Add, Update, Delete subscriptions – EF Core.
  - Update subscription count (+/-) – EF Core.
- Error handling (400, 404, 500 responses).
- SQL Server database integration.

---

## Requirements
- Visual Studio 2022
- .NET 7 or 8 SDK
- Microsoft SQL Server (Express or full)

---

## Setup Instructions
1. Clone or unzip the project.
2. Open in **Visual Studio**.
3. Update `appsettings.json` with your SQL Server connection:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(YourServer);Database=(YourDatabase);Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   }
4. Configure the Connection String in the Program.cs in the WEBAPI project.
5. Add Cors confiuration to add cors and add your client side url.
6. Install the Entity Framework SQLServer and Entity Framework Tools in Order to perform migration and to implement the CURD operation.
7. Install Entity Microsoft.AspNetCore.Identity.EntityFrameworkCore
8. Addded the Identity Configuration service in the Program.cs
9. Create one default user for Login Check use userid: testuser, password:Test@1234, and for Password reset EmailID:test@example.com.
10.No JWT token authentication is used here for creating the LoginTokens.
11.Before Starting the application add migration and update the database.
