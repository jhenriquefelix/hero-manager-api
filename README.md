# HeroManager API

API REST em **.NET 8** para gerenciamento de **super-heróis**.  
CRUD completo de heróis, associação de **superpoderes** e documentação via **Swagger**.

## ✨ Funcionalidades
- CRUD de **Heróis**: Create, Read, Update, Delete
- Lista de **Superpoderes** (seed automático)
- **Unicidade** de `NomeHeroi` (bloqueia duplicados)
- **Swagger/OpenAPI** com “try it out”
- **Entity Framework Core 8** (SQLite por padrão)
- **xUnit** + FluentAssertions (tests) e guia de **cobertura**
- CORS liberado em **desenvolvimento**

---

## ⚙️ Requisitos
- **.NET SDK 8.0+**
- (Opcional) SQLite instalado caso queira inspecionar o arquivo `.db`

---

## 🚀 Como rodar

### 1) Configuração do BD
`src/HeroManager.Api/appsettings.json`:
`json
{
  "ConnectionStrings": { "Default": "Data Source=heromanager.db" }
}`

### 1) Subir API
- dotnet restore
- dotnet run --project src/HeroManager.Api/HeroManager.Api.csproj

- Swagger: https://localhost:{porta}/swagger
- O banco é criado/atualizado na primeira execução; os superpoderes são “semeados” no OnModelCreating.
