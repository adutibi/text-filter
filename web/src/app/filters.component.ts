import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from './api.service';
import { FilterRule } from './models';

@Component({
  selector: 'app-filters',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css'
})
export class FiltersComponent implements OnInit {
  private readonly api = inject(ApiService);
  rules: FilterRule[] = [];
  message = '';
  error = '';
  newType = 'minimumLength';
  newMinimumLength = 3;
  newLetter = 't';

  ngOnInit(): void {
    this.reload();
  }

  reload(): void {
    this.api.getRules().subscribe({
      next: (rules) => (this.rules = rules),
      error: () => (this.error = 'Rules could not be loaded.')
    });
  }

  addRule(): void {
    const rule: FilterRule = {
      id: crypto.randomUUID().replaceAll('-', ''),
      type: this.newType,
      enabled: true,
      parameters: this.parametersForNewRule()
    };
    this.rules = [...this.rules, rule];
  }

  removeRule(id: string): void {
    this.rules = this.rules.filter((rule) => rule.id !== id);
  }

  save(): void {
    this.message = '';
    this.error = '';
    this.api.saveRules(this.rules).subscribe({
      next: (rules) => {
        this.rules = rules;
        this.message = 'Rules saved. The next job will use this pipeline.';
      },
      error: () => (this.error = 'Rules could not be saved.')
    });
  }

  private parametersForNewRule(): Record<string, string> {
    if (this.newType === 'minimumLength') {
      return { minimumLength: String(this.newMinimumLength) };
    }

    if (this.newType === 'containsLetter') {
      return { letter: this.newLetter };
    }

    return {};
  }
}
