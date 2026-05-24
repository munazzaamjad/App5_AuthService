// Munazza - 247263

namespace App5.Services
{
    public class AuthenticationStateService
    {
        public bool IsLoggedIn { get; private set; } = false;
        public string UserName { get; private set; } = "";
        public DateTime? LoginTime { get; private set; }

        // event to tell components when login state changes
        public event Action? OnChange;

        public void Login(string name)
        {
            IsLoggedIn = true;
            UserName = name;
            LoginTime = DateTime.Now;
            OnChange?.Invoke();
        }

        public void Logout()
        {
            IsLoggedIn = false;
            UserName = "";
            LoginTime = null;
            OnChange?.Invoke();
        }
    }
}
