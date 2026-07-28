# Blazor Pivot Table – PostgreSQL Database Connection using UrlAdaptor

## Project Overview

This repository demonstrates how to bind a PostgreSQL database to the Syncfusion Blazor Pivot Table using the UrlAdaptor. The sample application retrieves order data from PostgreSQL through an ASP.NET Core Web API controller and displays the data in a Pivot Table using `SfDataManager`.

The implementation follows a remote data binding architecture where the Pivot Table interacts with a controller endpoint instead of accessing the database directly. All read and CRUD operations are handled through HTTP endpoints that execute parameterized PostgreSQL queries using the Npgsql data provider.

### Key Features

- PostgreSQL database integration using Npgsql.
- Syncfusion Blazor Pivot Table with Field List support.
- URL Adaptor-based remote data binding.
- Full CRUD support (Insert, Update, Delete).
- Drill-through editing support.
- Parameterized SQL queries.
- ASP.NET Core Web API backend.
- Configurable connection string through application settings.

## Repository

**Sample Location / Source Code:**

https://github.com/SyncfusionExamples/syncfusion-blazor-pivot-table-postgresql-database-binding-sample

---

## Prerequisites

| Component | Version |
|------------|------------|
| Visual Studio 2022 or later | Latest |
| .NET SDK | .NET 10 or later |
| PostgreSQL | 13 or later |
| Npgsql | Latest |
| Syncfusion.Blazor.PivotTable | Latest |
| Syncfusion.Blazor.Themes | Latest |

> Install the latest compatible Syncfusion Blazor and Npgsql packages from NuGet.

---

## PostgreSQL Setup

### Create the Database

```sql
CREATE DATABASE OrderDB;
```

### Create the Orders Table

```sql
CREATE TABLE public.orders
(
    orderid SERIAL PRIMARY KEY,
    customername VARCHAR(100),
    employeeid INTEGER,
    shipcity VARCHAR(100),
    freight NUMERIC(10,2)
);
```

### Insert Sample Data

```sql
INSERT INTO public.orders (customername, employeeid, shipcity, freight)
VALUES
('Alice Johnson', 1, 'New York', 120.50);
```

## Configure the Connection String

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=OrderDB;Username=postgres;Password=your-password;"
  }
}
```

## Application Flow

PostgreSQL → Npgsql → OrderController → UrlAdaptor → SfDataManager → Pivot Table

## UrlAdaptor Configuration

```razor
<SfDataManager
    Url="/api/Order"
    InsertUrl="/api/Order/Insert"
    UpdateUrl="/api/Order/Update"
    RemoveUrl="/api/Order/Delete"
    Adaptor="Adaptors.UrlAdaptor">
</SfDataManager>
```

## Getting Started

```bash
git clone https://github.com/SyncfusionExamples/syncfusion-blazor-pivot-table-postgresql-database-binding-sample
cd URLAdaptor
dotnet restore
dotnet build
dotnet run
```

## CRUD Operations

### Read
- The Pivot Table requests data through the UrlAdaptor.
- OrderController retrieves data using Npgsql.
- The data is displayed and aggregated inside the Pivot Table.

### Insert
- Add a record through the drill-through grid.

### Update
- Edit a record through the drill-through grid.

### Delete
- Delete a record through the drill-through grid.

## Data Model

```csharp
public class Order
{
    [Key]
    public int? OrderID { get; set; }
    public string? CustomerName { get; set; }
    public int? EmployeeID { get; set; }
    public decimal? Freight { get; set; }
    public string? ShipCity { get; set; }
}
```

## Troubleshooting

### PostgreSQL Connection Issues
- Verify the connection string.
- Ensure PostgreSQL is running.
- Verify permissions.

### Controller Routing Issues
- Verify AddControllers().
- Verify MapControllers().

## Full Documentation
For step-by-step guidance on integrating PostgreSQL with the Syncfusion Blazor Pivot Table, including UrlAdaptor configuration, CRUD operations, and database connectivity, see the official [PostgreSQL database binding documentation](https://blazor.syncfusion.com/documentation/pivot-table/connecting-to-data-source/postgresql).
