import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

export default function Navbar() {
  const { user, logout } = useAuth();
  return (
    <div
      style={{
        display: "flex",
        justifyContent: "space-between",
        alignItems: "center",
        marginBottom: 12,
      }}
    >
      <div style={{ display: "flex", gap: 12 }}>
        <Link to="/">Home</Link>
        {user && <Link to="/loans">My Loans</Link>}
        {user?.role === "User" && <Link to="/loans/new">Request</Link>}
        {user?.role === "Admin" && <Link to="/admin">Admin</Link>}
      </div>
      <div>
        {!user ? (
          <>
            <Link to="/login">Login</Link> |{" "}
            <Link to="/register">Register</Link>
          </>
        ) : (
          <>
            <span style={{ marginRight: 10 }}>
              Hi, {user.username} ({user.role})
            </span>
            <button onClick={logout}>Logout</button>
          </>
        )}
      </div>
    </div>
  );
}
