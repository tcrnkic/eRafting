import { BoatCondition, BoatType } from './fleet-api.model';

/** Ključevi prevoda po vrijednosti enuma; koriste se i za dropdown i za prikaz u tabeli. */
export const BOAT_TYPE_LABELS: Record<BoatType, string> = {
  [BoatType.Raft]: 'FLEET.BOAT_TYPE.RAFT',
  [BoatType.Catamaran]: 'FLEET.BOAT_TYPE.CATAMARAN',
  [BoatType.Kayak]: 'FLEET.BOAT_TYPE.KAYAK'
};

export const BOAT_CONDITION_LABELS: Record<BoatCondition, string> = {
  [BoatCondition.Operational]: 'FLEET.BOAT_CONDITION.OPERATIONAL',
  [BoatCondition.InService]: 'FLEET.BOAT_CONDITION.IN_SERVICE',
  [BoatCondition.Retired]: 'FLEET.BOAT_CONDITION.RETIRED'
};

/** Pretvara Record u listu opcija za mat-select. */
export function toOptions<T extends number>(labels: Record<T, string>): { value: T; labelKey: string }[] {
  return (Object.keys(labels) as unknown as T[]).map((key) => ({
    value: Number(key) as T,
    labelKey: labels[key]
  }));
}

export const BOAT_TYPE_OPTIONS = toOptions(BOAT_TYPE_LABELS);
export const BOAT_CONDITION_OPTIONS = toOptions(BOAT_CONDITION_LABELS);