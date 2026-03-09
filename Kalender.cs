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
            Console.WriteLine("Mødelokale |    Dato    | Starttid | Sluttid | Booket af");

            foreach (Booking booking in _bookingListe) 
            {
                if (booking.Dato == dato)
                {
                    VisBookingInfo(booking);
                }
            }
        }
        public void VisBookingerForMedarbejder(int id)
        {
            Console.WriteLine("Nr. | Mødelokale |    Dato    | Starttid | Sluttid | Booket af");

            foreach (Booking booking in _bookingListe)
            {
                if (booking.Medarbejder.Id == id)
                {
                    Console.Write($"{_bookingListe.IndexOf(booking),-3} | ");
                    VisBookingInfo(booking);
                }
            }
        }
        public void SletBooking(int index) 
        {
            _bookingListe.RemoveAt(index);
        }
    }
}
