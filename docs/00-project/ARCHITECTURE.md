
# KingEstoque - Arquitetura do Projeto

## 1. Visão Geral

O KingEstoque é uma aplicação web ERP simplificada,
desenvolvida com C# e ASP.NET Core MVC.

O projeto tem como objetivo simular um sistema de
gestão empresarial para uma pequena empresa, proporcionando
experiência prática com desenvolvimento web tradicional
utilizando tecnologias do ecossistema .NET.

## 2. Padrão Arquitetural

A aplicação utiliza ASP.NET Core MVC.

A arquitetura segue a estrutura MVC padrão fornecida
pelo modelo de projeto ASP.NET Core.

## 3. Componentes Principais

### Controllers

Localização: Controllers/

Responsabilidades:

- Receber requisições HTTP.
- Coordenar operações da aplicação.
- Validar os modelos recebidos.
- Selecionar a View apropriada.
- Redirecionar usuários após operações bem-sucedidas.

Os Controllers devem permanecer focados no tratamento
das requisições e não devem conter regras de negócio
excessivamente complexas.

### Models

Localização: Models/

Responsabilidades:

- Representar as entidades da aplicação.
- Definir propriedades dos dados.
- Fornecer regras de validação quando apropriado.

Exemplos:

- Product
- Customer
- ErrorViewModel

### Views

Localização: Views/

Responsabilidades:

- Renderizar HTML utilizando Razor.
- Exibir dados da aplicação.
- Fornecer formulários e interações para os usuários.

As Views não devem conter lógica de acesso ao banco
de dados ou regras de negócio complexas.

### Views Compartilhadas

Localização: Views/Shared/

Responsabilidades:

- Fornecer o layout compartilhado da aplicação.
- Reutilizar componentes comuns da interface.
- Centralizar elementos Razor compartilhados.

O layout principal da aplicação é definido em
_ViewLayout.cshtml.

### Arquivos Estáticos

Localização: wwwroot/

Responsabilidades:

- Armazenar arquivos CSS.
- Armazenar arquivos JavaScript.
- Armazenar imagens e bibliotecas frontend.

## 4. Persistência de Dados

A aplicação utilizará SQL Server
e Entity Framework Core.

O diretório Data/ será introduzido quando
a persistência de dados for implementada.

Ele conterá:

- ApplicationDbContext
- Configurações do banco de dados
- Componentes relacionados à persistência

Os Models e o acesso ao banco de dados serão separados
conforme as necessidades do projeto.

## 5. Regras de Negócio

A lógica de negócio deverá permanecer simples inicialmente.

Quando as operações se tornarem complexas, um diretório
Services/ poderá ser introduzido para separar as regras
de negócio dos Controllers.

Não devem ser introduzidas abstrações desnecessárias.

## 6. Fluxo de Requisição

Navegador
  -> Requisição HTTP
  -> Controller
  -> Vinculação e validação do modelo
  -> Lógica da aplicação
  -> Acesso ao banco de dados, quando necessário
  -> Controller
  -> View Razor
  -> Resposta HTML
  -> Navegador

## 7. Frontend

A aplicação utilizará Views Razor renderizadas no servidor.

Tecnologias:

- HTML5
- CSS3
- JavaScript ES6+

React, Angular e Vue não fazem parte do projeto.

O JavaScript deverá ser utilizado para interações
no lado do cliente e melhorias progressivas da interface.

## 8. Princípios Arquiteturais

- Priorizar código simples e legível.
- Seguir a estrutura MVC existente.
- Evitar complexidade arquitetural desnecessária.
- Manter os Controllers focados no tratamento das requisições.
- Manter as Views focadas na apresentação.
- Separar regras de negócio complexas quando necessário.
- Utilizar operações assíncronas de banco de dados quando apropriado.
- Seguir as convenções estabelecidas pelo ASP.NET Core.
- Introduzir padrões arquiteturais somente quando necessário.

## 9. Estratégia de Desenvolvimento

A arquitetura evoluirá de forma incremental.

A implementação inicial seguirá a estrutura padrão
do projeto ASP.NET Core MVC.

Camadas e abstrações adicionais poderão ser introduzidas
conforme as necessidades de novas funcionalidades.

Todas as mudanças arquiteturais significativas deverão
ser documentadas e aprovadas antes da implementação.