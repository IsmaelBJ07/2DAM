import { AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { map } from 'rxjs';

@Component({
  selector: 'app-materiales',
  standalone: true,
  imports: [AsyncPipe, RouterLink],
  templateUrl: './materiales.component.html'
})
export class MaterialesComponent {
  private route = inject(ActivatedRoute);

  readonly orden$ = this.route.queryParamMap.pipe(
    map(params => params.get('orden') ?? 'asc')
  );

  readonly tipo$ = this.route.queryParamMap.pipe(
    map(params => params.get('tipo') ?? 'todos')
  );
}
