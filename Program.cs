using System;

public class Class1
{
    private string username;
    private string password;
    private string email;

    public void setUsername(string username)
    {
        this.username = username;
    }
    public string getUsername()
    {
        return this.username;
    }


    public void setPassword(string password)
    {
        this.password = password;
    }
    public string getPassword()
    {
        return this.password;
    }

    public void setEmail(string email)
    {
        this.email = email;
    }
    public string getEmail()
    {
        return this.email;
    }

}
public class Program1
{
    public static void Main(string[] args)
    {
        Class1 user = new Class1();
        user.setUsername("john_doe");
        user.setPassword("securepassword123");
        user.setEmail("username@gmail.com");
        Console.WriteLine("Username: " + user.getUsername());
        Console.WriteLine("Password: " + user.getPassword());
        Console.WriteLine("Email: " + user.getEmail());
    }
}
