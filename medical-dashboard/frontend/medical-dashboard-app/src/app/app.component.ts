import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DebuggerComponent } from './components/debugger/debugger.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, DebuggerComponent],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'medical-dashboard-app';
}