using System;
using System.Collections.Generic;
using System.Text;

namespace KontorNord
{
    public class Medarbejder
    {
        public int Id { get; set; } //Property for id
        public string Navn { get; set; } //Property for navn
         
        public Medarbejder(int id, string navn) //Konstruktør
        {
            Id = id;
            Navn = navn;
        }
    }
}
