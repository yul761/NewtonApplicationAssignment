import { ChangeDetectorRef, Component, NgZone, OnInit } from '@angular/core';
import { VideoGame, VideoGameListParams } from '../../core/models/video-game.model';
import { VideoGameService } from '../../core/services/video-game.service';

@Component({
  selector: 'app-game-list',
  standalone: false,
  templateUrl: './game-list.component.html',
  styleUrls: ['./game-list.component.css']
})
export class GameListComponent implements OnInit {
  games: VideoGame[] = [];
  search = '';
  sort: VideoGameListParams['sort'] = 'title';
  desc = false;
  isLoading = false;
  errorMessage = '';

  constructor(
    private readonly videoGameService: VideoGameService,
    private readonly ngZone: NgZone,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadGames();
  }

  loadGames(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.videoGameService
      .list({
        search: this.search.trim() || undefined,
        sort: this.sort,
        desc: this.desc
      })
      .subscribe({
        next: (games: VideoGame[]) => {
          this.ngZone.run(() => {
            this.games = games;
            this.isLoading = false;
            this.requestRender();
          });
        },
        error: () => {
          this.ngZone.run(() => {
            this.errorMessage = 'Unable to load video games.';
            this.isLoading = false;
            this.requestRender();
          });
        }
      });
  }

  toggleDirection(): void {
    this.desc = !this.desc;
    this.loadGames();
  }

  deleteGame(game: VideoGame): void {
    const shouldDelete = confirm(`Delete "${game.title}"?`);
    if (!shouldDelete) {
      return;
    }

    this.videoGameService.delete(game.id).subscribe({
      next: () => {
        this.ngZone.run(() => {
          this.loadGames();
          this.requestRender();
        });
      },
      error: () => {
        this.ngZone.run(() => {
          this.errorMessage = 'Delete failed.';
          this.requestRender();
        });
      }
    });
  }

  private requestRender(): void {
    queueMicrotask(() => this.cdr.detectChanges());
  }
}
