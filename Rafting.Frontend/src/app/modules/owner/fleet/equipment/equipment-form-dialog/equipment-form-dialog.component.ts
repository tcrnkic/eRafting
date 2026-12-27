import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { map } from 'rxjs';
import { EquipmentApiService } from '../../../../../api-services/fleet/equipment-api.service';
import {
  CreateEquipmentCommand,
  EquipmentCategory,
  EquipmentCondition,
  ListEquipmentQueryDto
} from '../../../../../api-services/fleet/fleet-api.model';
import {
  EQUIPMENT_CATEGORY_OPTIONS,
  EQUIPMENT_CONDITION_OPTIONS
} from '../../../../../api-services/fleet/fleet-options';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { AppValidators } from '../../../../../core/forms/validators';
import { ToasterService } from '../../../../../core/services/toaster.service';

/** Mora biti isto kao EquipmentEntity.Constraints.SizeMaxLength u backendu. */
export const EQUIPMENT_SIZE_MAX_LENGTH = 20;

/** Ulaz dijaloga: bez stavke = dodavanje, sa stavkom = izmjena. */
export interface EquipmentFormDialogData {
  item?: ListEquipmentQueryDto;
}

interface EquipmentForm {
  category: FormControl<EquipmentCategory | null>;
  size: FormControl<string>;
  quantity: FormControl<number | null>;
  condition: FormControl<EquipmentCondition | null>;
}

/** Forma za dodavanje i izmjenu opreme. Zatvara se sa `true` kad je sačuvano. */
@Component({
  selector: 'app-equipment-form-dialog',
  standalone: false,
  templateUrl: './equipment-form-dialog.component.html',
  styleUrl: './equipment-form-dialog.component.scss' 
})
export class EquipmentFormDialogComponent {
  private api = inject(EquipmentApiService);
  private dialogRef = inject(MatDialogRef<EquipmentFormDialogComponent, boolean>);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private data = inject<EquipmentFormDialogData>(MAT_DIALOG_DATA);

  readonly item = this.data.item;
  readonly isEdit = !!this.item;

  readonly categoryOptions = EQUIPMENT_CATEGORY_OPTIONS;
  readonly conditionOptions = EQUIPMENT_CONDITION_OPTIONS;
  readonly sizeMaxLength = EQUIPMENT_SIZE_MAX_LENGTH;

  readonly form = new FormGroup<EquipmentForm>({
    category: new FormControl<EquipmentCategory | null>(
      this.item?.category ?? EquipmentCategory.LifeJacket,
      [Validators.required]
    ),
    // veličina je opcionalna: nema Validators.required
    size: new FormControl(this.item?.size ?? '', {
      nonNullable: true,
      validators: [Validators.maxLength(EQUIPMENT_SIZE_MAX_LENGTH)]
    }),
    quantity: new FormControl<number | null>(this.item?.quantity ?? null, [
      Validators.required,
      Validators.min(0), // pravilo issuea B4: količina nije negativna (nula je dozvoljena)
      AppValidators.integer
    ]),
    condition: new FormControl<EquipmentCondition | null>(
      this.item?.condition ?? EquipmentCondition.Good,
      [Validators.required]
    )
  });

  isSaving = false;
  formError: string | null = null;

  save(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const payload: CreateEquipmentCommand = {
      category: value.category!,
      size: value.size.trim() || null, // prazno polje se šalje kao null, ne kao ""
      quantity: Number(value.quantity),
      condition: value.condition!
    };

    this.isSaving = true;
    this.formError = null;

    const request$ = this.item
      ? this.api.update(this.item.id, payload)
      : this.api.create(payload).pipe(map(() => undefined));

    request$.subscribe({
      next: () => {
        this.toaster.success(
          this.translate.instant(this.isEdit ? 'FLEET.EQUIPMENT.UPDATED' : 'FLEET.EQUIPMENT.CREATED')
        );
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isSaving = false;
        this.formError = applyServerErrors(this.form, err);
      }
    });
  }

  cancel(): void {
    this.dialogRef.close(false);
  }
}