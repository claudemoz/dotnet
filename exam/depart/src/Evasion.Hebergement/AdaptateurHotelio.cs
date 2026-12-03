using System.Globalization;
using Evasion.Hebergement.Externe;

namespace Evasion.Hebergement;

public class AdaptateurHotelio : IFournisseurHebergement
{
    private readonly HotelioClient _client;

    public AdaptateurHotelio(HotelioClient client) => _client = client;

    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {
        HotelioHotel[] hotels;
        try
        {
            hotels = _client.Search(ville, arrivee.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), nuits);
        }
        catch (HotelioUnavailableException)
        {
            return [];
        }

        return hotels
            .Select(h => new Offre(h.Name, h.NightlyRateCents / 100m * nuits))
            .ToList();
    }
}
