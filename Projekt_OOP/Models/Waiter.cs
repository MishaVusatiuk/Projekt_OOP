using System;

namespace RestaurantOrderSystem.Models
{
    public class Waiter
    {
        public int Id { get; set; }
        public string ImieNazwisko { get; set; }
        public string Telefon { get; set; }
        public bool Aktywny { get; set; }

        public Waiter(int id, string imieNazwisko, string telefon)
        {
            Id = id;
            ImieNazwisko = imieNazwisko;
            Telefon = telefon;
            Aktywny = true;
        }

        public void Wyswietl()
        {
            string status = Aktywny ? "[PRACUJE]" : "[WOLNE]";
            Console.WriteLine($"ID: {Id} | {ImieNazwisko} | Tel: {Telefon} | {status}");
        }
    }
}