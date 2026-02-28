using System;
using System.Collections.Generic;
using System.Text;

namespace E_Learning
{
    internal class User
    {
        private int _id;
        private string _name = "";
        private string _email = "";
        public int Id
        {
            get => _id;
            set => _id = value > 0 ? value : throw new ArgumentException("Id must be positive");
        }
        public string Name
        {
            get => _name;
            set => _name = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name is required");
        }
        public string Email
        {
            get => _email;
            set
            {
                if (value.Contains("@") || value.Contains(".com")) _email = value;
                else throw new ArgumentException("Invalid email format");
            }

        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Email: {Email}");
        }
    }
}
