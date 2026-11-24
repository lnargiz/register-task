abstract class User
{
    public string Name { get; private set; }
    public string Username { get; private set; }
    public string Email { get; private set; }

    public User(string name, string username, string email)
    {
        Name = name;
        Username = username;
        Email = email;
    }

    public abstract void Register();

    public virtual void DisplayInfo()
    {
        System.Console.WriteLine($"Username: {Username}");
    }
}