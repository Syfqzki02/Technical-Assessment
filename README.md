# Hotel Room Booking API Technical Assessment

[cite_start]This project is a simple RESTful API for managing hotel room bookings, built using **C# (.NET 8+)** [cite: 74][cite_start], **ASP.NET Core Web API** [cite: 75][cite_start], and **Entity Framework Core with an In-Memory database**[cite: 76].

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
    * [cite_start]Open your web browser to the **Swagger UI** page for interactive testing: `https://localhost:<port>/swagger`[cite: 65].

---

## 2. API Endpoints

[cite_start]The API includes all required endpoints [cite: 43] and a bonus feature endpoint.

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| **GET** | `/api/rooms` | [cite_start]Returns a list of all rooms[cite: 47]. |
| **GET** | `/api/bookings` | [cite_start]Returns all bookings[cite: 49]. |
| **POST** | `/api/bookings` | [cite_start]Creates a new booking[cite: 51]. Includes mandatory business logic. |
| **GET (Bonus)** | `/api/rooms/available?checkIn={date}&checkOut={date}` | Lists rooms available for a specified date range. |

### Business Logic (`POST /api/bookings`)

[cite_start]The `BookingService` layer strictly enforces the core assessment requirements[cite: 52, 53]:
1.  [cite_start]**Availability Check:** The service checks the room's `IsAvailable` status; booking is **not allowed** if the room is unavailable[cite: 52].
2.  [cite_start]**Room Status Update:** Upon successful creation of a booking, the associated `Room` entity's `IsAvailable` flag is **set to `false`**[cite: 53].

---

## 3. Design Decisions and Best Practices

[cite_start]The code is organized to meet the objective of writing **clean, maintainable, and testable code** [cite: 18] and utilizes all recommended bonus practices.

### Design Decisions

* [cite_start]**Clean Architecture (Controllers, Services, Data)**: The codebase is structured with **Controllers** handling HTTP requests, **Services** encapsulating all business logic (like availability checks), and a **Data** layer handling EF Core operations[cite: 63].
* **Dependency Injection (DI)**: Interfaces (`IRoomService`, `IBookingService`) are used, and services are registered as scoped services in `Program.cs` and injected into the Controllers. [cite_start]This principle makes the code easier to test and manage[cite: 62].
* [cite_start]**Tech Stack Adherence**: **Entity Framework Core** was used with the **InMemory** provider, as explicitly required, to allow for quick setup and testing without needing an external database[cite: 76].

### Reason for Not Using the Suggested Framework/Design

* [cite_start]**Unit Tests (xUnit/MSTest)**: While the code is structured for unit testing (using interfaces and DI), a dedicated test project with basic unit tests was **omitted** for brevity in the submission file, as the primary focus was on completing the core API requirements and integrating the high-value architectural bonuses (Clean Architecture and DI)[cite: 64].

---

## 4. Suggested Feature Implementation

[cite_start]To fulfill the requirement of suggesting and implementing a new feature[cite: 66], I implemented a more robust availability check:

**Feature: Date Range Availability Check**

The core requirement only uses a single `IsAvailable` boolean flag. In a practical hotel system, rooms need to be checked against date conflicts.

* **Implementation:** The **`GET /api/rooms/available`** endpoint checks the `Bookings` table for any date overlaps between existing reservations and the requested `checkIn`/`checkOut` dates. This provides a professional and functional availability solution.
