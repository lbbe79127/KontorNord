namespace KontorNord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;
            while (isRunning)
            {
                //Vis hovedmenu
                Console.WriteLine("--- HOVEDMENU ---\n");
                Console.WriteLine("1) Vis bookinger");
                Console.WriteLine("2) Opret booking");
                Console.WriteLine("3) Slet booking");
                Console.WriteLine("4) Ændre booking");
                Console.WriteLine("5) Afslut program");
                Console.Write("\nVælg en mulighed: ");

                // Vælg i menu
                string userInput = Console.ReadLine();
                switch (userInput)
                {
                    case "1": //Vis bookinger
                        break;
                    case "2": // Opret booking
                        break;
                    case "3": //Slet booking
                        break;
                    case "4": //Ændre booking (?)
                        break;
                    case "5": //Afsut program
                        Console.WriteLine("Programmet afsluttes");
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Ugyldig indtastning");
                        break;
                }

                //Pause før gå videre
                Console.WriteLine("Tryk enter for at fortsætte");
                Console.ReadLine();
                Console.Clear(); //Ryd skærm efter hver kommando
            } 
        }
    }
}
