# Control Household Expenses

Sistema completo para controle de gastos residenciais, permitindo gerenciamento de pessoas, categorias e transações financeiras.

---

## 🚀 Tecnologias Utilizadas

### Frontend

* React
* TypeScript
* Vite
* CSS

### Backend

* .NET (C#)
* Entity Framework
* API REST

### Outros

* JWT (Autenticação)
* Swagger (Documentação da API)
* SQL Server (Banco de Dados)

---

## 📂 Estrutura do Projeto

```bash
ControlHouseholdExpenses/ (Backend)
control-household-expenses-frontend/ (Frontend)
```

---

## ⚙️ Como Rodar o Projeto

### 🔹 Backend

```bash
cd ControlHouseholdExpenses
dotnet restore
dotnet run
```

A API estará disponível em:

```
https://localhost:5001
```

---

### 🔹 Frontend

```bash
cd control-household-expenses-frontend
npm install
npm run dev
```

A aplicação estará disponível em:

```
http://localhost:5173
```

---

## 📌 Funcionalidades

* Cadastro de pessoas
* Cadastro de categorias
* Cadastro de transações
* Listagem com paginação
* Filtros de busca
* Dashboard com totais financeiros
* Autenticação com JWT

---

## ⚠️ Regras de Negócio

* Menores de 18 anos só podem cadastrar **despesas**
* O valor da transação deve ser **positivo**
* A categoria deve respeitar o tipo da transação (receita/despesa)
* A descrição deve ter no máximo 400 caracteres

---

## 📊 Melhorias Futuras

* Testes automatizados
* Deploy em nuvem
* Dashboard com gráficos
* Exportação de dados

---

## 👨‍💻 Autor

Matheus Ferreira
