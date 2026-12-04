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

1. **Step 1 — Generating Foundational Blazor Components (Activity 1):**
   Microsoft Copilot accelerated scaffolding of the `EventItem` model and the reusable `EventCard.razor` component. It generated clean Razor markup with two-way data binding (`@bind` and `EventCallback<EventItem>`), allowing live inline updates to event names, dates, and locations while keeping parent state synchronized.

2. **Step 2 — Debugging Routing & Optimizing Performance (Activity 2):**
   Copilot helped identify edge cases in routing and rendering—specifically adding `:int` route constraints to `/events/{Id:int}` and `/register/{EventId:int}`, building a custom `<NotFound>` handler in `App.razor`, and adding null-safety checks when an unknown event ID is requested. For performance, Copilot suggested replacing standard `foreach` rendering with Blazor's `<Virtualize>` component and `@key` attributes, plus adding inline validation to reject blank inputs before state updates.

3. **Step 3 — Implementing Advanced Features (Activity 3):**
   Copilot assisted in designing `RegistrationModel` with `System.ComponentModel.DataAnnotations` attributes (`[Required]`, `[EmailAddress]`, `[Range]`, `[StringLength]`) and wiring up `<EditForm>` validation feedback in `Register.razor`. It also helped architect `UserSessionService` using event-driven state notifications (`OnSessionChanged` + `IDisposable` cleanup) so session state persists across navigation, and generated the interactive `Attendance.razor` dashboard with event filtering, live attendance rate calculations, and one-click check-in toggles.

## Running Locally

```bash
dotnet restore
dotnet run
```

