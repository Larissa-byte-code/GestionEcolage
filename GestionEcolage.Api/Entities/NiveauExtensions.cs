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
}
