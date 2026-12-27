import { NgModule } from '@angular/core';
import { AccountModule } from '../account/account-module';
import { SharedModule } from '../shared/shared-module';
import { OwnerHomeComponent } from './owner-home/owner-home.component';
import { OwnerLayoutComponent } from './owner-layout/owner-layout.component';
import { OwnerRoutingModule } from './owner-routing-module';
import { BoatsComponent } from './fleet/boats/boats.component';
import { BoatFormDialogComponent } from './fleet/boats/boat-form-dialog/boat-form-dialog.component';
import { EquipmentComponent } from './fleet/equipment/equipment.component';
import { EquipmentFormDialogComponent } from './fleet/equipment/equipment-form-dialog/equipment-form-dialog.component';

@NgModule({
  declarations: [OwnerLayoutComponent, OwnerHomeComponent, BoatsComponent, BoatFormDialogComponent, EquipmentComponent, EquipmentFormDialogComponent],
  imports: [
    OwnerRoutingModule,
    SharedModule,
    // "Moj profil" (/owner/profile), ista stranica kao kod admina
    AccountModule
  ]
})
export class OwnerModule {}