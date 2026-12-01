import type { ProductionStatus } from "../../../production/domain/entities/ProductionStatus";
import type { OliveVarieties } from "../../../shared/entities/OliveVarieties";
import type { HarvestDetails } from "../../domain/entities/HarvestDetails";
import type { HarvestDetailsResponse } from "../responses/HarvestDetailsResponse";

export function HarvestDetailsMapper(
  response: HarvestDetailsResponse,
): HarvestDetails {
  return {
    id: response.id,

    reference: response.reference,

    plotId: response.plotId,
    
    plotReference: response.plotReference,

    plotName: response.plotName,

    plannedDate: response.plannedDate,

    quantityKg: response.quantityKg,

    harvestedTrees: response.harvestedTrees,

    plannedTrees: response.plannedTrees,

    variety: response.varietyId as OliveVarieties,

    seasonId: response.seasonId,

    notes: response.notes,

    createdAt: response.createdAt,

    status: response.status as ProductionStatus,
    canBePressed: response.canBePressed ?? false,

    startTime: response.startTime,

    endTime: response.endTime,

    updatedAt: response.updatedAt,
    costs : response.costs,
    harvestType: response.harvestType,
    startWeather: response.startWeather ?? null,
  };
}
