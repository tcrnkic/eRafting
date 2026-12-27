import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, filter, switchMap, tap } from 'rxjs';
import { BoatsApiService } from '../../../../api-services/fleet/boats-api.service';
import {
  BoatCondition,
  BoatType,
  ListBoatsQueryDto,
  ListBoatsRequest
} from '../../../../api-services/fleet/fleet-api.model';
import {
  BOAT_CONDITION_LABELS,
  BOAT_CONDITION_OPTIONS,
  BOAT_TYPE_LABELS,
  BOAT_TYPE_OPTIONS
} from '../../../../api-services/fleet/fleet-options';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { MatDialog } from '@angular/material/dialog';
import { BoatFormDialogComponent, BoatFormDialogData } from './boat-form-dialog/boat-form-dialog.component';
/**
 * Čamci agencije (/owner/boats): lista s filterima i paginacijom, brisanje uz potvrdu.
 * Filteri su opcionalni i kombinuju se (I), isto kao u backend handleru.
 */
@Component({
  selector: 'app-boats',
  standalone: false,
  templateUrl: './boats.component.html',
  styleUrl: './boats.component.scss'
})
export class BoatsComponent
  extends BaseListPagedComponent<ListBoatsQueryDto, ListBoatsRequest>
  implements OnInit
{
  private api = inject(BoatsApiService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);
  private dialog = inject(MatDialog);

  readonly displayedColumns = ['name', 'type', 'capacity', 'condition', 'actions'];

  readonly typeOptions = BOAT_TYPE_OPTIONS;
  readonly conditionOptions = BOAT_CONDITION_OPTIONS;


  readonly filters = new FormGroup({
    search: new FormControl<string>('', { nonNullable: true }),
    type: new FormControl<BoatType | null>(null),
    condition: new FormControl<BoatCondition | null>(null)
  });

  constructor() {
    super();
    this.request = new ListBoatsRequest();
  }

  ngOnInit(): void {
    this.initList();

    // debounceTime: čekamo 300 ms poslije zadnjeg tipkanja, da ne šaljemo zahtjev na svako slovo
    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        this.request.search = value.search?.trim() || null;
        this.request.type = value.type ?? null;
        this.request.condition = value.condition ?? null;
        this.paging.page = 1; // novi filter uvijek počinje od prve stranice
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

  clearFilters(): void {
    this.filters.reset({ search: '', type: null, condition: null });
  }

  get hasActiveFilters(): boolean {
    const v = this.filters.getRawValue();
    return !!v.search || v.type !== null || v.condition !== null;
  }
  typeLabel(type: BoatType): string {
    return BOAT_TYPE_LABELS[type];
  }

  conditionLabel(condition: BoatCondition): string {
    return BOAT_CONDITION_LABELS[condition];
  }
    /** Bez argumenta = novi čamac, sa čamcem = izmjena. */
  openForm(boat?: ListBoatsQueryDto): void {
    this.dialog
      .open<BoatFormDialogComponent, BoatFormDialogData, boolean>(BoatFormDialogComponent, {
        width: '560px',
        maxWidth: '95vw',
        disableClose: true, // da se unos ne izgubi slučajnim klikom pored
        data: { boat }
      })
      .afterClosed()
      .pipe(filter((saved) => saved === true))
      .subscribe(() => this.loadPagedData());
  }
  onDelete(boat: ListBoatsQueryDto): void {
    this.dialogHelper
      .confirmIrreversible(
        'FLEET.BOATS.DELETE_TITLE',
        'FLEET.BOATS.DELETE_MESSAGE',
        'FLEET.BOATS.DELETE_CONFIRM',
        { name: boat.name }
      )
      .pipe(
        filter((confirmed) => confirmed),
        tap(() => this.startLoading()),
        switchMap(() => this.api.delete(boat.id))
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('FLEET.BOATS.DELETED'));
          this.loadPagedData();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }
}