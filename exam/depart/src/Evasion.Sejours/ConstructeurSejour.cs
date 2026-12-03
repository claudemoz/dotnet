namespace Evasion.Sejours;

// Partie B : complétez ce constructeur de séjours.
// Chaque étape mémorise sa valeur et renvoie le constructeur lui-même, pour enchaîner les appels :
//     new ConstructeurSejour().Vers("Porto").Du(depart, retour).Pour(2).AvecAssurance().Construire()
// Construire vérifie les règles de l'énoncé, puis crée le Sejour.
public class ConstructeurSejour
{
    private string? _destination;
    private DateOnly? _depart;
    private DateOnly? _retour;
    private int _voyageurs = 1;
    private string? _hotel;
    private decimal _prixNuit;
    private decimal _prixTransportParVoyageur;
    private bool _assurance;

    public ConstructeurSejour Vers(string destination)
    {
        _destination = destination;
        return this;
    }

    public ConstructeurSejour Du(DateOnly depart, DateOnly retour)
    {
        _depart = depart;
        _retour = retour;
        return this;
    }

    public ConstructeurSejour Pour(int voyageurs)
    {
        _voyageurs = voyageurs;
        return this;
    }

    public ConstructeurSejour AvecHotel(string nom, decimal prixNuit)
    {
        _hotel = nom;
        _prixNuit = prixNuit;
        return this;
    }

    public ConstructeurSejour AvecTransport(decimal prixParVoyageur)
    {
        _prixTransportParVoyageur = prixParVoyageur;
        return this;
    }

    public ConstructeurSejour AvecAssurance()
    {
        _assurance = true;
        return this;
    }

    public Sejour Construire()
    {
        if (string.IsNullOrWhiteSpace(_destination))
            throw new InvalidOperationException("La destination est obligatoire.");
        if (_depart is null || _retour is null)
            throw new InvalidOperationException("Les dates de départ et de retour sont obligatoires.");
        if (_retour.Value <= _depart.Value)
            throw new InvalidOperationException("La date de retour doit être postérieure à la date de départ.");

        return new Sejour(_destination, _depart.Value, _retour.Value, _voyageurs,
            _hotel, _prixNuit, _prixTransportParVoyageur, _assurance);
    }
}
