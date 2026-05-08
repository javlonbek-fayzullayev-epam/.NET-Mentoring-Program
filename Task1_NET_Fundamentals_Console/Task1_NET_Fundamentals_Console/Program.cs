using GreetingLogic;

#region Task 1
Console.Write("What is you username: ");
var username = Console.ReadLine();
if(string.IsNullOrEmpty(username))
{
    Console.WriteLine("Username cannot be empty. Please restart the application and enter a valid username.");
    return;
}
DateTime currentDate = DateTime.Now;

Console.WriteLine($"Hello, {username}! Welcome Today: {currentDate}");
Console.WriteLine("Press any button (but not on/off button) to continue...");
Console.ReadKey();
#endregion

#region Task 2
IGreetingService greetingService = new GreetingService();
var greetingMessage = greetingService.GetGreeting(username);

Console.WriteLine(greetingMessage);
#endregion