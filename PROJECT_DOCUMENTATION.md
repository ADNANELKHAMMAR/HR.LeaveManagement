# HR Leave Management System - Project Documentation

## 📋 Project Overview

**HR Leave Management System** is a comprehensive enterprise application for managing employee leave requests, built using **Clean Architecture** and **CQRS pattern** in .NET.

## 🏗️ Architecture Overview

The system follows **Clean Architecture** principles with clear separation of concerns:

```
📁 HR.LeaveManagement.Clean/
├── 📁 HR.LeaveManagement.API/          # Web API Layer
├── 📁 HR.LeaveManagement.Application/  # Business Logic (CQRS)
├── 📁 HR.LeaveManagement.Domain/      # Core Domain Models
├── 📁 HR.LeaveManagement.Infrastructure/ # External Services
├── 📁 HR.LeaveManagement.Persistence/ # Database Access
├── 📁 HR.LeaveManagement.BlazorUI/     # Frontend (Updated with Modern UI)
├── 📁 HR.LeaveManagement.Identity/    # Authentication
└── 📁 Test Projects/                  # Unit & Integration Tests
```

## 🎯 Key Features

### **Leave Management**
- Create, edit, and manage leave types
- Submit and track leave requests
- Approval workflow for managers
- Leave balance tracking

### **User Roles**
- **Employees**: Submit and track leave requests
- **Managers**: Approve/reject leave requests
- **Administrators**: Manage leave types and system settings

### **Modern UI Components**
- Responsive Bootstrap 5 design
- Interactive dashboards with statistics
- Advanced filtering and search
- Real-time status updates
- Mobile-friendly interface

## 🔧 Technical Stack

### **Backend**
- **.NET 8** (C#)
- **Entity Framework Core** (ORM)
- **MediatR** (CQRS implementation)
- **AutoMapper** (Object mapping)
- **ASP.NET Core Identity** (Authentication)
- **JWT Tokens** (API security)

### **Frontend**
- **Blazor WebAssembly**
- **Bootstrap 5** (CSS framework)
- **Bootstrap Icons** (Visual elements)
- **Custom CSS** (Modern styling)

### **Database**
- **SQL Server** (Primary database)
- **Code-First Migrations**

### **Testing**
- **xUnit** (Unit testing)
- **Moq** (Mocking framework)
- **Integration Tests**

## 📂 Project Structure Details

### **1. API Layer** (`HR.LeaveManagement.API`)
- RESTful endpoints for frontend consumption
- Controller classes handling HTTP requests
- Dependency injection configuration
- Swagger documentation

### **2. Application Layer** (`HR.LeaveManagement.Application`)
- **CQRS Pattern Implementation**:
  - `Commands/` - Write operations (Create, Update, Delete)
  - `Queries/` - Read operations (Get, List, Search)
  - `DTOs/` - Data Transfer Objects
  - `Interfaces/` - Repository interfaces
- Business logic and validation
- AutoMapper profiles

### **3. Domain Layer** (`HR.LeaveManagement.Domain`)
- Core business entities:
  - `LeaveType` (Vacation, Sick, Personal, etc.)
  - `LeaveRequest` (Employee leave applications)
  - `LeaveAllocation` (Assigned leave days)
- Domain exceptions
- Enums and constants

### **4. Infrastructure Layer** (`HR.LeaveManagement.Infrastructure`)
- Email services
- File storage
- External API integrations
- Background jobs

### **5. Persistence Layer** (`HR.LeaveManagement.Persistence`)
- Database context (`ApplicationDbContext`)
- Repository implementations
- Database migrations
- Seed data

### **6. Blazor UI** (`HR.LeaveManagement.BlazorUI`)
- **Pages/** - Main application pages:
  - `Index.razor` - Modern dashboard (updated)
  - `LeaveTypes/` - Leave type management (updated)
  - `LeaveRequests/` - Leave request workflow (updated)
  - `Login/Register/` - Authentication pages
- **Services/** - API service clients
- **Models/** - View models
- **wwwroot/** - Static assets and CSS

### **7. Identity** (`HR.LeaveManagement.Identity`)
- User authentication
- Role-based authorization
- JWT token generation
- User management

## 🚀 Getting Started

### **Prerequisites**
- .NET 8 SDK
- SQL Server
- Node.js (for frontend dependencies)

### **Setup Instructions**

1. **Clone the repository:**
   ```bash
   git clone https://github.com/ADNANELKHAMMAR/HR.LeaveManagement.git
   cd HR.LeaveManagement.Clean
   ```

2. **Configure database connection:**
   - Update `appsettings.json` files with your SQL Server connection string

3. **Apply database migrations:**
   ```bash
   cd HR.LeaveManagement.Persistence
   dotnet ef database update
   ```

4. **Run the application:**
   ```bash
   # Run API
   cd HR.LeaveManagement.API
   dotnet run
   
   # Run Blazor UI
   cd HR.LeaveManagement.BlazorUI
   dotnet run
   ```

5. **Access the application:**
   - API: `https://localhost:5001`
   - Blazor UI: `https://localhost:5002`

## 🎨 Modern UI Features (Recently Updated)

### **Dashboard Page** (`Index.razor`)
- Welcome message with current date
- Quick statistics cards (Available Leave, Used Leave, Pending Requests)
- Quick actions menu (Request Leave, My Requests, Leave Types, Profile)
- Recent activity table

### **Leave Types Management** (`LeaveTypes/Index.razor`)
- Search functionality
- Card-based layout
- Icon integration
- Responsive table with actions
- Loading states

### **Leave Requests Dashboard** (`LeaveRequests/Index.razor`)
- Statistics cards with icons
- Advanced filtering (status, date range, search)
- Employee avatars
- Enhanced table layout
- Status badges

### **CSS Enhancements** (`app.css`)
- Hover effects
- Avatar styling
- Card shadows
- Responsive adjustments
- Modern form controls

## 🔄 CQRS Pattern Implementation

The application uses **Command Query Responsibility Segregation**:

### **Commands (Write Operations)**
```csharp
// Example: CreateLeaveTypeCommand
public class CreateLeaveTypeCommand : IRequest<int>
{
    public string Name { get; set; }
    public int DefaultDays { get; set; }
}

public class CreateLeaveTypeCommandHandler : IRequestHandler<CreateLeaveTypeCommand, int>
{
    public async Task<int> Handle(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        // Business logic here
    }
}
```

### **Queries (Read Operations)**
```csharp
// Example: GetLeaveTypesQuery
public class GetLeaveTypesQuery : IRequest<List<LeaveTypeDto>>
{
}

public class GetLeaveTypesQueryHandler : IRequestHandler<GetLeaveTypesQuery, List<LeaveTypeDto>>
{
    public async Task<List<LeaveTypeDto>> Handle(GetLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        // Query logic here
    }
}
```

## 📊 Database Schema

### **Main Tables**

| Table | Description |
|--------|-------------|
| `LeaveTypes` | Types of leave (Vacation, Sick, etc.) |
| `LeaveRequests` | Employee leave requests |
| `LeaveAllocations` | Assigned leave days per employee |
| `AspNetUsers` | User accounts (Identity) |
| `AspNetRoles` | User roles (Employee, Manager, Admin) |

### **Key Relationships**
- `LeaveRequest` → `LeaveType` (Many-to-One)
- `LeaveRequest` → `Employee` (Many-to-One)
- `LeaveAllocation` → `LeaveType` (Many-to-One)
- `LeaveAllocation` → `Employee` (Many-to-One)

## 🔒 Authentication & Authorization

### **Roles**
- **Administrator**: Full system access
- **Manager**: Can approve/reject leave requests
- **Employee**: Can submit and view own requests

### **Policies**
- Role-based access control
- Attribute-based authorization (`[Authorize(Roles = "Administrator")]`)
- Policy-based authorization for complex rules

## 🧪 Testing Strategy

### **Unit Tests**
- Test individual components in isolation
- Mock dependencies using Moq
- Focus on business logic

### **Integration Tests**
- Test API endpoints
- Test database interactions
- Verify complete workflows

### **Test Coverage**
- Domain layer validation
- Application layer business logic
- API controller responses
- Repository operations

## 🛠️ Common Development Tasks

### **Adding a New Feature**
1. Create DTOs in `Application/DTOs/`
2. Add database entities in `Domain/`
3. Create repository interface in `Application/Interfaces/`
4. Implement repository in `Persistence/`
5. Add CQRS commands/queries in `Application/`
6. Create API endpoints in `API/Controllers/`
7. Add UI components in `BlazorUI/Pages/`
8. Write unit tests

### **Adding a New Page**
1. Create Razor component in `BlazorUI/Pages/`
2. Add service methods if needed
3. Create view model in `BlazorUI/Models/`
4. Add navigation link in `Shared/NavMenu.razor`
5. Style with Bootstrap classes and custom CSS

## 📁 File Naming Conventions

- **Commands**: `CreateEntityCommand`, `UpdateEntityCommand`, `DeleteEntityCommand`
- **Queries**: `GetEntityQuery`, `GetEntitiesQuery`, `GetEntityDetailQuery`
- **Handlers**: `CommandNameHandler`, `QueryNameHandler`
- **DTOs**: `EntityDto`, `EntityCreateDto`, `EntityUpdateDto`
- **Pages**: `EntityName.razor`, `EntityName.razor.cs`

## 🎯 Best Practices

### **Clean Code**
- Follow SOLID principles
- Single Responsibility Principle
- Meaningful method and variable names
- Consistent naming conventions

### **Performance**
- Use async/await for I/O operations
- Implement caching where appropriate
- Optimize database queries
- Use pagination for large datasets

### **Security**
- Always validate input
- Use parameterized queries
- Implement proper authorization
- Sanitize user input
- Use HTTPS everywhere

## 🔗 API Endpoints

### **Leave Types**
- `GET /api/leavetypes` - Get all leave types
- `GET /api/leavetypes/{id}` - Get leave type by ID
- `POST /api/leavetypes` - Create new leave type
- `PUT /api/leavetypes/{id}` - Update leave type
- `DELETE /api/leavetypes/{id}` - Delete leave type

### **Leave Requests**
- `GET /api/leaverequests` - Get all leave requests
- `GET /api/leaverequests/{id}` - Get leave request by ID
- `POST /api/leaverequests` - Create new leave request
- `PUT /api/leaverequests/{id}` - Update leave request
- `PUT /api/leaverequests/{id}/approve` - Approve request
- `PUT /api/leaverequests/{id}/reject` - Reject request

### **Authentication**
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/refresh` - Refresh token

## 📚 Learning Resources

### **Clean Architecture**
- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft Clean Architecture Template](https://docs.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)

### **CQRS Pattern**
- [CQRS Pattern Overview](https://docs.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- [MediatR Documentation](https://github.com/jbogard/MediatR)

### **Blazor**
- [Official Blazor Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor/)
- [Blazor University](https://blazor-university.com/)

### **Entity Framework Core**
- [EF Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [EF Core Performance Tips](https://docs.microsoft.com/en-us/ef/core/performance/)

## 🤝 Contributing

### **Branch Strategy**
- `main` - Production ready code
- `develop` - Integration branch
- `feature/*` - New features
- `bugfix/*` - Bug fixes
- `hotfix/*` - Critical production fixes

### **Pull Request Process**
1. Create feature branch from `develop`
2. Implement feature with tests
3. Update documentation
4. Create pull request to `develop`
5. Get code review approval
6. Merge to `develop`

### **Commit Messages**
- Use present tense ("Add feature" not "Added feature")
- First line: Summary (< 50 chars)
- Blank line
- Detailed explanation (if needed)
- Reference issue numbers

## 🐛 Troubleshooting

### **Common Issues**

**Database Connection Errors**
- Verify connection string in `appsettings.json`
- Check SQL Server is running
- Ensure user has proper permissions

**Migration Issues**
```bash
# Remove last migration
dotnet ef migrations remove

# Recreate migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update
```

**Blazor UI Not Loading**
- Check browser console for errors
- Verify API is running
- Clear browser cache
- Check CORS settings

## 📈 Future Enhancements

### **Planned Features**
- [ ] Email notifications for leave status changes
- [ ] Calendar view for leave requests
- [ ] Leave balance reports
- [ ] Team leave overview for managers
- [ ] Mobile app integration

### **Technical Improvements**
- [ ] Implement Redis caching
- [ ] Add API rate limiting
- [ ] Enhance logging and monitoring
- [ ] Implement CI/CD pipeline
- [ ] Add end-to-end tests

## 📞 Support

For issues, questions, or contributions:
- **GitHub Issues**: Report bugs and request features
- **Pull Requests**: Contribute code improvements
- **Documentation**: Help improve this guide

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

*Last updated: 2026-05-26*
*Generated by Mistral Vibe for project documentation*