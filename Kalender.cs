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
    }
}
