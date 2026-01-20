using RestaurantOrderSystem.Models;
using System;
using System.Collections.Generic;

namespace RestaurantOrderSystem.Managers
{
    public class OrderManager
    {
        private List<Order> zamowienia;
        private int nastepneId;

        public OrderManager()
        {
            zamowienia = new List<Order>();
            nastepneId = 1;
        }

        public int UtworzZamowienie(int stolikId, int kelnerId)
        {
            Order noweZamowienie = new Order(nastepneId, stolikId, kelnerId);
            zamowienia.Add(noweZamowienie);
            nastepneId++;
            return noweZamowienie.Id;
        }

        public void DodajDanieDoZamowienia(int zamowienieId, int numerDania, int ilosc, MenuManager menuManager)
        {
            Order zamowienie = ZnajdzZamowienie(zamowienieId);

            if (zamowienie == null)
            {
                Console.WriteLine("Nie znaleziono zamowienia!");
                return;
            }

            MenuItem danie = menuManager.ZnajdzDanie(numerDania);

            if (danie == null)
            {
                Console.WriteLine("Nie znaleziono dania!");
                return;
            }

            OrderItem pozycja = new OrderItem(danie.Numer, danie.Nazwa, danie.Cena, ilosc);
            zamowienie.Dania.Add(pozycja);
        }

        public void PokazWszystkieZamowienia()
        {
            Console.WriteLine("\n===== ZAMOWIENIA =====\n");

            if (zamowienia.Count == 0)
            {
                Console.WriteLine("Brak zamowien!");
                return;
            }

            foreach (var zamowienie in zamowienia)
            {
                zamowienie.Wyswietl();
            }
        }

        public void ZmienStatusZamowienia(int id, string nowyStatus)
        {
            Order zamowienie = ZnajdzZamowienie(id);

            if (zamowienie != null)
            {
                zamowienie.Status = nowyStatus;
            }
            else
            {
                Console.WriteLine("Nie znaleziono zamowienia!");
            }
        }

        private Order ZnajdzZamowienie(int id)
        {
            foreach (var zamowienie in zamowienia)
            {
                if (zamowienie.Id == id)
                {
                    return zamowienie;
                }
            }
            return null;
        }

        public void PokazStatystyki()
        {
            int wszystkie = zamowienia.Count;
            int przyjete = 0;
            int gotowanie = 0;
            int gotowe = 0;
            int dostarczone = 0;
            decimal sumaSprzedazy = 0;

            foreach (var zamowienie in zamowienia)
            {
                if (zamowienie.Status == "Przyjete") przyjete++;
                else if (zamowienie.Status == "Gotowanie") gotowanie++;
                else if (zamowienie.Status == "Gotowe") gotowe++;
                else if (zamowienie.Status == "Dostarczone")
                {
                    dostarczone++;
                    sumaSprzedazy = sumaSprzedazy + zamowienie.ObliczSume();
                }
            }

            Console.WriteLine($"Wszystkich zamowien: {wszystkie}");
            Console.WriteLine($"Przyjete: {przyjete}");
            Console.WriteLine($"W gotowaniu: {gotowanie}");
            Console.WriteLine($"Gotowe: {gotowe}");
            Console.WriteLine($"Dostarczone: {dostarczone}");
            Console.WriteLine($"Suma sprzedazy (dostarczone): {sumaSprzedazy} zl");
        }

        public List<Order> PobierzWszystkieZamowienia()
        {
            return zamowienia;
        }
    }
}