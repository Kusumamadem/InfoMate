import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, of } from 'rxjs';
import { catchError, retry, timeout, tap } from 'rxjs/operators';
import { ChatMessage } from '../models/chat-message';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  private apiUrl = `${environment.apiUrl}/api/chat`;
  private httpOptions = {
    headers: new HttpHeaders({
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    })
  };

  messageHistory: ChatMessage[] = [];

  constructor(private http: HttpClient) {}

  sendMessage(message: string): Observable<ChatMessage> {
    return this.http.post<ChatMessage>(
      this.apiUrl, 
      { message }, 
      this.httpOptions
    ).pipe(
      timeout(10000),
      retry(1),
      tap(response => {
        // Add a single message pair to the history with both user message and bot response
        const messagePair: ChatMessage = {
          userMessage: message,
          botResponse: response.botResponse,
          timestamp: new Date()
        };
        this.messageHistory.push(messagePair);
      }),
      catchError(this.handleError)
    );
  }

  getChatHistory(): Observable<ChatMessage[]> {
    return of(this.messageHistory);
  }

  clearHistory(): Observable<void> {
    this.messageHistory = [];
    return this.http.delete<void>(
      `${this.apiUrl}/history`,
      this.httpOptions
    ).pipe(
      timeout(5000),
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse) {
    let errorMessage = 'An error occurred';
    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = error.error.message;
    } else {
      // Server-side error
      errorMessage = `Error Code: ${error.status}\nMessage: ${error.message}`;
    }
    return throwError(() => new Error(errorMessage));
  }
}