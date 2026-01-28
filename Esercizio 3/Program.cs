using System.Runtime.CompilerServices;

namespace Esercizio_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome, cognome;
            Console.WriteLine("Dimmi il tuo nome");
            nome= Console.ReadLine();
            Console.WriteLine("Dimmi il tuo cognome");
            cognome= Console.ReadLine();
            string nome2 = nome.Substring(0, 1);
            string cognome2 = cognome.Substring(0, 1);
            Console.Write(nome2);
            Console.Write(cognome2);
        }
    }
}
