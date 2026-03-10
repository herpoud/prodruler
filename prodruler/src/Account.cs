using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prodruler.src
{
    internal class Account
    {
        public User User { get; set; }
        public Employee Employee { get; set; }
        public Account(User user) 
        { 
            this.User = user;
            this.Employee = User.Employee;
        }
        public string Welcome()
        {
            return $"Welcome {Employee.FName} {Employee.LName} - {User.Role.Name}";
        }
    }
}
