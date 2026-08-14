import { ChangeDetectionStrategy, Component, inject } from '@angular/core';

import { ToastService } from '../../../core/services/toast.service';
import { Icon, IconName } from '../icon/icon';

/** Renders the toast queue. Mounted once, in the app shell. */
@Component({
  selector: 'app-toast-host',
  imports: [Icon],
  templateUrl: './toast-host.html',
  styleUrl: './toast-host.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ToastHost {
  private readonly toastService = inject(ToastService);

  protected readonly toasts = this.toastService.toasts;

  protected iconFor(tone: string): IconName {
    if (tone === 'success') {
      return 'check';
    }

    return tone === 'error' ? 'alert' : 'tag';
  }

  protected dismiss(id: number): void {
    this.toastService.dismiss(id);
  }
}
