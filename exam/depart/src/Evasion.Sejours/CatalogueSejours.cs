namespace Evasion.Sejours;

// Partie B : les séjours « prêts à vendre ». Chaque méthode décrit un séjour type en pilotant le
// constructeur qu'elle reçoit.
public static class CatalogueSejours
{
    public static Sejour WeekEndARome(ConstructeurSejour constructeur, DateOnly vendredi) =>
        constructeur
            .Vers("Rome")
            .Du(vendredi, vendredi.AddDays(2))
            .Pour(2)
            .AvecHotel("Albergo Roma", 120m)
            .AvecTransport(150m)
            .AvecAssurance()
            .Construire();
}
