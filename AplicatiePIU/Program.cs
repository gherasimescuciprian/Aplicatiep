using LibrarieModele;
using NivelStocareDate;

namespace EvidentaRestaurant
{
    class Program
    {
        public static void Main()
        {
            IStocareData adminProduse = StocareFactory.GetAdministratorStocare();

            Produs? produsNou = null;
            string optiune;

            List<Produs> produse = new List<Produs>();

            do
            {
                Console.WriteLine("\n===== MENIU RESTAURANT =====");
                Console.WriteLine("C. Citire informatii produs de la tastatura");
                Console.WriteLine("I. Afisarea informatiilor despre ultimul produs introdus");
                Console.WriteLine("A. Afisare toate produsele din meniu");
                Console.WriteLine("F. Afisare produse fara ingrediente specificate");
                Console.WriteLine("S. Salvare produs in meniu");
                Console.WriteLine("X. Inchidere program");

                Console.WriteLine("\nAlegeti o optiune:");
                optiune = Console.ReadLine()?.ToUpper() ?? string.Empty;

                switch (optiune)
                {
                    case "C":
                        produsNou = CitireProdusDelasTastatura();
                        break;

                    case "I":
                        AfisareProdus(produsNou);
                        break;

                    case "A":
                        produse = adminProduse.GetProduse();
                        AfisareProduse(produse);
                        break;

                    case "F":
                        produse = adminProduse.GetProduse();
                        AfisareProduseFaraIngrediente(produse);
                        break;

                    case "S":
                        if (produsNou != null)
                        {
                            adminProduse.AddProdus(produsNou);
                            Console.WriteLine("Produs salvat in meniu.");
                        }
                        else
                        {
                            Console.WriteLine("Produsul nu a fost initializat.");
                        }
                        break;

                    case "X":
                        Console.WriteLine("Aplicatia va fi inchisa.");
                        return;

                    default:
                        Console.WriteLine("Optiune inexistenta.");
                        break;
                }

            } while (optiune.ToUpper() != "X");

            Console.ReadKey();
        }

        public static Produs CitireProdusDelasTastatura()
        {
            Console.WriteLine("Introduceti numele produsului:");
            string nume = Console.ReadLine();

            Console.WriteLine("Introduceti categoria (ex: Aperitiv, Fel principal, Desert, Bautura):");
            string categorie = Console.ReadLine();

            Console.WriteLine("Introduceti pretul (RON):");
            double.TryParse(Console.ReadLine(), out double pret);

            Produs produs = new Produs(0, nume, categorie, pret);

            Console.WriteLine("Introduceti numarul de ingrediente:");
            int.TryParse(Console.ReadLine(), out int nrIngrediente);

            string[] ingrediente = new string[nrIngrediente];
            for (int i = 0; i < nrIngrediente; i++)
            {
                Console.Write($"Ingredientul {i + 1}: ");
                ingrediente[i] = Console.ReadLine() ?? string.Empty;
            }
            produs.SetIngrediente(ingrediente);

            return produs;
        }

        public static void AfisareProdus(Produs? produs)
        {
            if (produs == null)
            {
                Console.WriteLine("Niciun produs initializat.");
            }
            else
            {
                Console.WriteLine(produs.Info());
            }
        }

        public static void AfisareProduse(List<Produs> produse)
        {
            if (produse.Count == 0)
            {
                Console.WriteLine("Meniul este gol.");
                return;
            }

            Console.WriteLine("Produsele din meniu sunt:");
            foreach (Produs produs in produse)
            {
                AfisareProdus(produs);
            }
        }

        public static void AfisareProduseFaraIngrediente(List<Produs> produse)
        {
            Console.WriteLine("Produse fara ingrediente specificate:");

            var produseSelectate = produse
                                    .Where(produs => produs.GetIngrediente().Length == 0);

            bool gasit = false;
            foreach (Produs produs in produseSelectate)
            {
                AfisareProdus(produs);
                gasit = true;
            }

            if (!gasit)
            {
                Console.WriteLine("Toate produsele au ingrediente specificate.");
            }
        }
    }
}