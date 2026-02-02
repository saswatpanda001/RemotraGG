import { AxiosError } from "axios";
import api, { tokenManager } from "./api";
import type { User, LoginRequest, RegisterRequest, AuthTokens, ApiResponse } from "@/types";

interface ApiErrorResponse {
  error?: string;
  message?: string;
}

function getErrorMessage(error: unknown, defaultMessage: string): string {
  if (error instanceof AxiosError) {
    const data = error.response?.data as ApiErrorResponse | undefined;
    return data?.error || data?.message || defaultMessage;
  }
  return defaultMessage;
}

export const authService = {
  async login(credentials: LoginRequest): Promise<ApiResponse<AuthTokens>> {
    try {
      const response = await api.post<AuthTokens>("/auth/login", credentials);
      const { accessToken, refreshToken, expiresAt } = response.data;
      tokenManager.setTokens(accessToken, refreshToken, expiresAt);
      return { data: response.data, success: true };
    } catch (error) {
      return {
        error: getErrorMessage(error, "Login failed"),
        success: false,
      };
    }
  },

  async register(data: RegisterRequest): Promise<ApiResponse<AuthTokens>> {
    try {
      const response = await api.post<AuthTokens>("/auth/register", data);
      const { accessToken, refreshToken, expiresAt } = response.data;
      tokenManager.setTokens(accessToken, refreshToken, expiresAt);
      return { data: response.data, success: true };
    } catch (error) {
      return {
        error: getErrorMessage(error, "Registration failed"),
        success: false,
      };
    }
  },

  async logout(): Promise<void> {
    try {
      const refreshToken = tokenManager.getRefreshToken();
      if (refreshToken) {
        await api.post("/auth/logout", { refreshToken });
      }
    } catch {
      // Ignore logout errors
    } finally {
      tokenManager.clearTokens();
    }
  },

  async getProfile(): Promise<ApiResponse<User>> {
    try {
      const response = await api.get<User>("/users/me");
      return { data: response.data, success: true };
    } catch (error) {
      return {
        error: getErrorMessage(error, "Failed to fetch profile"),
        success: false,
      };
    }
  },

  async updateProfile(data: Partial<User>): Promise<ApiResponse<User>> {
    try {
      const response = await api.put<User>("/users/me", data);
      return { data: response.data, success: true };
    } catch (error) {
      return {
        error: getErrorMessage(error, "Failed to update profile"),
        success: false,
      };
    }
  },

  async requestPasswordReset(email: string): Promise<ApiResponse<void>> {
    try {
      await api.post("/auth/forgot-password", { email });
      return { success: true };
    } catch (error) {
      return {
        error: getErrorMessage(error, "Failed to request password reset"),
        success: false,
      };
    }
  },

  async resetPassword(token: string, newPassword: string): Promise<ApiResponse<void>> {
    try {
      await api.post("/auth/reset-password", { token, newPassword });
      return { success: true };
    } catch (error) {
      return {
        error: getErrorMessage(error, "Failed to reset password"),
        success: false,
      };
    }
  },

  isAuthenticated(): boolean {
    return tokenManager.isAuthenticated();
  },
};
