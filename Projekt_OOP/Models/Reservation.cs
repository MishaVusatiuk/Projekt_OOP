using System;

namespace RestaurantOrderSystem.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string ImieNazwisko { get; set; }
        public string Telefon { get; set; }
        public int StolikId { get; set; }
        public DateTime DataRezerwacji { get; set; }
        public int IloscOsob { get; set; }
        public bool Aktywna { get; set; }

        public Reservation(int id, string imieNazwisko, string telefon, int stolikId,
                          DateTime dataRezerwacji, int iloscOsob)
        {
            Id = id;
            ImieNazwisko = imieNazwisko;
            Telefon = telefon;
            StolikId = stolikId;
            DataRezerwacji = dataRezerwacji;
            IloscOsob = iloscOsob;
            Aktywna = true;
        }

        public void Wyswietl()
        {
            string status = Aktywna ? "[AKTYWNA]" : "[ANULOWANA]";
            Console.WriteLine($"ID: {Id} | {ImieNazwisko} | Tel: {Telefon}");
            Console.WriteLine($"  Stolik: {StolikId} | Data: {DataRezerwacji:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Osob: {IloscOsob} | {status}");
            Console.WriteLine();
        }
    }
}