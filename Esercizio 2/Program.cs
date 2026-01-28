namespace Esercizio_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string indirizzo;
            Console.WriteLine("Dimmi l indirizzo e mail");
            indirizzo = Console.ReadLine();
            string[] indirizzo2 = indirizzo.Split('@');
            Console.WriteLine(indirizzo2[1]);
        }
    }
}
