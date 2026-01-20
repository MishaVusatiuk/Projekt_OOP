using RestaurantOrderSystem.Managers;
using System;

namespace RestaurantOrderSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            MenuManager menuManager = new MenuManager();
            TableManager tableManager = new TableManager();
            OrderManager orderManager = new OrderManager();
            ReservationManager reservationManager = new ReservationManager();
            WaiterManager waiterManager = new WaiterManager();

            bool programDziala = true;

            while (programDziala)
            {
                Console.Clear();
                Console.WriteLine("=========================================");
                Console.WriteLine("   RESTAURACJA - SYSTEM ZAMOWIEN");
                Console.WriteLine("=========================================");
                Console.WriteLine();
                Console.WriteLine("1. Menu - zarzadzanie daniami");
                Console.WriteLine("2. Stoliki - zarzadzanie stolikami");
                Console.WriteLine("3. Zamowienia - przyjmowanie zamowien");
                Console.WriteLine("4. Rezerwacje - rezerwacja stolikow");
                Console.WriteLine("5. Kelnerzy - zarzadzanie kelnerami");
                Console.WriteLine("6. Statystyki");
                Console.WriteLine("0. Wyjscie");
                Console.WriteLine();
                Console.Write("Wybierz opcje: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    ZarzadzanieMenu(menuManager);
                }
                else if (wybor == "2")
                {
                    ZarzadzanieStolikami(tableManager);
                }
                else if (wybor == "3")
                {
                    ZarzadzanieZamowieniami(orderManager, menuManager, tableManager, waiterManager);
                }
                else if (wybor == "4")
                {
                    ZarzadzanieRezerwacjami(reservationManager, tableManager);
                }
                else if (wybor == "5")
                {
                    ZarzadzanieKelnerami(waiterManager);
                }
                else if (wybor == "6")
                {
                    PokazStatystyki(orderManager, reservationManager);
                }
                else if (wybor == "0")
                {
                    programDziala = false;
                    Console.WriteLine("\nDziekujemy! Do zobaczenia!");
                }
                else
                {
                    Console.WriteLine("\nBledny wybor!");
                    Console.ReadKey();
                }
            }
        }

        static void ZarzadzanieMenu(MenuManager manager)
        {
            bool powrot = false;
            while (!powrot)
            {
                Console.Clear();
                Console.WriteLine("===== ZARZADZANIE MENU =====");
                Console.WriteLine("1. Dodaj danie");
                Console.WriteLine("2. Pokaz wszystkie dania");
                Console.WriteLine("3. Usun danie");
                Console.WriteLine("0. Powrot");
                Console.Write("\nWybierz opcje: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    Console.Write("\nNazwa dania: ");
                    string nazwa = Console.ReadLine();
                    Console.Write("Cena: ");
                    decimal cena = decimal.Parse(Console.ReadLine());
                    Console.Write("Kategoria (Przystawka/Danie glowne/Deser/Napoj): ");
                    string kategoria = Console.ReadLine();

                    manager.DodajDanie(nazwa, cena, kategoria);
                    Console.WriteLine("\nDanie dodane!");
                    Console.ReadKey();
                }
                else if (wybor == "2")
                {
                    manager.PokazWszystkieDania();
                    Console.ReadKey();
                }
                else if (wybor == "3")
                {
                    manager.PokazWszystkieDania();
                    Console.Write("\nPodaj numer dania do usuniecia: ");
                    int numer = int.Parse(Console.ReadLine());
                    manager.UsunDanie(numer);
                    Console.WriteLine("\nDanie usuniete!");
                    Console.ReadKey();
                }
                else if (wybor == "0")
                {
                    powrot = true;
                }
            }
        }

        static void ZarzadzanieStolikami(TableManager manager)
        {
            bool powrot = false;
            while (!powrot)
            {
                Console.Clear();
                Console.WriteLine("===== ZARZADZANIE STOLIKAMI =====");
                Console.WriteLine("1. Dodaj stolik");
                Console.WriteLine("2. Pokaz wszystkie stoliki");
                Console.WriteLine("3. Zmien status stolika");
                Console.WriteLine("0. Powrot");
                Console.Write("\nWybierz opcje: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    Console.Write("\nNumer stolika: ");
                    int numer = int.Parse(Console.ReadLine());
                    Console.Write("Ilosc miejsc: ");
                    int miejsca = int.Parse(Console.ReadLine());

                    manager.DodajStolik(numer, miejsca);
                    Console.WriteLine("\nStolik dodany!");
                    Console.ReadKey();
                }
                else if (wybor == "2")
                {
                    manager.PokazWszystkieStoliki();
                    Console.ReadKey();
                }
                else if (wybor == "3")
                {
                    manager.PokazWszystkieStoliki();
                    Console.Write("\nPodaj ID stolika: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Wolny? (tak/nie): ");
                    string odp = Console.ReadLine();
                    bool wolny = (odp.ToLower() == "tak");

                    manager.ZmienStatusStolika(id, wolny);
                    Console.WriteLine("\nStatus zmieniony!");
                    Console.ReadKey();
                }
                else if (wybor == "0")
                {
                    powrot = true;
                }
            }
        }

        static void ZarzadzanieZamowieniami(OrderManager orderManager, MenuManager menuManager,
                                            TableManager tableManager, WaiterManager waiterManager)
        {
            bool powrot = false;
            while (!powrot)
            {
                Console.Clear();
                Console.WriteLine("===== ZARZADZANIE ZAMOWIENIAMI =====");
                Console.WriteLine("1. Nowe zamowienie");
                Console.WriteLine("2. Pokaz wszystkie zamowienia");
                Console.WriteLine("3. Zmien status zamowienia");
                Console.WriteLine("0. Powrot");
                Console.Write("\nWybierz opcje: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    tableManager.PokazWszystkieStoliki();
                    Console.Write("\nPodaj ID stolika: ");
                    int stolikId = int.Parse(Console.ReadLine());

                    waiterManager.PokazWszystkichKelnerow();
                    Console.Write("\nPodaj ID kelnera: ");
                    int kelnerId = int.Parse(Console.ReadLine());

                    int zamowienieId = orderManager.UtworzZamowienie(stolikId, kelnerId);

                    if (zamowienieId > 0)
                    {
                        bool dodawanieDan = true;
                        while (dodawanieDan)
                        {
                            Console.Clear();
                            menuManager.PokazWszystkieDania();
                            Console.Write("\nPodaj numer dania (0 aby zakonczyc): ");
                            int danieNr = int.Parse(Console.ReadLine());

                            if (danieNr == 0)
                            {
                                dodawanieDan = false;
                            }
                            else
                            {
                                Console.Write("Ilosc: ");
                                int ilosc = int.Parse(Console.ReadLine());
                                orderManager.DodajDanieDoZamowienia(zamowienieId, danieNr, ilosc, menuManager);
                                Console.WriteLine("Dodano!");
                                Console.ReadKey();
                            }
                        }
                        Console.WriteLine("\nZamowienie utworzone!");
                    }
                    Console.ReadKey();
                }
                else if (wybor == "2")
                {
                    orderManager.PokazWszystkieZamowienia();
                    Console.ReadKey();
                }
                else if (wybor == "3")
                {
                    orderManager.PokazWszystkieZamowienia();
                    Console.Write("\nPodaj ID zamowienia: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.WriteLine("\nStatusy: 1-Przyjete, 2-Gotowanie, 3-Gotowe, 4-Dostarczone");
                    Console.Write("Wybierz status: ");
                    int statusNr = int.Parse(Console.ReadLine());

                    string status = "Przyjete";
                    if (statusNr == 2) status = "Gotowanie";
                    else if (statusNr == 3) status = "Gotowe";
                    else if (statusNr == 4) status = "Dostarczone";

                    orderManager.ZmienStatusZamowienia(id, status);
                    Console.WriteLine("\nStatus zmieniony!");
                    Console.ReadKey();
                }
                else if (wybor == "0")
                {
                    powrot = true;
                }
            }
        }

        static void ZarzadzanieRezerwacjami(ReservationManager manager, TableManager tableManager)
        {
            bool powrot = false;
            while (!powrot)
            {
                Console.Clear();
                Console.WriteLine("===== ZARZADZANIE REZERWACJAMI =====");
                Console.WriteLine("1. Nowa rezerwacja");
                Console.WriteLine("2. Pokaz wszystkie rezerwacje");
                Console.WriteLine("3. Anuluj rezerwacje");
                Console.WriteLine("0. Powrot");
                Console.Write("\nWybierz opcje: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    Console.Write("\nImie i nazwisko: ");
                    string imie = Console.ReadLine();
                    Console.Write("Telefon: ");
                    string telefon = Console.ReadLine();

                    tableManager.PokazWszystkieStoliki();
                    Console.Write("\nPodaj ID stolika: ");
                    int stolikId = int.Parse(Console.ReadLine());

                    Console.Write("Data (dd.MM.yyyy): ");
                    DateTime data = DateTime.Parse(Console.ReadLine());
                    Console.Write("Godzina (HH:mm): ");
                    TimeSpan godzina = TimeSpan.Parse(Console.ReadLine());
                    DateTime dataRezerwacji = data.Add(godzina);

                    Console.Write("Ilosc osob: ");
                    int iloscOsob = int.Parse(Console.ReadLine());

                    manager.DodajRezerwacje(imie, telefon, stolikId, dataRezerwacji, iloscOsob);
                    Console.WriteLine("\nRezerwacja dodana!");
                    Console.ReadKey();
                }
                else if (wybor == "2")
                {
                    manager.PokazWszystkieRezerwacje();
                    Console.ReadKey();
                }
                else if (wybor == "3")
                {
                    manager.PokazWszystkieRezerwacje();
                    Console.Write("\nPodaj ID rezerwacji: ");
                    int id = int.Parse(Console.ReadLine());
                    manager.AnulujRezerwacje(id);
                    Console.WriteLine("\nRezerwacja anulowana!");
                    Console.ReadKey();
                }
                else if (wybor == "0")
                {
                    powrot = true;
                }
            }
        }

        static void ZarzadzanieKelnerami(WaiterManager manager)
        {
            bool powrot = false;
            while (!powrot)
            {
                Console.Clear();
                Console.WriteLine("===== ZARZADZANIE KELNERAMI =====");
                Console.WriteLine("1. Dodaj kelnera");
                Console.WriteLine("2. Pokaz wszystkich kelnerow");
                Console.WriteLine("3. Usun kelnera");
                Console.WriteLine("0. Powrot");
                Console.Write("\nWybierz opcje: ");

                string wybor = Console.ReadLine();

                if (wybor == "1")
                {
                    Console.Write("\nImie i nazwisko: ");
                    string imie = Console.ReadLine();
                    Console.Write("Numer telefonu: ");
                    string telefon = Console.ReadLine();

                    manager.DodajKelnera(imie, telefon);
                    Console.WriteLine("\nKelner dodany!");
                    Console.ReadKey();
                }
                else if (wybor == "2")
                {
                    manager.PokazWszystkichKelnerow();
                    Console.ReadKey();
                }
                else if (wybor == "3")
                {
                    manager.PokazWszystkichKelnerow();
                    Console.Write("\nPodaj ID kelnera: ");
                    int id = int.Parse(Console.ReadLine());
                    manager.UsunKelnera(id);
                    Console.WriteLine("\nKelner usuniety!");
                    Console.ReadKey();
                }
                else if (wybor == "0")
                {
                    powrot = true;
                }
            }
        }

        static void PokazStatystyki(OrderManager orderManager, ReservationManager reservationManager)
        {
            Console.Clear();
            Console.WriteLine("===== STATYSTYKI RESTAURACJI =====");
            orderManager.PokazStatystyki();
            Console.WriteLine();
            reservationManager.PokazStatystykiRezerwacji();
            Console.ReadKey();
        }
    }
}