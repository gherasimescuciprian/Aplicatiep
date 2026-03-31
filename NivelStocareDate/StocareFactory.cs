namespace NivelStocareDate
{
    public class StocareFactory
    {
        // Schimbă tipul de stocare doar aici, restul aplicației rămâne neschimbat
        public static IStocareData GetAdministratorStocare()
        {
            // Decomentați linia dorită:

            // Stocare în fișier text:
            return new AdministrareProduseFisierText("produse.txt");

            // Stocare în memorie (date se pierd la închidere):
            // return new AdministrareProduseMemorie();
        }
    }
}