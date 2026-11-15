import {
  Component,
  DestroyRef,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  FormsModule
} from '@angular/forms';

import { ActivatedRoute, Router } from '@angular/router';

import { marked } from 'marked';
import { firstValueFrom } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ChatMessage, ConversationMessage } from '../chat.models';
import { ChatService } from '../chat.service';

import { renderChatMarkdown } from './code-block-copy';


@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [
    FormsModule
  ],
  templateUrl: './chat.html',
  styleUrl: './chat.scss'
})
export class Chat {
  private readonly route = inject(ActivatedRoute);
private readonly router = inject(Router);
  private readonly chatService = inject(ChatService);
  private readonly destroyRef = inject(DestroyRef);


  protected readonly conversationId = signal<string | null>(null);

  protected readonly messages = signal<ChatMessage[]>([]);

  protected readonly messageText = signal('');

  protected readonly isSending = signal(false);

  protected readonly errorMessage = signal('');

  ngOnInit(): void {
    this.route.paramMap
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(params => {
        const conversationId =
          params.get('conversationId');
  
        this.conversationId.set(conversationId);
  
        if (conversationId) {
          this.loadMessages(conversationId);
        } else {
          this.messages.set([]);
          this.errorMessage.set('');
        }
      });
  }

  private loadMessages(
    conversationId: string
  ): void {
    this.errorMessage.set('');
  
    this.chatService
      .getMessages(conversationId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: messages => {
          const chatMessages: ChatMessage[] =
            messages.map(message => ({
              role: message.role,
              content: message.content
            }));
  
          this.messages.set(chatMessages);
          
        },
  
        error: error => {
          console.error(
            'Failed to load conversation messages:',
            error
          );
  
          this.messages.set([]);
  
          this.errorMessage.set(
            'Unable to load conversation messages.'
          );
        }
      });
  }

  protected async sendMessage(): Promise<void> {
    const message =
      this.messageText().trim();

    if (!message || this.isSending()) {
      return;
    }

    this.isSending.set(true);
    this.errorMessage.set('');

    this.messages.update(messages => [
      ...messages,
      {
        role: 'user',
        content: message
      }
    ]);

    this.messageText.set('');

    try {
      if (!this.conversationId()) {
        const conversation =
          await this.chatService
            .createConversation({
              title: message.substring(0, 50)
            })
            .toPromise();

        if (!conversation) {
          throw new Error(
            'Conversation could not be created.'
          );
        }

        this.conversationId.set(
          conversation.id
        );
      }

      const conversationId =
        this.conversationId();

      if (!conversationId) {
        throw new Error(
          'Conversation ID is missing.'
        );
      }

      const response =
        await this.chatService
          .sendMessage(
            conversationId,
            {
              message
            }
          )
          .toPromise();

      if (!response) {
        throw new Error(
          'AI response was empty.'
        );
      }

      this.messages.update(messages => [
        ...messages,
        {
          role: 'assistant',
          content: response.content
        }
      ]);

    } catch (error) {
      console.error(
        'Chat request failed:',
        error
      );

      this.errorMessage.set(
        'Unable to get a response from the AI service.'
      );

    } finally {
      this.isSending.set(false);
    }
  }

  protected renderMarkdown(content: string): string {
    return renderChatMarkdown(content);
  }
}