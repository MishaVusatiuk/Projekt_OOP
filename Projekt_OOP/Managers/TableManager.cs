using System;
using System.Collections.Generic;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Managers
{
    public class TableManager
    {
        private List<Table> stoliki;
        private int nastepneId;

        public TableManager()
        {
            stoliki = new List<Table>();
            nastepneId = 1;
            DodajPrzykladoweStoliki();
        }

        private void DodajPrzykladoweStoliki()
        {
            DodajStolik(1, 2);
            DodajStolik(2, 4);
            DodajStolik(3, 4);
            DodajStolik(4, 6);
            DodajStolik(5, 8);
        }

        public void DodajStolik(int numer, int miejsca)
        {
            Table nowyStolik = new Table(nastepneId, numer, miejsca);
            stoliki.Add(nowyStolik);
            nastepneId++;
        }

        public void PokazWszystkieStoliki()
        {
            Console.WriteLine("\n===== STOLIKI =====\n");

            if (stoliki.Count == 0)
            {
                Console.WriteLine("Brak stolikow!");
                return;
            }

            foreach (var stolik in stoliki)
            {
                stolik.Wyswietl();
            }
        }

        public void ZmienStatusStolika(int id, bool wolny)
        {
            Table stolik = ZnajdzStolik(id);

            if (stolik != null)
            {
                stolik.Wolny = wolny;
            }
            else
            {
                Console.WriteLine("Nie znaleziono stolika o takim ID!");
            }
        }

        public Table ZnajdzStolik(int id)
        {
            foreach (var stolik in stoliki)
            {
                if (stolik.Id == id)
                {
                    return stolik;
                }
            }
            return null;
        }

        public int IloscWolnychStolikow()
        {
            int wolne = 0;
            foreach (var stolik in stoliki)
            {
                if (stolik.Wolny)
                {
                    wolne++;
                }
            }
            return wolne;
        }
    }
}