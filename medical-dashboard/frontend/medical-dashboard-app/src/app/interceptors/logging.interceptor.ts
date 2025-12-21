import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { tap } from 'rxjs/operators';

@Injectable()
export class LoggingInterceptor implements HttpInterceptor {
  intercept(req: HttpRequest<any>, next: HttpHandler) {
    console.log(`[HTTP] ${req.method} ${req.url}`);
    console.log('[HTTP] Request:', req);
    
    return next.handle(req).pipe(
      tap(
        event => {
          if (event instanceof HttpResponse) {
            console.log(`[HTTP] Response ${event.status}:`, event.body);
          }
        },
        error => {
          if (error instanceof HttpErrorResponse) {
            console.error(`[HTTP] Error ${error.status}:`, error.error);
          }
        }
      )
    );
  }
}