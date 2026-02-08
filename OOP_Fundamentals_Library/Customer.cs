namespace OOP_Fundamentals_Library
{
    public class Customer : Person
    {
        //замена виртуального метода базового класса
        public override void PrintInfo()
        {
            Console.WriteLine($"Customer: {Name}, {Age} years old");
        }
    }
}
