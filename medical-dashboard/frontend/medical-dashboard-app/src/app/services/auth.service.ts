import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { User, SignUpRequest, LoginRequest } from '../models/user.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    console.log('[DEBUG] AuthService initialized with API URL:', this.apiUrl);
    const storedUser = localStorage.getItem('currentUser');
    if (storedUser) {
      console.log('[DEBUG] Found stored user:', JSON.parse(storedUser));
      this.currentUserSubject.next(JSON.parse(storedUser));
    }
  }

  signUp(signUpData: SignUpRequest): Observable<any> {
    console.log('[DEBUG] AuthService.signUp called with data:', signUpData);
    return this.http.post(`${this.apiUrl}/signup`, signUpData).pipe(
      tap(response => {
        console.log('[DEBUG] SignUp response received:', response);
      })
    );
  }

  login(loginData: LoginRequest): Observable<any> {
    console.log('[DEBUG] AuthService.login called with data:', loginData);
    return this.http.post(`${this.apiUrl}/login`, loginData).pipe(
      tap(response => {
        console.log('[DEBUG] Login response received:', response);
      })
    );
  }

  logout(): void {
    console.log('[DEBUG] AuthService.logout called');
    localStorage.removeItem('currentUser');
    this.currentUserSubject.next(null);
  }

  setCurrentUser(user: User): void {
    console.log('[DEBUG] AuthService.setCurrentUser called with:', user);
    // Store the actual user data
    const userData = {
      id: user.id,
      fullName: user.fullName,
      email: user.email,
      gender: user.gender,
      phoneNumber: user.phoneNumber,
      profilePicture: user.profilePicture
    };
    localStorage.setItem('currentUser', JSON.stringify(userData));
    this.currentUserSubject.next(userData as User);
  }

  getCurrentUser(): User | null {
    const user = this.currentUserSubject.value;
    console.log('[DEBUG] AuthService.getCurrentUser returning:', user);
    return user;
  }

  isAuthenticated(): boolean {
    const isAuth = this.currentUserSubject.value !== null;
    console.log('[DEBUG] AuthService.isAuthenticated returning:', isAuth);
    return isAuth;
  }

  updateProfile(userData: Partial<User>): Observable<any> {
    console.log('[DEBUG] AuthService.updateProfile called with:', userData);
    const currentUser = this.getCurrentUser();
    if (!currentUser?.id) {
      throw new Error('No user ID found');
    }
    return this.http.put(`${this.apiUrl}/profile/${currentUser.id}`, userData).pipe(
      tap(response => {
        console.log('[DEBUG] UpdateProfile response received:', response);
      })
    );
  }
}