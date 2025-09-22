import { Component } from '@angular/core';
import { InfobarService } from '../../../../../../shared/natcraft-ui/src/lib/toolbars/infobar/infobar.service';
import { AuthenticationManagerService } from '@shared/natcraft-auth';
import { QuickLinksWidget } from '@shared/natcraft-ui';

@Component({
  selector: 'app-user-invite-list-page',
  imports: [],
  templateUrl: './user-invite-list-page.html',
  styleUrl: './user-invite-list-page.scss'
})
export class UserInviteListPage {
  constructor(private infobar: InfobarService) {}

  ngOnInit(): void {
    
  }
}
