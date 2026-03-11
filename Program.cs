using System.Globalization;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

namespace KontorNord
{
    internal class Program
    {
        
        static void Main(string[] args)
        {

            List<Mødelokale> mødelokaler = new List<Mødelokale>(); //Oprettet en liste
            mødelokaler.Add(new Mødelokale('A')); //Tilføjet og navngivet mødelokalerne 
			mødelokaler.Add(new Mødelokale('B'));
			mødelokaler.Add(new Mødelokale('C'));

            List<Medarbejder> medarbejdere = new List<Medarbejder>();
            medarbejdere.Add(new Medarbejder(101, "Sofie Møller"));
            medarbejdere.Add(new Medarbejder(102, "Amir Rahimi "));
            medarbejdere.Add(new Medarbejder(103, "Jonas Tved"));
            medarbejdere.Add(new Medarbejder(104, "Louise Falk"));
            medarbejdere.Add(new Medarbejder(105, "Mette Ates"));
			medarbejdere.Add(new Medarbejder(106, "Henrik Krøll"));

            Kalender kalender = new Kalender(new List<Booking> ());

            kalender.OpretBooking(medarbejdere[1], mødelokaler[1], new TimeOnly(11, 30), new TimeOnly( 12, 30), new DateOnly(2026, 03, 20));
            kalender.OpretBooking(medarbejdere[2], mødelokaler[2], new TimeOnly(10, 00), new TimeOnly(12, 30), new DateOnly(2026, 03, 25));
            kalender.OpretBooking(medarbejdere[3], mødelokaler[0], new TimeOnly(09, 30), new TimeOnly(13, 15), new DateOnly(2026, 06, 01));
            kalender.OpretBooking(medarbejdere[4], mødelokaler[1], new TimeOnly(08, 00), new TimeOnly(16, 00), new DateOnly(2026, 05, 20));
            kalender.OpretBooking(medarbejdere[5], mødelokaler[2], new TimeOnly(13, 30), new TimeOnly(15, 30), new DateOnly(2026, 03, 18));
			kalender.OpretBooking(medarbejdere[0], mødelokaler[0], new TimeOnly(14, 00), new TimeOnly(16, 30), new DateOnly(2026, 04, 20));
			kalender.OpretBooking(medarbejdere[1], mødelokaler[1], new TimeOnly(15, 15), new TimeOnly(15, 30), new DateOnly(2026, 06, 10));
			kalender.OpretBooking(medarbejdere[2], mødelokaler[2], new TimeOnly(10, 15), new TimeOnly(12, 15), new DateOnly(2026, 08, 01));
			kalender.OpretBooking(medarbejdere[3], mødelokaler[0], new TimeOnly(08, 30), new TimeOnly(15, 30), new DateOnly(2027, 02, 28));
			kalender.OpretBooking(medarbejdere[4], mødelokaler[1], new TimeOnly(09, 15), new TimeOnly(15, 30), new DateOnly(2026, 09, 09));
			kalender.OpretBooking(medarbejdere[5], mødelokaler[2], new TimeOnly(16, 00), new TimeOnly(17, 30), new DateOnly(2026, 03, 31));
			kalender.OpretBooking(medarbejdere[0], mødelokaler[0], new TimeOnly(13, 15), new TimeOnly(13, 30), new DateOnly(2026, 03, 22));
			kalender.OpretBooking(medarbejdere[1], mødelokaler[1], new TimeOnly(15, 00), new TimeOnly(16, 30), new DateOnly(2026, 03, 20));






			bool isRunning = true;
            while (isRunning)
            {
                //Vis hovedmenu
                Console.Clear(); //Ryd skærm efter hver kommando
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
                        Console.WriteLine();
                        DateOnly dato = DatoInput();
                        kalender.VisBookingerForDato(dato);
                        break;

                    case "2": // Opret booking
                        int medarbejderId = MedarbejderIdInput();
                        char lokaleId = LokaleIdInput();
                        dato = DatoInput();
                        var tidsrum = TidsrumInput();
                        int indexForMedarbejder = -1; //Her gemmer vi hvilket nummer på medarbejderlisten, der matcher vores id
                        foreach (Medarbejder medarbejder in medarbejdere)
                        {
                            if (medarbejderId == medarbejder.Id)
                            {
                                indexForMedarbejder = medarbejdere.IndexOf(medarbejder);
                                break;
                            }  
                        }
                        int indexForMødelokale = -1; //Her gemmer vi hvilket nummer på mødelokalelisten, der matcher vores mødelokale
                        foreach (Mødelokale mødelokale in mødelokaler)
                        {
                            if (lokaleId == mødelokale.Id)
                            {
                                indexForMødelokale = mødelokaler.IndexOf(mødelokale);
                                break;
                            }    
                        }
                        kalender.OpretBooking(medarbejdere[indexForMedarbejder], mødelokaler[indexForMødelokale], tidsrum.starttid, tidsrum.sluttid, dato);
                        break;

                    case "3": //Slet booking
                        medarbejderId = MedarbejderIdInput();
                        int[] bookingIndex = kalender.VisBookingerForMedarbejder(medarbejderId); // Vis medarbejderens bookinger og hent et array med bookingernes index i bookinglisten
                        if (bookingIndex.Length == 0)
                        {
                            Console.WriteLine("\nDu har ikke oprettet nogle bookinger");
                            break;
                        }
                        Console.WriteLine("\nIndtast nummeret på den booking der skal slettes");
                        while (true)
                        {
                            int sletIndex = int.Parse(Console.ReadLine())-1;
                            if (sletIndex >= 0 && sletIndex < bookingIndex.Length)
                            {
                                kalender.SletBooking(bookingIndex[sletIndex]);
                                break;
                            } else
                            {
                                Console.WriteLine($"Indtast et tal mellem 1 og {bookingIndex.Length}");
                            }

                        }
                        break;

                    case "4": //Ændre booking
                        medarbejderId = MedarbejderIdInput();
                        bookingIndex = kalender.VisBookingerForMedarbejder(medarbejderId); // Vis medarbejderens bookinger og hent et array med deres index i bookinglisten
                        if (bookingIndex.Length == 0)
                        {
                            Console.WriteLine("\nDu har ikke oprettet nogle bookinger");
                            break;
                        }
                        Console.WriteLine("\nIndtast nummeret på den booking der skal ændres");
                        int ændreIndex = int.Parse(Console.ReadLine()) - 1;
                        lokaleId = LokaleIdInput();
                        dato = DatoInput();
                        tidsrum = TidsrumInput();
                        indexForMødelokale = -1; //Her gemmer vi hvilket nummer på mødelokalelisten, der matcher vores mødelokale
                        foreach (Mødelokale mødelokale in mødelokaler)
                        {
                            if (lokaleId == mødelokale.Id)
                            {
                                indexForMødelokale = mødelokaler.IndexOf(mødelokale);
                                break;
                            }
                        }
                        while (true)
                        {
                            if (ændreIndex >= 0 && ændreIndex < bookingIndex.Length)
                            {
                                kalender.ÆndreBooking(bookingIndex[ændreIndex], mødelokaler[indexForMødelokale], tidsrum.starttid, tidsrum.sluttid, dato);
                                break;
                            }
                            else
                            {
                                Console.WriteLine($"Indtast et tal mellem 1 og {bookingIndex.Length}");
                                ændreIndex = int.Parse(Console.ReadLine()) - 1;
                            }
                        }
                        break;

                    case "5": //Afslut program
                        Console.WriteLine("\nProgrammet afsluttes");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("\nUgyldig indtastning");
                        break;
                }

                //Pause før gå videre
                Console.WriteLine("\nTryk enter for at fortsætte");
                Console.ReadLine();
                
        
            } 
        }
        public static DateOnly DatoInput() 
        {
            Console.WriteLine("Indtast dato i formatet ddMMyyyy");
            string visDatoString = Console.ReadLine();
            DateOnly dato = DateOnly.ParseExact(visDatoString, "ddMMyyyy");
            return dato;
        }
        public static int MedarbejderIdInput()
        {
            Console.WriteLine("\nIndtast medarbejder Id");
            int medarbejderId = int.Parse(Console.ReadLine());
            return medarbejderId;
        }
        public static char LokaleIdInput()
        {
            while (true)
            {
                Console.WriteLine("Hvilket lokale vil du booke? (A,B eller C)");
                char lokaleId = Char.ToUpper(Console.ReadLine()[0]);
                if (lokaleId == 'A' || lokaleId == 'B' || lokaleId == 'C')
                {
                    return lokaleId;
                }
                else
                {
                    Console.WriteLine("Ugyldig indtastning, prøv igen");
                }
            }
        }
        public static (TimeOnly starttid, TimeOnly sluttid) TidsrumInput() // Henter starttid og sluttid
        {
            while (true) // Bliv ved at spørge, indtil starttid indtastes i det rigtige format
            {
                bool erStartFørSlut = true; // Når starttid og sluttid er indtastet i det rigtige format, undersøges om starttid er før sluttid
                Console.WriteLine("Indtast starttidspunkt i formatet TTmm");
                string starttidString = Console.ReadLine();
                if (TimeOnly.TryParseExact(starttidString, "HHmm", out TimeOnly starttid)) // Tildeler en værdi til starttid og returnerer true, hvis startidString har det rigtige format
                {
                    while (true) // Bliv ved at spørge, indtil sluttid indtastes i det rigtige format
                    {
                        Console.WriteLine("Indtast sluttidspunkt i formatet TTmm");
                        string sluttidString = Console.ReadLine();
                        if (TimeOnly.TryParseExact(sluttidString, "HHmm", out TimeOnly sluttid))
                        {
                            if (starttid < sluttid)
                            {
                                return (starttid, sluttid);
                            }
                            else
                            {
                                erStartFørSlut = false;
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Forkert format, prøv igen");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Forkert format, prøv igen");
                }
                if (!erStartFørSlut)
                {
                    Console.WriteLine("Starttidspunkt skal være før sluttidspunkt, prøv igen");
                }
            }
        }
    }
}

