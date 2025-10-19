@echo off
echo Iniciando o Sistema CRUD - Backend C#
echo.
echo Verificando se o projeto esta configurado...
if not exist "PessoaCRUD.API.csproj" (
    echo Erro: Arquivo do projeto nao encontrado!
    echo Certifique-se de estar na pasta correta.
    pause
    exit /b 1
)
echo.
echo Restaurando pacotes NuGet...
dotnet restore
echo.
echo Iniciando o servidor da API...
echo A API estara disponivel em: https://localhost:7000
echo Swagger UI: https://localhost:7000/swagger
echo.
echo Credenciais padrao:
echo Email: admin@admin.com
echo Senha: admin123
echo.
dotnet run
