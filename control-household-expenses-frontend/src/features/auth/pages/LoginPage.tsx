import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import toast from "react-hot-toast";

import AuthLayout from "../components/AuthLayout";
import { loginSchema, type LoginFormData } from "../schemas/login.schema";
import { loginUser } from "../services/auth.service";
import { saveToken } from "../../../services/storage/authStorage";
import "../styles/auth.css";

function LoginPage() {
  const [serverError, setServerError] = useState("");
  const navigate = useNavigate();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormData>({
    resolver: zodResolver(loginSchema),
  });

  async function onSubmit(data: LoginFormData) {
    try {
      setServerError("");

      const response = await loginUser(data);

      if (!response?.token) {
        throw new Error("Token não retornado pela API");
      }

      saveToken(response.token);

      localStorage.setItem("user", JSON.stringify({
        nome: response.nome,
        username: response.username,
        email: response.email
      }));

      toast.success("Login realizado com sucesso!");
      navigate("/dashboard", { replace: true });
    } catch (error) {
      setServerError("Login ou senha inválidos");
      toast.error("Login ou senha inválidos");
    }
  }

  return (
    <AuthLayout>
      <div className="auth-form-wrapper">
        <h1 className="auth-title">Entrar</h1>
        <p className="auth-subtitle">Acesse sua conta para continuar</p>

        <form onSubmit={handleSubmit(onSubmit)} className="auth-form">
          <div className="auth-field">
            <label htmlFor="login">Login</label>
            <input
              id="login"
              type="text"
              placeholder="Digite seu login"
              {...register("login")}
            />
            {errors.login && (
              <span className="auth-error">{errors.login.message}</span>
            )}
          </div>

          <div className="auth-field">
            <label htmlFor="senha">Senha</label>
            <input
              id="senha"
              type="password"
              placeholder="Digite sua senha"
              {...register("senha")}
            />
            {errors.senha && (
              <span className="auth-error">{errors.senha.message}</span>
            )}
          </div>

          {serverError && <p className="auth-error">{serverError}</p>}

          <button className="auth-button" type="submit" disabled={isSubmitting}>
            {isSubmitting ? (
              <span className="auth-button-content">
                <span className="auth-spinner"></span>
                Entrando...
              </span>
            ) : (
              "Entrar"
            )}
          </button>
        </form>

        <div className="auth-link">
          Não tem conta? <Link to="/register">Criar conta</Link>
        </div>
      </div>
    </AuthLayout>
  );
}

export default LoginPage;