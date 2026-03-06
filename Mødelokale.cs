using System;
using System.Collections.Generic;
using System.Text;

namespace KontorNord
{
    public class Mødelokale
    {
        public string Id { get; set; } //Property for id

        public Mødelokale(string id) //Konstruktør
        {
            Id = id;
        }
    }
}
