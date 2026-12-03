namespace Evasion.Formules;

// Decorator 
public abstract class Option : IFormule
{
    protected readonly IFormule Formule;

    protected Option(IFormule formule) => Formule = formule;

    public virtual string Description => Formule.Description;
    public int Nuits => Formule.Nuits;
    public int Voyageurs => Formule.Voyageurs;
    public virtual decimal Prix() => Formule.Prix();
}

// + 4 % du prix de la formule enveloppée, arrondi au centime
public class Assurance : Option
{
    public Assurance(IFormule formule) : base(formule) { }

    public override string Description => Formule.Description + " + assurance";
    public override decimal Prix() => Math.Round(Formule.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

// + 40 € par voyageur
public class Transfert : Option
{
    public Transfert(IFormule formule) : base(formule) { }

    public override string Description => Formule.Description + " + transfert aéroport";
    public override decimal Prix() => Formule.Prix() + 40m * Voyageurs;
}

// + 22 € par nuit et par voyageur
public class DemiPension : Option
{
    public DemiPension(IFormule formule) : base(formule) { }

    public override string Description => Formule.Description + " + demi-pension";
    public override decimal Prix() => Formule.Prix() + 22m * Nuits * Voyageurs;
}
