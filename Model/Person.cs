using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Person : BaseEntity
    {
        private string pass;
        private string firstName;
        private string lastName;
        private string mail;
        private DateTime dateOfBirth;

        public string Pass { get => pass; set => pass = value; }
        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public string Mail { get => mail; set => mail = value; }
        public DateTime DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }

    }
}
