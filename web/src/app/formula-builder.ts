export interface FormulaFunction {
  id: string;
  label: string;
  hint: string;
  extra: 'none' | 'text' | 'number' | 'count' | 'startCount';
  result: 'boolean' | 'number' | 'text';
  example: string;
}

export interface FormulaClause {
  subject: 'word' | 'original';
  fn: string;
  extra: string;
  extra2: string;
  compare: string;
  value: string;
  negate: boolean;
}

export interface FormulaTemplate {
  name: string;
  formula: string;
}

export const FORMULA_SUBJECTS = [
  { id: 'word', label: 'Word' },
  { id: 'original', label: 'Original token' }
];

export const FORMULA_COMPARE = [
  { id: '=', label: 'equals' },
  { id: '<>', label: 'does not equal' },
  { id: '>', label: 'greater than' },
  { id: '>=', label: 'greater than or equal' },
  { id: '<', label: 'less than' },
  { id: '<=', label: 'less than or equal' }
];

export const FORMULA_FUNCTIONS: FormulaFunction[] = [
  { id: 'LEN', label: 'Length', hint: 'How many letters the word has.', extra: 'none', result: 'number', example: 'LEN(word)>=3' },
  { id: 'VOWELS', label: 'Vowel count', hint: 'How many vowels a, e, i, o, u the word has. y is not a vowel.', extra: 'none', result: 'number', example: 'VOWELS(word)>=2' },
  { id: 'CONTAINS', label: 'Contains text', hint: 'True when the word contains the given text.', extra: 'text', result: 'boolean', example: 'CONTAINS(word,"t")' },
  { id: 'STARTSWITH', label: 'Starts with', hint: 'True when the word starts with the given text.', extra: 'text', result: 'boolean', example: 'STARTSWITH(word,"wh")' },
  { id: 'ENDSWITH', label: 'Ends with', hint: 'True when the word ends with the given text.', extra: 'text', result: 'boolean', example: 'ENDSWITH(word,"ly")' },
  { id: 'EXACT', label: 'Exactly equals', hint: 'True when the word is exactly the given text. Case matters.', extra: 'text', result: 'boolean', example: 'EXACT(word,"Sky")' },
  { id: 'HASVOWEL', label: 'Has a vowel', hint: 'True when the word contains at least one vowel.', extra: 'none', result: 'boolean', example: 'HASVOWEL(word)' },
  { id: 'MIDDLE', label: 'Middle letter(s)', hint: 'The centre letter, or the centre two letters for even lengths.', extra: 'none', result: 'text', example: 'MIDDLE(word)="e"' },
  { id: 'LEFT', label: 'Left letters', hint: 'The first N letters of the word.', extra: 'count', result: 'text', example: 'LEFT(word,2)="wh"' },
  { id: 'RIGHT', label: 'Right letters', hint: 'The last N letters of the word.', extra: 'count', result: 'text', example: 'RIGHT(word,2)="ly"' },
  { id: 'MID', label: 'Middle slice', hint: 'N letters starting at position S. Positions start at 1.', extra: 'startCount', result: 'text', example: 'MID(word,2,2)="ha"' },
  { id: 'LOWER', label: 'Lower case', hint: 'The word in lower case.', extra: 'none', result: 'text', example: 'LOWER(word)="sky"' },
  { id: 'UPPER', label: 'Upper case', hint: 'The word in upper case.', extra: 'none', result: 'text', example: 'UPPER(word)="SKY"' },
  { id: 'SEARCH', label: 'Find text', hint: 'Position of the text, ignoring case. Use with a comparison.', extra: 'text', result: 'number', example: 'SEARCH("t",word)>=1' },
  { id: 'FIND', label: 'Find text with case', hint: 'Position of the text, matching case.', extra: 'text', result: 'number', example: 'FIND("T",original)>=1' }
];

export const FORMULA_TEMPLATES: FormulaTemplate[] = [
  { name: 'Length at least 3 and no t', formula: 'AND(LEN(word)>=3, NOT(CONTAINS(word,"t")))' },
  { name: 'At least 2 vowels', formula: 'VOWELS(word)>=2' },
  { name: 'Starts with wh or ends with ly', formula: 'OR(STARTSWITH(word,"wh"), ENDSWITH(word,"ly"))' },
  { name: 'Long words without an apostrophe', formula: 'AND(LEN(word)>=4, NOT(CONTAINS(original,"\'")))' }
];

export function emptyClause(): FormulaClause {
  return {
    subject: 'word',
    fn: 'LEN',
    extra: 't',
    extra2: '2',
    compare: '>=',
    value: '3',
    negate: false
  };
}

export function functionById(id: string): FormulaFunction {
  return FORMULA_FUNCTIONS.find((item) => item.id === id) || FORMULA_FUNCTIONS[0];
}

export function buildClause(clause: FormulaClause): string {
  const call = buildCall(clause);
  const compared = needsCompare(clause) ? `${call}${clause.compare}${literal(clause.value, functionById(clause.fn).result)}` : call;
  return clause.negate ? `NOT(${compared})` : compared;
}

export function applyJoin(current: string, snippet: string, join: 'replace' | 'and' | 'or'): string {
  const formula = (current || '').trim();
  if (join === 'replace' || !formula) {
    return snippet;
  }

  const wrapper = join === 'and' ? 'AND' : 'OR';
  return `${wrapper}(${unwrap(formula, wrapper)}, ${snippet})`;
}

export function describeClause(clause: FormulaClause): string {
  const subject = clause.subject === 'original' ? 'original token' : 'word';
  const fn = functionById(clause.fn);
  const built = buildClause(clause);
  return `${clause.negate ? 'Not: ' : ''}${subject} ${fn.label.toLowerCase()} → ${built}`;
}

function buildCall(clause: FormulaClause): string {
  const fn = functionById(clause.fn);
  const subject = clause.subject;
  if (fn.id === 'SEARCH' || fn.id === 'FIND') {
    return `${fn.id}(${quote(clause.extra)},${subject})`;
  }

  if (fn.extra === 'text') {
    return `${fn.id}(${subject},${quote(clause.extra)})`;
  }

  if (fn.extra === 'count') {
    return `${fn.id}(${subject},${numberOr(clause.extra, 1)})`;
  }

  if (fn.extra === 'startCount') {
    return `${fn.id}(${subject},${numberOr(clause.extra, 1)},${numberOr(clause.extra2, 1)})`;
  }

  return `${fn.id}(${subject})`;
}

function needsCompare(clause: FormulaClause): boolean {
  return functionById(clause.fn).result !== 'boolean';
}

function unwrap(formula: string, wrapper: string): string {
  const prefix = `${wrapper}(`;
  if (formula.toUpperCase().startsWith(prefix) && formula.endsWith(')')) {
    return formula.slice(prefix.length, -1);
  }

  return formula;
}

function literal(value: string, result: 'boolean' | 'number' | 'text'): string {
  if (result === 'number' || /^-?\d+(\.\d+)?$/.test(value.trim())) {
    return value.trim() || '0';
  }

  return quote(value);
}

function quote(value: string): string {
  return `"${(value || '').replaceAll('"', "'")}"`;
}

function numberOr(value: string, fallback: number): string {
  const parsed = Number.parseInt(value, 10);
  return Number.isFinite(parsed) ? String(parsed) : String(fallback);
}
