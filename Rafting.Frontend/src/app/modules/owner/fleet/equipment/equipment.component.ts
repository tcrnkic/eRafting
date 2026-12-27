import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, filter, switchMap, tap } from 'rxjs';
import { EquipmentApiService } from '../../../../api-services/fleet/equipment-api.service';
import {
  EquipmentCategory,
  EquipmentCondition,
  ListEquipmentQueryDto,
  ListEquipmentRequest
} from '../../../../api-services/fleet/fleet-api.model';
import {
  EQUIPMENT_CATEGORY_LABELS,
  EQUIPMENT_CATEGORY_OPTIONS,
  EQUIPMENT_CONDITION_LABELS,
  EQUIPMENT_CONDITION_OPTIONS
} from '../../../../api-services/fleet/fleet-options';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import {
  EquipmentFormDialogComponent,
  EquipmentFormDialogData
} from './equipment-form-dialog/equipment-form-dialog.component';

/**
 * Oprema agencije (/owner/equipment): lista s filterima i paginacijom,
 * dodavanje, izmjena i brisanje uz potvrdu. Filteri se kombinuju (I).
 */
@Component({
  selector: 'app-equipment',
  standalone: false,
  templateUrl: './equipment.component.html',
  styleUrl: './equipment.component.scss'
})
export class EquipmentComponent
  extends BaseListPagedComponent<ListEquipmentQueryDto, ListEquipmentRequest>
  implements OnInit
{
  private api = inject(EquipmentApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['category', 'size', 'quantity', 'condition', 'actions'];

  readonly categoryOptions = EQUIPMENT_CATEGORY_OPTIONS;
  readonly conditionOptions = EQUIPMENT_CONDITION_OPTIONS;

  readonly filters = new FormGroup({
    category: new FormControl<EquipmentCategory | null>(null),
    condition: new FormControl<EquipmentCondition | null>(null),
    size: new FormControl<string>('', { nonNullable: true })
  });

  constructor() {
    super();
    this.request = new ListEquipmentRequest();
  }

  ngOnInit(): void {
    this.initList();

    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        this.request.category = value.category ?? null;
        this.request.condition = value.condition ?? null;
        this.request.size = value.size?.trim() || null;
        this.paging.page = 1;
        this.loadPagedData();
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  categoryLabel(category: EquipmentCategory): string {
    return EQUIPMENT_CATEGORY_LABELS[category];
  }

  conditionLabel(condition: EquipmentCondition): string {
    return EQUIPMENT_CONDITION_LABELS[condition];
  }

  isGood(condition: EquipmentCondition): boolean {
    return condition === EquipmentCondition.Good;
  }

  clearFilters(): void {
    this.filters.reset({ category: null, condition: null, size: '' });
  }

  get hasActiveFilters(): boolean {
    const v = this.filters.getRawValue();
    return v.category !== null || v.condition !== null || !!v.size;
  }

  /** Bez argumenta = nova stavka, sa stavkom = izmjena. */
  openForm(item?: ListEquipmentQueryDto): void {
    this.dialog
      .open<EquipmentFormDialogComponent, EquipmentFormDialogData, boolean>(
        EquipmentFormDialogComponent,
        { width: '560px', maxWidth: '95vw', disableClose: true, data: { item } }
      )
      .afterClosed()
      .pipe(filter((saved) => saved === true))
      .subscribe(() => this.loadPagedData());
  }

  onDelete(item: ListEquipmentQueryDto): void {
    const name = this.translate.instant(this.categoryLabel(item.category));
    this.dialogHelper
      .confirmIrreversible(
        'FLEET.EQUIPMENT.DELETE_TITLE',
        'FLEET.EQUIPMENT.DELETE_MESSAGE',
        'FLEET.EQUIPMENT.DELETE_CONFIRM',
        { name: item.size ? `${name} (${item.size})` : name }
      )
      .pipe(
        filter((confirmed) => confirmed),
        tap(() => this.startLoading()),
        switchMap(() => this.api.delete(item.id))
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('FLEET.EQUIPMENT.DELETED'));
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }
}