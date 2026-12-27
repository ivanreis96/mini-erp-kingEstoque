# F01 — Aprendizado: layout e estrutura visual

## MVC e Razor

O ASP.NET Core MVC encaminha a requisição para uma ação do controller.
`HomeController.Index` devolve a View do dashboard. A ação `ComingSoon`
reconhece somente os identificadores dos módulos previstos e devolve uma
View informativa; identificadores desconhecidos retornam HTTP 404. Nenhuma
das ações consulta o banco de dados.

Uma View Razor combina HTML e expressões C#. A View do dashboard define
`ViewData["Title"]` e `ViewData["ActiveSection"]`, usados pelo layout
compartilhado no título e na navegação. A View informativa recebe esses
valores do controller. O Razor codifica valores exibidos no HTML.

`Views/_ViewStart.cshtml` seleciona `Views/Shared/_Layout.cshtml`. O layout
contém a estrutura comum e `@RenderBody()` indica onde a View da requisição
será inserida. Os Tag Helpers `asp-controller`, `asp-action` e `asp-route-id`
geram endereços usando as rotas MVC, evitando caminhos escritos manualmente.

## CSS e responsividade

O CSS usa Flexbox para organizar a sidebar e a área principal; CSS Grid
organiza os cards. Media queries alteram a grade e o menu conforme a largura
da tela. `minmax(0, 1fr)` e `min-width: 0` permitem que o conteúdo encolha
sem forçar a largura das colunas.

Cada item do menu possui um `span` independente para o ícone futuro, com
32 × 32 px e borda contrastante. Ele é decorativo (`aria-hidden`) e pode
ser substituído sem alterar o texto do link. Os quatro indicadores usam
valores fictícios explicitamente identificados, sem origem em dados reais.

## JavaScript e acessibilidade

O JavaScript puro adiciona a classe `js` ao documento depois de configurar
o botão. Em telas menores, essa classe permite recolher a sidebar; sem
JavaScript, a navegação permanece visível. O clique atualiza a classe
`sidebar-open`, `aria-expanded` e o rótulo do botão. A tecla Escape fecha
o menu e devolve o foco ao botão. Ao abrir, o foco vai para o primeiro link;
ao mudar de faixa de tela, o menu é fechado e o foco não permanece em uma
sidebar oculta.

O HTML usa `nav`, `main`, títulos e links semânticos. `aria-current="page"`
identifica a seção ativa, e `:focus-visible` destaca o foco do teclado.
Bootstrap e as demais bibliotecas frontend já existentes permanecem locais;
nenhuma biblioteca nova foi adicionada.

## Para estudar

- Ciclo de requisição MVC, ações de controller e respostas HTTP.
- Layouts, `ViewData`, codificação Razor e Tag Helpers.
- Flexbox, Grid, media queries e unidades responsivas.
- DOM, eventos, `classList` e `matchMedia` em JavaScript.
- Navegação por teclado, nomes acessíveis e atributos ARIA.