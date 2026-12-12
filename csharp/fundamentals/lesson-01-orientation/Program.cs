Console.WriteLine("What's your name?");
string name = Console.ReadLine() ?? "User";
int version = Environment.Version.Major;
Console.WriteLine($"Hello, {name}! You're running a .NET {version} application.");
