// GestionEcolage.Api/Entities/EleveParent.cs
namespace GestionEcolage.Api.Entities;

public class EleveParent
{
    public int EleveId { get; set; }
    public int ParentId { get; set; }
    public LienParente Lien { get; set; }
    public bool EstContactPrincipal { get; set; }

    public Eleve Eleve { get; set; } = null!;
    public Parent Parent { get; set; } = null!;
}
