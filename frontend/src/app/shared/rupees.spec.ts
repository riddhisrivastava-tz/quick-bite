import { Rupees } from './rupees';

describe('Rupees', () => {
  it.each([
    [260, '₹260'],
    [449.5, '₹449.50'],
    [10000, '₹10,000'],
  ])('shows %d as %s', (amount, expected) => {
    expect(new Rupees().transform(amount)).toBe(expected);
  });
});
