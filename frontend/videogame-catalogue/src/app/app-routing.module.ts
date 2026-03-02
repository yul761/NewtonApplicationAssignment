import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { GameEditComponent } from './features/game-edit/game-edit.component';
import { GameListComponent } from './features/game-list/game-list.component';

const routes: Routes = [
  { path: '', component: GameListComponent },
  { path: 'new', component: GameEditComponent },
  { path: 'edit/:id', component: GameEditComponent },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
