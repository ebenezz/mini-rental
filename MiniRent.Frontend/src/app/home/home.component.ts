import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../shared/services/auth.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule, MatButtonModule, MatIconModule],
  template: `
    <div class="landing-container">
      <!-- Navbar -->
      <nav class="landing-nav p-4 d-flex justify-between align-center">
        <div class="logo d-flex align-center gap-2">
          <mat-icon class="text-accent" style="font-size: 32px; height: 32px; width: 32px;">apartment</mat-icon>
          <span class="font-bold text-large">MiniRent</span>
        </div>
        <div class="nav-links d-flex gap-3">
          <a mat-button routerLink="/properties">Browse Properties</a>
          
          <ng-container *ngIf="!(auth.currentUser$ | async); else loggedInNav">
            <a mat-stroked-button routerLink="/login">Log In</a>
            <a mat-flat-button color="primary" routerLink="/register">Sign Up</a>
          </ng-container>
          
          <ng-template #loggedInNav>
            <a mat-flat-button color="primary" [routerLink]="auth.isTenant() ? '/tenant-dashboard' : '/dashboard'">
              Go to Dashboard
            </a>
          </ng-template>
        </div>
      </nav>

      <!-- Hero Section -->
      <main class="hero-section d-flex align-center justify-center text-center p-4">
        <div class="hero-content glass-card p-5">
          <h1 class="font-bold text-primary mb-2" style="font-size: 3.5rem; line-height: 1.1;">
            Elevate Your <br>Living Experience
          </h1>
          <p class="text-muted mb-4 text-large" style="max-width: 600px; margin: 0 auto;">
            Discover premium properties, manage your lease seamlessly, and experience modern luxury renting at your fingertips.
          </p>
          <div class="d-flex justify-center gap-3 mt-4">
            <button mat-flat-button color="accent" class="hero-btn" routerLink="/properties">
              Explore Portfolio
            </button>
            <button mat-stroked-button color="primary" class="hero-btn" routerLink="/register" *ngIf="!(auth.currentUser$ | async)">
              Become a Resident
            </button>
          </div>
        </div>
      </main>

      <!-- The MiniRent Difference -->
      <section class="info-section p-5">
        <div class="text-center mb-5 mt-4">
          <h2 class="font-bold text-primary" style="font-size: 2.5rem;">The MiniRent Standard</h2>
          <div class="accent-divider mx-auto my-3"></div>
          <p class="text-silver text-large" style="max-width: 700px; margin: 0 auto;">We redefine property management by combining exclusive listings with unparalleled digital convenience.</p>
        </div>
        
        <div class="grid-3 gap-4 mx-auto" style="max-width: 1200px;">
          <div class="feature-card p-4 text-center">
            <mat-icon class="feature-icon mb-3">diamond</mat-icon>
            <h3 class="font-bold text-primary">Curated Elegance</h3>
            <p class="text-silver text-small">Every property in our portfolio is meticulously inspected to ensure it meets our exacting standards of luxury.</p>
          </div>
          <div class="feature-card p-4 text-center">
            <mat-icon class="feature-icon mb-3">shield_person</mat-icon>
            <h3 class="font-bold text-primary">Secure & Private</h3>
            <p class="text-silver text-small">Your data and lease documents are protected with state-of-the-art encryption, ensuring total peace of mind.</p>
          </div>
          <div class="feature-card p-4 text-center">
            <mat-icon class="feature-icon mb-3">support_agent</mat-icon>
            <h3 class="font-bold text-primary">White-Glove Service</h3>
            <p class="text-silver text-small">Our dedicated agents are available around the clock to handle inquiries and prioritize your needs.</p>
          </div>
        </div>
      </section>

      <!-- How It Works Section -->
      <section class="how-it-works-section p-5">
        <div class="text-center mb-5">
          <h2 class="font-bold text-primary" style="font-size: 2.5rem;">Seamless Leasing</h2>
          <div class="accent-divider mx-auto my-3"></div>
        </div>
        
        <div class="timeline d-flex flex-column gap-4 mx-auto" style="max-width: 800px;">
          <div class="timeline-item d-flex align-center gap-4">
            <div class="step-circle font-bold">1</div>
            <div class="step-content">
              <h3 class="font-bold text-primary m-0">Discover</h3>
              <p class="text-silver m-0 text-small">Browse our exclusive collection and submit inquiries directly to our agents.</p>
            </div>
          </div>
          <div class="timeline-item d-flex align-center gap-4">
            <div class="step-circle font-bold">2</div>
            <div class="step-content">
              <h3 class="font-bold text-primary m-0">Apply & Sign</h3>
              <p class="text-silver m-0 text-small">Complete your application and sign your lease digitally through our secure portal.</p>
            </div>
          </div>
          <div class="timeline-item d-flex align-center gap-4">
            <div class="step-circle font-bold">3</div>
            <div class="step-content">
              <h3 class="font-bold text-primary m-0">Live & Enjoy</h3>
              <p class="text-silver m-0 text-small">Move in and use your Tenant Dashboard to manage payments, records, and requests.</p>
            </div>
          </div>
        </div>
      </section>

      <!-- CTA Footer -->
      <footer class="cta-footer text-center p-5">
        <h2 class="font-bold text-primary mb-3" style="font-size: 2.5rem;">Ready to upgrade your lifestyle?</h2>
        <p class="text-primary mb-4 text-large">Join our community of distinguished residents today.</p>
        <button mat-flat-button color="accent" class="hero-btn" routerLink="/register" *ngIf="!(auth.currentUser$ | async)">
          Register Now
        </button>
        <div class="footer-bottom mt-5 text-silver text-small">
          <p class="m-0">&copy; 2026 MiniRent. All rights reserved.</p>
        </div>
      </footer>
    </div>
  `,
  styles: [`
    .landing-container {
      min-height: 100vh;
      background: #dbd0c2;
      display: flex;
      flex-direction: column;
    }
    .landing-nav {
      background: rgba(219, 208, 194, 0.95);
      backdrop-filter: blur(12px);
      border-bottom: 1px solid rgba(212, 175, 55, 0.4); 
      box-shadow: 0 4px 30px rgba(58, 16, 18, 0.08); 
      position: sticky;
      top: 0;
      z-index: 100;
    }
    .hero-section {
      height: 80vh;
      background-image: url('https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?ixlib=rb-4.0.3&auto=format&fit=crop&w=2000&q=80');
      background-size: cover;
      background-position: center;
      position: relative;
    }
    .hero-section::before {
      content: '';
      position: absolute;
      top: 0; left: 0; right: 0; bottom: 0;
      background: linear-gradient(135deg, rgba(58, 16, 18, 0.85) 0%, rgba(58, 16, 18, 0.6) 100%); 
    }
    .hero-content {
      position: relative;
      z-index: 10;
      background: rgba(219, 208, 194, 0.95); 
      border: 1px solid rgba(212, 175, 55, 0.6); 
      box-shadow: 0 10px 40px rgba(58, 16, 18, 0.3), 0 0 20px rgba(212, 175, 55, 0.2); 
      border-radius: 16px;
      max-width: 800px;
      animation: fadeUp 1s ease-out forwards;
    }
    .text-large { font-size: 1.25rem; }
    .hero-btn { 
      padding: 8px 36px; 
      font-size: 1.1rem; 
      border-radius: 30px;
      letter-spacing: 0.5px;
    }
    
    .text-silver { color: #9d8062; }
    .mx-auto { margin-left: auto; margin-right: auto; }
    .my-3 { margin-top: 1rem; margin-bottom: 1rem; }
    
    .accent-divider {
      width: 60px;
      height: 4px;
      background: #d4af37;
      border-radius: 2px;
    }

    .feature-icon { 
      font-size: 48px; 
      height: 48px; 
      width: 48px;
      color: #d4af37;
    }
    
    .info-section {
      background: #dbd0c2; 
    }

    .feature-card {
      background: #dbd0c2; 
      border: 1px solid rgba(157, 128, 98, 0.4);
      border-radius: 12px;
      transition: all 0.4s ease;
      box-shadow: 0 8px 24px rgba(58, 16, 18, 0.05);
    }
    .feature-card:hover {
      transform: translateY(-8px);
      box-shadow: 0 16px 32px rgba(58, 16, 18, 0.1), 0 0 15px rgba(212, 175, 55, 0.2); 
      border-color: #d4af37;
    }

    .how-it-works-section {
      background: rgba(157, 128, 98, 0.1);
      border-top: 1px solid rgba(157, 128, 98, 0.3);
      border-bottom: 1px solid rgba(157, 128, 98, 0.3);
    }

    .timeline-item {
      background: #dbd0c2;
      padding: 1.5rem;
      border-radius: 12px;
      border: 1px solid rgba(157, 128, 98, 0.3);
      box-shadow: 0 4px 15px rgba(58, 16, 18, 0.03);
    }

    .step-circle {
      width: 50px;
      height: 50px;
      min-width: 50px;
      border-radius: 50%;
      background: #3a1012;
      color: #d4af37;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.5rem;
      border: 2px solid #d4af37;
      box-shadow: 0 4px 10px rgba(58, 16, 18, 0.2);
    }

    .cta-footer {
      background: #dbd0c2;
      position: relative;
    }
    .cta-footer::before {
      content: '';
      position: absolute;
      top: 0; left: 50%;
      transform: translateX(-50%);
      width: 100px;
      height: 1px;
      background: #d4af37;
    }

    .grid-3 { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); }
    
    @keyframes fadeUp {
      from { opacity: 0; transform: translateY(40px); }
      to { opacity: 1; transform: translateY(0); }
    }
  `]
})
export class HomeComponent {
  constructor(public auth: AuthService) {}
}

