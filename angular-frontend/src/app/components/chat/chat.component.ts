import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ChatService } from '../../services/chat.service';
import { ChatMessage } from '../../models/chat-message';
import { Subscription } from 'rxjs';
import { catchError, finalize } from 'rxjs/operators';

@Component({
  selector: 'app-chat',
  templateUrl: './chat.component.html',
  styleUrls: ['./chat.component.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule]
})
export class ChatComponent implements OnInit, OnDestroy, AfterViewChecked {
  @ViewChild('messageContainer') private messageContainer!: ElementRef;
  
  messages: ChatMessage[] = [];
  newMessage: string = '';
  isLoading: boolean = false;
  error: string | null = null;
  retryCount: number = 0;
  private maxRetries: number = 3;
  private subscriptions: Subscription = new Subscription();

  constructor(
    private chatService: ChatService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadChatHistory();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  ngAfterViewChecked(): void {
    this.scrollToBottom();
  }

  goBack(): void {
    this.router.navigate(['/']);
  }

  sendMessage(): void {
    if (!this.newMessage.trim() || this.isLoading) return;

    const messageText = this.newMessage.trim();
    this.newMessage = '';
    this.isLoading = true;
    this.error = null;

    const subscription = this.chatService.sendMessage(messageText)
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.retryCount = 0;
        })
      )
      .subscribe({
        next: (response: ChatMessage) => {
          this.messages = [...this.chatService.messageHistory];
          this.scrollToBottom();
        },
        error: (error: any) => {
          console.error('Error sending message:', error);
          this.error = error.message || 'Failed to get response. Please try again.';
        }
      });

    this.subscriptions.add(subscription);
  }

  clearChat(): void {
    this.chatService.clearHistory();
    this.messages = [];
    this.error = null;
  }

  retryLastAction(): void {
    if (this.retryCount >= this.maxRetries) {
      this.error = 'Maximum retry attempts reached. Please try a different question.';
      return;
    }
    this.retryCount++;
    this.error = null;
    this.sendMessage();
  }

  private loadChatHistory(): void {
    this.messages = [...this.chatService.messageHistory];
  }

  private scrollToBottom(): void {
    try {
      this.messageContainer.nativeElement.scrollTop = this.messageContainer.nativeElement.scrollHeight;
    } catch (err) { }
  }
}