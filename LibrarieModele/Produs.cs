namespace LibrarieModele
{
    public class Produs
    {
        // constante
        private const char SEPARATOR_PRINCIPAL_FISIER = ';';
        private const char SEPARATOR_SECUNDAR_FISIER = ' ';
        private const bool SUCCES = true;
        

        private const int ID = 0;
        private const int NUME = 1;
        private const int CATEGORIE = 2;
        private const int PRET = 3;
        private const int INGREDIENTE = 4;

        // data membră privată
        private string[] ingrediente;

        // proprietăți auto-implemented
        public int IdProdus { get; set; }
        public string Nume { get; set; }
        public string Categorie { get; set; }
        public double Pret { get; set; }

        public void SetIngrediente(string[] _ingrediente)
        {
            ingrediente = new string[_ingrediente.Length];
            _ingrediente.CopyTo(ingrediente, 0);
        }

        public string[] GetIngrediente()
        {
            // returnează o copie pentru a proteja datele interne
            return (string[])ingrediente.Clone();
        }

        // constructor implicit
        public Produs()
        {
            Nume = string.Empty;
            Categorie = string.Empty;
            Pret = 0;
            ingrediente = new string[0];
        }

        // constructor cu parametri
        public Produs(int idProdus, string nume, string categorie, double pret)
        {
            IdProdus = idProdus;
            Nume = nume;
            Categorie = categorie;
            Pret = pret;
            ingrediente = new string[0];
        }

        // constructor cu un singur parametru de tip string care reprezinta o linie dintr-un fisier text
        public Produs(string linieFisier)
        {
            string[] dateFisier = linieFisier.Split(SEPARATOR_PRINCIPAL_FISIER);

            this.IdProdus = Convert.ToInt32(dateFisier[ID]);
            this.Nume = dateFisier[NUME];
            this.Categorie = dateFisier[CATEGORIE];
            this.Pret = Convert.ToDouble(dateFisier[PRET]);
            ExtrageIngrediente(dateFisier[INGREDIENTE], SEPARATOR_SECUNDAR_FISIER);
        }

        public string Info()
        {
            string sIngrediente = string.Empty;
            if (ingrediente != null && ingrediente.Length > 0)
            {
                sIngrediente = string.Join(", ", ingrediente);
            }

            string info = $"Id:{IdProdus} Nume:{Nume ?? "NECUNOSCUT"} Categorie:{Categorie ?? "NECUNOSCUTA"} Pret:{Pret:F2} RON Ingrediente: [{sIngrediente}]";
            return info;
        }

        public string ConversieLaSirPentruFisier()
        {
            string sIngrediente = string.Empty;
            if (ingrediente != null && ingrediente.Length > 0)
            {
                sIngrediente = string.Join(SEPARATOR_SECUNDAR_FISIER.ToString(), ingrediente);
            }

            string obiectProdusUPentruFisier = string.Format("{1}{0}{2}{0}{3}{0}{4}{0}{5}",
                SEPARATOR_PRINCIPAL_FISIER,
                IdProdus.ToString(),
                (Nume ?? "NECUNOSCUT"),
                (Categorie ?? "NECUNOSCUTA"),
                Pret.ToString("F2"),
                sIngrediente);

            return obiectProdusUPentruFisier;
        }

        public void ExtrageIngrediente(string sirIngrediente, char delimitator = ' ')
        {
            List<string> listaIngrediente = new List<string>();

            foreach (var element in sirIngrediente.Split(delimitator))
            {
                string ing = element.Trim();
                if (!string.IsNullOrEmpty(ing))
                {
                    listaIngrediente.Add(ing);
                }
            }

            ingrediente = listaIngrediente.ToArray();
        }
        
    }
}