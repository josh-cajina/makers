import { http } from "./client";
export type Loan = {
  id: string;
  amount: number;
  termMonths: number;
  status: number;
  userId?: string;
  user?: { username: string };
};
export const myLoans = (token: string) => http<Loan[]>("/loans/my", {}, token);
export const requestLoan = (
  token: string,
  amount: number,
  termMonths: number
) =>
  http<Loan>(
    "/loans/request",
    { method: "POST", body: JSON.stringify({ amount, termMonths }) },
    token
  );
export const allLoans = (token: string) =>
  http<Loan[]>("/loans/all", {}, token);
export const approveLoan = (token: string, id: string) =>
  http(`/loans/${id}/approve`, { method: "POST" }, token);
export const rejectLoan = (token: string, id: string) =>
  http(`/loans/${id}/reject`, { method: "POST" }, token);
