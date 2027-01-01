import { assignmentPreset, describeRule, newConditionRule, newFormulaRule } from './filter-catalog';

describe('filter catalog', () => {
  it('describes a condition rule', () => {
    const rule = newConditionRule();
    rule.action = 'keep';
    rule.conditions = [{ field: 'length', operator: 'greaterOrEqual', value: '4' }];

    expect(describeRule(rule)).toContain('Keep when length greaterOrEqual 4');
  });

  it('describes a formula rule', () => {
    const rule = newFormulaRule();
    expect(describeRule(rule)).toContain('LEN(word)');
  });

  it('describes the vowel rule with its letters', () => {
    const rule = assignmentPreset()[0];
    expect(describeRule(rule)).toContain('a, e, i, o, u');
  });
});
