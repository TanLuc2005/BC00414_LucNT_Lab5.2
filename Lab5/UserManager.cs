using System;
using System.Collections.Generic;
using System.Linq;

namespace UserManagementApp
{
    /// <summary>
    /// Represents a user with username and password.
    /// </summary>
    public class User
    {
        public string Username { get; }
        public string Password { get; }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }

    /// <summary>
    /// Manages user registration and login in-memory.
    /// </summary>
    public class UserManager
    {
        private readonly List<User> _users = new();

        /// <summary>
        /// Registers a new user if username is unique and valid.
        /// </summary>
        public bool Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.", nameof(username));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            if (_users.Any(u => u.Username == username))
                return false;

            _users.Add(new User(username, password));
            return true;
        }

        /// <summary>
        /// Attempts to login with given credentials.
        /// </summary>
        public bool Login(string username, string password)
        {
            return _users.Any(u => u.Username == username && u.Password == password);
        }
    }
}
