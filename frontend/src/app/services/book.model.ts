// Bentuk data buku, sama dengan BookResponseDto di backend
export interface Book {
  id: number;
  title: string;
  author: string;
  isbn: string;
  year: number;
}
