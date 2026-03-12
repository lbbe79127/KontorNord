using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KontorNord
{
    public class Kalender
    {

        
        private List<Booking> _bookingListe; //Privat felt for bookingliste

        public List<Booking> GetBookingListe //Property med get for bookingliste
        {
            get { return _bookingListe;}
        }

        public Kalender(List<Booking> bookingListe) //Konstruktør
        {
            _bookingListe = bookingListe;
        }

        public void OpretBooking(Medarbejder medarbejder, Mødelokale mødelokale, TimeOnly starttid, TimeOnly sluttid, DateOnly dato)
        {
            _bookingListe.Add(new Booking(medarbejder, mødelokale,starttid, sluttid,dato));
            Console.WriteLine($"\n{medarbejder.Navn}, du har booket lokale {mødelokale.Id} d. {dato} fra {starttid}-{sluttid}");
        }

        public void VisBookingInfo(Booking booking)
        {
            Console.WriteLine($"{booking.Mødelokale.Id,-10} | {booking.Dato, -8} | {booking.Starttid, -8} | {booking.Sluttid, -7} | {booking.Medarbejder.Navn}");
        }

        public void VisBookingerForDato(DateOnly dato)
        {
            List<Booking> bookingerForDato = new List<Booking>(); //Tom liste, der skal indeholde bookinger der matcher dato
            foreach (Booking booking in _bookingListe)
            {
                if (booking.Dato == dato)
                {
                    bookingerForDato.Add(booking);
                }
            }
            Console.WriteLine("Mødelokale |    Dato    | Starttid | Sluttid | Booket af\n"); //Print header til skema
            foreach (Booking booking in PrioritetsSorteretListe(bookingerForDato)) //Bookinger for matchende datoer sorteres & info printes for hvert objekt i listen.
            {
                VisBookingInfo(booking);
            }
        }
        public int[] VisBookingerForMedarbejder(int medarbejderId)
        {
            List<Booking> bookingerForMedarbejder = new List<Booking>(); //Tom liste, der skal indeholde bookinger der matcher dato
            foreach (Booking booking in _bookingListe)
            {
                if (booking.Medarbejder.Id == medarbejderId)
                {
                    bookingerForMedarbejder.Add(booking);
                }
            }

            int[] bookingNr = new int[bookingerForMedarbejder.Count()]; // Array til at gemme index på bookingen
            int index = 0;

            Console.WriteLine("\nNr. | Mødelokale |    Dato    | Starttid | Sluttid | Booket af\n"); //Print header til skema
            
            foreach (Booking booking in PrioritetsSorteretListe(bookingerForMedarbejder)) //Bookinger for matchende medarbejder sorteres & info printes for hvert objekt i listen.
            {
                bookingNr[index] = _bookingListe.IndexOf(booking); // index i bookinglisten gemmes i bookingNr
                index++;
                Console.Write($"{(index),-3} | "); //Bookinger nummereres, startende med 1, så medarbejder kan referere til bookingen via arrayet bookingNr
                VisBookingInfo(booking);
            }
            return bookingNr;
        }
        public void SletBooking(int bookingNr)
        {
            Booking b = _bookingListe[bookingNr];
            Console.WriteLine($"\n{b.Medarbejder.Navn}, du har slettet din booking af lokale {b.Mødelokale.Id} d.{b.Dato} fra {b.Starttid}-{b.Sluttid}\n");
            _bookingListe.RemoveAt(bookingNr);
        }

        public void ÆndreBooking(int bookingNr, Mødelokale mødelokale, TimeOnly starttid, TimeOnly sluttid, DateOnly dato)
        {
            Booking b = _bookingListe[bookingNr];
            b.Mødelokale = mødelokale;
            b.Starttid = starttid;
            b.Sluttid = sluttid;
            b.Dato = dato;
            Console.WriteLine($"\n{b.Medarbejder.Navn}, du har ændret din booking til lokale {b.Mødelokale.Id} d.{b.Dato} fra {b.Starttid}-{b.Sluttid}\n");

        }

        public List<Booking> PrioritetsSorteretListe(List<Booking> liste) //Liste sorteres efter prioritet: Mødelokale.Id -> Dato -> Starttid -> Sluttid
        {
            return liste.OrderBy(e => e.Mødelokale.Id).ThenBy(e => e.Dato).ThenBy(e => e.Starttid).ThenBy(e => e.Sluttid).ToList();
        }
    }
}
