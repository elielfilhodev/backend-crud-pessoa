#!/bin/bash

echo "Iniciando o Sistema CRUD - Backend C#"
echo ""
echo "Verificando se o projeto está configurado..."
if [ ! -f "PessoaCRUD.API.csproj" ]; then
    echo "Erro: Arquivo do projeto não encontrado!"
    echo "Certifique-se de estar na pasta correta."
    exit 1
fi
echo ""
echo "Restaurando pacotes NuGet..."
dotnet restore
echo ""
echo "Iniciando o servidor da API..."
echo "A API estará disponível em: https://localhost:7000"
echo "Swagger UI: https://localhost:7000/swagger"
echo ""
echo "Credenciais padrão:"
echo "Email: admin@admin.com"
echo "Senha: admin123"
echo ""
dotnet run
