namespace AutoNova.Comportement.Configurateur;

/// <summary>La commande (fournie).</summary>
public interface ICommande
{
    string Libelle { get; }
    void Executer();
    void Annuler();
}

// Partie B.1 : les commandes concrètes

#pragma warning disable CS9113 // retirer ces lignes quand les paramètres sont utilisés
public class AjouterOption(Configuration config, string option) : ICommande
{
    public string Libelle => throw new NotImplementedException();
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}

public class RetirerOption(Configuration config, string option) : ICommande
{
    public string Libelle => throw new NotImplementedException();
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}

public class ChangerCouleur(Configuration config, string couleur) : ICommande
{
    public string Libelle => throw new NotImplementedException();
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}

// Partie B.3 : la macro-commande
public class MacroCommande(string libelle, params ICommande[] commandes) : ICommande
{
    public string Libelle => throw new NotImplementedException();
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}

// Bonus
public class Reinitialiser(Configuration config) : ICommande
{
    public string Libelle => "Réinitialiser";
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}
#pragma warning restore CS9113
