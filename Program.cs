using System.Security.Cryptography.X509Certificates;

namespace KontorNord
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Mødelokale> mødelokaler = new List<Mødelokale>(); //Oprettet en liste
            mødelokaler.Add(new Mødelokale("A")); //Tilføjet og navngivet mødelokalerne 
			mødelokaler.Add(new Mødelokale("B"));
			mødelokaler.Add(new Mødelokale("C"));

            List<Medarbejder> medarbejdere = new List<Medarbejder>();
            medarbejdere.Add(new Medarbejder(101, "Sofie Møller"));
            medarbejdere.Add(new Medarbejder(102, "Amir Rahimi "));
            medarbejdere.Add(new Medarbejder(103, "Jonas Tved"));
            medarbejdere.Add(new Medarbejder(104, "Louise Falk"));
            medarbejdere.Add(new Medarbejder(105, "Mette Ates"));
			medarbejdere.Add(new Medarbejder(106, "Henrik Krøll"));

            Kalender kalender = new Kalender(new List<Booking> ());

            kalender.OpretBooking(medarbejdere[4], mødelokaler[1], new TimeOnly(11, 25), new TimeOnly( 12, 30), new DateOnly(2026, 03, 20));
            kalender.visBookingInfo(kalender.GetBookingListe[0]);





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
