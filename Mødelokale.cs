using System;
using System.Collections.Generic;
using System.Text;

namespace KontorNord
{
    public class Mødelokale
    {
        public char Id { get; set; } //Property for id

        public Mødelokale(char id) //Konstruktør
        {
            Id = id;
        }
    }
}
