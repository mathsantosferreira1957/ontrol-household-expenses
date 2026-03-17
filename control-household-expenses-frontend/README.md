# 📊 ControlHouseholdExpenses - Frontend

## 📌 Visão Geral
O **ControlHouseholdExpenses** é uma aplicação web para controle de gastos residenciais que permite o gerenciamento de pessoas, categorias e transações (receitas e despesas), além de apresentar indicadores financeiros em um dashboard interativo. O projeto foi desenvolvido com foco em organização de código, escalabilidade e boas práticas de desenvolvimento full stack.

---

## 🚀 Tecnologias Utilizadas
Frontend:
- React + TypeScript
- Vite
- React Query (TanStack Query)
- React Hook Form
- Zod (validação)
- CSS puro (customizado)
- React Hot Toast (notificações)

Backend (integração):
- API REST em .NET
- Autenticação JWT

---

## 🧱 Arquitetura do Projeto
A aplicação segue arquitetura baseada em features, separando responsabilidades por domínio:

src/
├── components/
│   ├── layout/
│   └── ui/
├── features/
│   ├── auth/
│   ├── people/
│   ├── category/
│   ├── transaction/
│   └── dashboard/
├── services/
│   └── api/
├── styles/
└── main.tsx

Cada feature contém:
components, hooks, pages, schema, services, styles e types.

---

## 🔐 Autenticação
A aplicação utiliza JWT.

Fluxo:
1. Usuário faz login
2. Backend retorna token
3. Token é salvo no localStorage
4. Todas requisições enviam automaticamente o token

Header utilizado:
Authorization: Bearer {token}

Rotas protegidas bloqueiam acesso sem autenticação.

---

## 🌐 Cliente HTTP
Centralizado em:
src/services/api/http.ts

Responsabilidades:
- Injetar token automaticamente
- Tratar erros do backend
- Suportar retorno JSON e texto puro

Tratamento de erro:
throw new Error(errorMessage)

Exibição:
toast.error(error.message)

---

## 📊 Módulos do Sistema

### 👤 People
- Cadastro de pessoas
- Listagem paginada
- Filtros por código, nome e status

---

### 🏷️ Category
- Cadastro de categorias
- Tipos: Receita, Despesa ou Ambos
- Listagem paginada
- Filtros

---

### 💰 Transaction
- Criar, editar e excluir transações
- Listagem com paginação
- Filtros avançados

Filtros disponíveis:
- Código
- Descrição
- Valor mínimo e máximo
- Tipo
- Categoria
- Pessoa

Regras:
- Menores de idade só podem ter despesas
- Categoria deve ser compatível com o tipo da transação

---

### 📈 Dashboard
Funcionalidades:
- Cards de resumo (receitas, despesas, saldo)
- Últimas transações
- Totais por pessoa
- Totais por categoria

Endpoints utilizados:
GET /Transaction/totals  
GET /Transaction/last-hour  
GET /Transaction/totals-by-people  
GET /Transaction/totals-by-category  

---

## 🔄 Gerenciamento de Estado
Utiliza React Query para:
- Cache de dados
- Atualização automática
- Sincronização com backend

Exemplo:
queryClient.invalidateQueries(["transactions"]);
queryClient.invalidateQueries(["transactions", "totals"]);

---

## 🧾 Validação de Formulários
Utiliza Zod + React Hook Form

Exemplo:
- description obrigatório (máx 400)
- value maior que 0
- categoryId obrigatório
- peopleId obrigatório

---

## 🎨 Interface
- Layout responsivo
- Sidebar fixa
- Dashboard com abas
- Tela de login com branding
- Componentes reutilizáveis (DataGrid, filtros, modais)

---

## ⚙️ Como Rodar o Projeto

Pré-requisitos:
- Node.js 18+
- Backend .NET rodando

1. Clonar repositório:
git clone <url-do-repositorio>

2. Entrar na pasta:
cd control-household-expenses-frontend

3. Instalar dependências:
npm install

4. Configurar API:
Editar arquivo:
src/services/api/http.ts

Definir:
const BASE_URL = "https://localhost:7284/api";

5. Rodar aplicação:
npm run dev

6. Acessar:
http://localhost:5173

---

## ⚠️ Observações
- Backend deve estar ativo
- JWT obrigatório
- Erros do backend são exibidos diretamente via toast
- Projeto segue padrão modular para facilitar manutenção

---

## 🎯 Diferenciais
- Arquitetura organizada por domínio
- Integração completa com backend
- Tratamento real de erros
- UX moderna
- Componentização e reutilização
- Uso de boas práticas modernas (React Query + Zod)

---

## 👨‍💻 Autor
Matheus Ferreira  
Desenvolvedor Full Stack (.NET + React)