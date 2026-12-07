// GestionEcolage.Api/Entities/NiveauExtensions.cs
namespace GestionEcolage.Api.Entities;

public static class NiveauExtensions
{
    // Retourne le libellé d'affichage français correspondant au niveau scolaire
    public static string GetLibelle(this Niveau niveau) => niveau switch
    {
        Niveau.Sixieme => "6e",
        Niveau.Cinquieme => "5e",
        Niveau.Quatrieme => "4e",
        Niveau.Troisieme => "3e",
        Niveau.Premiere => "Première",
        _ => niveau.ToString()
    };
        // Détermine automatiquement le cycle tarifaire correspondant à un niveau scolaire
    public static CycleScolaire GetCycle(this Niveau niveau) => niveau switch
    {
        <= Niveau.CM2 => CycleScolaire.PrescolairePrimaire,
        <= Niveau.Troisieme => CycleScolaire.College,
        _ => CycleScolaire.Lycee
    };

    public static string GetLibelle(this CycleScolaire cycle) => cycle switch
    {
        CycleScolaire.PrescolairePrimaire => "Préscolaire & Primaire (TPS - CM2)",
        CycleScolaire.College => "Collège (6e - 3e)",
        CycleScolaire.Lycee => "Lycée (Seconde - Terminale)",
        _ => cycle.ToString()
    };

}
