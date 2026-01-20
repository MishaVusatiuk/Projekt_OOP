using System;

namespace RestaurantOrderSystem.Models
{
    public class MenuItem
    {
        public int Numer { get; set; }
        public string Nazwa { get; set; }
        public decimal Cena { get; set; }
        public string Kategoria { get; set; }
        public bool Dostepne { get; set; }

        public MenuItem(int numer, string nazwa, decimal cena, string kategoria)
        {
            Numer = numer;
            Nazwa = nazwa;
            Cena = cena;
            Kategoria = kategoria;
            Dostepne = true;
        }

        public void Wyswietl()
        {
            string status = Dostepne ? "[DOSTEPNE]" : "[NIEDOSTEPNE]";
            Console.WriteLine($"{Numer}. {Nazwa} - {Cena} zl ({Kategoria}) {status}");
        }
    }
}