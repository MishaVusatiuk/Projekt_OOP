using System;
using System.Collections.Generic;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Managers
{
    public class WaiterManager
    {
        private List<Waiter> kelnerzy;
        private int nastepneId;

        public WaiterManager()
        {
            kelnerzy = new List<Waiter>();
            nastepneId = 1;
            DodajPrzykladowychKelnerow();
        }

        private void DodajPrzykladowychKelnerow()
        {
            DodajKelnera("Anna Kowalska", "123-456-789");
            DodajKelnera("Jan Nowak", "987-654-321");
            DodajKelnera("Maria Wisniewska", "555-123-456");
        }

        public void DodajKelnera(string imieNazwisko, string telefon)
        {
            Waiter nowyKelner = new Waiter(nastepneId, imieNazwisko, telefon);
            kelnerzy.Add(nowyKelner);
            nastepneId++;
        }

        public void PokazWszystkichKelnerow()
        {
            Console.WriteLine("\n===== KELNERZY =====\n");

            if (kelnerzy.Count == 0)
            {
                Console.WriteLine("Brak kelnerow!");
                return;
            }

            foreach (var kelner in kelnerzy)
            {
                kelner.Wyswietl();
            }
        }

        public void UsunKelnera(int id)
        {
            Waiter kelner = ZnajdzKelnera(id);

            if (kelner != null)
            {
                kelnerzy.Remove(kelner);
            }
            else
            {
                Console.WriteLine("Nie znaleziono kelnera!");
            }
        }

        public Waiter ZnajdzKelnera(int id)
        {
            foreach (var kelner in kelnerzy)
            {
                if (kelner.Id == id)
                {
                    return kelner;
                }
            }
            return null;
        }

        public void ZmienStatusKelnera(int id, bool aktywny)
        {
            Waiter kelner = ZnajdzKelnera(id);

            if (kelner != null)
            {
                kelner.Aktywny = aktywny;
            }
            else
            {
                Console.WriteLine("Nie znaleziono kelnera!");
            }
        }

        public int IloscAktywnychKelnerow()
        {
            int aktywni = 0;
            foreach (var kelner in kelnerzy)
            {
                if (kelner.Aktywny)
                {
                    aktywni++;
                }
            }
            return aktywni;
        }
    }
}