import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  FORMULA_COMPARE,
  FORMULA_FUNCTIONS,
  FORMULA_SUBJECTS,
  FORMULA_TEMPLATES,
  FormulaClause,
  applyJoin,
  buildClause,
  describeClause,
  emptyClause,
  functionById
} from './formula-builder';

@Component({
  selector: 'app-formula-helper',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './formula-helper.component.html',
  styleUrl: './formula-helper.component.css'
})
export class FormulaHelperComponent {
  @Input() formula = '';
  @Output() formulaChange = new EventEmitter<string>();
  readonly subjects = FORMULA_SUBJECTS;
  readonly functions = FORMULA_FUNCTIONS;
  readonly compares = FORMULA_COMPARE;
  readonly templates = FORMULA_TEMPLATES;
  clause: FormulaClause = emptyClause();
  showGuide = false;
  selected = functionById('LEN');

  onFunctionChange(): void {
    this.selected = functionById(this.clause.fn);
    if (this.selected.extra === 'count') {
      this.clause.extra = '2';
    }

    if (this.selected.extra === 'startCount') {
      this.clause.extra = '1';
      this.clause.extra2 = '2';
    }

    if (this.selected.result === 'text') {
      this.clause.compare = '=';
    }

    if (this.selected.result === 'number') {
      this.clause.compare = '>=';
    }
  }

  snippet(): string {
    return buildClause(this.clause);
  }

  description(): string {
    return describeClause(this.clause);
  }

  useTemplate(formula: string): void {
    this.emit(formula);
  }

  insert(join: 'replace' | 'and' | 'or'): void {
    this.emit(applyJoin(this.formula, this.snippet(), join));
  }

  wrapNot(): void {
    const current = (this.formula || '').trim();
    this.emit(current ? `NOT(${current})` : `NOT(${this.snippet()})`);
  }

  insertExample(example: string): void {
    this.emit(applyJoin(this.formula, example, this.formula.trim() ? 'and' : 'replace'));
  }

  onFormulaInput(value: string): void {
    this.emit(value);
  }

  private emit(value: string): void {
    this.formula = value;
    this.formulaChange.emit(value);
  }
}
