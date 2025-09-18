namespace AnimalAbstracts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog d1 = new Dog();
            Dog d2 = new Dog();
            Cat c1 = new Cat();
            Cat c2 = new Cat();

            Console.WriteLine("=== CAT ===");
            c1.MakeSound();
            c1.Sleep();
            c1.Eat();


            Console.WriteLine("\n=== DOG ===");
            d1.MakeSound();
            d1.Sleep();
            d1.Eat();
        }
    }
}
