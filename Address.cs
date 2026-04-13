using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hundhotellet
{
    internal class Address
    {
        public string gatuAdress;
        public string stad;
        public string postnummer;
    
        public Address(string gatuAdress, string stad, string postnummer)
        {
            this.gatuAdress = gatuAdress;
            this.stad = stad;
            this.postnummer = postnummer;
        }

        public override string ToString()
        {
            return  gatuAdress + " " + stad + " " + postnummer;
        }
    }
}

