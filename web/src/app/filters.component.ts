import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from './api.service';
import { FormulaHelperComponent } from './formula-helper.component';
import { FilterRule } from './models';
import {
  NUMBER_FIELDS,
  TEXT_FIELDS,
  assignmentPreset,
  describeRule,
  emptyCondition,
  newConditionRule,
  newFormulaRule,
  operatorsFor
} from './filter-catalog';

@Component({
  selector: 'app-filters',
  standalone: true,
  imports: [CommonModule, FormsModule, FormulaHelperComponent],
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css'
})
export class FiltersComponent implements OnInit {
  private readonly api = inject(ApiService);
  readonly textFields = TEXT_FIELDS;
  readonly numberFields = NUMBER_FIELDS;
  rules: FilterRule[] = [];
  previewText = 'Alice currently has a clean sky, what rather the why cry gym fly Hello, world! Don\'t dry lynx';
  previewOutput = '';
  message = '';
  error = '';
  mode: 'condition' | 'formula' = 'condition';
  draftCondition = newConditionRule();
  draftFormula = newFormulaRule();

  ngOnInit(): void {
    this.reload();
  }

  operatorsFor = operatorsFor;
  describeRule = describeRule;

  reload(): void {
    this.api.getRules().subscribe({
      next: (rules) => {
        this.rules = rules.map((rule) => this.normalize(rule));
        this.preview();
      },
      error: () => (this.error = 'Rules could not be loaded.')
    });
  }

  applyAssignmentPreset(): void {
    this.rules = assignmentPreset();
    this.preview();
  }

  addConditionRule(): void {
    this.rules = [...this.rules, this.cloneRule(this.draftCondition)];
    this.draftCondition = newConditionRule();
    this.preview();
  }

  addFormulaRule(): void {
    this.rules = [...this.rules, this.cloneRule(this.draftFormula)];
    this.draftFormula = newFormulaRule();
    this.preview();
  }

  addCondition(rule: FilterRule): void {
    rule.conditions = [...(rule.conditions || []), emptyCondition()];
  }

  removeCondition(rule: FilterRule, index: number): void {
    rule.conditions = rule.conditions.filter((_, current) => current !== index);
  }

  onFieldChange(rule: FilterRule, index: number): void {
    const condition = rule.conditions[index];
    condition.operator = operatorsFor(condition.field)[0].id;
  }

  setFormula(rule: FilterRule, formula: string): void {
    rule.formula = formula;
    this.preview();
  }

  removeRule(id: string): void {
    this.rules = this.rules.filter((rule) => rule.id !== id);
    this.preview();
  }

  preview(): void {
    this.api.previewRules(this.previewText, this.rules).subscribe({
      next: (result) => {
        this.previewOutput = result.output;
        this.error = '';
      },
      error: (response) => {
        this.previewOutput = '';
        this.error = response?.error?.error || 'The preview could not be generated.';
      }
    });
  }

  save(): void {
    this.message = '';
    this.error = '';
    this.api.saveRules(this.rules).subscribe({
      next: (rules) => {
        this.rules = rules.map((rule) => this.normalize(rule));
        this.message = 'Rules saved. The next job will use this pipeline.';
        this.preview();
      },
      error: () => (this.error = 'Rules could not be saved.')
    });
  }

  private normalize(rule: FilterRule): FilterRule {
    return {
      ...rule,
      name: rule.name || describeRule(rule),
      action: rule.action || (rule.type === 'formula' ? 'keep' : 'remove'),
      match: rule.match || 'all',
      formula: rule.formula || '',
      conditions: rule.conditions || [],
      parameters: withLegacyDefaults(rule)
    };
  }

  private cloneRule(rule: FilterRule): FilterRule {
    return this.normalize({
      ...rule,
      id: crypto.randomUUID().replaceAll('-', ''),
      conditions: (rule.conditions || []).map((condition) => ({ ...condition })),
      parameters: { ...(rule.parameters || {}) }
    });
  }
}

function withLegacyDefaults(rule: FilterRule): Record<string, string> {
  const parameters = { ...(rule.parameters || {}) };
  if (rule.type === 'vowelInMiddle' && !parameters['vowels']) {
    parameters['vowels'] = 'aeiou';
  }

  if (rule.type === 'minimumLength' && !parameters['minimumLength']) {
    parameters['minimumLength'] = '3';
  }

  if (rule.type === 'containsLetter' && !parameters['letter']) {
    parameters['letter'] = 't';
  }

  return parameters;
}
