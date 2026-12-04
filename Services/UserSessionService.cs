namespace EventEase.Services
{
    public class UserSessionService
    {
        public string? UserName { get; private set; }
        public string? UserEmail { get; private set; }
        public DateTime? SessionStartedAt { get; private set; }
        public bool IsActive => !string.IsNullOrWhiteSpace(UserEmail);

        private readonly HashSet<int> _registeredEventIds = new();

        public IReadOnlyCollection<int> RegisteredEventIds => _registeredEventIds;

        public event Action? OnSessionChanged;

        public void StartOrUpdateSession(string name, string email, int? registeredEventId = null)
        {
            UserName = name.Trim();
            UserEmail = email.Trim();
            SessionStartedAt ??= DateTime.Now;

            if (registeredEventId.HasValue)
            {
                _registeredEventIds.Add(registeredEventId.Value);
            }

            OnSessionChanged?.Invoke();
        }

        public bool HasRegisteredForEvent(int eventId) => _registeredEventIds.Contains(eventId);

        public void ClearSession()
        {
            UserName = null;
            UserEmail = null;
            SessionStartedAt = null;
            _registeredEventIds.Clear();
            OnSessionChanged?.Invoke();
        }
    }
}
