using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hundhotellet
{
    internal class Meal
    {
        public int hourOfDay;
        public string foodType;
        public string amount;

        public Meal(int hourOfDay, string foodType, string amount)
        {
            this.hourOfDay = hourOfDay;
            this.foodType = foodType;
            this.amount = amount;
        }   



    }
}
