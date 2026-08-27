export interface LoginRequest {
  phoneOrEmail: string;
  password: string; 
}

export interface RegisterRequest {
  fullName: string;
  phone: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  message: string;
}

// --- NEW: Interface for the Reset Password payload ---
export interface ResetPasswordRequest {
  email: string;
  token: string;
  newPassword: string;
}