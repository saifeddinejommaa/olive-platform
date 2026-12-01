

using OlivePlatform.Application.Features.Analysis.Responses;
using OlivePlatform.Domain.Enums;

namespace OlivePlatform.Application.Features.Harvests.Responses
{
    public class HarvestDetailsResponse
    {
        public int Id { get; set; }

        public int SeasonId { get; set; }
        public string Reference { get; set; } = string.Empty;
        public int PlotId { get; set; }
        public string PlotReference { get; set; } = string.Empty;
        public string PlotName { get; set; } = string.Empty;

        public HarvestType HarvestType { get; set; }
        public DateTime PlannedDate { get; set; }
        public decimal QuantityKg { get; set; }
        public int PlannedTrees { get; set; }
        public required int VarietyId { get; set; }
        public int HarvestedTrees { get; set; }
        public string? Notes { get; set; }
        public ProductionStatus Status { get; set; }

        // Récolte terminée avec des lots restant à presser (analyse en attente comprise).
        public bool CanBePressed { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<HarvestCostSummaryResponse> Costs { get; set; } = new();

        // Météo au lancement (null tant que la récolte n'est pas lancée).
        public HarvestStartWeatherResponse? StartWeather { get; set; }
    }
}

