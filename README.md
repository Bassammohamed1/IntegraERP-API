# 🏭 Integra ERP — Manufacturing Enterprise Resource Planning API

**Integra ERP** is a manufacturing-focused Enterprise Resource Planning (ERP) system built with **ASP.NET Core Web API and C#**, designed to organize and manage essential business operations through a centralized backend system.

The system models the core processes of a manufacturing business, connecting inventory, procurement, production, sales, and financial management.

Rather than treating these areas as isolated CRUD operations, Integra ERP is designed around business entities, relationships, and workflows that maintain consistency across different operational modules.

## 🎯 Project Objectives

- Centralize essential manufacturing business operations.
- Manage finished products and raw materials.
- Track inventory across multiple warehouses.
- Organize procurement and goods receiving.
- Manage production orders and material consumption.
- Support sales, invoicing, and payment management.
- Maintain financial records through accounting entities and journal entries.
- Build a maintainable and extensible backend architecture.

## ✨ Core Modules & Features

### 📦 1. Product & Raw Material Management

Manage the items required by manufacturing operations.

**Products:**
- Product information and categorization.
- Cost price and selling price.
- Stock quantity tracking.
- Bill of Materials (BOM) relationships.

**Raw Materials:**
- Raw material information and categorization.
- Cost price.
- Available stock quantity.
- Minimum stock level.
- Reserved quantity.

**Advantages:**
- Separates finished products from production materials.
- Establishes the foundation for manufacturing calculations.
- Supports inventory monitoring and stock planning.
- Provides visibility into material availability and product costs.

### 🏬 2. Multi-Warehouse Inventory Management

Manage inventory across multiple warehouses while maintaining separate stock records for each warehouse.

Key capabilities include:
- Warehouse management.
- Stock tracking by warehouse and item.
- Stock transfers between warehouses.
- Inventory movement records.
- Different movement types for tracking stock changes.

**Advantages:**
- Provides visibility into stock distribution.
- Prevents treating inventory across different warehouses as a single undifferentiated quantity.
- Improves inventory traceability.
- Establishes a foundation for accurate stock reconciliation.

### 🛒 3. Procurement & Purchasing

Manage the purchasing side of manufacturing operations.

The purchasing domain covers:
- Suppliers.
- Purchase orders.
- Purchase order items.
- Goods receiving.
- Purchasing-related records.

**Advantages:**
- Organizes the acquisition of raw materials.
- Connects suppliers and purchased materials with inventory operations.
- Provides a structured foundation for tracking incoming goods.
- Helps maintain a clear purchasing history.

### 🏭 4. Manufacturing & Production Management

Represent manufacturing operations through production orders and Bills of Materials.

Key concepts include:
- Production orders.
- Production order items.
- Bill of Materials (BOM).
- Raw material requirements.
- Material consumption.
- Production status tracking.
- Finished product output.

**Advantages:**
- Connects production requirements with raw material inventory.
- Establishes traceability between production orders and materials.
- Supports production planning.
- Provides a foundation for calculating manufacturing costs.

### 📊 5. Inventory Monitoring & Stock Control

Support inventory monitoring through stock quantities, reservations, and minimum stock levels.

Important business scenarios include:
- Monitoring raw materials against minimum stock levels.
- Identifying products with zero available stock.
- Tracking reserved quantities.
- Recording inventory movements.
- Maintaining separate warehouse stock balances.

**Advantages:**
- Helps identify potential shortages.
- Improves visibility into material availability.
- Supports better inventory planning.
- Reduces the risk of making operational decisions using outdated stock information.

### 🧾 6. Sales Management

Represent customer sales operations through:
- Customers.
- Sales orders.
- Sales order items.
- Order statuses.
- Sales-related records.

**Advantages:**
- Organizes customer orders.
- Connects sales operations with product and inventory data.
- Establishes the foundation for order confirmation, stock reservation, and delivery workflows.

### 💳 7. Invoicing & Payment Management

Manage financial transactions associated with business operations.

Key concepts include:
- Invoices.
- Payments.
- Payment methods.
- Payment statuses.
- Payment-related records.

**Advantages:**
- Separates invoice records from payment transactions.
- Supports tracking outstanding and completed payments.
- Provides a structured foundation for financial reconciliation.
- Connects operational transactions with financial records.

### 📚 8. Accounting & Journal Entries

Represent accounting operations through a structured chart of accounts and journal entries.

Key concepts include:
- Chart of Accounts.
- Account types.
- Account balances.
- Journal entries.
- Debit and credit entries.
- Journal entry statuses.

**Advantages:**
- Establishes a structured representation of financial accounts.
- Supports double-entry accounting concepts.
- Provides a foundation for tracking financial transactions.
- Helps maintain traceability between business operations and accounting records.

## ⚙️ Business Operations

Integra ERP is designed to support business operations beyond basic entity management.

Examples of important operational scenarios include:

| Operation | Business purpose |
|---|---|
| Confirm Order | Move an eligible order into its confirmed state. |
| Cancel Order | Cancel an order according to its business rules. |
| Receive Goods | Record received purchasing items. |
| Reserve Stock | Reserve available inventory for an order. |
| Transfer Stock | Move inventory between warehouses. |
| Create Production Order | Represent a manufacturing requirement. |
| Consume Materials | Record raw materials used in production. |
| Record Payment | Track payment transactions and their status. |
| Post Journal Entry | Represent the accounting posting process. |

These operations are intended to enforce business rules and maintain consistency between related records.

## 🏗️ Architecture — Onion Architecture

Integra ERP follows **Onion Architecture**, emphasizing separation of concerns, dependency inversion, and maintainable application design.

### Project Structure

```text
IntegraERP/
│
├── APILayer/
│   └── Controllers, API configuration,
│       middleware and HTTP endpoints
│
├── ApplicationLayer/
│   └── Business services, interfaces,
│       requests, responses and validation
│
├── DomainLayer/
│   └── Domain models, entities and enums
│
├── InfrastructureLayer/
│   └── Repository implementations,
│       Unit of Work and database access
│
├── IntegraERPTests/
│   └── Automated tests
│
├── .github/
│   └── workflows/
│
├── Dockerfile
├── docker-compose.yml
└── IntegraERP.slnx
```

### Layer Responsibilities

**Domain Layer**
- Contains the core domain entities and business concepts.
- Defines the fundamental business structure.
- Remains independent of infrastructure concerns.

**Application Layer**
- Contains application services and business operations.
- Defines repository and Unit of Work abstractions.
- Coordinates application use cases and business rules.

**Infrastructure Layer**
- Implements data access abstractions.
- Handles persistence and database communication.
- Provides concrete repository and Unit of Work implementations.

**API Layer**
- Exposes RESTful HTTP endpoints.
- Handles incoming requests and responses.
- Connects the presentation/API boundary with application services.

### Dependency Direction

The architecture follows dependency inversion:

```text
API Layer
   |
   v
Application Layer
   ^
   |
Infrastructure Layer

Domain Layer
   ^
   |
Application Layer
```

The core principle is that business abstractions should not depend on infrastructure implementations.

### Design Patterns

- **Repository Pattern:** Separates data access responsibilities from application logic.
- **Unit of Work Pattern:** Coordinates persistence operations across repositories.
- **Dependency Injection:** Provides loosely coupled dependencies.
- **Service Layer:** Encapsulates application operations and business rules.

## 🧪 Testing

The repository includes a dedicated `IntegraERPTests` project.

Automated testing is an important part of the development process, providing a foundation for validating application behavior and protecting business logic as the system evolves.

## 🐳 Docker & Containerization

The repository includes:
- Dockerfile.
- Docker Compose configuration.
- Docker ignore configuration.

These files provide a containerization setup for packaging and running the application and its configured dependencies.

## 🔄 CI/CD — GitHub Actions

The project includes GitHub Actions workflows to support automated build and test processes.

The CI/CD pipeline is intended to:
- Build the solution.
- Execute automated tests.
- Validate changes through the development workflow.
- Support Docker image building and publishing to GitHub Container Registry.

## 🛠️ Technology Stack

| Category | Technology |
|---|---|
| Programming Language | C# |
| Backend Framework | ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Architecture | Onion Architecture |
| Design Patterns | Repository, Unit of Work |
| Dependency Management | Dependency Injection |
| Containerization | Docker, Docker Compose |
| CI/CD | GitHub Actions |
| Container Registry | GitHub Container Registry |
| Logging | Serilog |
| Validation | Data Annotations / FluentValidation |
| API Documentation | Swagger / OpenAPI |
| Testing | IntegraERPTests project |

## 🚀 Running the Project

1. Clone the repository:

```bash
git clone https://github.com/Bassammohamed1/IntegraERP-API.git
```

2. Open `IntegraERP.slnx` in Visual Studio.

3. Configure the SQL Server connection string.

4. Apply the Entity Framework Core database migrations:

```bash
dotnet ef database update
```

5. Run the API project.

6. Open the Swagger UI to explore the available endpoints.

## 📌 Project Highlights

Integra ERP demonstrates practical backend engineering concepts through a manufacturing-oriented business domain.

Its main engineering focus areas include:

- Enterprise domain modeling.
- Business-oriented API design.
- Onion Architecture and dependency inversion.
- Repository and Unit of Work patterns.
- Multi-warehouse inventory concepts.
- Manufacturing and material management.
- Financial and accounting domain modeling.
- Containerization and CI/CD practices.

## 🔮 Future Development

The system can be extended with additional capabilities such as:
- Advanced reporting and analytics.
- More comprehensive automated integration testing.
- Expanded inventory forecasting.
- Advanced accounting reports.
- Further performance and scalability improvements.

---

**Developed by Bassam Mohamed**

GitHub: https://github.com/Bassammohamed1
