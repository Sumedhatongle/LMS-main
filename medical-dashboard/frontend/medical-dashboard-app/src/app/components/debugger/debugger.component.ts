import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-debugger',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="debug-panel" *ngIf="showDebugger">
      <div class="debug-header">
        🐛 Debug Console
        <button (click)="toggleDebugger()" class="close-btn">×</button>
      </div>
      <div class="debug-content">
        <div *ngFor="let log of debugLogs" [class]="'log-' + log.type">
          <span class="timestamp">{{log.timestamp}}</span>
          <span class="message">{{log.message}}</span>
        </div>
      </div>
      <div class="debug-controls">
        <button (click)="clearLogs()">Clear</button>
        <button (click)="testAPI()">Test API</button>
      </div>
    </div>
    <button class="debug-toggle" (click)="toggleDebugger()" *ngIf="!showDebugger">
      🐛 Debug
    </button>
  `,
  styles: [`
    .debug-panel {
      position: fixed;
      bottom: 20px;
      right: 20px;
      width: 400px;
      height: 300px;
      background: #1e1e1e;
      color: #fff;
      border: 1px solid #333;
      border-radius: 8px;
      z-index: 9999;
      font-family: monospace;
      font-size: 12px;
    }
    .debug-header {
      background: #333;
      padding: 10px;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .debug-content {
      height: 200px;
      overflow-y: auto;
      padding: 10px;
    }
    .debug-controls {
      padding: 10px;
      border-top: 1px solid #333;
    }
    .debug-controls button {
      margin-right: 10px;
      padding: 5px 10px;
      background: #007acc;
      color: white;
      border: none;
      border-radius: 4px;
      cursor: pointer;
    }
    .close-btn {
      background: #f44747;
      color: white;
      border: none;
      border-radius: 50%;
      width: 25px;
      height: 25px;
      cursor: pointer;
    }
    .debug-toggle {
      position: fixed;
      bottom: 20px;
      right: 20px;
      background: #007acc;
      color: white;
      border: none;
      padding: 10px;
      border-radius: 8px;
      cursor: pointer;
      z-index: 9999;
    }
    .log-info { color: #9cdcfe; }
    .log-success { color: #4ec9b0; }
    .log-error { color: #f44747; }
    .log-warning { color: #ffcc02; }
    .timestamp { color: #808080; margin-right: 10px; }
  `]
})
export class DebuggerComponent {
  showDebugger = false;
  debugLogs: any[] = [];

  constructor() {
    this.log('Debugger initialized', 'info');
  }

  toggleDebugger() {
    this.showDebugger = !this.showDebugger;
  }

  log(message: string, type: 'info' | 'success' | 'error' | 'warning' = 'info') {
    this.debugLogs.push({
      message,
      type,
      timestamp: new Date().toLocaleTimeString()
    });
    console.log(`[DEBUG] ${message}`);
  }

  clearLogs() {
    this.debugLogs = [];
  }

  async testAPI() {
    this.log('Testing API connection...', 'info');
    try {
      const response = await fetch('http://localhost:5219/api/auth');
      const data = await response.json();
      this.log(`API Response: ${data.message}`, 'success');
    } catch (error) {
      this.log(`API Error: ${error}`, 'error');
    }
  }
}