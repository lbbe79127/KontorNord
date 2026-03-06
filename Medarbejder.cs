using System;
using System.Collections.Generic;
using System.Text;

namespace KontorNord
{
    public class Medarbejder
    {
        public string Id { get; set; } //Property for id
        public string Navn { get; set; } //Property for navn

        public Medarbejder(string id, string navn) //Konstruktør
        {
            Id = id;
            Navn = navn;
        }
    }
}
