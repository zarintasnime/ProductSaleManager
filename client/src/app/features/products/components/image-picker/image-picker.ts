import { ChangeDetectionStrategy, Component, input, output, signal } from '@angular/core';

import { Icon } from '../../../../shared/components/icon/icon';

/**
 * Dumb file chooser: shows whatever preview it is given and reports the picked
 * file upwards. It never talks to the API — the form page owns that decision.
 */
@Component({
  selector: 'app-image-picker',
  imports: [Icon],
  templateUrl: './image-picker.html',
  styleUrl: './image-picker.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ImagePicker {
  readonly previewUrl = input('');
  readonly caption = input('PNG, JPG or WebP · up to 2 MB');
  readonly disabled = input(false);

  readonly fileSelected = output<File>();
  readonly cleared = output<void>();

  protected readonly dragging = signal(false);

  protected onFileInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (file) {
      this.fileSelected.emit(file);
    }

    // Allow picking the same file twice in a row.
    input.value = '';
  }

  protected onDragOver(event: DragEvent): void {
    event.preventDefault();

    if (!this.disabled()) {
      this.dragging.set(true);
    }
  }

  protected onDragLeave(): void {
    this.dragging.set(false);
  }

  protected onDrop(event: DragEvent): void {
    event.preventDefault();
    this.dragging.set(false);

    if (this.disabled()) {
      return;
    }

    const file = event.dataTransfer?.files?.[0];

    if (file) {
      this.fileSelected.emit(file);
    }
  }
}
