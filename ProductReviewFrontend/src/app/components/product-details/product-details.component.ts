import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Product } from '../../models/product.model';
import { Review } from '../../models/review.model';
import { ProductService } from '../../services/product.service';
import { ReviewService } from '../../services/review.service';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, ReactiveFormsModule],
  templateUrl: './product-details.component.html',
  styleUrl: './product-details.component.css'
})
export class ProductDetailsComponent implements OnInit {
  product: Product | null = null;
  reviews: Review[] = [];
  ratingDistribution: number[] = [0, 0, 0, 0, 0];
  isLoading: boolean = false;
  reviewForm: FormGroup;
  submitError: string = '';
  submitSuccess: boolean = false;
  defaultProductImage = 'assets/smartphone.jpg';

  // Mapping of product names to asset image files
  private productImageMap: { [key: string]: string } = {
    'laptop pro': 'assets/laptop.jpg',
    'smartphone x': 'assets/phone.jpg',
    'wireless headphones': 'assets/headphone.jpg',
    'digital camera': 'assets/camera.jpg',
    'smartwatch': 'assets/smartwatch.jpg',
    'tablet plus': 'assets/tablet.jpg',
    'gaming mouse': 'assets/mouse.jpg',
    'mechanical keyboard': 'assets/keyboard.jpg',
    '4k monitor': 'assets/moniter.jpg',
    'wireless printer': 'assets/printer.jpg',
    'bluetooth speaker': 'assets/speaker.jpg',
    'power bank': 'assets/powerbank.jpg'
  };

  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private reviewService: ReviewService,
    private fb: FormBuilder
  ) {
    this.reviewForm = this.fb.group({
      customerName: ['', [Validators.required, Validators.minLength(2)]],
      rating: [5, Validators.required],
      comment: ['', [Validators.required, Validators.minLength(5)]],
      photoUrl: ['']
    });
  }

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.loadProduct(parseInt(id));
      }
    });
  }

  loadProduct(id: number): void {
    this.isLoading = true;
    this.productService.getProductById(id).subscribe({
      next: (data) => {
        this.product = data;
        this.loadReviews(id);
      },
      error: (error) => {
        console.error('Error loading product:', error);
        this.isLoading = false;
      }
    });
  }

  loadReviews(productId: number): void {
    this.reviewService.getReviewsByProductId(productId).subscribe({
      next: (data) => {
        this.reviews = data.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading reviews:', error);
        this.isLoading = false;
      }
    });

    this.reviewService.getRatingDistribution(productId).subscribe({
      next: (data) => {
        this.ratingDistribution = data;
      },
      error: (error) => {
        console.error('Error loading rating distribution:', error);
      }
    });
  }

  onSubmitReview(): void {
    if (!this.reviewForm.valid || !this.product) return;

    const newReview: Review = {
      id: 0,
      productId: this.product.id,
      ...this.reviewForm.value,
      createdAt: new Date()
    };

    this.reviewService.addReview(newReview).subscribe({
      next: () => {
        this.submitSuccess = true;
        this.submitError = '';
        this.reviewForm.reset({ rating: 5 });
        
        setTimeout(() => {
          this.submitSuccess = false;
          this.loadReviews(this.product!.id);
        }, 2000);
      },
      error: (error) => {
        if (error.status === 409) {
          this.submitError = 'You have already reviewed this product.';
        } else {
          this.submitError = 'Error submitting review. Please try again.';
        }
        console.error('Error submitting review:', error);
      }
    });
  }

  getStarArray(rating: number): number[] {
    const fullStars = Math.floor(rating);
    const arr = Array(fullStars).fill(1);
    if (rating % 1 !== 0) {
      arr.push(0.5);
    }
    while (arr.length < 5) {
      arr.push(0);
    }
    return arr;
  }

  getStar(value: number): string {
    if (value === 1) return '★';
    if (value === 0.5) return '⭐';
    return '☆';
  }

  getDistributionPercentage(count: number): number {
    const total = this.ratingDistribution.reduce((a, b) => a + b, 0);
    return total === 0 ? 0 : (count / total) * 100;
  }

  getProductImage(): string {
    // Use the image URL from the API response
    if (this.product && this.product.imageUrl) {
      return this.product.imageUrl;
    }
    // Fallback to mapping or default image
    if (this.product && this.product.name) {
      const imagePath = this.productImageMap[this.product.name.toLowerCase()];
      if (imagePath) {
        return imagePath;
      }
    }
    return this.defaultProductImage;
  }

  onImageError(event: any): void {
    event.target.src = this.defaultProductImage;
  }
}
