namespace AutoNova.Comportement.Controles;

public record DemandeCommande(
    string Modele, int Quantite, decimal PrixTtc, decimal Acompte, int RemisePourcentage);

public record Verdict(bool Acceptee, string Motif)
{
    public static Verdict Accepte() => new(true, "Commande acceptée");
    public static Verdict Refus(string motif) => new(false, motif);
}

// Partie C.1 : le maillon
public abstract class Controle
{
    private Controle? _suivant;

    /// <summary>Accroche le maillon suivant et le renvoie, pour enchaîner.</summary>
    public Controle Puis(Controle suivant)
    {
        _suivant = suivant;
        return suivant;
    }

    public Verdict Verifier(DemandeCommande demande)
    {
        var motif = MotifDeRefus(demande);
        if (motif is not null)
            return Verdict.Refus(motif);              // premier refus : la chaîne s'arrête

        return _suivant?.Verifier(demande)            // sinon, on passe au maillon suivant
            ?? Verdict.Accepte();                     // fin de chaîne : tout le monde a laissé passer
    }

    /// <summary>Le motif de refus, ou null si ce contrôle laisse passer la demande.</summary>
    protected abstract string? MotifDeRefus(DemandeCommande demande);
}

// Partie C.2 : les contrôles concrets

public class ControleStock(IReadOnlyDictionary<string, int> stock) : Controle
{
    protected override string? MotifDeRefus(DemandeCommande d)
    {
        var disponibles = stock.GetValueOrDefault(d.Modele, 0);
        return d.Quantite > disponibles
            ? $"Stock insuffisant pour {d.Modele} ({disponibles} disponibles)"
            : null;
    }
}

public class ControleAcompte : Controle
{
    protected override string? MotifDeRefus(DemandeCommande d) =>
        d.Acompte < d.PrixTtc * 0.10m
            ? "Acompte insuffisant : 10 % minimum"
            : null;
}

public class ControleRemise : Controle
{
    protected override string? MotifDeRefus(DemandeCommande d) =>
        d.RemisePourcentage switch
        {
            > 20 => $"Remise de {d.RemisePourcentage} % refusée",
            > 10 when d.Quantite < 5 =>
                $"Remise de {d.RemisePourcentage} % réservée aux flottes de 5 véhicules",
            _ => null,
        };
}

// Partie C.3 : la chaîne standard
public static class ChaineDeControles
{
    public static Controle Standard(IReadOnlyDictionary<string, int> stock)
    {
        var premier = new ControleStock(stock);
        premier.Puis(new ControleAcompte()).Puis(new ControleRemise());
        return premier;
    }
}
