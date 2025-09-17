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

### 1) Configuração
`src/HeroManager.Api/appsettings.json`:
```json
{
  "ConnectionStrings": { "Default": "Data Source=heromanager.db" }
}
