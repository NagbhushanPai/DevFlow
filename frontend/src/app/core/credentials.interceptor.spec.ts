import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { beforeEach, describe, expect, it } from 'vitest';
import { credentialsInterceptor } from './credentials.interceptor';
import { crossSiteClientHeader } from './environment';

describe('credentialsInterceptor', () => {
  let http: HttpClient;
  let controller: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([credentialsInterceptor])), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpClient);
    controller = TestBed.inject(HttpTestingController);
  });

  it('sends cookies and the CSRF header on API calls (incl. auth endpoints)', () => {
    http.get('/api/projects').subscribe();
    http.post('/api/auth/refresh', {}).subscribe();

    for (const url of ['/api/projects', '/api/auth/refresh']) {
      const request = controller.expectOne(url).request;
      expect(request.withCredentials).toBe(true);
      expect(request.headers.get(crossSiteClientHeader.name)).toBe(crossSiteClientHeader.value);
    }
  });

  it('leaves non-API requests untouched', () => {
    http.get('/assets/logo.svg').subscribe();
    const request = controller.expectOne('/assets/logo.svg').request;
    expect(request.withCredentials).toBe(false);
    expect(request.headers.has(crossSiteClientHeader.name)).toBe(false);
  });
});
