import { useState } from "react";
import { useAuth } from "../context/AuthContext";
import { requestLoan } from "../api/loans";
import { useNavigate } from "react-router-dom";

export default function LoanRequestPage() {
  const { token } = useAuth();
  const nav = useNavigate();
  const [amount, setAmount] = useState(1000);
  const [term, setTerm] = useState(12);
  const [err, setErr] = useState("");

  const submit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErr("");
    try {
      await requestLoan(token!, amount, term);
      nav("/loans");
    } catch (e: any) {
      setErr(e.message);
    }
  };

  return (
    <div>
      <h2>Request Loan</h2>
      <form onSubmit={submit}>
        <div>
          <label>Amount</label>
          <input
            type="number"
            min={1}
            value={amount}
            onChange={(e) => setAmount(+e.target.value)}
          />
        </div>
        <div>
          <label>Term (months)</label>
          <input
            type="number"
            min={1}
            value={term}
            onChange={(e) => setTerm(+e.target.value)}
          />
        </div>
        {err && <p style={{ color: "red" }}>{err}</p>}
        <button>Submit</button>
        <button type="button" onClick={() => nav("/loans")}>
          Cancel
        </button>
      </form>
    </div>
  );
}
