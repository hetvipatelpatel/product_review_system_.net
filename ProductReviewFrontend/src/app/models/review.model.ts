export interface Review {
  id: number;
  productId: number;
  customerName: string;
  rating: number;
  comment: string;
  photoUrl?: string;
  createdAt: Date;
}
