
# F01 - Layout e Estrutura Visual do KingEstoque

## Status

Rascunho

## 1. Objetivo

Desenvolver a estrutura visual principal do KingEstoque,
criando um layout administrativo que será compartilhado
por todos os módulos do ERP.

O objetivo é estabelecer uma identidade visual consistente
e uma estrutura de navegação que permita adicionar novas
funcionalidades futuramente.

## 2. Escopo

- Criar o layout principal da aplicação.
- Desenvolver um menu lateral de navegação.
- Desenvolver um cabeçalho superior.
- Criar uma área principal para exibição do conteúdo.
- Desenvolver a página inicial do dashboard.
- Criar cards informativos ilustrativos.
- Implementar navegação entre as seções.
- Garantir responsividade para diferentes tamanhos de tela.

## 3. Estrutura de Navegação

O menu lateral deverá conter:

- Dashboard
- Produtos
- Clientes
- Estoque
- Vendas
- Relatórios

Os módulos que ainda não foram implementados deverão
aparecer como opções visuais de navegação, sem simular
funcionalidades que ainda não existem.

O Dashboard será a página inicial da aplicação.

## 4. Dashboard

O dashboard inicial deverá apresentar:

### Cards informativos

- Total de produtos cadastrados.
- Total de clientes cadastrados.
- Valor total do estoque.
- Quantidade de produtos com estoque baixo.

Nesta primeira etapa, os indicadores poderão utilizar
valores ilustrativos, identificados como dados fictícios.

### Área de conteúdo

Criar uma estrutura visual preparada para receber
informações e indicadores de outros módulos futuramente.

Não implementar consultas ao banco de dados nesta etapa.

## 5. Identidade Visual

Diretrizes visuais:

- Interface administrativa moderna e minimalista.
- Sidebar em tom azul-marinho escuro.
- Área principal com fundo cinza claro.
- Cards com fundo branco.
- Tipografia legível.
- Espaçamento consistente entre os componentes.
- Cores de destaque utilizadas com moderação.

A identidade visual deverá ser consistente em todas
as páginas da aplicação.

## 6. Responsividade

O layout deverá funcionar em:

- Desktop.
- Tablets.
- Dispositivos móveis.

Em telas menores, o menu lateral deverá poder ser
recolhido ou transformado em menu de navegação compacto.

O conteúdo principal deverá se adaptar à largura disponível.

## 7. Requisitos Técnicos

- ASP.NET Core MVC.
- Razor Views.
- HTML5.
- CSS3.
- JavaScript puro.
- Reutilização do layout compartilhado _Layout.cshtml.
- Utilização da estrutura existente em wwwroot/.

Não utilizar React, Angular ou Vue.

Antes de adicionar bibliotecas externas, verificar
as dependências já existentes no projeto.

## 8. Critérios de Aceitação

- O layout principal é exibido corretamente.
- O menu lateral apresenta todas as seções previstas.
- A navegação entre as páginas funciona.
- O Dashboard é exibido como página inicial.
- Os cards informativos possuem apresentação consistente.
- O layout funciona em diferentes resoluções.
- Os módulos ainda não implementados não apresentam
  funcionalidades fictícias.
- A aplicação compila sem erros.
- O código segue a arquitetura definida no projeto.

## 9. Fora do Escopo

- Autenticação de usuários.
- Controle de permissões.
- Integração com banco de dados.
- Dados reais no dashboard.
- CRUD de produtos.
- CRUD de clientes.
- Funcionalidades de vendas e estoque.

## 10. Objetivos de Aprendizado

- Entender o funcionamento de Razor Views.
- Entender o papel do _Layout.cshtml.
- Trabalhar com Partial Views.
- Compreender a organização de arquivos estáticos.
- Praticar HTML semântico.
- Praticar CSS e Flexbox/Grid.
- Trabalhar com responsividade.
- Utilizar JavaScript para interações da interface.
- Entender a navegação no ASP.NET Core MVC.
