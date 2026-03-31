using LibrarieModele;

namespace NivelStocareDate
{
    public class AdministrareProduseFisierText : IStocareData
    {
        private const int ID_PRIMUL_PRODUS = 1;
        private const int INCREMENT = 1;
        private string numeFisier;

        public AdministrareProduseFisierText(string numeFisier)
        {
            this.numeFisier = numeFisier;
            // se încearcă deschiderea fișierului în modul OpenOrCreate
            // astfel încât să fie creat dacă nu există
            Stream streamFisierText = File.Open(numeFisier, FileMode.OpenOrCreate);
            streamFisierText.Close();
        }

        public void AddProdus(Produs produs)
        {
            produs.IdProdus = GetNextIdProdus();

            // al doilea parametru setat la 'true' indică modul 'append'
            using (StreamWriter streamWriterFisierText = new StreamWriter(numeFisier, true))
            {
                streamWriterFisierText.WriteLine(produs.ConversieLaSirPentruFisier());
            }
        }

        public List<Produs> GetProduse()
        {
            List<Produs> produse = new List<Produs>();

            using (StreamReader streamReader = new StreamReader(numeFisier))
            {
                string linieFisier;

                while ((linieFisier = streamReader.ReadLine()) != null)
                {
                    produse.Add(new Produs(linieFisier));
                }
            }

            return produse;
        }

        public Produs GetProdus(string nume, string categorie)
        {
            using (StreamReader streamReader = new StreamReader(numeFisier))
            {
                string linieFisier;

                while ((linieFisier = streamReader.ReadLine()) != null)
                {
                    Produs produs = new Produs(linieFisier);
                    if (produs.Nume.Equals(nume) && produs.Categorie.Equals(categorie))
                        return produs;
                }
            }

            return null;
        }

        public Produs GetProdus(int idProdus)
        {
            using (StreamReader streamReader = new StreamReader(numeFisier))
            {
                string linieFisier;

                while ((linieFisier = streamReader.ReadLine()) != null)
                {
                    Produs produs = new Produs(linieFisier);
                    if (produs.IdProdus == idProdus)
                        return produs;
                }
            }

            return null;
        }

        public bool UpdateProdus(Produs produsActualizat)
        {
            List<Produs> produse = GetProduse();
            bool actualizareCuSucces = false;

            // al doilea parametru setat la 'false' indică modul 'overwrite'
            using (StreamWriter streamWriterFisierText = new StreamWriter(numeFisier, false))
            {
                foreach (Produs produs in produse)
                {
                    Produs produsPentruScrisInFisier = produs;
                    if (produs.IdProdus == produsActualizat.IdProdus)
                    {
                        produsPentruScrisInFisier = produsActualizat;
                    }
                    streamWriterFisierText.WriteLine(produsPentruScrisInFisier.ConversieLaSirPentruFisier());
                }
                actualizareCuSucces = true;
            }

            return actualizareCuSucces;
        }

        private int GetNextIdProdus()
        {
            List<Produs> produse = GetProduse();

            if (produse.Count == 0)
            {
                return ID_PRIMUL_PRODUS;
            }

            return produse.Last().IdProdus + INCREMENT;
        }
    }
}