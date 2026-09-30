export interface LoginRequest { 
    email: string; 
    password: string; 
} 

export interface LoginResponse { 
    userId: string; 
    email: string; 
    displayName: string; 
    accessToken: string; 
    expiresInMinutes: number; 
} 

export interface RegisterRequest { 
    email: string; 
    displayName: string; 
    password: string; 
} 

export interface RegisterResponse { 
    userId: string; 
    email: string; 
    displayName: string; 
    accessToken: string; 
    expiresInMinutes: number; 
} 

export interface CurrentUser { 
    id: string; 
    email: string; 
    displayName: string; 
    isActive: boolean; 
} 