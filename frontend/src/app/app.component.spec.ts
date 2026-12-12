import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthService } from './core/auth.service';
import { NotificationService } from './core/notification.service';
import { RealtimeService } from './core/realtime.service';
import { AppComponent } from './app.component';

describe('AppComponent theme toggle', () => {
  let originalTheme: string | null;

  beforeEach(() => {
    originalTheme = localStorage.getItem('devflow-theme');
  });

  afterEach(() => {
    if (originalTheme === null) {
      localStorage.removeItem('devflow-theme');
    } else {
      localStorage.setItem('devflow-theme', originalTheme);
    }
    delete document.documentElement.dataset['theme'];
    TestBed.resetTestingModule();
  });

  const setup = () => {
    TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { isAuthenticated: () => false, logout: vi.fn() } },
        {
          provide: NotificationService,
          useValue: {
            notifications: signal([]),
            unreadCount: signal(0),
            clear: vi.fn(),
            load: vi.fn(),
            markAllAsRead: vi.fn(),
            markAsRead: vi.fn(),
          },
        },
        { provide: RealtimeService, useValue: { status: signal('disconnected'), connect: vi.fn(), stop: vi.fn() } },
      ],
    });
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    return fixture;
  };

  it('restores a saved theme and persists a toggle', () => {
    localStorage.setItem('devflow-theme', 'light');
    const fixture = setup();
    const button: HTMLButtonElement = fixture.nativeElement.querySelector('.theme-toggle');

    expect(document.documentElement.dataset['theme']).toBe('light');
    expect(button.getAttribute('aria-label')).toBe('Switch to dark mode');
    expect(button.getAttribute('aria-pressed')).toBe('false');

    button.click();
    fixture.detectChanges();

    expect(document.documentElement.dataset['theme']).toBe('dark');
    expect(localStorage.getItem('devflow-theme')).toBe('dark');
    expect(button.getAttribute('aria-label')).toBe('Switch to light mode');
    expect(button.getAttribute('aria-pressed')).toBe('true');
  });
});
