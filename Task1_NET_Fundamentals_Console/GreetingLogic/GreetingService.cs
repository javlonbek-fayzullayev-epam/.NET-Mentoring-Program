namespace GreetingLogic
{
    public class GreetingService : IGreetingService
    {
        public string GetGreeting(string name)
        {
            string currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string username = string.IsNullOrEmpty(name) ? "User" : name;

            return $"{currentTime} Hello, {username}!";
        }
    }
}