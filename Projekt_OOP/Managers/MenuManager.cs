using System;
using System.Collections.Generic;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Managers
{
    public class MenuManager
    {
        private List<MenuItem> dania;
        private int nastepnyNumer;

        public MenuManager()
        {
            dania = new List<MenuItem>();
            nastepnyNumer = 1;
            DodajPrzykladoweDania();
        }

        private void DodajPrzykladoweDania()
        {
            DodajDanie("Rosol z makaronem", 12m, "Przystawka");
            DodajDanie("Krem pomidorowy", 14m, "Przystawka");
            DodajDanie("Salatka grecka", 16m, "Przystawka");
            DodajDanie("Krazki cebulowe", 15m, "Przystawka");
            DodajDanie("Bruschetta", 18m, "Przystawka");

            DodajDanie("Stek wolowy", 55m, "Danie glowne");
            DodajDanie("Kurczak w sosie", 38m, "Danie glowne");
            DodajDanie("Pizza Margherita", 25m, "Danie glowne");
            DodajDanie("Pizza Pepperoni", 30m, "Danie glowne");
            DodajDanie("Burger klasyczny", 32m, "Danie glowne");
            DodajDanie("Spaghetti Bolognese", 28m, "Danie glowne");
            DodajDanie("Kotlet schabowy", 30m, "Danie glowne");
            DodajDanie("Pierogi ruskie", 22m, "Danie glowne");
            DodajDanie("Ryba z frytkami", 35m, "Danie glowne");
            DodajDanie("Lasagne", 32m, "Danie glowne");

            DodajDanie("Lody", 12m, "Deser");
            DodajDanie("Sernik", 16m, "Deser");
            DodajDanie("Tiramisu", 18m, "Deser");

            DodajDanie("Coca-Cola", 8m, "Napoj");
            DodajDanie("Sok pomaranczowy", 10m, "Napoj");
        }

        public void DodajDanie(string nazwa, decimal cena, string kategoria)
        {
            MenuItem noweDanie = new MenuItem(nastepnyNumer, nazwa, cena, kategoria);
            dania.Add(noweDanie);
            nastepnyNumer++;
        }

        public void PokazWszystkieDania()
        {
            Console.WriteLine("\n===== MENU RESTAURACJI =====\n");

            if (dania.Count == 0)
            {
                Console.WriteLine("Menu jest puste!");
                return;
            }

            Console.WriteLine("--- PRZYSTAWKI ---");
            foreach (var danie in dania)
            {
                if (danie.Kategoria == "Przystawka")
                {
                    danie.Wyswietl();
                }
            }

            Console.WriteLine("\n--- DANIA GLOWNE ---");
            foreach (var danie in dania)
            {
                if (danie.Kategoria == "Danie glowne")
                {
                    danie.Wyswietl();
                }
            }

            Console.WriteLine("\n--- DESERY ---");
            foreach (var danie in dania)
            {
                if (danie.Kategoria == "Deser")
                {
                    danie.Wyswietl();
                }
            }

            Console.WriteLine("\n--- NAPOJE ---");
            foreach (var danie in dania)
            {
                if (danie.Kategoria == "Napoj")
                {
                    danie.Wyswietl();
                }
            }
        }

        public void UsunDanie(int numer)
        {
            MenuItem danieDoUsuniecia = null;
            foreach (var danie in dania)
            {
                if (danie.Numer == numer)
                {
                    danieDoUsuniecia = danie;
                    break;
                }
            }

            if (danieDoUsuniecia != null)
            {
                dania.Remove(danieDoUsuniecia);
            }
            else
            {
                Console.WriteLine("Nie znaleziono dania o takim numerze!");
            }
        }

        public MenuItem ZnajdzDanie(int numer)
        {
            foreach (var danie in dania)
            {
                if (danie.Numer == numer)
                {
                    return danie;
                }
            }
            return null;
        }
    }
}