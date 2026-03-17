import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Link, useNavigate } from "react-router-dom";
import toast from "react-hot-toast";
import AuthLayout from "../components/AuthLayout";
import { registerSchema, type RegisterFormData } from "../schemas/register.schema";
import { registerUser } from "../services/register.service";
import "../styles/auth.css";

function RegisterPage() {
  const navigate = useNavigate();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
    reset,
  } = useForm<RegisterFormData>({
    resolver: zodResolver(registerSchema),
  });

  async function onSubmit(data: RegisterFormData) {
    try {
      await registerUser({
        nome: data.nome,
        username: data.username,
        email: data.email,
        senha: data.senha,
      });

      toast.success("Conta criada com sucesso!");
      reset();

      setTimeout(() => {
        navigate("/", { replace: true });
      }, 1500);
    } catch (error) {
      toast.error("Não foi possível criar a conta. Verifique os dados informados.");
    }
  }

  return (
    <AuthLayout>
      <h1 className="auth-title">Criar conta</h1>

      <p className="auth-subtitle">
        Preencha os dados para criar sua conta
      </p>

      <form onSubmit={handleSubmit(onSubmit)}>
        <div className="auth-field">
          <label htmlFor="nome">Nome</label>
          <input
            id="nome"
            type="text"
            placeholder="Informe seu nome"
            maxLength={100}
            {...register("nome")}
          />
          {errors.nome && (
            <span className="auth-error">{errors.nome.message}</span>
          )}
        </div>

        <div className="auth-field">
          <label htmlFor="username">Username</label>
          <input
            id="username"
            type="text"
            placeholder="Informe seu username"
            maxLength={30}
            {...register("username")}
          />
          {errors.username && (
            <span className="auth-error">{errors.username.message}</span>
          )}
        </div>

        <div className="auth-field">
          <label htmlFor="email">E-mail</label>
          <input
            id="email"
            type="email"
            placeholder="Informe seu e-mail"
            maxLength={100}
            {...register("email")}
          />
          {errors.email && (
            <span className="auth-error">{errors.email.message}</span>
          )}
        </div>

        <div className="auth-field">
          <label htmlFor="senha">Senha</label>
          <input
            id="senha"
            type="password"
            placeholder="Informe sua senha"
            maxLength={30}
            {...register("senha")}
          />
          {errors.senha && (
            <span className="auth-error">{errors.senha.message}</span>
          )}
        </div>

        <button className="auth-button" type="submit" disabled={isSubmitting}>
          {isSubmitting ? (
            <span className="auth-button-content">
              <span className="auth-spinner"></span>
              Criando conta...
            </span>
          ) : (
            "Criar conta"
          )}
        </button>
      </form>

      <div className="auth-link">
        Já possui conta? <Link to="/">Fazer login</Link>
      </div>
    </AuthLayout>
  );
}

export default RegisterPage;