using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hundhotellet
{
    internal class Owner
    {

        public string Firstname;
        public string Lastname;
        public Address address;
       
        public Owner(string Firstname, string Lastname, Address address)
        {
            this.Firstname = Firstname;
            this.Lastname = Lastname;
            this.address = address;
        }

        public override string ToString()
        {
            return   Firstname + " " + Lastname + " " + address;
        }

    }
}
