import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { RouterTestingModule } from '@angular/router/testing';
import { of } from 'rxjs';
import { NgbAlertModule } from '@ng-bootstrap/ng-bootstrap';
import { VideoGameService } from '../../core/services/video-game.service';
import { GameListComponent } from './game-list.component';

describe('GameListComponent', () => {
  let component: GameListComponent;
  let fixture: ComponentFixture<GameListComponent>;
  let videoGameServiceSpy: jasmine.SpyObj<VideoGameService>;

  beforeEach(async () => {
    videoGameServiceSpy = jasmine.createSpyObj<VideoGameService>('VideoGameService', ['list', 'delete']);
    videoGameServiceSpy.list.and.returnValue(of([
      { id: 1, title: 'Game 1', genre: 'Action', releaseDate: '2024-01-01', price: 59.99, publisher: 'Studio' }
    ]));

    await TestBed.configureTestingModule({
      imports: [FormsModule, RouterTestingModule, NgbAlertModule],
      declarations: [GameListComponent],
      providers: [{ provide: VideoGameService, useValue: videoGameServiceSpy }]
    }).compileComponents();

    fixture = TestBed.createComponent(GameListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads games on init', () => {
    expect(videoGameServiceSpy.list).toHaveBeenCalled();
    expect(component.games.length).toBe(1);
    expect(component.isLoading).toBeFalse();
  });
});
