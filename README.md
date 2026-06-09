# 🛰️ SafeShelter - API de Beacon de Emergência Satelital

> **Global Solution 2026/1 - FIAP (Economia Espacial)**

Em cenários de desastres naturais extremos, como enchentes devastadoras ou deslizamentos de terra, a infraestrutura terrestre de comunicações é frequentemente a primeira a colapsar. Esse apagão isola as populações afetadas, impedindo pedidos de socorro.

O **SafeShelter** resolve esse problema crítico conectando a exploração do ecossistema espacial com uma necessidade humanitária urgente. O projeto simula a recepção de pacotes mínimos e otimizados de dados de **Beacons (sinalizadores de emergência)** via redes de satélites de baixa órbita (**LEO - Low Earth Orbit**), operando de forma independente das redes convencionais de telecomunicação da Terra.

---

# 🏗️ Arquitetura e Organização do Projeto

A API foi desenvolvida utilizando **ASP.NET Core 8 (C#)**, estruturada no padrão arquitetural em camadas para garantir alta performance, separação de responsabilidades e facilidade de manutenção.

## Estrutura do Projeto

### Controllers

Responsáveis pela exposição dos endpoints REST e processamento das requisições HTTP.

Exemplo:

* `EmergenciasController`

### Models / Entities

Responsáveis pelo mapeamento das tabelas do banco de dados:

* Comunidades
* Dispositivos
* SosLogs

### Data

Contém o contexto do Entity Framework Core:

* `AppDbContext`

Atua como ponte entre a API e o banco de dados Oracle.

### DTOs (Data Transfer Objects)

Objetos utilizados para validação e transferência de dados entre cliente e servidor, garantindo que apenas as informações necessárias sejam trafegadas.

---

# 🗄️ Modelagem de Banco de Dados

A persistência de dados utiliza um banco relacional **Oracle Database**, garantindo integridade referencial através dos seguintes relacionamentos:

## Relacionamento 1:N (Um para Muitos)

### Comunidade → Dispositivos

Uma comunidade pode possuir diversos dispositivos físicos instalados.

```text
Comunidade (1)
      │
      └───────< Dispositivo (N)
```

### Dispositivo → SOS Logs

Um dispositivo pode emitir diversos alertas ao longo do tempo.

```text
Dispositivo (1)
      │
      └───────< SosLog (N)
```

### Migrations

O projeto utiliza **Entity Framework Migrations** para versionamento e gerenciamento do esquema do banco de dados.

---

# 🛠️ Tecnologias Utilizadas

* .NET 8 (C#)
* ASP.NET Core Web API
* Entity Framework Core
* Oracle.EntityFrameworkCore
* Oracle Database
* Migrations
* System.Text.Json

### Configuração de Serialização

Foi utilizado:

```csharp
ReferenceHandler.IgnoreCycles
```

para evitar loops infinitos durante a serialização de entidades relacionadas.

---

# 🚀 Como Executar o Projeto

## 1. Clonar o Repositório

```bash
git clone https://github.com/SEU_USUARIO/SafeShelter.Api.git
cd SafeShelter.Api
```

---

## 2. Configurar o Banco de Dados

No arquivo:

```json
appsettings.json
```

configure sua string de conexão Oracle:

```json
"ConnectionStrings": {
  "DefaultConnection": "User Id=SEU_USUARIO;Password=SUA_SENHA;Data Source=SEU_ORACLE"
}
```

---

## 3. Restaurar Dependências

```bash
dotnet restore
```

---

## 4. Executar a Aplicação

```bash
dotnet run
```

A API será iniciada localmente.

---

# 🧪 Testes com Postman

A API possui validação automática de entradas.

Caso um dispositivo envie um JSON inválido ou mal formatado, a aplicação retornará:

```http
400 Bad Request
```

---

## 1️⃣ Setup Inicial do Banco

Cria dados básicos para testes.

### Endpoint

```http
POST /api/v1/Emergencias/setup-teste
```

### URL Completa

```http
http://localhost:5099/api/v1/Emergencias/setup-teste
```

### Retorno Esperado

```http
200 OK
```

---

## 2️⃣ Enviar Sinal SOS (Beacon)

Simula um dispositivo acionando o botão de emergência.

### Endpoint

```http
POST /api/v1/Emergencias
```

### URL Completa

```http
http://localhost:5099/api/v1/Emergencias
```

### Body

```json
{
  "idDispositivo": "ESP32-RM551234",
  "tipoAlerta": "PANICO",
  "latitude": -23.5631,
  "longitude": -46.6543,
  "timestamp": "2026-05-28T01:00:00Z"
}
```

### Retorno Esperado

```http
201 Created
```

---

## 3️⃣ Listar Emergências Ativas

Retorna os chamados pendentes para atendimento.

### Endpoint

```http
GET /api/v1/Emergencias/ativas
```

### URL Completa

```http
http://localhost:5099/api/v1/Emergencias/ativas
```

### Retorno Esperado

```http
200 OK
```

### Exemplo de Resposta

```json
[
  {
    "id": 1,
    "status": "PENDENTE",
    "tipoAlerta": "PANICO"
  }
]
```

---

## 4️⃣ Atualizar Status do Atendimento

Permite que equipes de resgate informem o andamento do atendimento.

### Endpoint

```http
PUT /api/v1/Emergencias/{id}/status
```

### URL Completa

```http
http://localhost:5099/api/v1/Emergencias/1/status
```

> Substitua o valor **1** pelo ID gerado ao criar a emergência.

### Body

```json
{
  "novoStatus": "EM_DESLOCAMENTO"
}
```

### Retorno Esperado

```http
200 OK
```

---

# 🎯 Objetivo do Projeto

O SafeShelter demonstra como tecnologias espaciais podem ser aplicadas para aumentar a resiliência de comunidades vulneráveis em cenários de desastre.

Mesmo quando redes móveis, internet e telefonia ficam indisponíveis, sinais mínimos de emergência podem ser transmitidos via satélite, permitindo:

* Solicitação de socorro;
* Localização de vítimas;
* Priorização de resgates;
* Redução do tempo de resposta;
* Maior eficiência das equipes da Defesa Civil.

---

# 👨‍💻 Desenvolvedores - Equipe SafeShelter

* **Gabriel Costa Solano** - RM: 562325*
* **Kaiky Pereira Rodrigues** - RM: 564578*
* **Leandro Guarido** - RM: 561760

---

## 📄 Licença

Projeto acadêmico desenvolvido para a disciplina **Global Solution 2026/1 - FIAP**, com finalidade educacional e demonstrativa.
