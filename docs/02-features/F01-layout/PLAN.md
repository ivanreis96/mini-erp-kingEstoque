# F01 - Plano de Implementação: Layout e Estrutura Visual

## Status

Aprovado com alterações.

## 1. Diagnóstico atual

- A aplicação já usa ASP.NET Core MVC em .NET 10 e a rota padrão abre `Home/Index`.
- `Views/Shared/_Layout.cshtml` contém o layout padrão do template, com navegação superior, links Home/Privacy e área principal; ainda não há sidebar nem estrutura administrativa.
- `Views/Home/Index.cshtml` ainda exibe o conteúdo inicial padrão do template, sem dashboard.
- `HomeController` contém as ações Index, Privacy e Error; não há páginas para os módulos do ERP.
- `wwwroot/css/site.css` contém estilos iniciais do template e `wwwroot/js/site.js` está vazio, além do comentário padrão.
- Bootstrap está disponível localmente em `wwwroot/lib/bootstrap` (CSS e JS bundle), assim como jQuery e scripts de validação. Nenhum pacote frontend adicional é necessário; a interação do menu será feita com JavaScript puro.
- A aplicação tem apenas o projeto web; não foram encontrados projetos ou diretórios de testes.
- A estrutura atual não atende aos requisitos de sidebar, cabeçalho administrativo, dashboard, indicadores fictícios, navegação dos módulos e responsividade da F01.

## 2. Escopo proposto

Implementar somente o shell administrativo e a página inicial do dashboard, conforme a SPEC. Não incluir persistência, autenticação, CRUD ou lógica de negócio. Os indicadores serão estáticos e claramente identificados como fictícios.

### Componentes visuais

- Layout compartilhado com sidebar azul-marinho, cabeçalho superior e área principal cinza-clara.
- Marca textual KingEstoque e identificação da seção atual.
- Navegação para Dashboard, Produtos, Clientes, Estoque, Vendas e Relatórios, com indicação visual da seção ativa.
- Quatro cards brancos no dashboard: total de produtos, total de clientes, valor do estoque e produtos com estoque baixo.
- Conteúdo do dashboard preparado para receber outros indicadores futuramente, sem buscar ou simular dados reais.
- Página informativa genérica “em breve” para os módulos que ainda não existem.

## 3. Etapas de implementação

1. Atualizar o layout compartilhado para a estrutura administrativa e navegação comum.
2. Substituir a página inicial padrão pelo dashboard com os quatro cards identificados como dados fictícios.
3. Adicionar uma página informativa reutilizável e uma ação no `HomeController` para as opções ainda não implementadas.
4. Adicionar estilos próprios ao `wwwroot/css/site.css`, mantendo Bootstrap local para estrutura/utilitários onde fizer sentido e sem adicionar dependências.
5. Implementar no `wwwroot/js/site.js` a abertura e o recolhimento da sidebar em telas menores, com estado e rótulo acessíveis.
6. Atualizar a documentação de aprendizado da F01 e validar o resultado conforme a seção 7.

## 4. Arquivos previstos

### Criar

- `Views/Home/ComingSoon.cshtml` — página informativa reutilizável para os módulos sem implementação.

### Modificar

- `Views/Shared/_Layout.cshtml` — estrutura compartilhada, idioma, cabeçalho, sidebar, navegação e área de conteúdo.
- `Views/Home/Index.cshtml` — dashboard inicial e cards ilustrativos.
- `Controllers/HomeController.cs` — ação para a página informativa dos módulos.
- `wwwroot/css/site.css` — estilos do layout, dashboard e breakpoints responsivos.
- `wwwroot/js/site.js` — controle do menu móvel.
- `docs/02-features/F01-layout/LEARNING.md` — registrar os conceitos e decisões introduzidos.

Nenhum arquivo de código será alterado antes da aprovação deste plano.

## 5. Responsividade

- Desktop: sidebar persistente à esquerda e conteúdo principal ocupando o espaço restante.
- Tablets e celulares: sidebar recolhida por padrão, acionada por botão no cabeçalho; permitir fechá-la novamente e manter o conteúdo utilizável sem rolagem horizontal.
- Cards: grade com múltiplas colunas em telas largas, reduzindo gradualmente até uma coluna em telas estreitas.
- Usar breakpoints CSS/Bootstrap existentes, sem instalar bibliotecas.

## 6. Estratégia de navegação

- Dashboard será o destino inicial e o único módulo com conteúdo funcional nesta etapa.
- Produtos, Clientes, Estoque, Vendas e Relatórios serão links para uma página informativa “em breve”, sem operações ou dados que aparentem implementar esses módulos.
- O layout marcará a seção atual e permitirá voltar ao Dashboard pela navegação comum.
- O menu móvel terá controle por botão com rótulo acessível e comportamento de abrir/fechar.

## 7. Testes e critérios de validação

- Executar `dotnet build` e confirmar compilação sem erros.
- Executar a aplicação e confirmar que a rota inicial exibe o dashboard.
- Verificar os seis itens de navegação; os cinco módulos futuros devem abrir a página informativa, sem apresentar funções fictícias.
- Inspecionar visualmente o layout em desktop, tablet e celular, confirmando o recolhimento/abertura do menu e a adaptação dos cards sem overflow horizontal.
- Confirmar que os quatro indicadores estão presentes e identificados como fictícios.
- Conferir acessibilidade básica: estrutura semântica, botão de menu com nome/estado acessíveis, foco visível e links distinguíveis.
- Como não há projeto de testes no repositório, não adicionar framework de testes nesta F01; registrar testes automatizados como dependência futura se a equipe desejar.

## 8. Riscos e dependências

- A SPEC está marcada como “Rascunho”; deve permanecer a referência aprovada antes da implementação.
- `docs/00-project/ROADMAP.md` e `docs/01-guidelines/CODING-STANDARDS.md` não existem nos caminhos indicados pelas instruções permanentes. A arquitetura, produto e stack foram consultados; confirmar/criar os documentos ausentes é uma pendência de governança, não parte automática desta F01.
- `DEVELOPMENT-STATUS.md` também não foi localizado; portanto, não há arquivo atual para atualizar conforme o fluxo permanente. A criação desse documento deve ser decidida antes ou durante a aprovação da implementação.
- Não há biblioteca de ícones dedicada disponível nem será adicionada uma sem aprovação. A interface deverá continuar compreensível sem depender de ícones externos.
- A navegação informativa exige uma rota e uma View adicionais, mantendo explícito que os módulos não estão implementados.
- Os valores ilustrativos podem ser confundidos com dados reais se o aviso de ficção não for visível; o aviso deve acompanhar o dashboard e os cards.

## 9. Decisões visuais registradas

- Navegação móvel: sidebar recolhida por padrão e controlada por botão.
- Módulos futuros: links abrem uma página genérica de aviso “em breve”, sem simular funcionalidades.
- Identidade de cores e estilo: seguir a SPEC (sidebar azul-marinho, fundo principal cinza-claro, cards brancos, tipografia legível e destaques moderados).
- Dependências: reutilizar recursos locais existentes; não adicionar bibliotecas, fontes remotas ou frameworks frontend.

## Aprovação

- [ ] Aprovado
- [x] Aprovado com alterações
- [ ] Rejeitado

Comentários/alterações solicitadas:
    Aprovado, só destacaria três cuidados:
    - Ícones: cada item do menu deve ter uma área reservada de dimensões consistentes, por exemplo, um círculo de 32 × 32 px, com borda e fundo contrastante. O texto deve começar sempre na mesma posição.
    - Substituição futura: essa área deve ser um elemento independente do texto, para que posteriormente possamos inserir SVG, imagem ou componente de uma biblioteca sem reconstruir o menu.
    - Development Status: o Copilot deve criar ou preencher docs/DEVELOPMENT-STATUS.md, conforme você autorizou, registrando a F01 como em andamento e, depois, concluída somente quando os critérios forem validados.Vamos prosseguir sem o roadmap mesmo, porém o development status foi criado e você pode iniciar o preenchimento
_
