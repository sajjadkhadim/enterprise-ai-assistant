import {
  Component,
  inject
} from '@angular/core';

import {
  FormsModule
} from '@angular/forms';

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

  protected conversationId: string | null = null;

  protected messages: ChatMessage[] = [];

  protected messageText = '';

  protected isSending = false;

  protected errorMessage = '';

  protected async sendMessage(): Promise<void> {
    const message =
      this.messageText.trim();

    if (!message || this.isSending) {
      return;
    }

    this.isSending = true;
    this.errorMessage = '';

    this.messages.push({
      role: 'user',
      content: message
    });

    this.messageText = '';

    try {
      if (!this.conversationId) {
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

        this.conversationId =
          conversation.id;
      }

      const response =
        await this.chatService
          .sendMessage(
            this.conversationId,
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

      this.messages.push({
        role: 'assistant',
        content: response.content
      });

    } catch (error) {
      console.error(
        'Chat request failed:',
        error
      );

      this.errorMessage =
        'Unable to get a response from the AI service.';

    } finally {
      this.isSending = false;
    }
  }
}