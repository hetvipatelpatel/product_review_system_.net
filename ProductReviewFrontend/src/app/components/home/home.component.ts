import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Product } from '../../models/product.model';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  products: Product[] = [];
  filteredProducts: Product[] = [];
  searchQuery: string = '';
  sortBy: string = 'name';
  isLoading: boolean = false;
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

  constructor(private productService: ProductService) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading = true;
    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.filteredProducts = [...this.products];
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.isLoading = false;
      }
    });
  }

  onSearch(): void {
    if (!this.searchQuery.trim()) {
      this.loadProducts();
      return;
    }

    this.isLoading = true;
    this.productService.searchProducts(this.searchQuery).subscribe({
      next: (data) => {
        this.filteredProducts = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error searching products:', error);
        this.isLoading = false;
      }
    });
  }

  onSort(): void {
    this.isLoading = true;
    this.productService.getProductsSorted(this.sortBy).subscribe({
      next: (data) => {
        this.filteredProducts = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error sorting products:', error);
        this.isLoading = false;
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

  getProductImage(product: Product): string {
    // Use the image URL from the API response
    if (product && product.imageUrl) {
      return product.imageUrl;
    }
    // Fallback to mapping or default image
    if (product && product.name) {
      const imagePath = this.productImageMap[product.name.toLowerCase()];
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
