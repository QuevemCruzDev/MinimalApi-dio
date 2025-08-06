# 📘 MinimalApi-Desafio de Projeto DiO - API com ASP.NET Core

API desenvolvida com ASP.NET Core (Minimal API), utilizando Entity Framework Core com MySQL e autenticação JWT.

## 🚀 Endpoints

### ✅ `GET /`
Retorna um JSON com informações básicas da aplicação.

---

## 🔐 Endpoints de Autenticação

### 🔒 `POST /administradores/login`
Realiza o login e retorna um token JWT.

**Body:**
```json
{
  "email": "admin@admin.com",
  "senha": "123456"
}
```

**Resposta esperada:**
```json
{
  "token": "<jwt_token>"
}
```

---

## 👤 Endpoints de Administradores

### 📄 `GET /administradores?pagina={n}`
Retorna lista paginada de administradores.

### 📄 `GET /administradores/{id}`
Retorna um administrador por ID.

### ➕ `POST /administradores`
Cadastra um novo administrador.

**Body:**
```json
{
  "nome": "João",
  "email": "joao@email.com",
  "senha": "123456"
}
```

### ✏️ `PUT /administradores/{id}`
Atualiza dados de um administrador existente.

**Body:**
```json
{
  "id": 1,
  "nome": "João Atualizado",
  "email": "joao@email.com",
  "senha": "novaSenha"
}
```

### ❌ `DELETE /administradores/{id}`
Exclui um administrador pelo ID.

---

## 🚗 Endpoints de Veículos

### ➕ `POST /veiculos`
Cadastra um novo veículo.

**Body:**
```json
{
  "modelo": "Civic",
  "marca": "Honda",
  "placa": "XYZ-1234"
}
```

### 📄 `GET /veiculos?pagina={n}`
Lista veículos com paginação.

### 🔍 `GET /veiculos/{id}`
Busca um veículo por ID.

### ✏️ `PUT /veiculos/{id}`
Atualiza um veículo.

**Body:**
```json
{
  "modelo": "Civic",
  "marca": "Honda",
  "placa": "XYZ-5678"
}
```

### ❌ `DELETE /veiculos/{id}`
Remove um veículo.

---

## 🔐 Autenticação

A autenticação utiliza JWT. Após o login, use o token em chamadas protegidas:

```
Authorization: Bearer <seu_token>
```