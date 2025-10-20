using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_5.Third_Project.User
{
    internal abstract class User
    {
        public string Name { get; set; }

        protected User(string name)
        {
            Name = name;    
        }

        public abstract Discount GetDiscount();
    }
}
