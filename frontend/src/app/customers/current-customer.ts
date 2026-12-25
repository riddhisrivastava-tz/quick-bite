import { Injectable, signal } from '@angular/core';

export interface KnownCustomer {
  id: number;
  fullName: string;
}

const storageKey = 'quickbite.customer';

/**
 * Remembers who is using this browser, because QuickBite has no login.
 * Only the number and name are kept, not the email address or phone number.
 */
@Injectable({ providedIn: 'root' })
export class CurrentCustomer {
  private readonly current = signal(read());

  readonly customer = this.current.asReadonly();

  remember({ id, fullName }: KnownCustomer) {
    this.current.set({ id, fullName });
    write(JSON.stringify({ id, fullName }));
  }

  forget() {
    this.current.set(null);
    write(null);
  }
}

// Browser storage can be blocked or hold something unexpected. Then we just start with nobody.
function read(): KnownCustomer | null {
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) ?? 'null');
    return Number.isInteger(saved?.id) && typeof saved.fullName === 'string' ? saved : null;
  } catch {
    return null;
  }
}

function write(value: string | null) {
  try {
    if (value === null) {
      localStorage.removeItem(storageKey);
    } else {
      localStorage.setItem(storageKey, value);
    }
  } catch {
    // The customer is still known until the page is closed.
  }
}
