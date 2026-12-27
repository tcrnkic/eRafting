import {
  BoatCondition,
  BoatType,
  EquipmentCategory,
  EquipmentCondition
} from './fleet-api.model';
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

export const EQUIPMENT_CATEGORY_LABELS: Record<EquipmentCategory, string> = {
  [EquipmentCategory.Helmet]: 'FLEET.EQUIPMENT_CATEGORY.HELMET',
  [EquipmentCategory.LifeJacket]: 'FLEET.EQUIPMENT_CATEGORY.LIFE_JACKET',
  [EquipmentCategory.Paddle]: 'FLEET.EQUIPMENT_CATEGORY.PADDLE',
  [EquipmentCategory.Wetsuit]: 'FLEET.EQUIPMENT_CATEGORY.WETSUIT',
  [EquipmentCategory.Other]: 'FLEET.EQUIPMENT_CATEGORY.OTHER'
};

export const EQUIPMENT_CONDITION_LABELS: Record<EquipmentCondition, string> = {
  [EquipmentCondition.Good]: 'FLEET.EQUIPMENT_CONDITION.GOOD',
  [EquipmentCondition.Damaged]: 'FLEET.EQUIPMENT_CONDITION.DAMAGED',
  [EquipmentCondition.Retired]: 'FLEET.EQUIPMENT_CONDITION.RETIRED'
};

export const EQUIPMENT_CATEGORY_OPTIONS = toOptions(EQUIPMENT_CATEGORY_LABELS);
export const EQUIPMENT_CONDITION_OPTIONS = toOptions(EQUIPMENT_CONDITION_LABELS);