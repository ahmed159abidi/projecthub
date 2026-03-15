import { Component, OnInit, signal, effect, ElementRef, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { ChatMessage, ChatUser } from '../../../core/models/models';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
<div class="chat-container">
  <!-- User List Sidebar -->
  <div class="user-list">
    <div class="list-header">
      <div style="display:flex; justify-content:space-between; align-items:center">
        <h3>Messages</h3>
        <button class="icon-btn-sm" (click)="ngOnInit()">🔄</button>
      </div>
      <p>{{ users().length }} contacts</p>
    </div>
    <div class="users-scroll">
      @for (u of users(); track u.id) {
        <div class="user-item" [class.active]="selectedUser()?.id === u.id" (click)="selectUser(u)">
          <div class="avatar">{{ u.nom[0] }}</div>
          <div class="user-meta">
            <div class="user-name">{{ u.nom }}</div>
            <div class="user-type">{{ u.type }}</div>
          </div>
        </div>
      }
    </div>
  </div>

  <!-- Chat Area -->
  <div class="chat-area">
    @if (selectedUser()) {
      <div class="chat-header">
        <div class="avatar">{{ selectedUser()!.nom[0] }}</div>
        <div>
          <div class="header-name">{{ selectedUser()!.nom }}</div>
          <div class="header-status">{{ selectedUser()!.type }}</div>
        </div>
      </div>

      <div class="messages-area" #scrollMe>
        @for (m of messages(); track m.id) {
          <div class="msg-wrapper" [class.own]="m.senderId === auth.currentUser()?.userId">
            <div class="msg-bubble">
              <div class="msg-sender">{{ m.senderNom }} ({{ m.senderType }})</div>
              <div class="msg-content">{{ m.content }}</div>
              <div class="msg-time">{{ m.sentAt | date:'HH:mm' }}</div>
            </div>
          </div>
        } @empty {
          <div class="empty-chat">Démarrer la conversation avec {{ selectedUser()!.nom }}</div>
        }
      </div>

      <div class="chat-footer">
        <input type="text" [(ngModel)]="newMsg" (keyup.enter)="send()" placeholder="Écrivez votre message..."/>
        <button class="btn-send" (click)="send()" [disabled]="!newMsg.trim()">Envoyer</button>
      </div>
    } @else {
      <div class="no-selection">
        <span class="big-icon">💬</span>
        <h2>Sélectionnez une conversation</h2>
        <p>Choisissez un collègue pour commencer à discuter.</p>
      </div>
    }
  </div>
</div>
  `,
  styles: [`
    .chat-container { display:flex; height:calc(100vh - 120px); background:#161b27; border:1px solid #1e2535; border-radius:12px; overflow:hidden; }
    .user-list { width:280px; border-right:1px solid #1e2535; display:flex; flex-direction:column; background:#0f1117; }
    .list-header { padding:20px; border-bottom:1px solid #1e2535; }
    .list-header h3 { font-size:18px; font-weight:800; color:#e2e8f5; }
    .list-header p { font-size:12px; color:#5a6a88; margin-top:4px; }
    .users-scroll { flex:1; overflow-y:auto; padding:10px; }
    .user-item { display:flex; align-items:center; gap:12px; padding:12px; border-radius:10px; cursor:pointer; transition:all 0.2s; margin-bottom:4px; }
    .user-item:hover { background:rgba(255,255,255,0.03); }
    .user-item.active { background:rgba(108,99,255,0.1); border:1px solid rgba(108,99,255,0.2); }
    .avatar { width:40px; height:40px; border-radius:50%; background:linear-gradient(135deg,#6c63ff,#8b84ff); display:flex; align-items:center; justify-content:center; font-weight:700; color:#fff; flex-shrink:0; }
    .user-meta { flex:1; }
    .user-name { font-size:14px; font-weight:600; color:#e2e8f5; }
    .user-type { font-size:11px; color:#5a6a88; }

    .chat-area { flex:1; display:flex; flex-direction:column; background:#161b27; }
    .chat-header { padding:15px 20px; border-bottom:1px solid #1e2535; display:flex; align-items:center; gap:12px; background:#161b27; }
    .header-name { font-size:15px; font-weight:700; color:#e2e8f5; }
    .header-status { font-size:11px; color:#43e97b; }

    .messages-area { flex:1; overflow-y:auto; padding:20px; display:flex; flex-direction:column; gap:12px; }
    .msg-wrapper { display:flex; width:100%; }
    .msg-wrapper.own { justify-content:flex-end; }
    .msg-bubble { max-width:70%; padding:10px 14px; border-radius:14px; background:#1e2535; position:relative; }
    .msg-wrapper.own .msg-bubble { background:#6c63ff; color:#fff; }
    .msg-sender { font-size:10px; font-weight:700; margin-bottom:4px; opacity:0.8; }
    .msg-content { font-size:14px; line-height:1.4; }
    .msg-time { font-size:9px; margin-top:4px; text-align:right; opacity:0.6; }

    .chat-footer { padding:15px 20px; border-top:1px solid #1e2535; display:flex; gap:12px; }
    .chat-footer input { flex:1; background:#0f1117; border:1px solid #2a3347; border-radius:8px; padding:10px 15px; color:#e2e8f5; outline:none; }
    .btn-send { background:#6c63ff; color:#fff; border:none; padding:0 20px; border-radius:8px; font-weight:700; cursor:pointer; }
    .btn-send:disabled { opacity:0.5; cursor:not-allowed; }

    .no-selection { flex:1; display:flex; flex-direction:column; align-items:center; justify-content:center; color:#5a6a88; }
    .big-icon { font-size:64px; margin-bottom:20px; }
    .empty-chat { text-align:center; color:#5a6a88; font-size:13px; margin-top:40px; }
  `]
})
export class ChatComponent implements OnInit {
  @ViewChild('scrollMe') private myScrollContainer?: ElementRef;

  users = signal<ChatUser[]>([]);
  selectedUser = signal<ChatUser | null>(null);
  messages = signal<ChatMessage[]>([]);
  newMsg = '';

  constructor(private api: ApiService, public auth: AuthService) {}

  ngOnInit() {
    this.api.getChatUsers().subscribe(u => this.users.set(u));
  }

  selectUser(u: ChatUser) {
    this.selectedUser.set(u);
    this.loadMessages();
  }

  loadMessages() {
    if (!this.selectedUser()) return;
    this.api.getConversation(this.selectedUser()!.id).subscribe(m => {
      this.messages.set(m);
      setTimeout(() => this.scrollToBottom(), 10);
    });
  }

  send() {
    if (!this.newMsg.trim() || !this.selectedUser()) return;
    this.api.sendMessage(this.selectedUser()!.id, this.newMsg).subscribe(m => {
      this.messages.update(list => [...list, m]);
      this.newMsg = '';
      setTimeout(() => this.scrollToBottom(), 10);
    });
  }

  private scrollToBottom(): void {
    try {
      this.myScrollContainer!.nativeElement.scrollTop = this.myScrollContainer!.nativeElement.scrollHeight;
    } catch(err) { }
  }
}
