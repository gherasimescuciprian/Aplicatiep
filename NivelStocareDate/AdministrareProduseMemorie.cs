using LibrarieModele;

namespace NivelStocareDate
{
    public class AdministrareProduseMemorie : IStocareData
    {
        private List<Produs> produse;

        public AdministrareProduseMemorie()
        {
            produse = new List<Produs>();
        }

        public void AddProdus(Produs produs)
        {
            produs.IdProdus = GetNextIdProdus();
            produse.Add(produs);
        }

        public List<Produs> GetProduse()
        {
            return produse;
        }

        public Produs? GetProdus(int idProdus)
        {
            foreach (Produs produs in produse)
            {
                if (produs.IdProdus == idProdus)
                {
                    return produs;
                }
            }

            return null;
        }

        public Produs? GetProdus(string nume, string categorie)
        {
            return produse?.FirstOrDefault(produs =>
                produs.Nume.Equals(nume, StringComparison.OrdinalIgnoreCase) &&
                produs.Categorie.Equals(categorie, StringComparison.OrdinalIgnoreCase)
            );
        }

        public bool UpdateProdus(Produs p)
        {
            throw new Exception("Optiunea UpdateProdus nu este implementata");
        }

        public int GetNextIdProdus()
        {
            if (produse.Count == 0)
            {
                return 1;
            }

            return produse.Last().IdProdus + 1;
        }
    }
}