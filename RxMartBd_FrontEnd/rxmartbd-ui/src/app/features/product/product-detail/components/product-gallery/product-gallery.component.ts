import { Component, Input, OnInit, signal, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-product-gallery',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './product-gallery.component.html',
  styleUrls: ['./product-gallery.component.scss']
})
export class ProductGalleryComponent implements OnInit {
  @Input() images: string[] = [];
  @Input() thumbnailPath?: string;
  
  @ViewChild('mainImg') mainImg!: ElementRef;

  activeImage = signal<string>('');
  isZooming = false;
  lensStyle = {};
  zoomStyle = {};

  ngOnInit() {
    if (this.images && this.images.length > 0) this.activeImage.set(this.images[0]);
    else if (this.thumbnailPath) this.activeImage.set(this.thumbnailPath);
  }

  setActiveImage(img: string) { this.activeImage.set(img); }

  onMouseMove(e: MouseEvent) {
    this.isZooming = true;
    const img = this.mainImg.nativeElement;
    const rect = img.getBoundingClientRect();
    
    // Position the lens
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;
    this.lensStyle = { left: `${x - 50}px`, top: `${y - 50}px` };

    // Set background for zoomed panel (2x zoom)
    this.zoomStyle = {
      backgroundImage: `url(${this.activeImage()})`,
      backgroundPosition: `${-(x * 2 - 150)}px ${-(y * 2 - 150)}px`
    };
  }

  onMouseLeave() { this.isZooming = false; }
}