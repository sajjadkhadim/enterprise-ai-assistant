import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { environment } from '../../../environments/environment';

import {
  Conversation,
  ConversationMessage,
  CreateConversationRequest,
  CreateConversationResponse,
  SendMessageRequest,
  SendMessageResponse
} from './chat.models';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private readonly http =
    inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiBaseUrl}/conversations`;

    getConversations() {
      return this.http.get<Conversation[]>(
       this.apiUrl
      );
    }

  createConversation(
    request: CreateConversationRequest
  ) {
    return this.http.post<CreateConversationResponse>(
      this.apiUrl,
      request
    );
  }

  sendMessage(
    conversationId: string,
    request: SendMessageRequest
  ) {
    return this.http.post<SendMessageResponse>(
      `${this.apiUrl}/${conversationId}/messages`,
      request
    );
  }

  getMessages(conversationId: string) {
    return this.http.get<ConversationMessage[]>(
      `${this.apiUrl}/${conversationId}/messages`
    );
  }
}