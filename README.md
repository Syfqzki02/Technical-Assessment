# Hotel Room Booking API Technical Assessment

This project is a simple RESTful API for managing hotel room bookings, built using **C# (.NET 8+)**, **ASP.NET Core Web API**, and **Entity Framework Core with an In-Memory database**.

## 1. How to Run the Application

This application requires the **.NET 8 SDK** or later installed.

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/Syfqzki02/Technical-Assessment
    cd BookingProject
    ```
2.  **Run the application from the root directory:**
    ```bash
    dotnet run
    ```
3.  **Access the API Documentation:**
    * The API will typically run on `https://localhost:<port>/`.
    * Open your web browser to the **Swagger UI** page for interactive testing: `https://localhost:<port>/swagger`.

---

## 2. API Endpoints

The API includes all required endpoints and a bonus feature endpoint.

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/api/rooms` | Returns a list of all rooms. |
| **GET** | `/api/bookings` | Returns all bookings. |
| **POST** | `/api/bookings` | Creates a new booking. Includes mandatory business logic. |
| **GET (Bonus)** | `/api/rooms/available?checkIn={date}&checkOut={date}` | Lists rooms available for a specified date range. |

### Business Logic (`POST /api/bookings`)

The `BookingService` layer strictly enforces the core assessment requirements:
1.  **Availability Check:** The service checks the room's `IsAvailable` status; booking is **not allowed** if the room is unavailable.
2.  **Room Status Update:** Upon successful creation of a booking, the associated `Room` entity's `IsAvailable` flag is **set to `false`**.

---

## 3. Design Decisions and Best Practices

The code is organized to meet the objective of writing **clean, maintainable, and testable code** and utilizes all recommended bonus practices.

### Design Decisions

* **Clean Architecture (Controllers, Services, Data)**: The codebase is structured with **Controllers** handling HTTP requests, **Services** encapsulating all business logic (like availability checks), and a **Data** layer handling EF Core operations.
* **Dependency Injection (DI)**: Interfaces (`IRoomService`, `IBookingService`) are used, and services are registered as scoped services in `Program.cs` and injected into the Controllers. This principle makes the code easier to test and manage.
* **Tech Stack Adherence**: **Entity Framework Core** was used with the **InMemory** provider, as explicitly required, to allow for quick setup and testing without needing an external database.

### Reason for Not Using the Suggested Framework/Design

* **Unit Tests (xUnit/MSTest)**: While the code is structured for unit testing (using interfaces and DI), a dedicated test project with basic unit tests was **omitted** for brevity in the submission file, as the primary focus was on completing the core API requirements and integrating the high-value architectural bonuses (Clean Architecture and DI).

---

## 4. Suggested Feature Implementation

To fulfill the requirement of suggesting and implementing a new feature, I implemented a more robust availability check:

**Feature: Date Range Availability Check**

The core requirement only uses a single `IsAvailable` boolean flag. In a practical hotel system, rooms need to be checked against date conflicts.

* **Implementation:** The **`GET /api/rooms/available`** endpoint checks the `Bookings` table for any date overlaps between existing reservations and the requested `checkIn`/`checkOut` dates. This provides a professional and functional availability solution.
