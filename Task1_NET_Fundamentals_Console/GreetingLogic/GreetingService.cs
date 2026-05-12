namespace GreetingLogic
{
    public class GreetingService : IGreetingService
    {
        public string GetGreeting(string name)
        {
            var currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var username = string.IsNullOrEmpty(name) ? "User" : name;

            return $"{currentTime} Hello, {username}!";
        }
    }
}