import { create } from "zustand";
import { persist, createJSONStorage } from "zustand/middleware";
import type { User } from "@/types";
import { authService } from "@/services/auth";
import { tokenManager } from "@/services/api";

interface AuthState {
  user: User | null;
  isLoading: boolean;
  isAuthenticated: boolean;
  error: string | null;

  // Actions
  login: (usernameOrEmail: string, password: string) => Promise<boolean>;
  register: (username: string, email: string, password: string, phoneNumber?: string) => Promise<boolean>;
  logout: () => Promise<void>;
  fetchUser: () => Promise<void>;
  updateUser: (data: Partial<User>) => Promise<boolean>;
  clearError: () => void;
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      user: null,
      isLoading: false,
      isAuthenticated: false,
      error: null,

      login: async (usernameOrEmail, password) => {
        set({ isLoading: true, error: null });
        const result = await authService.login({ usernameOrEmail, password });

        if (result.success) {
          await get().fetchUser();
          set({ isLoading: false, isAuthenticated: true });
          return true;
        }

        set({ isLoading: false, error: result.error || "Login failed" });
        return false;
      },

      register: async (username, email, password, phoneNumber) => {
        set({ isLoading: true, error: null });
        const result = await authService.register({ username, email, password, phoneNumber });

        if (result.success) {
          await get().fetchUser();
          set({ isLoading: false, isAuthenticated: true });
          return true;
        }

        set({ isLoading: false, error: result.error || "Registration failed" });
        return false;
      },

      logout: async () => {
        set({ isLoading: true });
        await authService.logout();
        set({ user: null, isAuthenticated: false, isLoading: false });
      },

      fetchUser: async () => {
        if (!tokenManager.isAuthenticated()) {
          set({ user: null, isAuthenticated: false });
          return;
        }

        set({ isLoading: true });
        const result = await authService.getProfile();

        if (result.success && result.data) {
          set({ user: result.data, isAuthenticated: true, isLoading: false });
        } else {
          set({ user: null, isAuthenticated: false, isLoading: false });
        }
      },

      updateUser: async (data) => {
        set({ isLoading: true, error: null });
        const result = await authService.updateProfile(data);

        if (result.success && result.data) {
          set({ user: result.data, isLoading: false });
          return true;
        }

        set({ isLoading: false, error: result.error || "Update failed" });
        return false;
      },

      clearError: () => set({ error: null }),
    }),
    {
      name: "remotra-auth",
      storage: createJSONStorage(() => sessionStorage),
      partialize: (state) => ({
        isAuthenticated: state.isAuthenticated,
      }),
    }
  )
);
