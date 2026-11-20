# Capstone Project Architecture: Repository Pattern (DB-First Approach)

---

### 1. High-Level Overview & Core Concepts
* **Architecture Pattern:** Repository Pattern with a Database-First Approach.
* **Core Benefit (Separation of Concerns):** Decouples UI/API routing, business rules, and database operations into independent layers, making the codebase maintainable, testable, and scalable.

---

### 2. The Restaurant Analogy (Quick Mental Model)
* **Controller (The Waiter):** Takes the customer's request at the table, forwards it to the manager, and returns the final response without knowing how the meal is prepared.
* **Business Logic / Service Layer (The Restaurant Manager):** Validates the request (e.g., checks rules, pricing, discounts), decides what needs to happen, and passes specific tasks to the kitchen.
* **Data Access Logic / Repository (The Kitchen / Chef – *"Khana Yaha Bnega"*):** Directly handles raw ingredients, recipes, and tools to prepare and package data.
* **EF Core Context (The Pantry / Storage Shelves):** The bridge holding data models and executing direct queries/transactions with the database.
* **Database (The Warehouse / Cold Storage):** Where raw data actually resides permanently.

---

### 3. Layer-by-Layer Breakdown

#### A. Controller
* **Role:** The entry point for incoming HTTP requests (GET, POST, PUT, DELETE).
* **Responsibility:** Handles routing, basic input model binding/validation, and calls the Business Logic layer. It does not perform business calculations or execute SQL queries.

#### B. Business Logic Layer (Service Interface & Class)
* **Role:** Houses the domain rules, workflow rules, and data transformation.
* **Components:**
  * **Interface (`IService`):** Acts as a contract defining available operations (e.g., `SaveData(dto)`). Promotes loose coupling and simplifies unit testing via mocking.
  * **Implementation Class (`Service`):** Applies domain logic, calculates values, enforces business constraints, and invokes repository methods (e.g., `Calling savedata func`).

#### C. Data Access Logic / Repository Layer (Interface & Class)
* **Role:** Isolates direct database querying and persistence mechanisms from the rest of the application.
* **Components:**
  * **Interface (`IRepository`):** Defines database operation contracts (e.g., `SaveData(entity)`, `GetById(id)`).
  * **Implementation Class (`Repository` – *"Khana Yaha Bnega"*):** Contains the actual data manipulation logic (CRUD operations). It directly utilizes the EF Core `DbContext`.

#### D. EF Core Context (`DbContext`)
* **Role:** Object-Relational Mapper (ORM) tracking entities and managing database connections.
* **Responsibility:** Translates C# LINQ queries into SQL statements, manages change tracking, and commits transactions to the underlying database via `.SaveChanges()` / `.SaveChangesAsync()`.

---

### 4. Data Flow Lifecycle (Step-by-Step)
1. **Request Received:** Client calls an endpoint on the **Controller**.
2. **Business Delegation:** Controller invokes a method on the **Business Logic Interface** (`saveData`).
3. **Data Access Delegation:** Business Logic processes business rules and triggers the **Data Access Interface** (`Save data`).
4. **Context Execution:** The **Data Access Class** interacts with the **EF Core Context**.
5. **Database Persistence:** EF Core executes SQL queries against the database and returns results back up the chain to the client.