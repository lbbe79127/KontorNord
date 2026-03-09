using System;
using System.Collections.Generic;
using System.Text;

namespace KontorNord
{
    public class Booking
    {
        public Medarbejder Medarbejder { get; set; } //Property for medarbejder
        public Mødelokale Mødelokale { get; set; } //Property for mødelokale (grøn medarbejder klassen/hvid medarbejder er navnet)

        public TimeOnly Starttid {  get; set; }
        public TimeOnly Sluttid { get; set; }

        public DateOnly Dato { get; set; }
        public Booking (Medarbejder medarbejder, Mødelokale mødelokale, TimeOnly starttid, TimeOnly sluttid, DateOnly dato) //Kontruktør
        {
            Medarbejder = medarbejder;
            Mødelokale = mødelokale;
            Starttid = starttid;
            Sluttid = sluttid;
            Dato = dato;
        }

    }
}
