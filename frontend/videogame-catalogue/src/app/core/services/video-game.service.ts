import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { VideoGame, VideoGameListParams, VideoGameUpsertDto } from '../models/video-game.model';

@Injectable({
  providedIn: 'root'
})
export class VideoGameService {
  private readonly baseUrl = `${environment.apiBaseUrl}/api/videogames`;

  constructor(private readonly http: HttpClient) {}

  list(params: VideoGameListParams) {
    let httpParams = new HttpParams();

    if (params.search) {
      httpParams = httpParams.set('search', params.search);
    }

    if (params.sort) {
      httpParams = httpParams.set('sort', params.sort);
    }

    if (params.desc !== undefined) {
      httpParams = httpParams.set('desc', params.desc);
    }

    return this.http.get<VideoGame[]>(this.baseUrl, { params: httpParams });
  }

  getById(id: number) {
    return this.http.get<VideoGame>(`${this.baseUrl}/${id}`);
  }

  create(dto: VideoGameUpsertDto) {
    return this.http.post<VideoGame>(this.baseUrl, dto);
  }

  update(id: number, dto: VideoGameUpsertDto) {
    return this.http.put<VideoGame>(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
