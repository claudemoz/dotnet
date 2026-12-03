namespace Evasion.Vols;

// Partie E : complétez le vol. Il prévient ses abonnés d'un retard sans savoir qui ils sont :
// il ne connaît que IObservateurVol.
public class Vol
{
    private readonly List<IObservateurVol> _abonnes = [];

    public Vol(string numero, TimeOnly heurePrevue)
    {
        Numero = numero;
        HeurePrevue = heurePrevue;
    }

    public string Numero { get; }
    public TimeOnly HeurePrevue { get; }

    // S'abonner deux fois ne donne qu'une notification.
    public void Abonner(IObservateurVol observateur)
    {
        if (!_abonnes.Contains(observateur))
            _abonnes.Add(observateur);
    }

    public void Desabonner(IObservateurVol observateur) => _abonnes.Remove(observateur);

    // Prévient chaque abonné avec un RetardVol (numéro, minutes, nouvelle heure = heure prévue + minutes).
    // Aucune notification si minutes vaut 0 ou moins.
    public void AnnoncerRetard(int minutes)
    {
        if (minutes <= 0)
            return;

        var retard = new RetardVol(Numero, minutes, HeurePrevue.AddMinutes(minutes));
        // Copie de la liste : un abonné peut se désabonner pendant la notification.
        foreach (var abonne in _abonnes.ToList())
            abonne.SurRetard(retard);
    }
}
