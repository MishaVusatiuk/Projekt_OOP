using System;
using System.Collections.Generic;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Managers
{
    public class ReservationManager
    {
        private List<Reservation> rezerwacje;
        private int nastepneId;

        public ReservationManager()
        {
            rezerwacje = new List<Reservation>();
            nastepneId = 1;
        }

        public void DodajRezerwacje(string imieNazwisko, string telefon, int stolikId,
                                   DateTime dataRezerwacji, int iloscOsob)
        {
            Reservation nowaRezerwacja = new Reservation(nastepneId, imieNazwisko, telefon,
                                                         stolikId, dataRezerwacji, iloscOsob);
            rezerwacje.Add(nowaRezerwacja);
            nastepneId++;
        }

        public void PokazWszystkieRezerwacje()
        {
            Console.WriteLine("\n===== REZERWACJE =====\n");

            if (rezerwacje.Count == 0)
            {
                Console.WriteLine("Brak rezerwacji!");
                return;
            }

            Console.WriteLine("--- AKTYWNE ---");
            foreach (var rezerwacja in rezerwacje)
            {
                if (rezerwacja.Aktywna)
                {
                    rezerwacja.Wyswietl();
                }
            }

            Console.WriteLine("--- ANULOWANE ---");
            foreach (var rezerwacja in rezerwacje)
            {
                if (!rezerwacja.Aktywna)
                {
                    rezerwacja.Wyswietl();
                }
            }
        }

        public void AnulujRezerwacje(int id)
        {
            Reservation rezerwacja = ZnajdzRezerwacje(id);

            if (rezerwacja != null)
            {
                rezerwacja.Aktywna = false;
            }
            else
            {
                Console.WriteLine("Nie znaleziono rezerwacji!");
            }
        }

        private Reservation ZnajdzRezerwacje(int id)
        {
            foreach (var rezerwacja in rezerwacje)
            {
                if (rezerwacja.Id == id)
                {
                    return rezerwacja;
                }
            }
            return null;
        }

        public void PokazStatystykiRezerwacji()
        {
            int wszystkie = rezerwacje.Count;
            int aktywne = 0;
            int anulowane = 0;

            foreach (var rezerwacja in rezerwacje)
            {
                if (rezerwacja.Aktywna)
                {
                    aktywne++;
                }
                else
                {
                    anulowane++;
                }
            }

            Console.WriteLine("=== STATYSTYKI REZERWACJI ===");
            Console.WriteLine($"Wszystkich rezerwacji: {wszystkie}");
            Console.WriteLine($"Aktywne: {aktywne}");
            Console.WriteLine($"Anulowane: {anulowane}");
        }

        // WARUNEK: sprawdza czy stolik jest wolny w danym czasie (rezerwacja trwa 2h)
        public bool CzyStolikZarezerwowany(int stolikId, DateTime data)
        {
            foreach (var rezerwacja in rezerwacje)
            {
                if (rezerwacja.StolikId == stolikId && rezerwacja.Aktywna)
                {
                    if (rezerwacja.DataRezerwacji.Date == data.Date)
                    {
                        TimeSpan roznica = rezerwacja.DataRezerwacji - data;
                        if (roznica.TotalHours < 2 && roznica.TotalHours > -2)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}