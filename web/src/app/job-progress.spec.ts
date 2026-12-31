import { percentOf, processProgress, uploadProgress } from './job-progress';

describe('job progress', () => {
  it('reports upload percent from loaded bytes', () => {
    const progress = uploadProgress(512, 1024);

    expect(progress.phase).toBe('upload');
    expect(progress.percent).toBe(50);
    expect(progress.detail).toContain('KB');
  });

  it('reports processing percent from chunks', () => {
    const progress = processProgress(398, 2048);

    expect(progress.phase).toBe('process');
    expect(progress.percent).toBe(19);
    expect(progress.detail).toBe('398 of 2048 chunks');
  });

  it('clamps percent into 0 to 100', () => {
    expect(percentOf(5, 0)).toBe(0);
    expect(percentOf(12, 10)).toBe(100);
  });
});
