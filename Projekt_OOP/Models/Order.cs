using System;
using System.Collections.Generic;

namespace RestaurantOrderSystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int StolikId { get; set; }
        public int KelnerId { get; set; }
        public DateTime DataZamowienia { get; set; }
        public string Status { get; set; }
        public List<OrderItem> Dania { get; set; }

        public Order(int id, int stolikId, int kelnerId)
        {
            Id = id;
            StolikId = stolikId;
            KelnerId = kelnerId;
            DataZamowienia = DateTime.Now;
            Status = "Przyjete";
            Dania = new List<OrderItem>();
        }

        public decimal ObliczSume()
        {
            decimal suma = 0;
            foreach (var danie in Dania)
            {
                suma = suma + danie.ObliczCene();
            }
            return suma;
        }

        public void Wyswietl()
        {
            Console.WriteLine($"\n===== ZAMOWIENIE #{Id} =====");
            Console.WriteLine($"Stolik: {StolikId}");
            Console.WriteLine($"Kelner ID: {KelnerId}");
            Console.WriteLine($"Data: {DataZamowienia:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine("\nDania:");

            foreach (var danie in Dania)
            {
                danie.Wyswietl();
            }

            Console.WriteLine($"\nRazem do zaplaty: {ObliczSume()} zl");
            Console.WriteLine("==========================");
        }
    }
}