namespace AutoNova.Comportement.Suivi;

// Partie A.2 : les observateurs concrets

#pragma warning disable CS9113 // retirer ces lignes quand le paramètre est utilisé
public class AvisClient(IMessagerie messagerie) : IObservateurCommande
#pragma warning restore CS9113
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau) =>
        throw new NotImplementedException();
}

public class JournalDeSuivi : IObservateurCommande
{
    public List<string> Lignes { get; } = [];

    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau) =>
        throw new NotImplementedException();
}

#pragma warning disable CS9113
public class EnqueteSatisfaction(IMessagerie messagerie) : IObservateurCommande
#pragma warning restore CS9113
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau) =>
        throw new NotImplementedException();
}
