import { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { myLoans } from "../api/loans";

export default function LoansPage() {
  const { token, user } = useAuth();
  const [loans, setLoans] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [err, setErr] = useState("");
  const status = (s: number) =>
    s === 0 ? "Pending" : s === 1 ? "Approved" : "Rejected";

  useEffect(() => {
    (async () => {
      try {
        setLoans(await myLoans(token!));
      } catch (e: any) {
        setErr(e.message);
      } finally {
        setLoading(false);
      }
    })();
  }, [token]);

  return (
    <div>
      <h2>My Loans</h2>
      <p>User: {user?.username}</p>
      {loading ? (
        <p>Loading...</p>
      ) : err ? (
        <p style={{ color: "red" }}>{err}</p>
      ) : (
        <>
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Amount</th>
                <th>Term</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {loans.map((l) => (
                <tr key={l.id}>
                  <td>{l.id}</td>
                  <td>{l.amount}</td>
                  <td>{l.termMonths}</td>
                  <td>{status(l.status)}</td>
                </tr>
              ))}
              {loans.length === 0 && (
                <tr>
                  <td colSpan={4}>No loans</td>
                </tr>
              )}
            </tbody>
          </table>
          <p>
            <a href="/loans/new">Request a loan</a>
          </p>
        </>
      )}
    </div>
  );
}
