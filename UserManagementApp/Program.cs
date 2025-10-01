using System;

namespace UserManagementApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new UserManager();
            manager.Register("demo", "password");
            Console.WriteLine(manager.Login("demo", "password") ? "Login success" : "Login failed");
        }
    }
}