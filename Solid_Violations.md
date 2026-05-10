# Violations of the SOLID Principles

---

### 1. Single Responsibility Principle (SRP)
* **Where:** `Controllers/ItemController.cs`
  * **Line 17:** `public async Task<IActionResult> GetAll()`
  * **Line 41:** `public async Task<IActionResult> GetById(int id)`
* **Issue:** The controller handled multiple unrelated responsibilities: routing HTTP requests, calculating statistics (averages and total counts) directly inside endpoint actions, and printing logs to stdout using raw `Console.WriteLine` statements. A controller should only orchestrate incoming HTTP requests and return appropriate HTTP responses.
* **Fix:** Statistical calculations and core filtering logic were extracted and delegated to a newly introduced business service layer (`GradeService.cs`). Raw `Console.WriteLine` statements were replaced by injecting ASP.NET Core's native structured logging abstraction (`ILogger<GradeController>`).

---

### 2. Dependency Inversion Principle (DIP)
* **Where:** `Program.cs` (entire file) and `Controllers/ItemController.cs` (Lines 11–14)
* **Issue:** The codebase suffered from two direct dependency inversion violations:
  1. The controller was tightly coupled directly to the data layer contract (`IItemReader`), bypassing any business layer interface.
  2. The Dependency Injection (IoC) container in `Program.cs` contained no service or repository registrations. Running the application in this state would cause an instant runtime dependency-resolution crash upon invoking any endpoint.
* **Fix:** Service and repository dependencies were properly registered in the IoC container within `Program.cs` using the standard `AddScoped` lifetime, alongside configuring the factory-managed `HttpClient` registration. The controller was successfully decoupled by forcing it to depend on the abstract business interface `IGradeService`, which subsequently communicates with `IGradeRepository`.

---

### 3. Interface Segregation & Domain Naming (ISP)
* **Where:** * `Interfaces/IItemReader.cs` (Lines 3–7)
  * `Repositories/ItemRepository.cs` (Line 5)
* **Issue:** Despite the application modeling a student grade book, the domain abstractions used generic terms like `Item`, `IItemReader`, and `ItemRepository`. This generic naming stripped the application of its business domain context. Furthermore, splitting read-only structures through an interface like `IItemReader` on a simple domain model lacked semantic cohesion with the actual repository pattern.
* **Fix:** The domain model class `Item` was renamed to `Grade` to match the exact business requirements. The generic `IItemReader` interface was discarded in favor of a cohesive, domain-specific `IGradeRepository` contract to manage grade data retrieval cleanly.

---

### 4. Open/Closed Principle (OCP)
* **Where:** `Repositories/ItemRepository.cs` (Lines 5–19)
* **Issue:** The starter repository implementation relied on a hardcoded, local in-memory collection (`List<Item>`). Transitioning the application to retrieve data from an external API or a database required directly modifying the internal code logic of existing retrieval methods within `ItemRepository.cs`. This left the system closed to extension and open to modification.
* **Fix:** The data layer was designed around the `IGradeRepository` abstraction. The updated implementation, `GradeRepository`, dynamically retrieves records from the external endpoint using an injected `HttpClient`. This design keeps the business and controller layers closed to modification; a future switch to a SQL database only requires writing a separate `SqlGradeRepository` implementing `IGradeRepository` and updating the registration in `Program.cs`.

---

### 5. Liskov Substitution Principle (LSP)
* **Where:** `Repositories/ItemRepository.cs` (Lines 5–19)
* **Issue:** The base implementation `ItemRepository` held mutable internal state (`_items`) while marking its query methods as `virtual`. This design invited subclasses to inherit from the repository and override its data retrieval methods. However, overriding these methods would bypass or break the base class's internal state tracking (`_items` and `_nextId`), violating LSP as the base class could not be cleanly substituted by its subclasses without breaking program correctness.
* **Fix:** The inheritance-based model was discarded. The new `GradeRepository` directly implements the `IGradeRepository` interface with non-virtual, sealed methods. Future alternative data sources are intended to implement the `IGradeRepository` interface directly from scratch, avoiding subclassing and the fragile overriding of base repository behaviors.