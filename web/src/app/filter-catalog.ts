import { FilterCondition, FilterRule } from './models';

export interface CatalogOption {
  id: string;
  label: string;
}

export const TEXT_FIELDS: CatalogOption[] = [
  { id: 'text', label: 'Word' },
  { id: 'original', label: 'Original token' },
  { id: 'firstLetter', label: 'First letter' },
  { id: 'lastLetter', label: 'Last letter' },
  { id: 'middle', label: 'Middle letter(s)' }
];

export const NUMBER_FIELDS: CatalogOption[] = [
  { id: 'length', label: 'Length' },
  { id: 'vowelCount', label: 'Vowel count' }
];

export const TEXT_OPERATORS: CatalogOption[] = [
  { id: 'equals', label: 'equals' },
  { id: 'notEquals', label: 'does not equal' },
  { id: 'contains', label: 'contains' },
  { id: 'notContains', label: 'does not contain' },
  { id: 'startsWith', label: 'starts with' },
  { id: 'endsWith', label: 'ends with' },
  { id: 'matches', label: 'matches wildcard' }
];

export const NUMBER_OPERATORS: CatalogOption[] = [
  { id: 'equals', label: 'equals' },
  { id: 'notEquals', label: 'does not equal' },
  { id: 'greaterThan', label: 'greater than' },
  { id: 'greaterOrEqual', label: 'greater than or equal' },
  { id: 'lessThan', label: 'less than' },
  { id: 'lessOrEqual', label: 'less than or equal' }
];

export function isNumericField(field: string): boolean {
  return field === 'length' || field === 'vowelCount';
}

export function operatorsFor(field: string): CatalogOption[] {
  return isNumericField(field) ? NUMBER_OPERATORS : TEXT_OPERATORS;
}

export function emptyCondition(): FilterCondition {
  return { field: 'text', operator: 'contains', value: '' };
}

export function newConditionRule(): FilterRule {
  return {
    id: newId(),
    name: 'Custom condition',
    type: 'condition',
    enabled: true,
    action: 'remove',
    match: 'all',
    formula: '',
    conditions: [emptyCondition()],
    parameters: {}
  };
}

export function newFormulaRule(): FilterRule {
  return {
    id: newId(),
    name: 'Formula filter',
    type: 'formula',
    enabled: true,
    action: 'keep',
    match: 'all',
    formula: 'AND(LEN(word)>=3, NOT(CONTAINS(word,"t")))',
    conditions: [],
    parameters: {}
  };
}

export function assignmentPreset(): FilterRule[] {
  return [
    legacyRule('Vowel in the middle', 'vowelInMiddle', { vowels: 'aeiou' }),
    legacyRule('Minimum length 3', 'minimumLength', { minimumLength: '3' }),
    legacyRule('Contains t', 'containsLetter', { letter: 't' })
  ];
}

export function describeRule(rule: FilterRule): string {
  if (rule.type === 'formula') {
    return rule.formula || 'Empty formula';
  }

  if (rule.type === 'condition') {
    const join = rule.match === 'any' ? ' OR ' : ' AND ';
    const parts = (rule.conditions || []).map(describeCondition);
    return `${rule.action === 'keep' ? 'Keep' : 'Remove'} when ${parts.join(join)}`;
  }

  return legacyLabel(rule);
}

function describeCondition(condition: FilterCondition): string {
  return `${condition.field} ${condition.operator} ${condition.value}`.trim();
}

function legacyLabel(rule: FilterRule): string {
  if (rule.type === 'minimumLength') {
    return `Remove when length < ${rule.parameters['minimumLength'] || '3'}`;
  }

  if (rule.type === 'containsLetter') {
    return `Remove when the word contains ${rule.parameters['letter'] || 't'}`;
  }

  if (rule.type === 'vowelInMiddle') {
    return `Remove when the middle letter(s) include ${formatVowels(rule.parameters['vowels'] || 'aeiou')}`;
  }

  return rule.type;
}

function formatVowels(value: string): string {
  const letters = [...value.toLowerCase()].filter((character) => /[a-z]/.test(character));
  return letters.length === 0 ? 'a vowel' : letters.join(', ');
}

function legacyRule(name: string, type: string, parameters: Record<string, string>): FilterRule {
  return {
    id: newId(),
    name,
    type,
    enabled: true,
    action: 'remove',
    match: 'all',
    formula: '',
    conditions: [],
    parameters
  };
}

function newId(): string {
  return crypto.randomUUID().replaceAll('-', '');
}
