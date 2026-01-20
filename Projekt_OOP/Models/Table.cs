using System;

namespace RestaurantOrderSystem.Models
{
    public class Table
    {
        public int Id { get; set; }
        public int NumerStolika { get; set; }
        public int IloscMiejsc { get; set; }
        public bool Wolny { get; set; }

        public Table(int id, int numerStolika, int iloscMiejsc)
        {
            Id = id;
            NumerStolika = numerStolika;
            IloscMiejsc = iloscMiejsc;
            Wolny = true;
        }

        public void Wyswietl()
        {
            string status = Wolny ? "[WOLNY]" : "[ZAJETY]";
            Console.WriteLine($"ID: {Id} | Stolik nr {NumerStolika} | Miejsc: {IloscMiejsc} | {status}");
        }
    }
}