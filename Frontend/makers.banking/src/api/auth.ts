import { http } from "./client";
export type LoginDto = { username: string; password: string };
export type LoginResponse = {
  token: string;
  user: { id: string; username: string; role: "User" | "Admin" };
};
export const login = (dto: LoginDto) =>
  http<LoginResponse>("/auth/login", {
    method: "POST",
    body: JSON.stringify(dto),
  });
export const register = (dto: LoginDto) =>
  http<LoginResponse>("/auth/register", {
    method: "POST",
    body: JSON.stringify(dto),
  });
