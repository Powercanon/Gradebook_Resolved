# SOLID Violations — Code Review Report

## 1. Single Responsibility Principle (SRP)

### Violation 1 — `ItemController.cs` — Business logic and logging inside controller

**File:** `Controllers/ItemController.cs`  
**Methods:** `GetAll()`, `GetById()`

**Why it's a violation:**  
The controller was doing three unrelated things at once: handling HTTP requests, computing statistics (average value, total count), and writing logs with raw `Console.WriteLine`. Each of these is a separate responsibility. A controller should only translate HTTP input into a response and delegate everything else.

**Fix applied:**  
- Moved logging to the injected `ILogger<GradeController>`, which is the correct ASP.NET Core mechanism.
- Moved statistics and filtering logic into `GradeService`.
- The controller now only calls the service and returns the result.

---

### Violation 2 — `ItemRepository.cs` — Unused write infrastructure mixed into a read-only class

**File:** `Repositories/ItemRepository.cs`  
**Fields:** `_items`, `_nextId`

**Why it's a violation:**  
The repository held a mutable in-memory list and a `_nextId` counter, suggesting it was meant to handle writes too — but no write methods existed. Having infrastructure for a responsibility the class never fulfills is still an SRP violation (the class implies two roles: reading and managing state for writing).

**Fix applied:**  
Removed the in-memory list entirely. The new `HttpGradeRepository` has a single responsibility: fetching grades from the external HTTP endpoint.

---

## 2. Open/Closed Principle (OCP)

### Violation — `ItemRepository.cs` — Data source hardcoded, impossible to extend without modification

**File:** `Repositories/ItemRepository.cs`

**Why it's a violation:**  
The data source (an empty in-memory list) was hardcoded inside the class. Switching to a different source (database, HTTP, file) would require modifying the class itself, not extending it.

**Fix applied:**  
The repository is now `HttpGradeRepository`, which depends only on an injected `HttpClient`. Swapping the data source in the future only requires registering a different `IGradeReader` implementation in `Program.cs` — the rest of the codebase stays unchanged.

---

## 3. Liskov Substitution Principle (LSP)

### Violation — `ItemRepository.cs` — Unjustified `virtual` methods

**File:** `Repositories/ItemRepository.cs`  
**Methods:** `GetByIdAsync()`, `GetAllAsync()`

**Why it's a violation:**  
Both methods were marked `virtual` without any subclass existing. This implies a subclass could override them and change their behaviour (for example, not filtering by `IsActive`), which would break the contract expected by callers — a textbook LSP risk.

**Fix applied:**  
Removed `virtual`. The new `HttpGradeRepository` is a concrete, sealed implementation. Variation is achieved through the DI container (different classes implementing `IGradeReader`), not inheritance.

---

## 4. Interface Segregation Principle (ISP)

### No significant violation found.

`IGradeReader` is a focused, minimal interface with two methods. It does not force implementors to implement methods they don't need.

---

## 5. Dependency Inversion Principle (DIP)

### Violation 1 — `Program.cs` — `IItemReader` never registered in DI container

**File:** `Program.cs`

**Why it's a violation:**  
The controller depended on `IItemReader` (the abstraction — correct), but `Program.cs` never registered any concrete implementation for it. At runtime the app would crash with a dependency resolution error. High-level modules must be able to receive their dependencies through injection, which requires the composition root to be complete.

**Fix applied:**  
`Program.cs` now registers both dependencies:
```csharp
builder.Services.AddHttpClient<IGradeReader, HttpGradeRepository>();
builder.Services.AddScoped<IGradeService, GradeService>();
```

---

### Violation 2 — `ItemController.cs` — Logging via `Console.WriteLine` (concrete dependency)

**File:** `Controllers/ItemController.cs`  
**Methods:** `GetAll()`, `GetById()`

**Why it's a violation:**  
Using `Console.WriteLine` directly is depending on a concrete low-level detail. If you want to change how logging works (write to a file, send to a monitoring system), you'd have to modify the controller. The controller should depend on an abstraction (`ILogger<T>`), not a concrete output mechanism.

**Fix applied:**  
Replaced all `Console.WriteLine` calls with `ILogger<GradeController>`, injected via the constructor.

---

## 6. Naming / Domain Language

### Not a SOLID violation, but noted as a code quality issue

**Files:** All files

**Issue:**  
The project is called `GradeBook` but all classes and interfaces were named `Item` (`Item`, `IItemReader`, `ItemController`, `ItemRepository`). This makes the domain intent unclear.

**Fix applied:**  
All types renamed to reflect the actual domain:

| Old name | New name |
|---|---|
| `Item` | `Grade` |
| `IItemReader` | `IGradeReader` |
| `ItemController` | `GradeController` |
| `ItemRepository` | `HttpGradeRepository` |
