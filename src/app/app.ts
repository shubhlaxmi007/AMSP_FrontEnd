import { Component, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { User } from '../pages/user/user';

@Component({
  selector: 'app-root',
  imports: [User,RouterLink,RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('AMSP');
}
