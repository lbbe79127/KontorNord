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
        public void VisBookingerForMedarbejder(int id)
        {
            List<Booking> bookingerForMedarbejder = new List<Booking>(); //Tom liste, der skal indeholde bookinger der matcher dato
            foreach (Booking booking in _bookingListe)
            {
                if (booking.Medarbejder.Id == id)
                {
                    bookingerForMedarbejder.Add(booking);
                }
            }
            Console.WriteLine("Nr. | Mødelokale |    Dato    | Starttid | Sluttid | Booket af\n"); //Print header til skema
            foreach (Booking booking in PrioritetsSorteretListe(bookingerForMedarbejder)) //Bookinger for matchende medarbejder sorteres & info printes for hvert objekt i listen.
            {
                Console.Write($"{_bookingListe.IndexOf(booking),-3} | "); //Index printes forrest i skema, så medarbejder kan referere til bookingen
                VisBookingInfo(booking);
            }
        }
        public void SletBooking(int index) 
        {
            _bookingListe.RemoveAt(index);
        }

        public List<Booking> PrioritetsSorteretListe(List<Booking> liste) //Liste sorteres efter prioritet: Mødelokale.Id -> Dato -> Starttid -> Sluttid
        {
            return liste.OrderBy(e => e.Mødelokale.Id).ThenBy(e => e.Dato).ThenBy(e => e.Starttid).ThenBy(e => e.Sluttid).ToList();
        }
    }
}
