# Status de desenvolvimento

## F01 — Layout e Estrutura Visual

**Status:** Concluída.

Plano aprovado com alterações e critérios de aceitação da SPEC verificados.

### Validação realizada

- `dotnet build`: compilação concluída sem erros e sem avisos.
- Dashboard acessível na rota inicial, com quatro indicadores identificados
  como fictícios.
- Os seis itens do menu foram verificados; os cinco módulos ainda não
  implementados abrem páginas informativas e permitem retornar ao dashboard.
- Um identificador de módulo inválido retorna HTTP 404. A rota de
  privacidade existente permanece acessível.
- Layout verificado no navegador integrado nas larguras de 1440, 1024, 768,
  375 e 320 px, sem rolagem horizontal indevida nos casos testados.
- Menu móvel: abertura e fechamento, estado acessível, foco por teclado,
  Escape e mudança de largura verificados. Sem o script da F01, a navegação
  permanece visível.
- Os seis espaços reservados para ícones possuem 32 × 32 px e alinhamento
  uniforme dos textos.

Não foram adicionadas dependências nem projetos de testes automatizados.

## F02 — Gerenciamento de Produtos

**Status:** Concluída.

Plano aprovado e critérios da SPEC validados.

### Validação realizada

- `dotnet build`: compilação concluída sem erros e sem avisos.
- Migration `InitialCreateProducts` gerada e aplicada no banco
  `KingEstoqueDb` da instância SQL Server Express `localhost\SQLEXPRESS`.
- Tabela `Products` criada com os seis campos da entidade.
- Cadastro, edição e exclusão confirmada validados pelas rotas HTTP do MVC.
- GET de exclusão apresentou confirmação sem remover o registro; o POST removeu
  o registro.
- Produto inativo deixou de aparecer na listagem padrão e permaneceu acessível
  pelos detalhes.
- Nome somente com espaços, preço zero e estoque negativo foram rejeitados
  pela validação server-side.
- IDs inexistentes em detalhes retornaram HTTP 404.
- Dados temporários utilizados durante a validação foram removidos.

Não foram adicionadas bibliotecas frontend, camadas arquiteturais ou projetos
de testes automatizados.