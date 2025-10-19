# 📋 Instruções de Instalação e Execução

## 🎯 Visão Geral

Este sistema CRUD completo foi desenvolvido com:
- **Backend:** C# .NET 8 + SQL Server
- **Frontend:** React + Bootstrap
- **Banco:** SQL Server (LocalDB)

## 🚀 Passo a Passo para Executar

### 1. Pré-requisitos

Certifique-se de ter instalado:
- ✅ **.NET 8 SDK** - [Download aqui](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ **Node.js 16+** - [Download aqui](https://nodejs.org/)
- ✅ **SQL Server** ou **SQL Server LocalDB** (já vem com Visual Studio)
- ✅ **Visual Studio 2022** ou **VS Code** (recomendado)

### 2. Executar o Backend (API)

```bash
# 1. Abra o terminal na pasta do projeto
cd PessoaCRUD.API

# 2. Restaure os pacotes NuGet
dotnet restore

# 3. Execute a aplicação
dotnet run
```

**✅ Sucesso se aparecer:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7000
```

**🌐 Acesse:**
- **API:** https://localhost:7000
- **Swagger:** https://localhost:7000/swagger

### 3. Executar o Frontend (React)

```bash
# 1. Abra um NOVO terminal na pasta do frontend
cd pessoa-crud-frontend

# 2. Instale as dependências (primeira vez)
npm install

# 3. Execute a aplicação
npm start
```

**✅ Sucesso se aparecer:**
```
Local:            http://localhost:3000
On Your Network:  http://192.168.x.x:3000
```

**🌐 Acesse:** http://localhost:3000

### 4. Fazer Login

Use as credenciais padrão:
- **Email:** admin@admin.com
- **Senha:** admin123

## 🔧 Scripts de Automação

### Windows
```bash
# Backend
start-backend.bat

# Frontend
cd pessoa-crud-frontend
start.bat
```

### Linux/Mac
```bash
# Backend
chmod +x start-backend.sh
./start-backend.sh

# Frontend
cd pessoa-crud-frontend
chmod +x start.sh
./start.sh
```

## 🗄️ Configuração do Banco de Dados

O sistema usa **SQL Server LocalDB** por padrão. O banco é criado automaticamente na primeira execução.

**String de conexão atual:**
```
Server=(localdb)\mssqllocaldb;Database=PessoaCRUD;Trusted_Connection=true
```

**Para usar SQL Server completo:**
1. Edite `appsettings.json`
2. Altere a string de conexão:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SEU_SERVIDOR;Database=PessoaCRUD;User Id=SEU_USUARIO;Password=SUA_SENHA;"
  }
}
```

## 🎨 Funcionalidades do Sistema

### ✅ Sistema de Login
- Autenticação JWT segura
- Proteção de rotas
- Logout automático

### ✅ Gerenciamento de Pessoas
- **Cadastrar** novas pessoas
- **Listar** com paginação
- **Filtrar** por nome, CPF, cidade
- **Editar** dados existentes
- **Excluir** com confirmação

### ✅ Integração com CEP
- Busca automática de endereço
- Preenchimento automático
- Validação de formato

### ✅ Interface Responsiva
- Design adaptável
- Bootstrap 5
- Ícones intuitivos
- Loading states

## 🐛 Solução de Problemas

### Erro: "Cannot connect to database"
```bash
# Verifique se o SQL Server está rodando
# Ou use LocalDB:
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

### Erro: "Port 3000 is already in use"
```bash
# Pare outros processos na porta 3000
# Ou use uma porta diferente:
set PORT=3001 && npm start
```

### Erro: "CORS policy"
- Verifique se o backend está rodando em https://localhost:7000
- O CORS está configurado para aceitar http://localhost:3000

### Erro: "Module not found"
```bash
# Reinstale as dependências
cd pessoa-crud-frontend
rm -rf node_modules package-lock.json
npm install
```

## 📱 Testando o Sistema

1. **Login:** Use admin@admin.com / admin123
2. **Cadastrar:** Clique em "Nova Pessoa"
3. **Filtrar:** Use os filtros na parte superior
4. **Editar:** Clique no ícone de lápis
5. **Excluir:** Clique no ícone de lixeira
6. **CEP:** Digite um CEP válido para preenchimento automático

## 🎯 Dados de Teste

**CEPs válidos para teste:**
- 01310-100 (Av. Paulista, São Paulo)
- 20040-020 (Centro, Rio de Janeiro)
- 40070-110 (Centro, Salvador)

## 📞 Suporte

Se encontrar problemas:
1. Verifique se todos os pré-requisitos estão instalados
2. Confirme se as portas 3000 e 7000 estão livres
3. Verifique os logs no console
4. Teste a API diretamente no Swagger

---

**🎉 Sistema pronto para uso!**
