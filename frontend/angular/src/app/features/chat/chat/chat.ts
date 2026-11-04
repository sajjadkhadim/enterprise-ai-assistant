import {
  Component,
  inject,
  signal
} from '@angular/core';

import {
  FormsModule
} from '@angular/forms';

import { marked } from 'marked';

import { ChatMessage } from '../chat.models';
import { ChatService } from '../chat.service';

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
  private readonly chatService =
    inject(ChatService);

  protected readonly conversationId =
    signal<string | null>(null);

  protected readonly messages =
    signal<ChatMessage[]>([]);

  protected readonly messageText =
    signal('');

  protected readonly isSending =
    signal(false);

  protected readonly errorMessage =
    signal('');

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
    return marked.parse(content) as string;
  }
}