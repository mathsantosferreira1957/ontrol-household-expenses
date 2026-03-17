import { Navigate, Outlet } from "react-router-dom";
import { getToken } from "../../../services/storage/authStorage";

export function ProtectedRoute() {
  const token = getToken();

  return token ? <Outlet /> : <Navigate to="/" replace />;
}