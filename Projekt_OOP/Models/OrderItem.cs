using System;

namespace RestaurantOrderSystem.Models
{
    public class OrderItem
    {
        public int NumerDania { get; set; }
        public string NazwaDania { get; set; }
        public decimal Cena { get; set; }
        public int Ilosc { get; set; }

        public OrderItem(int numerDania, string nazwaDania, decimal cena, int ilosc)
        {
            NumerDania = numerDania;
            NazwaDania = nazwaDania;
            Cena = cena;
            Ilosc = ilosc;
        }

        public decimal ObliczCene()
        {
            return Cena * Ilosc;
        }

        public void Wyswietl()
        {
            Console.WriteLine($"  {NazwaDania} x{Ilosc} = {ObliczCene()} zl");
        }
    }
}