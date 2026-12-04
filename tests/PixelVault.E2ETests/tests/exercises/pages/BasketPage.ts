import { type Locator, type Page } from '@playwright/test';

export class BasketPage {
  readonly lines: Locator;
  readonly lineTitle: Locator;
  readonly lineQuantity: Locator;
  readonly lineTotal: Locator;
  readonly total: Locator;

  constructor(page: Page) {
    this.lines = page.getByTestId('basket-line');
    this.lineTitle = page.getByTestId('line-title');
    this.lineQuantity = page.getByTestId('line-quantity');
    this.lineTotal = page.getByTestId('line-total');
    this.total = page.getByTestId('basket-total');
  }
}

  /*async viewBasket()
  {
    await expect(this.page.getByTestId('basket-line')).toHaveCount(1);
    await expect(this.page.getByTestId('line-title')).toHaveText('Ashes of Valdren');
    await expect(this.page.getByTestId('line-quantity')).toHaveValue('2');
    await expect(this.page.getByTestId('line-total')).toHaveText('$119.98');
    await expect(this.page.getByTestId('basket-total')).toHaveText('$119.98');
  }*/
