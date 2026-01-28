namespace Esercizi_stringhe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome;
            Console.WriteLine("Dimmi il tuo nome");
            nome=Console.ReadLine();
            nome = nome.Trim();
            nome = nome.ToUpper();
            int caratteri=nome.Length;
            Console.WriteLine(nome);
            Console.WriteLine($"I caratteri sono:" + caratteri);
        }
    }
}
