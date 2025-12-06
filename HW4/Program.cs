using System.Collections.Specialized;

namespace HW4
{
    public class Program
    {
        static void Main(string[] args)
        {

            DigitalCounter counter = new DigitalCounter(0, 5, 0);
            for (int i = 0; i < 10; i++)
            {
                Console.Write(counter.GetValue() + " -> ");
                counter.Increase();
            }
            Console.WriteLine("кінець");
            Console.ReadKey();
        }
    }
}
