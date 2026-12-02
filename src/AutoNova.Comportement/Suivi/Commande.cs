namespace AutoNova.Comportement.Suivi;

public enum Statut { EnPreparation, Expediee, Livree, Annulee }

/// <summary>L'observateur : ce qui veut être prévenu d'un changement de statut.</summary>
public interface IObservateurCommande
{
    void StatutModifie(Commande commande, Statut ancien, Statut nouveau);
}

public record StatutModifieArgs(Statut Ancien, Statut Nouveau);

// Partie A.1 : le sujet
public class Commande(string numero, string emailClient)
{
    public string Numero => numero;
    public string EmailClient => emailClient;
    public Statut Statut { get; private set; } = Statut.EnPreparation;

    // Partie A.3
#pragma warning disable CS0067 // retirer ces lignes quand l'événement est déclenché
    public event EventHandler<StatutModifieArgs>? StatutModifie;
#pragma warning restore CS0067

    public void Abonner(IObservateurCommande observateur) => throw new NotImplementedException();

    public void Desabonner(IObservateurCommande observateur) => throw new NotImplementedException();

    public void ChangerStatut(Statut nouveau) => throw new NotImplementedException();
}
