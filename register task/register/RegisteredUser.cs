class RegisteredUser : User
{
    public RegisteredUser(string name, string username, string email)
        : base(name, username, email)
    {
    }

    public override void Register()
    {
        System.Console.WriteLine("Registration successful!");
    }

    public override void DisplayInfo()
    {
        System.Console.WriteLine($"WELCOME, {Username.ToUpper()}!");
        System.Console.WriteLine("Ready to start playing?");
    }
}