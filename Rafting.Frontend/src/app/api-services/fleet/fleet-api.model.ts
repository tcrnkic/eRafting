import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// Brojevi moraju biti isti kao u C# enumima (backend šalje enume kao brojeve).
export enum BoatType {
  Raft = 1,
  Catamaran = 2,
  Kayak = 3
}

export enum BoatCondition {
  Operational = 1,
  InService = 2,
  Retired = 3
}

// === QUERIES ===

/** Query parametri za GET /Boats. Filteri su opcionalni; null/undefined se ne šalju. */
export class ListBoatsRequest extends BasePagedQuery {
  search?: string | null;
  type?: BoatType | null;
  condition?: BoatCondition | null;
}

/** Corresponds to: ListBoatsQueryDto.cs */
export interface ListBoatsQueryDto {
  id: number;
  name: string;
  type: BoatType;
  capacity: number;
  condition: BoatCondition;
  /** true samo kad je čamac ispravan (u servisu ili ispisan se ne može dodijeliti) */
  canBeAssigned: boolean;
}

export type ListBoatsResponse = PageResult<ListBoatsQueryDto>;

/** Corresponds to: GetBoatQueryDto.cs */
export interface GetBoatQueryDto {
  id: number;
  name: string;
  type: BoatType;
  capacity: number;
  condition: BoatCondition;
}

// === COMMANDS ===

/** Corresponds to: CreateBoatCommand.cs. Agencija se ne šalje, backend je uzima iz tokena. */
export interface CreateBoatCommand {
  name: string;
  type: BoatType;
  capacity: number;
  condition: BoatCondition;
}

/** PUT /Boats/{id}: isto tijelo kao kod kreiranja, id ide u adresu. */
export type UpdateBoatCommand = CreateBoatCommand;

// ===================== OPREMA =====================

export enum EquipmentCategory {
  Helmet = 1,
  LifeJacket = 2,
  Paddle = 3,
  Wetsuit = 4,
  Other = 5
}

export enum EquipmentCondition {
  Good = 1,
  Damaged = 2,
  Retired = 3
}

/** Query parametri za GET /Equipment. Filteri su opcionalni i kombinuju se. */
export class ListEquipmentRequest extends BasePagedQuery {
  category?: EquipmentCategory | null;
  condition?: EquipmentCondition | null;
  /** dio veličine, npr. "M" */
  size?: string | null;
}

/** Corresponds to: ListEquipmentQueryDto.cs */
export interface ListEquipmentQueryDto {
  id: number;
  category: EquipmentCategory;
  size: string | null;
  quantity: number;
  condition: EquipmentCondition;
}

export type ListEquipmentResponse = PageResult<ListEquipmentQueryDto>;

/** Corresponds to: CreateEquipmentCommand.cs */
export interface CreateEquipmentCommand {
  category: EquipmentCategory;
  /** null = oprema bez veličine */
  size: string | null;
  /** cijeli broj >= 0 */
  quantity: number;
  condition: EquipmentCondition;
}

/** PUT /Equipment/{id}: isto tijelo, id ide u adresu. */
export type UpdateEquipmentCommand = CreateEquipmentCommand;