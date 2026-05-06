# 📝 Text Normalization API (.NET)
API REST desenvolvida em ASP.NET Core para **normalizar textos “gritados”**, reduzindo excesso de pontuações como `?` e `!`.

## 📌 Objetivo
Transformar textos com muitas exclamações e interrogações em uma forma mais legível.

## ✅ Exemplos
| Entrada | Saída |
|--------|------|
| Como é??????? | Como é? |
| Não!!!!!!!! | Não! |
| O que???!!!!! Não acredito!!! | O que?! Não acredito! |

## 🚀 Tecnologias utilizadas
- .NET 6+
- ASP.NET Core Web API
- Swagger (OpenAPI)

## 🧱 Estrutura do projeto
/Controllers
/Services
/Repositories
/Domain
Program.cs


## ⚙️ Como executar

### 1. Clonar o repositório
git clone https://github.com/seu-usuario/text-normalization-api.git


### 2. Abrir no Visual Studio
- Abra o arquivo `.sln`

### 3. Executar
- Pressione `F5` ou clique em **Run**


## 🧪 Testando a API
Abra o Swagger automaticamente ou acesse:
https://localhost:xxxx/swagger

## 📌 Endpoint
GET /api/text?text=O que???!!!!! Não acredito!!!

## ✅ Resposta esperada

```json
{
  "original": "O que???!!!!! Não acredito!!!",
  "normalizado": "O que?! Não acredito!"
}
