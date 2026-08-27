import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search-toolbar',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './search-toolbar.component.html',
  styleUrls: ['./search-toolbar.component.scss']
})
export class SearchToolbarComponent {
  // Receives real data from the parent SearchResultComponent
  @Input() resultCount: number = 0;
  @Input() searchQuery: string = '';
  
  // Emits the sort command up to the parent to rearrange the array
  @Output() sortChanged = new EventEmitter<string>();
  
  selectedSort: string = 'featured';

  onSortChange(): void {
    console.log('Sorting by:', this.selectedSort);
    // Emits the selected sort string (e.g., 'price-asc')
    this.sortChanged.emit(this.selectedSort);
  }
}