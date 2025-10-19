# Sistema CRUD - Cadastro de Pessoas

Sistema completo para cadastro e gerenciamento de pessoas, desenvolvido com **React** (frontend) e **C# .NET 8** (backend), utilizando **SQL Server** como banco de dados.

## 🚀 Funcionalidades

### Frontend (React + Bootstrap)
- ✅ **Sistema de Login** com JWT
- ✅ **Interface Responsiva** com Bootstrap 5
- ✅ **Listagem de Pessoas** com paginação
- ✅ **Filtros Avançados** (nome, CPF, cidade)
- ✅ **Cadastro e Edição** de pessoas
- ✅ **Exclusão** com confirmação
- ✅ **Integração com ViaCEP** para busca automática de endereço
- ✅ **Validação de Formulários** em tempo real
- ✅ **Tratamento de Erros** e feedback visual

### Backend (C# .NET 8)
- ✅ **API RESTful** com ASP.NET Core
- ✅ **Autenticação JWT** segura
- ✅ **Entity Framework Core** com SQL Server
- ✅ **Validação de Dados** com Data Annotations
- ✅ **Swagger/OpenAPI** para documentação
- ✅ **CORS** configurado para frontend
- ✅ **Paginação** e filtros otimizados
- ✅ **Tratamento de Exceções** global

## 🛠️ Tecnologias Utilizadas

### Frontend
- **React 18** - Biblioteca para interface
- **React Router DOM** - Roteamento
- **Bootstrap 5** - Framework CSS
- **Bootstrap Icons** - Ícones
- **Axios** - Cliente HTTP
- **Context API** - Gerenciamento de estado

### Backend
- **.NET 8** - Framework principal
- **ASP.NET Core** - API Web
- **Entity Framework Core** - ORM
- **SQL Server** - Banco de dados
- **JWT Bearer** - Autenticação
- **BCrypt** - Hash de senhas
- **Swagger** - Documentação da API

## 📋 Pré-requisitos

- **Node.js** 16+ (para o frontend)
- **.NET 8 SDK** (para o backend)
- **SQL Server** ou **SQL Server LocalDB**
- **Visual Studio** ou **VS Code** (recomendado)

## 🚀 Como Executar

### 1. Backend (API)

```bash
# Navegue para a pasta do backend
cd PessoaCRUD.API

# Restaure os pacotes
dotnet restore

# Execute a aplicação
dotnet run
```

**Ou use o script:**
- **Windows:** `start-backend.bat`
- **Linux/Mac:** `./start-backend.sh`

A API estará disponível em:
- **API:** https://localhost:7000
- **Swagger:** https://localhost:7000/swagger

### 2. Frontend (React)

```bash
# Navegue para a pasta do frontend
cd pessoa-crud-frontend

# Instale as dependências
npm install

# Execute a aplicação
npm start
```

**Ou use o script:**
- **Windows:** `start.bat`
- **Linux/Mac:** `./start.sh`

O frontend estará disponível em: http://localhost:3000

## 🔐 Credenciais Padrão

- **Email:** admin@admin.com
- **Senha:** admin123

## 📁 Estrutura do Projeto

```
Sistema-CRUD/
├── PessoaCRUD.API/              # Backend C#
│   ├── Controllers/             # Controladores da API
│   ├── Models/                  # Modelos de dados
│   ├── Data/                    # Contexto do Entity Framework
│   ├── Services/                # Serviços de negócio
│   └── Program.cs               # Configuração da aplicação
├── pessoa-crud-frontend/        # Frontend React
│   ├── src/
│   │   ├── components/          # Componentes React
│   │   ├── contexts/            # Contextos (Auth)
│   │   ├── services/            # Serviços de API
│   │   └── App.js               # Aplicação principal
│   └── public/                  # Arquivos públicos
└── README.md                    # Este arquivo
```

## 🎯 Funcionalidades Detalhadas

### Sistema de Autenticação
- Login seguro com JWT
- Proteção de rotas
- Logout automático em caso de token expirado
- Usuário padrão pré-cadastrado

### Gerenciamento de Pessoas
- **Campos:** Nome, CPF, Email, Telefone, Endereço completo
- **Validações:** CPF, Email, CEP, campos obrigatórios
- **Filtros:** Por nome, CPF ou cidade
- **Paginação:** 5, 10, 20 ou 50 itens por página
- **CRUD Completo:** Criar, Ler, Atualizar, Excluir

### Integração com CEP
- Busca automática de endereço via ViaCEP
- Preenchimento automático de logradouro, bairro, cidade e estado
- Validação de formato de CEP

### Interface Responsiva
- Design adaptável para desktop, tablet e mobile
- Componentes Bootstrap para consistência
- Loading states e feedback visual
- Ícones intuitivos

## 🔧 Configuração do Banco de Dados

O sistema utiliza **SQL Server LocalDB** por padrão. A string de conexão está configurada em `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PessoaCRUD;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

O banco de dados é criado automaticamente na primeira execução.

## 📚 Documentação da API

Acesse a documentação interativa da API através do Swagger:
- **URL:** https://localhost:7000/swagger

## 🚀 Deploy

### Frontend
```bash
cd pessoa-crud-frontend
npm run build
```

### Backend
```bash
cd PessoaCRUD.API
dotnet publish -c Release
```

## 🤝 Contribuição

1. Faça um fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 📞 Suporte

Para dúvidas ou suporte, entre em contato através dos issues do repositório.

---

**Desenvolvido com ❤️ usando React e C# .NET 8**
