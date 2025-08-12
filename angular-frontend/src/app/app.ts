import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ChatComponent } from './components/chat/chat.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterModule, ChatComponent, CommonModule],
  template: `
    <div class="app-container">
      <header class="app-header">
        <h1>InfoMate</h1>
        <p>Cognizant Assistant</p>
      </header>
      <main class="main-content">
        <app-chat></app-chat>
      </main>
    </div>
  `,
  styles: [`
    .app-container {
      height: 100vh;
      display: flex;
      flex-direction: column;
      background-color: #f0f2f5;
    }

    .app-header {
      background-color: #ffffff;
      padding: 1rem 2rem;
      box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
      text-align: center;
    }

    .app-header h1 {
      color: #1a73e8;
      margin: 0;
      font-size: 1.8rem;
    }

    .app-header p {
      color: #5f6368;
      margin: 0.5rem 0 0;
      font-size: 1rem;
    }

    .main-content {
      flex: 1;
      padding: 2rem;
      overflow: hidden;
    }
  `]
})
export class AppComponent {
  title = 'InfoMate';
}
