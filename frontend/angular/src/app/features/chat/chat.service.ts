import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  CreateConversationRequest,
  CreateConversationResponse,
  SendMessageRequest,
  SendMessageResponse
} from './chat.models';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiBaseUrl}/conversations`;

  createConversation(
    request: CreateConversationRequest
  ): Observable<CreateConversationResponse> {
    return this.http.post<CreateConversationResponse>(
      this.apiUrl,
      request
    );
  }

  sendMessage(
    conversationId: string,
    request: SendMessageRequest
  ): Observable<SendMessageResponse> {
    return this.http.post<SendMessageResponse>(
      `${this.apiUrl}/${conversationId}/messages`,
      request
    );
  }
}