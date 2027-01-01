import { applyJoin, buildClause, emptyClause } from './formula-builder';

describe('formula builder', () => {
  it('builds a length comparison', () => {
    expect(buildClause(emptyClause())).toBe('LEN(word)>=3');
  });

  it('builds a negated contains check', () => {
    const clause = emptyClause();
    clause.fn = 'CONTAINS';
    clause.extra = 't';
    clause.negate = true;

    expect(buildClause(clause)).toBe('NOT(CONTAINS(word,"t"))');
  });

  it('joins a second clause with AND', () => {
    expect(applyJoin('LEN(word)>=3', 'NOT(CONTAINS(word,"t"))', 'and'))
      .toBe('AND(LEN(word)>=3, NOT(CONTAINS(word,"t")))');
  });
});
