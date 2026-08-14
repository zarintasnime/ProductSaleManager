import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable, map, of, switchMap } from 'rxjs';

import { AppError } from '../../../../core/models/api-error.model';
import {
  PRODUCT_SIZES,
  Product,
  ProductPayload,
  ProductSize,
} from '../../../../core/models/product.model';
import { ToastService } from '../../../../core/services/toast.service';
import { ProductStore } from '../../../../core/state/product-store';
import { Icon } from '../../../../shared/components/icon/icon';
import { ProductSizePipe } from '../../../../shared/pipes/product-size.pipe';
import { ImagePicker } from '../../components/image-picker/image-picker';
import { SaleFormGroup, SalesEditor, createSaleGroup } from '../../components/sales-editor/sales-editor';

type ProductFormGroup = FormGroup<{
  productName: FormControl<string>;
  price: FormControl<number>;
  size: FormControl<ProductSize>;
  onSale: FormControl<boolean>;
  sales: FormArray<SaleFormGroup>;
}>;

/**
 * One page serves both `/products/new` and `/products/:id/edit`.
 * The route parameter arrives through `withComponentInputBinding()`.
 */
@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule, RouterLink, Icon, ImagePicker, SalesEditor, ProductSizePipe],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductForm implements OnInit {
  private readonly store = inject(ProductStore);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  /** Bound from the `:id` route parameter. Absent on the create route. */
  readonly id = input<string>();

  protected readonly sizes = PRODUCT_SIZES;
  protected readonly today = new Date().toISOString().slice(0, 10);

  protected readonly form: ProductFormGroup = new FormGroup({
    productName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2), Validators.maxLength(80)],
    }),
    price: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(0.01)],
    }),
    size: new FormControl<ProductSize>(ProductSize.Medium, { nonNullable: true }),
    onSale: new FormControl(false, { nonNullable: true }),
    sales: new FormArray<SaleFormGroup>([]),
  });

  protected readonly productId = signal<number | null>(null);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly loadError = signal<string | null>(null);

  private readonly pendingFile = signal<File | null>(null);
  private readonly pendingPreview = signal('');
  private readonly storedImageUrl = signal('');

  protected readonly isEdit = computed(() => this.productId() !== null);
  protected readonly previewUrl = computed(() => this.pendingPreview() || this.storedImageUrl());
  protected readonly pendingFileName = computed(() => this.pendingFile()?.name ?? '');

  protected readonly heading = computed(() => (this.isEdit() ? 'Edit product' : 'New product'));

  protected get salesArray(): FormArray<SaleFormGroup> {
    return this.form.controls.sales;
  }

  ngOnInit(): void {
    const routeId = Number(this.id());

    if (!this.id() || Number.isNaN(routeId)) {
      this.addSale();
      return;
    }

    this.productId.set(routeId);
    this.loadProduct(routeId);
  }

  /* ------------------------------- Fields ------------------------------- */

  protected setSize(size: ProductSize): void {
    this.form.controls.size.setValue(size);
  }

  protected toggleOnSale(): void {
    const control = this.form.controls.onSale;
    control.setValue(!control.value);
  }

  protected addSale(): void {
    this.salesArray.push(createSaleGroup(null, this.today, 1));
  }

  protected removeSale(index: number): void {
    this.salesArray.removeAt(index);
  }

  protected invalid(control: 'productName' | 'price'): boolean {
    const field = this.form.controls[control];
    return field.invalid && (field.touched || field.dirty);
  }

  /* -------------------------------- Image ------------------------------- */

  protected onFileSelected(file: File): void {
    if (file.size > 2 * 1024 * 1024) {
      this.toast.error('That image is larger than 2 MB. Pick a smaller one.');
      return;
    }

    this.revokePreview();
    this.pendingFile.set(file);
    this.pendingPreview.set(URL.createObjectURL(file));
  }

  protected onImageCleared(): void {
    if (this.pendingFile()) {
      this.revokePreview();
      this.pendingFile.set(null);
      this.pendingPreview.set('');
      return;
    }

    const id = this.productId();

    if (id === null || !this.storedImageUrl()) {
      return;
    }

    this.store.removeImage(id).subscribe({
      next: () => {
        this.storedImageUrl.set('');
        this.toast.success('Image removed');
      },
      error: (error: AppError) => this.toast.error(error.message),
    });
  }

  /* -------------------------------- Save -------------------------------- */

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.error('Check the highlighted fields before saving.');
      return;
    }

    this.saving.set(true);

    const payload = this.toPayload();
    const id = this.productId();
    const request = id === null ? this.store.create(payload) : this.store.update(id, payload);

    request.pipe(switchMap((product) => this.attachImage(product))).subscribe({
      next: (product) => {
        this.saving.set(false);
        this.store.load(true);
        this.store.loadStats();
        this.toast.success(id === null ? `Added ${product.productName}` : 'Changes saved');
        void this.router.navigate(['/products']);
      },
      error: (error: AppError) => {
        this.saving.set(false);
        this.toast.error(error.message);
      },
    });
  }

  protected cancel(): void {
    void this.router.navigate(['/products']);
  }

  /* ------------------------------ Internals ----------------------------- */

  private attachImage(product: Product): Observable<Product> {
    const file = this.pendingFile();

    if (!file) {
      return of(product);
    }

    return this.store.uploadImage(product.productId, file).pipe(map(() => product));
  }

  private toPayload(): ProductPayload {
    const value = this.form.getRawValue();

    return {
      productName: value.productName.trim(),
      price: Number(value.price),
      size: value.size,
      onSale: value.onSale,
      sales: value.sales.map((sale) => ({
        saleId: sale.saleId ?? null,
        date: sale.date,
        quantity: Number(sale.quantity),
      })),
    };
  }

  private loadProduct(id: number): void {
    this.loading.set(true);

    this.store.fetchOne(id).subscribe({
      next: (product) => {
        this.patchForm(product);
        this.loading.set(false);
      },
      error: (error: AppError) => {
        this.loadError.set(error.message);
        this.loading.set(false);
      },
    });
  }

  private patchForm(product: Product): void {
    this.form.patchValue({
      productName: product.productName,
      price: product.price,
      size: product.size,
      onSale: product.onSale,
    });

    this.salesArray.clear();

    for (const sale of [...product.sales].sort((a, b) => a.date.localeCompare(b.date))) {
      this.salesArray.push(createSaleGroup(sale.saleId, sale.date.slice(0, 10), sale.quantity));
    }

    this.storedImageUrl.set(product.pictureUrl ?? '');
  }

  private revokePreview(): void {
    const url = this.pendingPreview();

    if (url) {
      URL.revokeObjectURL(url);
    }
  }
}
