using LibrarieModele;

namespace NivelStocareDate
{
    // definitia interfetei
    public interface IStocareData
    {
        void AddProdus(Produs p);
        List<Produs> GetProduse();
        Produs GetProdus(int idProdus);
        Produs GetProdus(string nume, string categorie);
        bool UpdateProdus(Produs p);
    }
}