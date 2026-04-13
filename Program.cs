namespace hundhotellet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hundhotell Hundhotell = new Hundhotell();
            AddTestData(Hundhotell);
            Hundhotell.PrintInfo();
            Console.WriteLine("------------------------------");
            Hundhotell.PrintFeedingSchedule();
            Console.WriteLine("------------------------------");
            Hundhotell.PrintPickups();



        }
        static void AddTestData(Hundhotell Hundhotell)
        {
            Address adress1 = new Address("gatuadress1", "stad1", "postnummer1");
            Address adress2 = new Address("gatuadress2 ", "stad2 ", "postnummer1");

            Owner owner1 = new Owner("firstname1", "lastname1", adress1);
            Owner owner2 = new Owner("firstname2 ", "lastname2 ", adress2);

            Dog testDog1 = new Dog("fido", "123456", owner1);
            Dog testDog2 = new Dog("lassie", "654321", owner2);
            Hundhotell.SetDog(2, testDog1);
            Hundhotell.SetDog(5, testDog2);


            Console.WriteLine(adress2);

            Meal testMeal1 = new Meal(7, "kött", "2kg");
            Meal testMeal2 = new Meal(14, "pasta", "500g");
            testDog1.AddMeal(testMeal1);
            testDog1.AddMeal(testMeal2);

            Meal testMeal3 = new Meal(8, "fisk", "1kg");
            testDog2.AddMeal(testMeal3);
        }



      
        
    }
}

