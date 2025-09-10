using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TDDApproach
{
    public interface IRole
    {
        bool CanView();
        bool CanEdit();
    }

    public abstract class User
    {
        string Name { get; set; }
        public IRole Role { get; set; }

        protected User(string name, IRole role)
        {
            Name = name;
            Role = role;
        }

        public void ShowPermissions()
        {
            Console.WriteLine($"User Name: {Name}, Can Edit: {Role.CanEdit()}, Can View:{Role.CanView()}");
        }
    }

    public class AdminRole : IRole
    {
        public bool CanEdit() => true;
        public bool CanView() => true;
    }

    public class UserRole : IRole
    {
        public bool CanEdit() => false;
        public bool CanView() => true;
    }

    public class GuestRole : IRole
    {
        public bool CanEdit() => false;
        public bool CanView() => false;
    }

    public class AdminUser : User
    {
        public AdminUser(string name) : base(name, new AdminRole()) {}
    }

    public class GuestUser : User
    {
        public GuestUser(string name) : base(name, new GuestRole()) {}
    }

    public class UserUser : User
    {
        public UserUser(string name) : base(name, new UserRole()) {}
    }

    class Program
    {
        static void Main()
        {
            List<User> users = new List<User>
            {
                new AdminRole("Wiki"),
                new UserRole("Bob"),
                new GuestRole("Hansi")
            };

            foreach (var user in users)
            {
                user.ShowPermissions();
            }
        }
    }
}