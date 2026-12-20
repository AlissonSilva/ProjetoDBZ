# Como executar o ProjetoDBZ

Este projeto e uma API ASP.NET Core baseada em .NET 9.0. Ela utiliza MySQL como banco de dados e JWT para autenticacao.

## Requisitos

- .NET SDK 9.0
- MySQL Server
- DotNet EF Core CLI, necessario somente para aplicar as migrations

Na raiz do projeto, confirme que o SDK esta disponivel:

```powershell
dotnet --version
```

## 1. Configurar o banco de dados MySQL

O arquivo `appsettings.json` usa esta conexao padrao:

```text
Server=localhost;Database=DBZ;User=root;Password=;
```

Crie um banco de dados chamado `DBZ` ou altere a connection string para corresponder ao seu ambiente.

Exemplo para criar o banco no MySQL:

```sql
CREATE DATABASE DBZ CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

Para sobrescrever a connection string sem alterar o arquivo do projeto no PowerShell:

```powershell
$env:ConnectionStrings__AppDbConnectionString = "Server=localhost;Database=DBZ;User=root;Password=sua_senha;"
```

## 2. Configurar a chave JWT

A chave JWT nao esta armazenada no projeto e precisa ser informada localmente.

Na raiz da solucao, execute:

```powershell
dotnet user-secrets set "Jwt:Key" "sua-chave-secreta-com-pelo-menos-32-caracteres" --project .\src\ProjetoDBZ\ProjetoDBZ.csproj
```

## 3. Instalar o DotNet EF Core CLI

Se o comando `dotnet ef` ainda nao estiver instalado:

```powershell
dotnet tool install --global dotnet-ef
```

Caso ja esteja instalado, atualize-o quando necessario:

```powershell
dotnet tool update --global dotnet-ef
```

## 4. Restaurar dependencias e aplicar migrations

A partir da raiz do projeto:

```powershell
dotnet restore
dotnet ef database update --project .\src\ProjetoDBZ\ProjetoDBZ.csproj --startup-project .\src\ProjetoDBZ\ProjetoDBZ.csproj
```

O projeto ja possui migrations na pasta `Migrations`.

## 5. Executar a API

Na raiz da solucao:

```powershell
dotnet run --project .\src\ProjetoDBZ\ProjetoDBZ.csproj --launch-profile http
```

Por padrao, a API ficara disponivel em:

```text
http://localhost:5357
```

Tambem e possivel executar o perfil HTTPS:

```powershell
dotnet run --project .\src\ProjetoDBZ\ProjetoDBZ.csproj --launch-profile https
```

No perfil HTTPS, os enderecos configurados sao:

```text
https://localhost:5358
http://localhost:5357
```

## 6. Acessar o Swagger

Com o ambiente de desenvolvimento ativo, abra:

```text
http://localhost:5357/swagger
```

Ou, no perfil HTTPS:

```text
https://localhost:5358/swagger
```

O Swagger permite consultar e testar os endpoints da API. Para os endpoints protegidos, realize o login, copie o token JWT retornado e informe-o no botao `Authorize`, usando o formato:

```text
Bearer seu-token-jwt
```

## Executar os testes

A partir da raiz da solucao:

```powershell
dotnet test
```

Para compilar toda a solucao:

```powershell
dotnet build
```
