import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { of } from 'rxjs';
import { NgbAlertModule } from '@ng-bootstrap/ng-bootstrap';
import { GameEditComponent } from './game-edit.component';
import { VideoGameService } from '../../core/services/video-game.service';

describe('GameEditComponent', () => {
  let component: GameEditComponent;
  let fixture: ComponentFixture<GameEditComponent>;
  let videoGameServiceSpy: jasmine.SpyObj<VideoGameService>;

  beforeEach(async () => {
    videoGameServiceSpy = jasmine.createSpyObj<VideoGameService>('VideoGameService', ['getById', 'create', 'update']);
    videoGameServiceSpy.getById.and.returnValue(of({
      id: 10,
      title: 'Loaded Game',
      genre: 'RPG',
      releaseDate: '2024-02-03T00:00:00',
      price: 49.99,
      publisher: 'Studio'
    }));

    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, RouterTestingModule, NgbAlertModule],
      declarations: [GameEditComponent],
      providers: [
        { provide: VideoGameService, useValue: videoGameServiceSpy },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: new Map([['id', '10']]) } }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(GameEditComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads existing game in edit mode', () => {
    expect(videoGameServiceSpy.getById).toHaveBeenCalledWith(10);
    expect(component.form.controls.title.value).toBe('Loaded Game');
    expect(component.isLoading).toBeFalse();
  });
});
