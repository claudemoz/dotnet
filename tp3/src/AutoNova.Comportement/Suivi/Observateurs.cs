namespace AutoNova.Comportement.Suivi;

// Partie A.2 : les observateurs concrets

public class AvisClient(IMessagerie messagerie) : IObservateurCommande
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        var etat = nouveau switch
        {
            Statut.Expediee => "expédiée",
            Statut.Livree => "livrée",
            Statut.Annulee => "annulée",
            _ => null, // retour en préparation : rien à envoyer
        };

        if (etat is not null)
            messagerie.Envoyer(commande.EmailClient, $"Votre commande {commande.Numero} est {etat}");
    }
}

public class JournalDeSuivi : IObservateurCommande
{
    public List<string> Lignes { get; } = [];

    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau) =>
        Lignes.Add($"{commande.Numero} : {ancien} -> {nouveau}");
}

public class EnqueteSatisfaction(IMessagerie messagerie) : IObservateurCommande
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        if (nouveau != Statut.Livree)
            return;

        messagerie.Envoyer(commande.EmailClient, $"Donnez votre avis sur la commande {commande.Numero}");
        commande.Desabonner(this); // une seule enquête par commande
    }
}
