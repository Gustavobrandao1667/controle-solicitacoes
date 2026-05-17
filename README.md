# Controle de Solicitacoes

Projeto simples para a avaliacao tecnica de estagio em automacao de processos.

## O que o sistema faz

- Cadastra novas solicitacoes.
- Lista as solicitacoes existentes.
- Permite alterar o status.
- Filtra a lista por status.
- Mostra um resumo com pendentes e concluidas.

## Tecnologias usadas

- Back-end: C# com ASP.NET Core Minimal API.
- Front-end: HTML, CSS e JavaScript puro.
- Dados: lista em memoria.

## Como rodar

1. Instale o .NET SDK 8 ou superior.
2. Abra a pasta do projeto no VS Code.
3. No terminal, entre na pasta da aplicacao:

```bash
cd ControleSolicitacoes
```

4. Rode o projeto:

```bash
dotnet run
```

5. Abra no navegador o endereco que aparecer no terminal.

Normalmente sera algo como:

```text
http://localhost:5000
```

## Endpoints

Listar solicitacoes:

```http
GET /solicitacoes
```

Criar solicitacao:

```http
POST /solicitacoes
```

Exemplo:

```json
{
  "titulo": "Compra notebook",
  "solicitante": "Joao",
  "status": "Pendente"
}go
```

Atualizar status:

```http
PUT /solicitacoes/1
```

Exemplo:

```json
{
  "status": "Concluida"
}
```

## Regras

- O titulo e obrigatorio.
- O status e obrigatorio.
- O sistema nao cadastra solicitacoes com campos vazios.
