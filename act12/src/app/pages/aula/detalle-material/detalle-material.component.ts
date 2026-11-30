import { AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { map } from 'rxjs';

@Component({
  selector: 'app-detalle-material',
  standalone: true,
  imports: [AsyncPipe, RouterLink],
  templateUrl: './detalle-material.component.html'
})
export class DetalleMaterialComponent {
  private route = inject(ActivatedRoute);

  readonly id$ = this.route.paramMap.pipe(
    map(params => params.get('id'))
  );

  readonly origen$ = this.route.queryParamMap.pipe(
    map(params => params.get('origen') ?? 'sin indicar')
  );
}
