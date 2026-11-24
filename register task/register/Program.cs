System.Console.WriteLine("================================");
System.Console.WriteLine("       WELCOME TO QUIZAPP");
System.Console.WriteLine("================================");
System.Console.WriteLine("Create your account to get started.\n");

string name = GetName();
string lastName = GetLastName();
string username = GetUsername();
string email = GetEmail();
string password = GetPassword();

ConfirmPassword(password);

RegisteredUser user = new RegisteredUser(name, username, email);

user.Register();

System.Console.WriteLine("\n================================");
user.DisplayInfo();
System.Console.WriteLine("================================");


string GetName()
{
    while (true)
    {
        System.Console.Write("Name: ");
        string name = System.Console.ReadLine() ?? "";

        if (name != "" && HasLetter(name))
            return name;

        System.Console.WriteLine("Invalid name.");
    }
}


string GetLastName()
{
    while (true)
    {
        System.Console.Write("Last Name (not required): ");
        string lastName = System.Console.ReadLine() ?? "";

        if (lastName == "" || HasLetter(lastName))
            return lastName;

        System.Console.WriteLine("Invalid last name.");
    }
}


string GetUsername()
{
    while (true)
    {
        System.Console.Write("Username: ");
        string username = System.Console.ReadLine() ?? "";

        if (username != "" && HasLetter(username))
            return username;

        System.Console.WriteLine("Invalid username.");
    }
}


string GetEmail()
{
    while (true)
    {
        System.Console.Write("Email: ");
        string email = System.Console.ReadLine() ?? "";

        if (email.Contains("@") && email.Contains("."))
            return email;

        System.Console.WriteLine("Invalid email.");
    }
}


string GetPassword()
{
    while (true)
    {
        System.Console.Write("Password: ");
        string password = System.Console.ReadLine() ?? "";

        int lowerCount = 0;
        bool hasUpper = false;
        bool hasSpecial = false;

        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsLower(password[i]))
                lowerCount++;

            if (char.IsUpper(password[i]))
                hasUpper = true;

            if (!char.IsLetterOrDigit(password[i]))
                hasSpecial = true;
        }

        if (password.Length >= 8 && lowerCount >= 6 && hasUpper && hasSpecial)
            return password;

        System.Console.WriteLine("Password must contain at least 6 lowercase letters, 1 uppercase letter and 1 special character.");
    }
}


void ConfirmPassword(string password)
{
    while (true)
    {
        System.Console.Write("Confirm password: ");
        string confirm = System.Console.ReadLine() ?? "";

        if (confirm == password)
            return;

        System.Console.WriteLine("Passwords do not match.");
    }
}


bool HasLetter(string text)
{
    for (int i = 0; i < text.Length; i++)
    {
        if (char.IsLetter(text[i]))
            return true;
    }

    return false;
}