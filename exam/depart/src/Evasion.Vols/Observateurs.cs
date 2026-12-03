namespace Evasion.Vols;

// Partie E : complétez les deux services prévenus des retards.

// Prévient le voyageur par SMS, via la messagerie reçue.
// Texte : « Vol AF1234 retardé de 45 min, nouveau départ à 10h15 »
public class NotificationVoyageur : IObservateurVol
{
    private readonly string _telephone;
    private readonly Messagerie _messagerie;

    public NotificationVoyageur(string telephone, Messagerie messagerie)
    {
        _telephone = telephone;
        _messagerie = messagerie;
    }

    public void SurRetard(RetardVol retard) =>
        _messagerie.Envoyer(_telephone,
            $"Vol {retard.Numero} retardé de {retard.Minutes} min, nouveau départ à {retard.HeureAffichee}");
}

// Ouvre un dossier d'indemnisation à partir de 3 heures (180 min) de retard.
// Dossier : « AF1234 : 200 min »
public class AssuranceRetard : IObservateurVol
{
    public List<string> Dossiers { get; } = [];

    private const int SeuilMinutes = 180;

    public void SurRetard(RetardVol retard)
    {
        if (retard.Minutes >= SeuilMinutes)
            Dossiers.Add($"{retard.Numero} : {retard.Minutes} min");
    }
}
