using LibrarySystem.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public abstract class LibraryUser:IDisplayable
    {
        public LibraryUser(string name, string phone)
        {
            Name = name;
            Phone = phone;  
        }

        public string Name { get; protected set; }
        public string Phone { get;protected set; }

        public abstract string ToDisplay();



    }
}
