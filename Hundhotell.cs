using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Loader;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace hundhotellet
{
    internal class Hundhotell
    {

        public Dog[] DogArray = new Dog[10];


        public void SetDog(int CageNumber, Dog dog)
        {
            DogArray[CageNumber] = dog;

        }

        public Dog GetDog(int CageNumber)
        {

            return DogArray[CageNumber];
        }

        public void PrintInfo()
        {
            for (int i = 0; i < DogArray.Length; i++)
            {
                if (DogArray[i] != null)
                {
                    Console.WriteLine("Bur " + i + ": " + DogArray[i]);
                    //Console.WriteLine("Bur " + i + ": " + DogArray[i].owner.Firstname + " " + " " + DogArray[i].owner.address);
                }
            }

        }
        public void PrintFeedingSchedule()
        {
            for (int i = 0; i < DogArray.Length; i++)
            {
                if (DogArray[i] != null)
                {
                    Console.WriteLine("Bur " + i + ": " + DogArray[i].name);
                    foreach (Meal meal in DogArray[i].mealList)
                    {
                        Console.WriteLine("   " + meal.hourOfDay + ": " + meal.foodType + " " + meal.amount);
                    }
                }
            }
        }

        public void PrintPickups()
        {
            for (int i = 0; i < DogArray.Length; i++)
            {
                if (DogArray[i] != null)
                {
                    Console.WriteLine("Bur " + i + ": " + DogArray[i].name);
                }

                    if (DogArray[i].visit != null)
                    {
                        Console.WriteLine("   Hämtas: " + DogArray[i].visit.pickupTime);
                    }
                }
            }

        }
    }

