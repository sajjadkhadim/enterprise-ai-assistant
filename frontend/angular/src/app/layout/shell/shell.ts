import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { AuthService } from '../../core/auth/auth.service';
import { ChatService } from '../../features/chat/chat.service';
import { Conversation } from '../../features/chat/chat.models';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './shell.html',
  styleUrl: './shell.scss'
})
export class Shell implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  private readonly chatService =
    inject(ChatService);

  protected readonly conversations =
    signal<Conversation[]>([]);

  protected readonly conversationsLoading =
    signal(false);

  protected readonly conversationsError =
    signal('');

  ngOnInit(): void {
    console.log('Shell ngOnInit');

    this.loadConversations();
  }

  protected loadConversations(): void {
    console.log('Loading conversations...');

    this.conversationsLoading.set(true);
    this.conversationsError.set('');

    this.chatService
      .getConversations()
      .subscribe({
        next: conversations => {
          console.log('Conversations:', conversations);

          this.conversations.set(conversations);
          this.conversationsLoading.set(false);
        },

        error: error => {
          console.error(
            'Failed to load conversations:',
            error
          );

          this.conversationsError.set(
            'Unable to load conversations.'
          );

          this.conversationsLoading.set(false);
        }
      });
  }

  protected logout(): void {
    this.authService.logout();

    this.router.navigate(['/login']);
  }
}