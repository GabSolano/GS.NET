Aqui está o README completo, formatado e pronto. É só copiar tudo que está dentro do bloco de código abaixo e colar no seu arquivo `README.md` no GitHub.

Ele já cobre todos os pontos exigidos pela rubrica de avaliação da FIAP (arquitetura, testes, relacionamentos e tratamento de erros).

```markdown
# 🛰️ SafeShelter - API de Beacon de Emergência Satelital

**Global Solution 2026/1 - FIAP (Economia Espacial)**

[cite_start]Em cenários de desastres naturais extremos, como enchentes devastadoras ou deslizamentos de terra, a infraestrutura terrestre de comunicações é frequentemente a primeira a colapsar[cite: 4, 5]. Esse apagão isola as populações afetadas, impedindo pedidos de socorro.

O **SafeShelter** resolve esse problema crítico conectando a exploração do ecossistema espacial com uma necessidade humanitária urgente. [cite_start]O projeto simula a recepção de pacotes mínimos e otimizados de dados de Beacons (sinalizadores de emergência) via redes de satélites de baixa órbita (LEO), operando de forma independente das redes convencionais de telecomunicação da Terra[cite: 7, 8, 9].

---

## 🏗️ Arquitetura e Organização do Projeto

A API foi desenvolvida utilizando **ASP.NET Core 8 (C#)**, estruturada no padrão arquitetural em camadas para garantir alta performance, separação de responsabilidades e facilidade de manutenção:

* **Controllers:** Exposição dos endpoints REST e processamento das requisições HTTP (`EmergenciasController`).
* **Models / Entities:** Mapeamento das tabelas do banco de dados (Comunidades, Dispositivos e Logs).
* **Data:** Contexto do Entity Framework Core (`AppDbContext`), atuando como ponte entre a API e o Oracle.
* **DTOs (Data Transfer Objects):** Objetos de transferência para validar e trafegar apenas os dados estritamente necessários entre o cliente e o servidor.

### Modelagem de Banco de Dados e Relacionamentos
A persistência de dados utiliza um banco de dados relacional robusto (**Oracle**). O sistema foi modelado para garantir integridade referencial com os seguintes relacionamentos **1:N (Um para Muitos)**:

1. Uma `Comunidade` (Bairro/Região) possui vários `Dispositivos` físicos instalados.
2. Um `Dispositivo` (ESP32 / Beacon) emite vários `SosLogs` (Histórico de Alertas).

*Nota: Se uma entidade principal for deletada, os dados relacionados podem sofrer exclusão em cascata ou restrição, garantindo a consistência do banco.*

*(Insira aqui a imagem do seu Diagrama de Banco de Dados ou Arquitetura)*

---

## 🛠️ Tecnologias Utilizadas

* **.NET 8 (C#)** - Construção da API RESTful.
* **Entity Framework Core** - ORM principal do projeto.
* **Oracle.EntityFrameworkCore** - Provedor oficial para conexão ao banco Oracle.
* **Migrations** - Utilizadas para rastrear e aplicar mudanças nas classes C# diretamente no esquema do banco de dados ao longo do tempo.
* **System.Text.Json** - Configurado com `IgnoreCycles` para evitar loops infinitos na serialização de dados relacionais.

---

## 🚀 Como Executar o Projeto

1. **Clone o repositório:**
   ```bash
   git clone [https://github.com/SEU_USUARIO/SafeShelter.Api.git](https://github.com/SEU_USUARIO/SafeShelter.Api.git)
   cd SafeShelter.Api

```

2. **Configuração do Banco de Dados:**
No arquivo `appsettings.json`, insira as credenciais do seu banco de dados Oracle na propriedade `DefaultConnection`.
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=...;User Id=...;Password=...;"
}

```


3. **Restaurar e Rodar a Aplicação:**
Abra o terminal na pasta raiz do projeto e execute:
```bash
dotnet restore
dotnet run

```


*A API iniciará localmente (geralmente em `http://localhost:5099` ou `http://localhost:5000`).*

---

## 🧪 Instruções para Testes (Postman) e Tratamento de Erros

A API foi construída com validação de entradas. Se um dispositivo enviar um JSON corrompido ou com formato inválido, a aplicação bloqueia a requisição automaticamente e retorna um erro **400 Bad Request**.

Para testar o fluxo feliz da aplicação de ponta a ponta, utilize o Postman com as rotas abaixo:

### 1. Setup Inicial do Banco (POST)

Cria as entidades base (Comunidade e Dispositivo) para permitir testes sem erro 404.

* **URL:** `POST http://localhost:5099/api/v1/Emergencias/setup-teste`
* **Retorno Esperado:** `200 OK`

### 2. Enviar Sinal de SOS - Beacon (POST)

Simula o hardware ativando o botão de pânico e enviando a carga útil.

* **URL:** `POST http://localhost:5099/api/v1/Emergencias`
* **Body (raw/JSON):**
```json
{
  "idDispositivo": "ESP32-RM551234",
  "tipoAlerta": "PANICO",
  "latitude": -23.5631,
  "longitude": -46.6543,
  "timestamp": "2026-05-28T01:00:00Z"
}

```


* **Retorno Esperado:** `201 Created` (Alerta salvo no banco de dados).

### 3. App Mobile - Listar Emergências Ativas (GET)

Retorna a lista de chamados pendentes para as viaturas da Defesa Civil.

* **URL:** `GET http://localhost:5099/api/v1/Emergencias/ativas`
* **Retorno Esperado:** `200 OK` (Com a lista JSON das ocorrências).

### 4. App Mobile - Socorrista a Caminho (PUT)

Atualiza o estado do atendimento, otimizando recursos para que outras equipes saibam que o resgate já iniciou.

* **URL:** `PUT http://localhost:5099/api/v1/Emergencias/1/status` *(Substitua o '1' pelo ID gerado na etapa 2)*
* **Body (raw/JSON):**
```json
{
  "novoStatus": "EM_DESLOCAMENTO"
}

```


* **Retorno Esperado:** `200 OK`

---

## 👨‍💻 Desenvolvedores (Equipe SafeShelter)

* **[Seu Nome Completo]** - RM: [Seu RM]
* **[Nome do(a) Colega]** - RM: [RM do(a) Colega]
* **[Nome do(a) Colega]** - RM: [RM do(a) Colega]

```

```