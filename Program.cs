namespace test;

class Program
{
    static void Main(string[] args)
    {
        bool playAgain = true;
        while (playAgain)
        {
            Random random = new Random();
            int secretNumber = random.Next(0, 101);
            bool guessed = false;

            Console.WriteLine("Hádej číslo 1-100:");

            while (!guessed)
            {
                Console.WriteLine("Zadej číslo: ");
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out int quess))
                {
                    Console.WriteLine("Neplatný vstup, zadejte celé číslo!");
                    continue;
                }
                if (quess < secretNumber)
                {
                    Console.WriteLine("Hádej větší číslo!");
                }
                else if (quess > secretNumber)
                {
                    Console.WriteLine("Hádej menší číslo!");
                }
                else
                {
                    Console.WriteLine("Gratuluji, uhodl jsi správné číslo!");
                    guessed = true;
                }

            }
            Console.WriteLine("Chceš hrát znovu? (a/n): ");
            string again = Console.ReadLine()?.ToLower() ?? "n";
            playAgain = (again == "a");
        }
        Console.Write("Konec hry");
    }
}
