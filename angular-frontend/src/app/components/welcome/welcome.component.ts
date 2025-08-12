import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-welcome',
  templateUrl: './welcome.component.html',
  styleUrls: ['./welcome.component.scss'],
  standalone: true,
  imports: [CommonModule]
})
export class WelcomeComponent {
  constructor(private router: Router) {}

  startChat() {
    this.router.navigate(['/chat']);
  }
} 