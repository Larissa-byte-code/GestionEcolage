// GestionEcolage.Api/Services/IEtatPdfService.cs
using GestionEcolage.Api.DTOs;

namespace GestionEcolage.Api.Services;

public interface IEtatPdfService
{
    Task<(byte[] ContenuPdf, string NomFichier)> GenererRecuPdfAsync(int paiementId, CancellationToken cancellationToken = default);
    Task<(byte[] ContenuPdf, string NomFichier)> GenererListeClassePdfAsync(int classeId, CancellationToken cancellationToken = default);
    Task<EtatImpayesResponse> GetEtatImpayesAsync(int? classeId, int? mois, int? annee, CancellationToken cancellationToken = default);
    Task<(byte[] ContenuPdf, string NomFichier)> GenererEtatImpayesPdfAsync(int? classeId, int? mois, int? annee, CancellationToken cancellationToken = default);
    Task<JournalEncaissementsResponse> GetJournalEncaissementsAsync(DateOnly? dateDebut, DateOnly? dateFin, int? classeId, CancellationToken cancellationToken = default);
    Task<(byte[] ContenuPdf, string NomFichier)> GenererJournalEncaissementsPdfAsync(DateOnly? dateDebut, DateOnly? dateFin, int? classeId, CancellationToken cancellationToken = default);
}
