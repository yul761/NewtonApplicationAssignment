export interface VideoGame {
  id: number;
  title: string;
  genre: string | null;
  releaseDate: string;
  price: number;
  publisher: string | null;
}

export interface VideoGameUpsertDto {
  title: string;
  genre: string | null;
  releaseDate: string;
  price: number;
  publisher: string | null;
}

export interface VideoGameListParams {
  search?: string;
  sort?: 'title' | 'releaseDate' | 'price';
  desc?: boolean;
}
