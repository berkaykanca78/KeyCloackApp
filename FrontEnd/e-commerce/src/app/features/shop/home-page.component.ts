import {
  Component,
  ChangeDetectionStrategy,
  inject,
  signal,
  computed,
} from '@angular/core';
import { Store } from '@ngrx/store';
import { Router, RouterLink } from '@angular/router';
import { InventoryService } from '../../core/api/inventory.service';
import { AuthService } from '../../core/auth/auth.service';
import type { AddBasketItemRequest, InventoryPublicItem } from '../../core/api/api-types';
import { BasketActions } from '../../features/basket/state/basket.actions';

const PENDING_BASKET_ITEM_KEY = 'pendingBasketItem';

@Component({
  selector: 'app-home-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.scss',
})
export class HomePageComponent {
  private readonly inventory = inject(InventoryService);
  private readonly store = inject(Store);
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);

  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly items = signal<InventoryPublicItem[]>([]);
  protected readonly hasItems = computed(() => this.items().length > 0);

  constructor() {
    this.inventory.getPublic().subscribe({
      next: (res) => {
        this.items.set(res.items);
        this.loading.set(false);
        this.flushPendingBasketItem();
      },
      error: () => {
        this.error.set('Ürünler yüklenemedi.');
        this.loading.set(false);
      },
    });
  }

  protected imageUrl(id: string): string {
    return this.inventory.getImageUrl(id);
  }

  protected addToBasket(item: InventoryPublicItem): void {
    this.store.dispatch(
      BasketActions.addToBasket({
        request: this.toBasketRequest(item),
      })
    );
  }

  /** Giriş yapıp sepete ekle: ürünü saklar, giriş sayfasına yönlendirir; giriş sonrası ana sayfada sepete eklenir. */
  protected goToLoginAndAddToBasket(item: InventoryPublicItem, event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    try {
      sessionStorage.setItem(PENDING_BASKET_ITEM_KEY, JSON.stringify(this.toBasketRequest(item)));
    } catch {
      // storage full / private mode
    }
    this.router.navigate(['/giris'], { queryParams: { returnUrl: '/urunler' } });
  }

  private toBasketRequest(item: InventoryPublicItem): AddBasketItemRequest {
    return {
      productId: item.productId,
      productName: item.productName,
      inventoryItemId: item.id,
      quantity: 1,
      unitPrice: item.unitPrice ?? item.priceAfterDiscount ?? undefined,
      currency: item.currency ?? undefined,
    };
  }

  private flushPendingBasketItem(): void {
    if (!this.auth.isAuthenticated()) return;
    try {
      const raw = sessionStorage.getItem(PENDING_BASKET_ITEM_KEY);
      if (!raw) return;
      const request = JSON.parse(raw) as AddBasketItemRequest;
      if (request?.productId) {
        this.store.dispatch(BasketActions.addToBasket({ request }));
      }
    } catch {
      // ignore parse error
    } finally {
      sessionStorage.removeItem(PENDING_BASKET_ITEM_KEY);
    }
  }
}
