
# F02 - Gerenciamento de Produtos

## Status

Rascunho

## Objetivo

Implementar o cadastro e o gerenciamento de produtos
no ERP KingEstoque.

## Escopo

- Listar produtos.
- Visualizar detalhes de um produto.
- Cadastrar produtos.
- Editar produtos.
- Excluir produtos.
- Validar os dados dos produtos.
- Persistir os produtos no SQL Server.

## Campos do Produto

| Campo | Tipo | Obrigatório |
|---|---|---|
| Id | int | Sim |
| Name | string | Sim |
| Description | string | Não |
| Price | decimal | Sim |
| StockQuantity | int | Sim |
| IsActive | bool | Sim |

## Regras de Negócio

- O nome do produto não pode estar vazio.
- O preço do produto deve ser maior que zero.
- A quantidade em estoque não pode ser negativa.
- Produtos inativos não devem aparecer na listagem padrão.
- A exclusão de um produto deve ser confirmada pelo usuário.

## Interface do Usuário

- Página de listagem de produtos.
- Formulário de cadastro de produtos.
- Formulário de edição de produtos.
- Confirmação de exclusão.
- Mensagens de validação.

## Requisitos Técnicos

- ASP.NET Core MVC.
- Razor Views.
- Entity Framework Core.
- SQL Server.
- HTML.
- CSS.
- JavaScript somente quando necessário.

## Critérios de Aceitação

- Um produto pode ser cadastrado com sucesso.
- Dados inválidos são rejeitados.
- Os produtos são persistidos no banco de dados.
- A listagem exibe os produtos cadastrados.
- Um produto pode ser editado.
- Um produto pode ser excluído após confirmação.
- As mensagens de validação são exibidas corretamente.
- A aplicação é compilada sem erros.

## Fora do Escopo

- Categorias de produtos.
- Imagens de produtos.
- Leitura de código de barras.
- Histórico de movimentações de estoque.
- Importação de produtos via Excel.

## Objetivos de Aprendizado

- Fluxo de requisições no padrão MVC.
- Model Binding (vinculação de modelos).
- Data Annotations (anotações de validação).
- Formulários Razor.
- Entity Framework Core.
- Operações CRUD.
- Validação no servidor.
