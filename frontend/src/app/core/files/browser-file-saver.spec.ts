import { TestBed } from '@angular/core/testing';
import { BrowserFileSaver } from './browser-file-saver';

describe('BrowserFileSaver', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('clicks a temporary download anchor with the file name and releases the object url', () => {
    const createObjectUrl = vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:resume');
    const revokeObjectUrl = vi.spyOn(URL, 'revokeObjectURL').mockImplementation(() => undefined);
    const clickedAnchors: HTMLAnchorElement[] = [];
    vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(function (
      this: HTMLAnchorElement,
    ) {
      clickedAnchors.push(this);
    });

    TestBed.inject(BrowserFileSaver).save(new Blob(['pdf']), 'Gabriel-Lima-Resume.pdf');

    expect(createObjectUrl).toHaveBeenCalledTimes(1);
    expect(clickedAnchors).toHaveLength(1);
    expect(clickedAnchors[0].download).toBe('Gabriel-Lima-Resume.pdf');
    expect(clickedAnchors[0].getAttribute('href')).toBe('blob:resume');
    expect(document.body.contains(clickedAnchors[0])).toBe(false);
    expect(revokeObjectUrl).toHaveBeenCalledWith('blob:resume');
  });
});
