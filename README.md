# 🏭 Integra ERP — Manufacturing Enterprise Resource Planning System

**Integra ERP** is a manufacturing-focused Enterprise Resource Planning system built using **ASP.NET Core Web API, C#, and SQL Server**. It provides a centralized backend solution for managing and connecting essential business operations, including procurement, inventory, manufacturing, sales, invoicing, payments, and accounting.

Unlike conventional CRUD-based applications, Integra ERP incorporates real-world business workflows that coordinate multiple entities and ensure consistency across interconnected business operations.

The project emphasizes clean architecture, domain modeling, business logic, automated testing, and maintainable backend development.

## 🚀 Core Modules & Features

### 📦 1. Product & Raw Material Management

Manage finished products and the raw materials required for manufacturing.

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

**Business Advantages:**
- Distinguishes finished goods from production materials.
- Establishes material requirements for manufacturing.
- Supports stock monitoring and production planning.
- Provides the foundation for product cost calculations.

### 🏬 2. Multi-Warehouse Inventory Management

Manage inventory across multiple warehouses while maintaining independent stock records.

**Implemented capabilities:**
- Warehouse management.
- Warehouse-specific stock tracking.
- Stock transfers between warehouses.
- Inventory movement records.
- Movement types for identifying inventory changes.

**Business Advantages:**
- Provides visibility into stock distribution.
- Maintains separate inventory balances for different warehouses.
- Improves inventory traceability.
- Supports accurate stock movement tracking.

### 🛒 3. Procurement & Purchasing Management

Manage the procurement process from purchasing orders to receiving purchased goods.

**Implemented workflows:**
- Supplier management.
- Purchase order management.
- Purchase order items.
- Goods receiving.
- Purchasing-related CRUD operations.

**Business Advantages:**
- Organizes the procurement process.
- Connects purchased materials with inventory operations.
- Supports tracking incoming goods.
- Establishes a structured purchasing workflow.

### 🏭 4. Manufacturing & Production Management

Manage manufacturing operations through production orders and Bills of Materials.

**Implemented workflows:**
- Production order creation and management.
- Production order status tracking.
- Bill of Materials (BOM).
- Raw material consumption.
- Production-related inventory operations.

**Business Advantages:**
- Connects production requirements with raw material availability.
- Tracks materials consumed during manufacturing.
- Establishes traceability between production orders and inventory operations.
- Connects manufacturing operations with finished-product inventory.

### 📊 5. Inventory Control & Stock Operations

Implement business-oriented inventory operations beyond basic stock CRUD.

**Implemented capabilities:**
- Stock reservation.
- Order confirmation.
- Warehouse stock transfers.
- Inventory movement tracking.
- Raw material quantity management.
- Reserved quantity management.

**Business Advantages:**
- Supports inventory allocation for customer orders.
- Helps prevent inconsistent stock operations.
- Maintains visibility into stock movements.
- Connects sales and manufacturing workflows with inventory management.

### 🧾 6. Sales & Delivery Management

Manage customer orders and their related operational processes.

**Implemented workflows:**
- Customer management.
- Sales order management.
- Sales order items.
- Order confirmation.
- Stock reservation.
- Sales and delivery workflows.

**Business Advantages:**
- Connects customer orders with inventory availability.
- Supports controlled order processing.
- Links sales operations with stock reservation and delivery.
- Provides a structured order fulfillment process.

### 💳 7. Invoicing & Payment Management

Manage financial transactions associated with business operations.

**Implemented capabilities:**
- Invoice management.
- Payment processing.
- Payment methods.
- Payment statuses.
- Payment-related records.

**Business Advantages:**
- Organizes customer invoicing and payment records.
- Supports tracking payment transactions and their statuses.
- Establishes connections between operational transactions and financial records.

### 📚 8. Accounting & Journal Entries

Implement accounting concepts to represent and manage financial transactions.

**Implemented capabilities:**
- Chart of Accounts.
- Account types.
- Account balances.
- Journal entries.
- Debit and credit entries.
- Journal entry status management.
- Journal entry posting.
- Journal entry reversal.

**Business Advantages:**
- Applies double-entry accounting concepts.
- Supports structured financial recordkeeping.
- Provides traceability for accounting transactions.
- Supports controlled posting and reversal of journal entries.

## 🔄 Business Workflows

One of the main strengths of Integra ERP is the implementation of interconnected business operations.

The following workflows are implemented:

### Purchasing & Goods Receiving

```text
Supplier
   |
   v
Purchase Order
   |
   v
Purchase Order Items
   |
   v
Goods Receiving
   |
   v
Inventory Update
```

### Sales & Order Fulfillment

```text
Customer
   |
   v
Sales Order
   |
   v
Order Confirmation
   |
   v
Stock Reservation
   |
   v
Delivery
```

### Manufacturing & Material Consumption

```text
Production Order
   |
   v
Bill of Materials
   |
   v
Raw Material Requirements
   |
   v
Material Consumption
   |
   v
Production Output
```

### Accounting Workflow

```text
Business Transactions
        |
        v
   Journal Entry
        |
        v
      Draft
        |
        v
     Posting
        |
        v
  Account Balances
```

Journal entry reversal is also supported to handle accounting corrections through a controlled reversal operation.

## 🏗️ Architecture — Onion Architecture

Integra ERP follows **Onion Architecture**, emphasizing separation of concerns, dependency inversion, and maintainable application design.

### Solution Structure

```text
IntegraERP/
│
├── APILayer/
│   └── Controllers and HTTP endpoints
│
├── ApplicationLayer/
│   └── Services, interfaces,
│       requests and application logic
│
├── DomainLayer/
│   └── Domain models, entities and enums
│
├── InfrastructureLayer/
│   └── Repository implementations,
│       Unit of Work and persistence
│
├── IntegraERPTests/
│   └── Automated unit and integration tests
│
├── .github/
│   └── workflows/
│
├── Dockerfile
├── docker-compose.yml
│
└── IntegraERP.slnx
```

### Layer Responsibilities

**Domain Layer**
- Contains core domain entities and business concepts.
- Defines the fundamental business structure.
- Remains independent of infrastructure implementations.

**Application Layer**
- Contains application services and business operations.
- Defines repository and Unit of Work abstractions.
- Coordinates application use cases and business rules.

**Infrastructure Layer**
- Implements data access abstractions.
- Handles database communication and persistence.
- Provides concrete repository and Unit of Work implementations.

**API Layer**
- Exposes RESTful HTTP endpoints.
- Handles incoming requests and HTTP responses.
- Connects API controllers with application services.

### Design Patterns & Principles

- **Onion Architecture:** Organizes the application around its core domain.
- **Repository Pattern:** Separates data access from application logic.
- **Unit of Work Pattern:** Coordinates persistence operations across repositories.
- **Dependency Injection:** Promotes loose coupling and testability.
- **Separation of Concerns:** Keeps responsibilities organized across layers.
- **Dependency Inversion:** Makes core application abstractions independent of infrastructure implementations.

## 🧪 Automated Testing

Integra ERP includes both unit tests and integration tests.

**Unit Testing**
- Validates individual application components.
- Tests business logic independently.
- Uses isolated dependencies to verify expected behavior.

**Integration Testing**
- Tests interactions between application components.
- Validates API and application behavior across integrated boundaries.
- Helps detect issues that isolated unit tests may not identify.

Testing is an important part of maintaining application reliability as business workflows become more complex.

## 🐳 Docker & Containerization

The repository includes Docker and Docker Compose configuration.

These provide a containerization setup for packaging and running the application and its configured dependencies.

## 🔄 CI/CD — GitHub Actions

The project includes GitHub Actions workflows for automated build and testing.

The pipeline supports:
- Automated solution builds.
- Automated test execution.
- Continuous validation of code changes.
- Docker image building and publishing to GitHub Container Registry as part of the configured delivery workflow.

## 🛠️ Technology Stack

| Category | Technology |
|---|---|
| Language | C# |
| Backend | ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Architecture | Onion Architecture |
| Design Patterns | Repository, Unit of Work |
| Dependency Management | Dependency Injection |
| Logging | Serilog |
| API Documentation | Swagger / OpenAPI |
| Validation | Data Annotations / FluentValidation |
| Testing | Unit & Integration Testing |
| Testing Framework | xUnit |
| Mocking | FakeItEasy |
| Containerization | Docker, Docker Compose |
| CI/CD | GitHub Actions |
| Container Registry | GitHub Container Registry |

## 🚀 Getting Started

### Prerequisites

- .NET SDK compatible with the solution.
- Microsoft SQL Server.
- Docker (optional).

### Installation

Clone the repository:

```bash
git clone https://github.com/Bassammohamed1/IntegraERP-API.git
```

Navigate to the project directory and configure the database connection string.

Apply the Entity Framework Core migrations:

```bash
dotnet ef database update
```

Build the solution:

```bash
dotnet build
```

Run the API project:

```bash
dotnet run
```

Open Swagger UI to explore the available API endpoints.

## 💡 Engineering Highlights

Integra ERP demonstrates practical backend engineering through:

- Complex manufacturing domain modeling.
- Interconnected business workflows.
- Multi-warehouse inventory management.
- Stock reservation and movement operations.
- Production and material consumption workflows.
- Double-entry accounting concepts.
- Journal entry posting and reversal.
- Onion Architecture and dependency inversion.
- Unit and integration testing.
- Docker containerization and CI/CD automation.

## 🔮 Potential Future Enhancements

Potential areas for further development include:

- Advanced business reporting and analytics.
- Inventory forecasting and demand planning.
- Expanded financial reporting.
- Performance monitoring and optimization.
- Additional automated test coverage for edge cases.

---

**Developed by Bassam Mohamed**

GitHub: https://github.com/Bassammohamed1
