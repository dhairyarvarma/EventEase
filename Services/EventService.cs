using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly List<EventItem> _events = new()
        {
            new EventItem
            {
                Id = 1,
                Name = "Annual Tech Innovation Summit",
                Date = new DateTime(2026, 12, 18, 9, 0, 0),
                Location = "Seattle Convention Center, WA",
                Category = "Corporate",
                Capacity = 250,
                Description = "A full-day conference exploring .NET architecture, cloud-native systems, and AI-assisted development."
            },
            new EventItem
            {
                Id = 2,
                Name = "Winter Charity Gala",
                Date = new DateTime(2026, 12, 22, 18, 30, 0),
                Location = "Grand Hyatt Ballroom, Chicago, IL",
                Category = "Social",
                Capacity = 150,
                Description = "Formal evening dinner and fundraiser supporting local STEM education initiatives."
            },
            new EventItem
            {
                Id = 3,
                Name = "Full-Stack Developer Workshop",
                Date = new DateTime(2027, 1, 10, 10, 0, 0),
                Location = "Austin Tech Hub, TX",
                Category = "Workshop",
                Capacity = 60,
                Description = "Hands-on coding lab covering Blazor WebAssembly, state management, and performance tuning."
            },
            new EventItem
            {
                Id = 4,
                Name = "Startup Founders Networking Mixer",
                Date = new DateTime(2027, 1, 19, 17, 0, 0),
                Location = "SoMa Loft, San Francisco, CA",
                Category = "Networking",
                Capacity = 120,
                Description = "Connect with engineers, product leads, and early-stage founders over refreshments."
            }
        };

        private readonly List<RegistrationModel> _registrations = new()
        {
            new RegistrationModel
            {
                Id = 1,
                EventId = 1,
                FullName = "Aarav Sharma",
                Email = "aarav.sharma@example.com",
                TicketCount = 1,
                IsCheckedIn = true,
                RegisteredAt = DateTime.Now.AddDays(-2)
            },
            new RegistrationModel
            {
                Id = 2,
                EventId = 1,
                FullName = "Elena Rodriguez",
                Email = "elena.r@example.com",
                TicketCount = 2,
                IsCheckedIn = false,
                RegisteredAt = DateTime.Now.AddDays(-1)
            },
            new RegistrationModel
            {
                Id = 3,
                EventId = 2,
                FullName = "Marcus Chen",
                Email = "m.chen@example.com",
                TicketCount = 1,
                IsCheckedIn = true,
                RegisteredAt = DateTime.Now.AddHours(-10)
            }
        };

        private int _nextRegistrationId = 4;

        public event Action? OnDataChanged;

        public IReadOnlyList<EventItem> GetEvents() => _events;

        public EventItem? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public void UpdateEvent(EventItem updatedEvent)
        {
            var existing = GetEventById(updatedEvent.Id);
            if (existing is null) return;

            existing.Name = updatedEvent.Name.Trim();
            existing.Date = updatedEvent.Date;
            existing.Location = updatedEvent.Location.Trim();
            existing.Description = updatedEvent.Description.Trim();
            NotifyChanged();
        }

        public IReadOnlyList<RegistrationModel> GetRegistrations(int? eventId = null)
        {
            if (eventId.HasValue)
            {
                return _registrations.Where(r => r.EventId == eventId.Value).ToList();
            }
            return _registrations;
        }

        public int GetRegisteredSeatCount(int eventId)
        {
            return _registrations.Where(r => r.EventId == eventId).Sum(r => r.TicketCount);
        }

        public int GetCheckedInCount(int eventId)
        {
            return _registrations.Where(r => r.EventId == eventId && r.IsCheckedIn).Sum(r => r.TicketCount);
        }

        public (bool Success, string Message) RegisterAttendee(RegistrationModel model)
        {
            var targetEvent = GetEventById(model.EventId);
            if (targetEvent is null)
            {
                return (false, "Selected event was not found.");
            }

            bool alreadyRegistered = _registrations.Any(r =>
                r.EventId == model.EventId &&
                r.Email.Equals(model.Email.Trim(), StringComparison.OrdinalIgnoreCase));

            if (alreadyRegistered)
            {
                return (false, "This email address is already registered for this event.");
            }

            int currentSeats = GetRegisteredSeatCount(model.EventId);
            if (currentSeats + model.TicketCount > targetEvent.Capacity)
            {
                int remaining = Math.Max(0, targetEvent.Capacity - currentSeats);
                return (false, $"Not enough seats available. Only {remaining} seat(s) left.");
            }

            var record = new RegistrationModel
            {
                Id = _nextRegistrationId++,
                EventId = model.EventId,
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                TicketCount = model.TicketCount,
                Notes = model.Notes.Trim(),
                RegisteredAt = DateTime.Now,
                IsCheckedIn = false
            };

            _registrations.Add(record);
            NotifyChanged();
            return (true, $"Successfully registered {record.FullName} for {targetEvent.Name}.");
        }

        public void ToggleCheckIn(int registrationId)
        {
            var record = _registrations.FirstOrDefault(r => r.Id == registrationId);
            if (record is null) return;

            record.IsCheckedIn = !record.IsCheckedIn;
            NotifyChanged();
        }

        private void NotifyChanged() => OnDataChanged?.Invoke();
    }
}
