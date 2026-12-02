# Session 14 - EF Core Relationships

This solution contains the three systems from the Session 14 assignment. Each project is self-contained and demonstrates entity navigation properties, foreign keys, and relationship mapping in `ApplicationDbContext`.

## Projects

- **ECommerceSystem** - Category to Product and Customer to Order are one-to-many relationships. Order and Product use the `OrderDetail` join entity.
- **LibrarySystem** - Author to Book is one-to-many. Book and Borrower use the `Loan` join entity, which also stores loan dates.
- **HealthCareSystem** - Patient and Doctor use the `Appointment` join entity, which stores the appointment date.

## Database diagrams

### E-Commerce System

![E-Commerce database diagram](Database%20Diagrams/ECommerceSystem-DatabaseDiagram.png)

### Library System

![Library database diagram](Database%20Diagrams/LibrarySystem-DatabaseDiagram.png)

### Health Care System

![Health Care database diagram](Database%20Diagrams/HealthCareSystem-DatabaseDiagram.png)

Open `Session14.sln` in Visual Studio and select the project you want to run. Each project targets .NET 10 and uses SQL Server through its `ApplicationDbContext` connection string. Update the server/database setting in that context if your local SQL Server uses a different instance.
