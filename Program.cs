using System.Collections;
using System.ComponentModel.Design;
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
                        Medarbejder medarbejder = MedarbejderIdInput(medarbejdere);
                        Mødelokale mødelokale = LokaleIdInput(mødelokaler);
                        dato = DatoInput();
                        var tidsrum = TidsrumInput();
                        kalender.OpretBooking(medarbejder, mødelokale, tidsrum.starttid, tidsrum.sluttid, dato);
                        break;

                    case "3": //Slet booking
                        medarbejder = MedarbejderIdInput(medarbejdere);
                        int[] bookingIndex = kalender.VisBookingerForMedarbejder(medarbejder.Id); // Vis medarbejderens bookinger og hent et array med bookingernes index i bookinglisten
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
                        medarbejder = MedarbejderIdInput(medarbejdere);
                        bookingIndex = kalender.VisBookingerForMedarbejder(medarbejder.Id); // Vis medarbejderens bookinger og hent et array med deres index i bookinglisten
                        if (bookingIndex.Length == 0)
                        {
                            Console.WriteLine("\nDu har ikke oprettet nogle bookinger");
                            break;
                        }
                        Console.WriteLine("\nIndtast nummeret på den booking der skal ændres");
                        int ændreIndex = int.Parse(Console.ReadLine()) - 1;
                        mødelokale = LokaleIdInput(mødelokaler);
                        dato = DatoInput();
                        tidsrum = TidsrumInput();
                        while (true)
                        {
                            if (ændreIndex >= 0 && ændreIndex < bookingIndex.Length)
                            {
                                kalender.ÆndreBooking(bookingIndex[ændreIndex], mødelokale, tidsrum.starttid, tidsrum.sluttid, dato);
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
            while (true) {
                Console.WriteLine("Indtast dato i formatet ddMMyyyy");
                string datoString = Console.ReadLine();
                if (DateOnly.TryParseExact(datoString, "ddMMyyyy", out DateOnly dato))
                {
                    return dato;
                }
                else
                {
                    Console.WriteLine("Datoformat er ikke korrekt, prøv igen");
                }
            }
        }
        public static Medarbejder MedarbejderIdInput(List<Medarbejder> medarbejdere)
        {
            while (true)
            {
                Console.WriteLine("\nIndtast medarbejder Id");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int medarbejderId))
                {
                    Medarbejder medarbejder = medarbejdere.FirstOrDefault(m => m.Id == medarbejderId);
                    if (medarbejder != null)
                    {
                        return medarbejder;
                    }
                    else
                    {
                        Console.WriteLine("Medarbejder findes ikke, indtast gyldig id");
                    }
                }
                else
                { 
                    Console.WriteLine("Indtast et gyldigt id");
                }    
            }
        }
        public static Mødelokale LokaleIdInput(List <Mødelokale> mødelokaler)
        {
            while (true)
            {
                Console.WriteLine("\nIndtast mødelokale (A, B eller C)");
                string input = Console.ReadLine();
                if (char.TryParse(input, out char mødelokaleId))
                {
                    mødelokaleId = Char.ToUpper(mødelokaleId);
                    Mødelokale mødelokale = mødelokaler.FirstOrDefault(m => m.Id == mødelokaleId);
                    if (mødelokale != null)
                    {
                        return mødelokale;
                    }
                    else
                    {
                        Console.WriteLine("Mødelokale findes ikke, indtast gyldig id");
                    }
                }
                else
                {
                    Console.WriteLine("Indtast et gyldigt id");
                }
            }
        }
        public static (TimeOnly starttid, TimeOnly sluttid) TidsrumInput() // Henter starttid og sluttid
        {
            while (true) // Bliv ved at spørge, indtil starttid indtastes i det rigtige format
            {
                bool erStartFørSlut = true; // Når starttid og sluttid er indtastet i det rigtige format, undersøges om starttid er før sluttid
                Console.WriteLine("Indtast starttidspunkt i formatet TTmm");
                string tidString = Console.ReadLine();
                if (TimeOnly.TryParseExact(tidString, "HHmm", out TimeOnly starttid)) // Tildeler en værdi til starttid og returnerer true, hvis tidString har det rigtige format
                {
                    while (true) // Bliv ved at spørge, indtil sluttid indtastes i det rigtige format
                    {
                        Console.WriteLine("Indtast sluttidspunkt i formatet TTmm");
                        tidString = Console.ReadLine();
                        if (TimeOnly.TryParseExact(tidString, "HHmm", out TimeOnly sluttid))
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

