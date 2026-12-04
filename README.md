# EventEase — Blazor WebAssembly Event Management App

EventEase is a Blazor WebAssembly (.NET 8) application designed to browse, manage, register for, and track attendance across corporate and social events.

## Key Features

- **Foundational Event Card Component (`Components/EventCard.razor`):** Displays event name, date, location, description, and live remaining capacity, with inline **Quick Edit** using two-way data binding (`@bind`, `@bind:event="oninput"`, and `EventCallback<EventItem>`).
- **Routing & Error Handling (`App.razor`, `Pages/EventDetails.razor`, `Pages/Register.razor`):** Parameterized routes with `:int` route constraints (`/events/{Id:int}`, `/register/{EventId:int}`), graceful missing-event fallback UI, and a custom `<NotFound>` 404 view.
- **Performance Optimization (`Pages/Events.razor`):** Uses Blazor `<Virtualize>` and `@key` directives for efficient DOM diffing and smooth scrolling across large event lists, along with input validation on both quick edits and registration forms.
- **Registration Form with Validation (`Pages/Register.razor`):** Built with `<EditForm>`, `<DataAnnotationsValidator />`, and `<ValidationMessage />` enforcing required fields, valid email format, ticket limits (1–10), duplicate-email prevention, and capacity checks.
- **User Session State Management (`Services/UserSessionService.cs`):** Reactive service registered in `Program.cs` that tracks active user details and registered events across all pages and displays live session status in `MainLayout.razor`.
- **Attendance Tracker (`Pages/Attendance.razor`):** Filters registrations by event, calculates real-time reserved seats and attendance percentage, and toggles attendee check-in status dynamically.

## Project Structure

```text
EventEase/
├── App.razor
├── EventEase.csproj
├── Program.cs
├── _Imports.razor
├── Components/
│   └── EventCard.razor
├── Layout/
│   └── MainLayout.razor
├── Models/
│   ├── EventItem.cs
│   └── RegistrationModel.cs
├── Pages/
│   ├── Attendance.razor
│   ├── EventDetails.razor
│   ├── Events.razor
│   ├── Home.razor
│   └── Register.razor
├── Services/
│   ├── EventService.cs
│   └── UserSessionService.cs
└── wwwroot/
    ├── index.html
    └── css/
        └── app.css
```

## How Microsoft Copilot Assisted in Each Development Step

- **Step 1 — Foundational components:** Copilot helped scaffold the event model and reusable event card, including inline editing and two-way binding.
- **Step 2 — Routing and performance:** Copilot helped refine parameterized routes, missing-event handling, list virtualization, and input validation.
- **Step 3 — Advanced features:** Copilot helped implement registration validation, reactive session state, and the attendance tracker.

## Running Locally

```bash
dotnet restore
dotnet run
```
