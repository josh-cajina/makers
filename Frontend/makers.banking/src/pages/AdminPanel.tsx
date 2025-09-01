import { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { allLoans, approveLoan, rejectLoan } from "../api/loans";

export default function AdminPanel() {
  const { token, user } = useAuth();
  const [loans, setLoans] = useState<any[]>([]);
  const [err, setErr] = useState("");
  const status = (s: number) =>
    s === 0 ? "Pending" : s === 1 ? "Approved" : "Rejected";

  const load = async () => {
    try {
      setLoans(await allLoans(token!));
    } catch (e: any) {
      setErr(e.message);
    }
  };
  useEffect(() => {
    load();
  }, [token]);

  const act = async (id: string, a: "approve" | "reject") => {
    try {
      if (a === "approve") await approveLoan(token!, id);
      else await rejectLoan(token!, id);
      setLoans((x) =>
        x.map((l) =>
          l.id === id ? { ...l, status: a === "approve" ? 1 : 2 } : l
        )
      );
    } catch (e: any) {
      alert(e.message);
    }
  };

  return (
    <div>
      <h2>Admin Panel</h2>
      <p>Admin: {user?.username}</p>
      {err && <p style={{ color: "red" }}>{err}</p>}
      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>User</th>
            <th>Amount</th>
            <th>Term</th>
            <th>Status</th>
            <th>Action</th>
          </tr>
        </thead>
        <tbody>
          {loans.map((l) => (
            <tr key={l.id}>
              <td>{l.id}</td>
              <td>{l.user?.username ?? l.userId}</td>
              <td>{l.amount}</td>
              <td>{l.termMonths}</td>
              <td>{status(l.status)}</td>
              <td>
                {l.status === 0 ? (
                  <>
                    <button onClick={() => act(l.id, "approve")}>
                      Approve
                    </button>{" "}
                    <button onClick={() => act(l.id, "reject")}>Reject</button>
                  </>
                ) : (
                  <i>—</i>
                )}
              </td>
            </tr>
          ))}
          {loans.length === 0 && (
            <tr>
              <td colSpan={6}>No data</td>
            </tr>
          )}
        </tbody>
      </table>
      <button onClick={load}>Refresh</button>
    </div>
  );
}
