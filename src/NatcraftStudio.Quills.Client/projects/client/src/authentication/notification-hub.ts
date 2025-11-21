import { inject, Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject, take } from 'rxjs';
import { CAMPAIGN_API_BASE_URL, SentInviteResponse } from '../apis/game/campaigns';
import { AuthService } from '@auth0/auth0-angular';

@Injectable({ providedIn: 'root' })
export class NotificationHubService {
  private connection?: signalR.HubConnection;

  private readonly apiUrl = inject(CAMPAIGN_API_BASE_URL);
  private readonly auth = inject(AuthService);

  private readonly sentInvitesSubject$ = new Subject<SentInviteResponse>();
  public readonly sentInvites$ = this.sentInvitesSubject$.asObservable();

  start(): void {
    // already started
    if (this.connection) {
      return;
    }

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.apiUrl}/hubs/notifications`, {
        // If you later secure the hub with JWT, plug the access token here:
        // accessTokenFactory: () => this.auth.getAccessTokenSilently().toPromise()
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.registerHandlers();

    this.connection
      .start()
      .then(() => {
        console.log('[SignalR] NotificationsHub connected');

        // get Auth0 user once and subscribe to their email group
        this.auth.user$.pipe(take(1)).subscribe(user => {
          const email = user?.email;

          if (!email) {
            console.warn('[SignalR] No email on Auth0 user – cannot subscribe to email group');
            return;
          }

          this.connection!
            .invoke('SubscribeToEmail', email)
            .then(() => {
              console.log('[SignalR] Subscribed to email group:', email);
            })
            .catch(err => {
              console.error('[SignalR] SubscribeToEmail failed', err);
            });
        });
      })
      .catch(error => {
        console.error('[SignalR] Connection failed', error);
      });
  }

  stop(): void {
    if (!this.connection) {
      return;
    }

    this.connection
      .stop()
      .catch(err => console.error('[SignalR] Error stopping connection', err))
      .finally(() => {
        this.connection = undefined;
      });
  }

  private registerHandlers(): void {
    if (!this.connection) {
      return;
    }

    this.connection.on('inviteSent', (payload: SentInviteResponse) => {
      console.log('[SignalR] inviteSent received', payload);
      this.sentInvitesSubject$.next(payload);
    });
  }
}
