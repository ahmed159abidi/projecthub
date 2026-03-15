# 🚀 ProjectHub — SaaS Project Management

Full-stack application built with **Angular 17** (frontend) + **.NET 9 Web API** (backend).  
Designed from the UML diagram and Cahier des Charges: Societe · Utilisateur · TypeUtilisateur · Projet · Tache · SousTache · Pointage · Role · Permission · Module · Attachement · MembreDuProjet.

---

## ✨ Modules & Features

- **Dashboard**: Admin & User stats with dynamic signals.
- **User Management**: CRUD Users with Societe-based isolation (SaaS).
- **Project & Task Management**: CRUD Projects and Tasks with multiple assignments.
- **RH & Personnel**: Congés (Annuel, Maladie, RTT), Absences tracking, and Pointage.
- **Evaluation & Tests**: Dynamic technical tests with automatic scoring.
- **Communication**: Real-time Chat with role-based identity display.
- **Security**: RBAC (Role-Based Access Control) with dynamic permissions.

---

## 📁 Project Structure

```
projecthub/
├── backend/                         # .NET 9 Web API
│   ├── Controllers/
│   │   ├── AuthController.cs        # Login, Register
│   │   ├── ChatController.cs        # Messages & Conversation
│   │   ├── DashboardController.cs   # Admin & User stats
│   │   ├── NotificationsController.cs # System notifications
│   │   ├── PointageController.cs    # Work hours tracking
│   │   ├── ProjetsController.cs     # Projects & Tasks
│   │   ├── RhController.cs          # Congés & Absences
│   │   ├── TestsController.cs       # Technical tests & results
│   │   └── UtilisateursController.cs # Users & Permissions management
│   ├── Models/Models.cs             # EF entities with dynamic permissions
│   ├── DTOs/DTOs.cs                 # Request/Response DTOs
│   ├── Data/AppDbContext.cs         # EF Core DbContext + Seed data
│   ├── Services/JwtService.cs       # JWT generation & validation
│   └── appsettings.json             # DB connection + JWT config
│
├── frontend/                        # Angular 17 Standalone
│   └── src/app/
│       ├── core/                    # Models, Services, Interceptors, Guards
│       ├── features/
│       │   ├── auth/                # Login & Register
│       │   ├── admin/               # Dashboard, Users, Projects, Roles/Permissions
│       │   └── user/                # Dashboard, Projects, Tasks, RH, Pointage, Chat, Tests
│       └── shared/components/sidebar/ # Dynamic Sidebars (Admin & User)
│
└── scripts_new/                     # SQL Scripts & Resources
    └── initial_schema.sql           # Full SQL Server script with schema & data
```

---

## ⚙️ Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 9.0+ |
| SQL Server | 2019+ (or LocalDB) |
| Node.js | 18+ |
| Angular CLI | 17+ |

---

## 🔧 Installation & Setup

### 1. Database Configuration
You have two options to setup the database:

**Option A: Automatic (EF Core)**
1. Edit `backend/appsettings.json` connection string.
2. Run `dotnet ef database update` in the `backend` folder.

**Option B: Manual (SQL Script)**
1. Open **SQL Server Management Studio (SSMS)**.
2. Execute the script located at `scripts_new/initial_schema.sql`.

### 2. Backend Startup
```bash
cd backend
dotnet restore
dotnet build
dotnet run
```
API starts at: **http://localhost:5000**

### 3. Frontend Startup
```bash
cd frontend
npm install
npm start
```
Frontend starts at: **http://localhost:4200**

---

## 🔑 Default Accounts

| Role | Email | Password |
|------|-------|----------|
| SuperAdmin | `superadmin@projecthub.com` | `Admin@123` |
| Admin | `admin@projecthub.com` | `Admin@123` |
| Developer | `ahmed@projecthub.com` | `User@123` |

---

## 🎨 Frontend Setup

```bash
cd frontend
npm install
ng serve
```

App will start at: **http://localhost:4200**

---

## 🔐 Demo Accounts

| Role | Email | Password |
|------|-------|----------|
| Super Admin | superadmin@projecthub.com | Admin@123 |
| Admin | admin@projecthub.com | Admin@123 |
| Chef de Projet | ahmed@projecthub.com | User@123 |

---

## 🔀 Routing

### Public
| Route | Component |
|-------|-----------|
| `/auth/login` | Login |
| `/auth/register` | Register |

### Admin (requires Admin/SuperAdmin role)
| Route | Component |
|-------|-----------|
| `/admin/dashboard` | Dashboard stats |
| `/admin/users` | User management |
| `/admin/projects` | Project management |
| `/admin/roles` | Roles & Permissions |

### User (any authenticated user)
| Route | Component |
|-------|-----------|
| `/user/dashboard` | Personal dashboard |
| `/user/projects` | My projects |
| `/user/tasks` | My tasks |

---

## 🔌 API Endpoints

### Auth
```
POST /api/auth/login          { email, password }
POST /api/auth/register       { nom, email, password, typeUtilisateurId }
POST /api/auth/change-password { oldPassword, newPassword }  [Auth]
```

### Utilisateurs
```
GET    /api/utilisateurs              [Admin] → paginated list
GET    /api/utilisateurs/{id}         [Auth]
GET    /api/utilisateurs/me           [Auth]
POST   /api/utilisateurs              [Admin]
PUT    /api/utilisateurs/{id}         [Auth]
DELETE /api/utilisateurs/{id}         [SuperAdmin]
```

### Projets
```
GET    /api/projets                   [Auth] → paginated, filtered by user
GET    /api/projets/{id}              [Auth]
POST   /api/projets                   [Admin]
PUT    /api/projets/{id}              [Auth]
DELETE /api/projets/{id}              [Admin]
GET    /api/projets/{id}/membres      [Auth]
POST   /api/projets/{id}/membres      [Auth]
```

### Taches
```
GET    /api/taches                    [Auth] → filtered by user assignments
POST   /api/taches                    [Auth]
PUT    /api/taches/{id}               [Auth]
DELETE /api/taches/{id}               [Auth]
```

### Dashboard
```
GET /api/dashboard/admin              [Admin]
GET /api/dashboard/user               [Auth]
```

### Lookups
```
GET /api/roles                        [Admin]
GET /api/types-utilisateurs           [Auth]
GET /api/societes                     [Admin]
```

---

## 🏗️ UML Entities Implemented

| Entity | Status |
|--------|--------|
| Societe | ✅ Model + Seeded |
| TypeUtilisateur | ✅ Model + Seeded (6 types) |
| Utilisateur | ✅ Full CRUD + JWT |
| Role | ✅ CRUD |
| Module | ✅ Model + Seeded |
| Permission | ✅ Model |
| Projet | ✅ Full CRUD |
| ProjetUtilisateur | ✅ Pivot N:M |
| MembreDuProjet | ✅ Full |
| Tache | ✅ Full CRUD |
| SousTache | ✅ Model |
| TacheAssignation | ✅ Pivot N:M |
| Attachement | ✅ Model |
| Pointage | ✅ Model + Stats |
| TypePointage | ✅ Model |
| Application | ✅ Model |

---

## 🚀 Production Deployment

### Backend
```bash
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
ng build --configuration production
# Serve dist/ with nginx or deploy to CDN
```

### Environment Variables (Production)
```bash
ConnectionStrings__DefaultConnection="Server=prod-server;..."
JwtSettings__SecretKey="your-production-secret"
```
