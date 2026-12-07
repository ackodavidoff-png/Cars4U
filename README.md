# 🚗 Cars4U


![.NET Version](https://img.shields.io/badge/.NET-10.0-purple)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-blue)
![License](https://img.shields.io/badge/license-MIT-green)

---

## 📋 Table of Contents

- [About the Project](#about-the-project)
- [Technologies Used](#technologies-used)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Features](#features)
- [Usage](#usage)
- [Database Setup](#database-setup)
- [Configuration](#configuration)
- [Contributing](#contributing)
- [License](#license)
- [Contact](#contact)

---

<a id="about-the-project"></a>
## 📖 About the Project

Cars4U is a web-based application, built as part of the *ASP.NET Fundamentals* course, using the ASP.NET technology, MVC architecture and Entity Framework technology. Cars4U is a car selling platform, similar to a famous bulgarian car selling platform. In Cars4U users can be registered in the machine local SQL database server.  


---

<a id="technologies-used"></a>
## 🛠️ Technologies Used

| Technology            | Version  | Purpose                          |
|-----------------------|----------|----------------------------------|
| ASP.NET Core MVC      | 10.0     | Web framework                    |
| Entity Framework Core | 10.0     | ORM / Database access            |
| Transact SQL          | 22       | Database                         |
| Bootstrap             | 5.3      | Frontend styling                 |
| Razor Pages / Views   | -        | Server-side HTML rendering       |

---


<a id="prerequisites"></a>
## ✅ Prerequisites

Make sure you have the following installed before running the project:

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) or SQLite (if used)
- [Git](https://git-scm.com/)

---

<a id="getting-started"></a>
## 🚀 Getting Started

Follow these steps to get the project running locally.

### 1. Clone the repository

```bash
git clone https://github.com/ackodavidoff-png/Cars4U.git
cd Cars4U
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Apply database migrations

```bash
cd WebApplication1
dotnet ef database update --project WebApplication1.Data --startup-project WebApplication1
```

### 4. Run the application

```bash
dotnet run
dotnet ef database update --project WebApplication1.Data --startup-project WebApplication1
```

The app will be available at `https://localhost:5087` or `https://localhost:7083`.

---

<a id="project-structure"></a>
## 📁 Project Structure

```
WebApplication1/
│
├── Areas/                      # Code for Identity
├── Controllers/                # MVC Controllers
├── Properties/                 # Json information about the project
├── SQLQueries/                 # Helpful SQL queries
├── Views/                      # Razor Views (.cshtml)
├── wwwroot/                    # Static files (CSS, JS, images)
├── appsettings.json            # App configuration
└── Program.cs                  # App entry point and middleware setup

WebApplication1.Data
|
├── Configuration/
│   │
│   ├── Favorites/              # Configuration for favorites in DbContext
│   └── Towns/                  # Configuration for towns in DbContext
├── Migrations/                 # Contains information about the migrations in DbContext
├── Repository/                 # Repositories for the application
├── Seeding/
│   │
│   └── Utilities/
│       │
│       └── IdentitySeeder.cs   # Seeds information about the Admin account
└── ApplicationDbContext.cs     # Application Database context

WebApplication1.Data.Models/
│
├── Enums/                      # Contains enumerations in the Database
├── ApplicationUser.cs          # Contains properties about the application user
├── Car.cs                      # Contains properties about the car
├── Favorite.cs                 # Contains properties about the favorites
└── Town.cs                     # Contains properties about the towns

WebApplication1.GCommon/
│
├── ApplicationConstraints.cs   # Constraints for the application
├── EntityConstraints.cs        # Constraints for the entities in the database
├── Error messages.cs           # Error messages for the application
├── IdentityConstants.cs        # Constants for identity
├── NotificationMessages.cs     # Notification messages
└── PaginatedList.cs            # An enumerable for paginations

WebApplication1.Services/       #Business logic / service layer
│
├── Core/                       # Interfaces for the services
├── CarService.cs               # Car service
└── FavoriteService.cs          # Favorites service

WebApplication1.Services.Data/  # DTOs for the applicatiion

WebApplication1.Services.Tests/ #Tests for the services

WebApplication1.ViewModels/     # ViewModels
```

---

<a id="features"></a>
## ✨ Features

- [✅] User registration and login (ASP.NET Identity)
- [✅] Create car (Login required)
- [✅] Preview car
- [✅] Edit car (Login required)
- [✅] Delete car (Login required)
- [✅] Input validation (server-side & client-side)
- [✅] Responsive UI with Bootstrap
- [✅] Browse cars by town
- [✅] Add cars to favorites (Login required)  
### ✨ New features
- [✅] New design
- [✅] Admin panel (Only for admins)
- [✅] Town Manager (Only for admins)
- [✅] Car Manager (Only for admins)
- [✅] User Manager (Only for admins)
- [✅] User role manager (Only for admins)
- [✅] Top 3 cars in the home page

---

<a id="usage"></a>
## 💻 Usage

How to register  
![Register](docs/images/register_screenshot.png)
```
1. Go to Register.
2. Type your firstname, last name, username, town, password, then confirm your password.
3. Click "Register".
```

You can login with the Admin account  
Admin account info  
Username: `Admin`  
Password: `123456admin`

How to login  
![Login](docs/images/screenshot_login.png)
```
1. Go to Login.
2. Type your username and password.
3. Click "Login".
```

How to add a car  
![Cars](docs/images/cars_screenshot.png)  
![AddCars](docs/images/create_car_screenshot.png)  
![CarAdded](docs/images/car_created_screenshot.png)  

```
1. Make sure you are logged in.
2. Go to Cars or My cars.
3. Click "Add car".
4. Type your information about the car.
5. Click "Add".
```

![MyCars](docs/images/my_cars_screenshot.png)
![EditCar](docs/images/edit_car_screenshot.png)  
![CarEdited](docs/images/car_edited_screenshot.png)

How to edit a car
```
1. Make sure you are logged in.
2. Go to My cars.
3. Click "Edit" on the car you want to edit.
4. Edit some of the fields.
5. Click "Save changes".
```

![DeleteCar](docs/images/delete_car_screenshot.png)
![CarDeleteConfirmation](docs/images/car_delete_confirmation.png)

How to delete a car
```
1. Make sure you are logged in.
2. Go to My cars.
3. Click "Delete" on the car you want to delete.
4. On the confirmation page click on "Yes"
```

The Admin panel should look something like this  
![AdminPanel](docs/images/admin_panel_screenshot.png)

![TownManager](docs/images/admin_panel_town_manager.png)

How to delete town (Only for admins)  
```
1. Make sure you are logged in with the built-in Admin account or any other account with an Admin role.
2. Go to Town manager in the Admin panel.
3. Go to the town you want to delete.
4. Make sure there are no users registered in this town, otherwise the system won't let you delete it.
5. Click "Delete".
6. On the confirmation page click "Yes".
```

How to Edit town name (Only for admins)
```
1. Make sure you are logged in with the built-in Admin account or any other account with an Admin role.
2. Go to Town manager in the Admin panel.
3. Go to the town you want to edit its name.
4. Write down the new name of the town.
5. Click "Edit".
```

![CarManager](docs/images/admin_panel_car_manager.png)

How to Delete user's car (Only for admins)
```
1. Make sure you are logged in with the built-in Admin account or any other account with an Admin role.
2. Go to Car manager in the Admin panel.
3. Go to the car you want to delete.
4. Click "Delete".
5. On the confirmation page click "Yes".
```

![UserManager](docs/images/admin_panel_user_manager.png)

How to Delete user (Only for admins)
```
1. Make sure you are logged in with the built-in Admin account or any other account with an Admin role.
2. Go to User manager in the Admin panel.
3. Go to the user you want to delete.
4. Click "Delete".
5. On the confirmation page click "Yes".
```

![UserRoleManager](docs/images/admin_panel_user_role_manager.png)

How to assign/remove user's role
```
1. Make sure you are logged in with the built-in Admin account or any other account with an Admin role.
2. Go to User role changer in the Admin panel.
3. Go to the user you want to assign/remove a role.
4. In the dropdown select the role you want to assign/remove.
5. Click "Assign" or "Remove".
```

**Important** You can not delete the default Admin user or changing its role.

<a id="database-setup"></a>
## 🗄️ Database Setup

The project uses **Entity Framework Core** with a Code-First approach.

Connection string is configured in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Cars4U;Trusted_Connection=True;Encrypt=false"
}
```

To create and seed the database:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

<a id="configuration"></a>
## ⚙️ Configuration

Key settings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Cars4U;Trusted_Connection=True;Encrypt=false"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Important:** If the default connection string does not work, go to the `appsettings.json` and change the server name to your local database SQL server.

<a id="contributing"></a>
## 🤝 Contributing

Contributions are welcome! To contribute:

1. Fork the repository
2. Create a new branch: `git checkout -b feature/your-feature-name`
3. Commit your changes: `git commit -m "Add some feature"`
4. Push to the branch: `git push origin feature/your-feature-name`
5. Open a Pull Request

---

<a id="license"></a>
## 📄 License

This project is licensed under the **MIT License**.

---

<a id="contact"></a>
## 📬 Contact

[ackodavidoff-png](https://github.com/ackodavidoff-png/Cars4U)

Project Link: [https://github.com/ackodavidoff-png/Cars4U](https://github.com/ackodavidoff-png/Cars4U)

---

*Built as part of the **ASP.NET Fundamentals** course.*
