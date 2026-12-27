import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BoatsApiService } from '../../../../../api-services/fleet/boats-api.service';
import {
  BoatCondition,
  BoatType,
  CreateBoatCommand,
  ListBoatsQueryDto
} from '../../../../../api-services/fleet/fleet-api.model';
import {
  BOAT_CONDITION_OPTIONS,
  BOAT_TYPE_OPTIONS
} from '../../../../../api-services/fleet/fleet-options';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { AppValidators } from '../../../../../core/forms/validators';
import { ToasterService } from '../../../../../core/services/toaster.service';
import {map} from 'rxjs';
/** Ograničenja moraju biti ista kao u backendu (BoatEntity.Constraints). */
export const BOAT_NAME_MAX_LENGTH = 60;
export const BOAT_MIN_CAPACITY = 1;
export const BOAT_MAX_CAPACITY = 8;

/** Ulaz dijaloga: bez čamca = dodavanje, sa čamcem = izmjena. */
export interface BoatFormDialogData {
  boat?: ListBoatsQueryDto;
}

interface BoatForm {
  name: FormControl<string>;
  type: FormControl<BoatType | null>;
  capacity: FormControl<number | null>;
  condition: FormControl<BoatCondition | null>;
}

/**
 * Forma za dodavanje i izmjenu čamca. Zatvara se sa `true` kad je čamac sačuvan,
 * da lista zna da treba ponovo učitati podatke.
 */
@Component({
  selector: 'app-boat-form-dialog',
  standalone: false,
  templateUrl: './boat-form-dialog.component.html', 
  styleUrl: './boat-form-dialog.component.scss'
})
export class BoatFormDialogComponent {
  private api = inject(BoatsApiService);
  private dialogRef = inject(MatDialogRef<BoatFormDialogComponent, boolean>);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private data = inject<BoatFormDialogData>(MAT_DIALOG_DATA);

  readonly boat = this.data.boat;
  readonly isEdit = !!this.boat;

  readonly typeOptions = BOAT_TYPE_OPTIONS;
  readonly conditionOptions = BOAT_CONDITION_OPTIONS;
  readonly nameMaxLength = BOAT_NAME_MAX_LENGTH;
  readonly minCapacity = BOAT_MIN_CAPACITY;
  readonly maxCapacity = BOAT_MAX_CAPACITY;

  readonly form = new FormGroup<BoatForm>({
    name: new FormControl(this.boat?.name ?? '', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(BOAT_NAME_MAX_LENGTH)]
    }),
    type: new FormControl<BoatType | null>(this.boat?.type ?? BoatType.Raft, [Validators.required]),
    capacity: new FormControl<number | null>(this.boat?.capacity ?? null, [
      Validators.required,
      Validators.min(BOAT_MIN_CAPACITY),
      Validators.max(BOAT_MAX_CAPACITY),
      AppValidators.integer
    ]),
    condition: new FormControl<BoatCondition | null>(
      this.boat?.condition ?? BoatCondition.Operational,
      [Validators.required]
    )
  });

  isSaving = false;
  formError: string | null = null;

  save(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched(); // pokaže greške u svim praznim poljima odjednom
      return;
    }

    const value = this.form.getRawValue();
    const payload: CreateBoatCommand = {
      name: value.name.trim(),
      type: value.type!,
      capacity: Number(value.capacity),
      condition: value.condition!
    };

    this.isSaving = true;
    this.formError = null;

       const request$ = this.boat
      ? this.api.update(this.boat.id, payload)
      : this.api.create(payload).pipe(map(() => undefined));

    request$.subscribe({
      next: () => {
        this.toaster.success(
          this.translate.instant(this.isEdit ? 'FLEET.BOATS.UPDATED' : 'FLEET.BOATS.CREATED')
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