namespace AutoNova.Comportement.Configurateur;

/// <summary>La commande (fournie).</summary>
public interface ICommande
{
    string Libelle { get; }
    void Executer();
    void Annuler();
}

// Partie B.1 : les commandes concrètes

public class AjouterOption(Configuration config, string option) : ICommande
{
    public string Libelle => $"Ajouter {option}";

    public void Executer()
    {
        if (config.Contient(option))
            throw new InvalidOperationException($"L'option {option} est déjà présente.");
        config.Ajouter(option);
    }

    public void Annuler() => config.Retirer(option);
}

public class RetirerOption(Configuration config, string option) : ICommande
{
    private int _position = -1;

    public string Libelle => $"Retirer {option}";

    public void Executer()
    {
        _position = config.PositionDe(option);
        if (_position < 0)
            throw new InvalidOperationException($"L'option {option} est absente.");
        config.Retirer(option);
    }

    public void Annuler() => config.Inserer(_position, option);
}

public class ChangerCouleur(Configuration config, string couleur) : ICommande
{
    private string _ancienneCouleur = config.Couleur;

    public string Libelle => $"Couleur {couleur}";

    public void Executer()
    {
        _ancienneCouleur = config.Couleur;
        config.Couleur = couleur;
    }

    public void Annuler() => config.Couleur = _ancienneCouleur;
}

// Partie B.3 : la macro-commande
public class MacroCommande(string libelle, params ICommande[] commandes) : ICommande
{
    public string Libelle => libelle;

    public void Executer()
    {
        var faites = new Stack<ICommande>();
        try
        {
            foreach (var commande in commandes)
            {
                commande.Executer();
                faites.Push(commande);
            }
        }
        catch
        {
            // Tout ou rien : on défait ce qui a déjà été fait, du plus récent au plus ancien.
            while (faites.Count > 0)
                faites.Pop().Annuler();
            throw;
        }
    }

    public void Annuler()
    {
        for (var i = commandes.Length - 1; i >= 0; i--)
            commandes[i].Annuler();
    }
}

#pragma warning disable CS9113 // retirer ces lignes quand le paramètre est utilisé (bonus)
// Bonus
public class Reinitialiser(Configuration config) : ICommande
{
    public string Libelle => "Réinitialiser";
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}
#pragma warning restore CS9113
