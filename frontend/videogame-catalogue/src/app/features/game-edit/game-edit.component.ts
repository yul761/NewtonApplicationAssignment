import { ChangeDetectorRef, Component, NgZone, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { VideoGame, VideoGameUpsertDto } from '../../core/models/video-game.model';
import { VideoGameService } from '../../core/services/video-game.service';

@Component({
  selector: 'app-game-edit',
  standalone: false,
  templateUrl: './game-edit.component.html',
  styleUrls: ['./game-edit.component.css']
})
export class GameEditComponent implements OnInit {
  gameId: number | null = null;
  isSaving = false;
  isLoading = false;
  errorMessage = '';

  readonly form;

  constructor(
    private readonly fb: FormBuilder,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly videoGameService: VideoGameService,
    private readonly ngZone: NgZone,
    private readonly cdr: ChangeDetectorRef
  ) {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      genre: ['', [Validators.maxLength(100)]],
      releaseDate: [this.getTodayDate(), [Validators.required]],
      price: [0, [Validators.required, Validators.min(0)]],
      publisher: ['', [Validators.maxLength(120)]]
    });
  }

  get titleControl() {
    return this.form.controls.title;
  }

  get isEditMode(): boolean {
    return this.gameId !== null;
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    this.gameId = Number(id);
    this.loadGame(this.gameId);
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.isSaving = true;

    const value = this.form.getRawValue();
    const dto: VideoGameUpsertDto = {
      title: value.title?.trim() ?? '',
      genre: value.genre?.trim() ? value.genre.trim() : null,
      releaseDate: value.releaseDate ?? this.getTodayDate(),
      price: Number(value.price),
      publisher: value.publisher?.trim() ? value.publisher.trim() : null
    };

    const request$ = this.isEditMode
      ? this.videoGameService.update(this.gameId as number, dto)
      : this.videoGameService.create(dto);

    request$.subscribe({
      next: () => {
        this.ngZone.run(() => {
          this.isSaving = false;
          this.router.navigateByUrl('/');
          this.requestRender();
        });
      },
      error: () => {
        this.ngZone.run(() => {
          this.isSaving = false;
          this.errorMessage = 'Save failed.';
          this.requestRender();
        });
      }
    });
  }

  cancel(): void {
    this.router.navigateByUrl('/');
  }

  private loadGame(id: number): void {
    this.isLoading = true;

    this.videoGameService.getById(id).subscribe({
      next: (game: VideoGame) => {
        this.ngZone.run(() => {
          try {
            const payload = (game ?? {}) as unknown as Record<string, unknown>;
            const title = (payload['title'] as string) ?? (payload['Title'] as string) ?? '';
            const genre = (payload['genre'] as string | null) ?? (payload['Genre'] as string | null) ?? '';
            const releaseDate =
              (payload['releaseDate'] as string | null) ??
              (payload['ReleaseDate'] as string | null) ??
              null;
            const price = Number((payload['price'] as number | string) ?? (payload['Price'] as number | string) ?? 0);
            const publisher =
              (payload['publisher'] as string | null) ?? (payload['Publisher'] as string | null) ?? '';

            this.form.patchValue({
              title,
              genre: genre ?? '',
              releaseDate: this.toDateInputValue(releaseDate),
              price: Number.isNaN(price) ? 0 : price,
              publisher: publisher ?? ''
            });
          } catch {
            this.errorMessage = 'Received data but could not render the form.';
          } finally {
            this.isLoading = false;
            this.requestRender();
          }
        });
      },
      error: () => {
        this.ngZone.run(() => {
          this.errorMessage = 'Unable to load game.';
          this.isLoading = false;
          this.requestRender();
        });
      }
    });
  }

  private toDateInputValue(dateIso: string | null | undefined): string {
    if (!dateIso) {
      return this.getTodayDate();
    }

    const raw = String(dateIso);
    if (/^\d{4}-\d{2}-\d{2}$/.test(raw)) {
      return raw;
    }

    if (raw.includes('T')) {
      return raw.split('T')[0];
    }

    const date = new Date(dateIso);
    if (Number.isNaN(date.getTime())) {
      return this.getTodayDate();
    }

    return date.toISOString().split('T')[0];
  }

  private getTodayDate(): string {
    const now = new Date();
    const timezoneOffsetMs = now.getTimezoneOffset() * 60 * 1000;
    const localDate = new Date(now.getTime() - timezoneOffsetMs);
    return localDate.toISOString().split('T')[0];
  }

  private requestRender(): void {
    queueMicrotask(() => this.cdr.detectChanges());
  }
}
