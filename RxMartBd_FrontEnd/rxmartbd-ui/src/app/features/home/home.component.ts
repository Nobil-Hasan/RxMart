import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeroCarouselComponent } from '../../components/hero-carousel/hero-carousel.component';
import { CategoryRowComponent } from '../../components/category-row/category-row.component'; 
import { BrandSpotlightComponent } from '../../components/brand-spotlight/brand-spotlight.component';
import { FeaturedRowComponent } from '../product/featured-row/featured-row.component';
import { ProductGridComponent } from '../../components/product-grid/product-grid.component';
import { BentoGridComponent } from '../../components/bento-grid/bento-grid.component'; 
import { EssentialsBentoComponent } from '../../components/essentials-bento/essentials-bento.component';
import { FlashDealsComponent } from  '../../components/flash-deals/flash-deals.component'; // Import the component

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule, 
    HeroCarouselComponent, 
    CategoryRowComponent, 
    BrandSpotlightComponent,
    FeaturedRowComponent, 
    ProductGridComponent,
    BentoGridComponent, 
    EssentialsBentoComponent,
    FlashDealsComponent // Register the component
  ], 
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent {
}