namespace AfficherFiche
{
    internal class Program
    {
        static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Pseudo : {pseudo}.{classe}@{serveur}");
            Console.WriteLine($"Niveau : {niveau}");
            Console.WriteLine($"XP pour le niveau suivant : {niveau * 100 + 190}");
            Console.WriteLine("--------------------------------");

        }

        static void Main(string[] args)
        {
            Console.WriteLine("Entrez votre pseudo :");
            string pseudo = Console.ReadLine();
            Console.WriteLine("Entrez votre classe :");
            string classe = Console.ReadLine();
            Console.WriteLine("Entrez votre serveur :");
            string serveur = Console.ReadLine();
            Console.WriteLine("Entrez votre niveau :");
            int niveau = int.Parse(Console.ReadLine());
            AfficherFiche(pseudo, classe, serveur, niveau);
        }
    }
}
