static int ExperienceRequise(int niveau)
{
    return 20 * niveau * niveau + 30 * niveau + 50;
}

static string TagJoueur(string pseudo, string classe, string serveur)
{
    return pseudo + "." + classe + "@" + serveur;
}

static void AfficherBlason(string prenom, string nom)
{
    Console.WriteLine($"Blason du héros : [{prenom[0]}.{nom[0]}]");
}

static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
{
    Console.WriteLine("==============================");
    Console.WriteLine(" " + TagJoueur(pseudo, classe, serveur));
    Console.WriteLine(" Niveau : " + niveau);
    Console.WriteLine(" XP pour le niveau suivant : " + ExperienceRequise(niveau));
    Console.WriteLine("==============================");
}

// MAIN

Console.Write("Entrez votre prénom : ");
string prenom = Console.ReadLine();

Console.Write("Entrez votre nom : ");
string nom = Console.ReadLine();

AfficherBlason(prenom, nom);

Console.Write("Entrez votre pseudo : ");
string pseudo = Console.ReadLine();

Console.Write("Entrez votre classe : ");
string classe = Console.ReadLine();

Console.Write("Entrez votre serveur : ");
string serveur = Console.ReadLine();

Console.Write("Entrez votre niveau : ");
int niveau = int.Parse(Console.ReadLine());

AfficherFiche(pseudo, classe, serveur, niveau);