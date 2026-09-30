export interface CreateConversationRequest {
  title: string;
}

export interface CreateConversationResponse {
  id: string;
  title: string;
}

export interface SendMessageRequest {
  message: string;
}

export interface SendMessageResponse {
  userMessageId: string;
  assistantMessageId: string;
  content: string;
  model: string;
  inputTokens: number;
  outputTokens: number;
}

export interface ChatMessage {
  role: 'user' | 'assistant';
  content: string;
}