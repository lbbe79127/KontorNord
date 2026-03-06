using System;
using System.Collections.Generic;
using System.Text;

namespace KontorNord
{
    public class Booking
    {
        public Medarbejder Medarbejder { get; set; } //Property for medarbejder
        public Mødelokale Mødelokale { get; set; } //Property for mødelokale
        public Booking (Medarbejder medarbejder, Mødelokale mødelokale) //Kontruktør
        {
            Medarbejder = medarbejder;
            Mødelokale = mødelokale;
        }
    }
}
