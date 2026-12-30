# F02 - Plano de Implementação: Gerenciamento de Produtos

## Status

Aprovado.

## 1. Diagnóstico atual

- A aplicação segue ASP.NET Core MVC em .NET 10. A rota padrão aponta para `Home/Index`.
- Existem somente `HomeController`, `ErrorViewModel` e as Views da F01; ainda não há entidade Product, controller ou Views de produtos.
- O layout compartilhado em `Views/Shared/_Layout.cshtml` contém o link Produtos apontando para a página informativa da F01.
- O projeto já referencia `Microsoft.EntityFrameworkCore.SqlServer` e `Microsoft.EntityFrameworkCore.Design` na versão 10.0.16.
- Ainda não existem `Data/ApplicationDbContext`, configuração do EF Core no `Program.cs`, connection string ou migrations.
- O `appsettings.Development.json` não contém configuração de conexão. A estratégia concreta de SQL Server deverá ser confirmada antes de executar migrations ou testar persistência.
- Não foi encontrado projeto de testes automatizados. Os documentos de roadmap e guidelines de código, banco, UI e testes citados nas instruções não existem nos caminhos esperados. `docs/DEVELOPMENT-STATUS.md` existe e registra a F01 como concluída.
- O `LEARNING.md` específico da F02 já existe e deverá ser atualizado após a implementação aprovada.

## 2. Abordagem proposta

Implementar o CRUD de produtos usando o MVC existente, EF Core e SQL Server, sem criar camadas ou dependências adicionais. O Controller coordenará as operações assíncronas com `ApplicationDbContext`; as Views Razor serão responsáveis por exibir listagem, formulário, detalhes e confirmação de exclusão.

O fluxo incluirá:

- Listagem somente de produtos ativos por padrão, com nome, preço, estoque, situação e ações.
- Cadastro e edição com validação server-side; o estoque aceita zero, o preço deve ser maior que zero e o nome não pode ser vazio ou conter apenas espaços.
- A entidade `Product` terá exatamente os seis campos da SPEC: `Id`, `Name`, `Description`, `Price`, `StockQuantity` e `IsActive`.
- `Description` será persistida e disponível nos formulários de cadastro e edição e na página de detalhes. A listagem permanecerá limitada aos dados definidos pela SPEC: nome, preço, estoque, situação e ações.
- Novos produtos terão `IsActive = true` por padrão, com o formulário permitindo alterar a situação entre ativo e inativo.
- Produtos inativos não aparecerão na listagem padrão, mas poderão ser consultados pelos detalhes e terão sua situação editável.
- Detalhes em modo de leitura.
- Exclusão permanente após confirmação explícita, usando uma requisição POST protegida contra falsificação de requisição; abrir uma URL por GET não excluirá dados.
- Respostas de não encontrado para IDs inexistentes e mensagens de sucesso somente após persistência confirmada.
- Feedback entre redirecionamentos usando o mecanismo existente do ASP.NET Core MVC, sem introduzir serviço de notificação.
- Migrations do EF Core para criar/evoluir o esquema, aplicadas ao SQL Server escolhido para desenvolvimento.

## 3. Etapas de implementação

1. Verificar se SQL Server LocalDB está disponível no ambiente de desenvolvimento. Caso esteja, utilizar LocalDB com uma connection string apropriada e configurar `DefaultConnection` sem registrar credenciais no repositório. Caso não esteja disponível, interromper a configuração do banco e solicitar confirmação antes de instalar ou alterar a estratégia de persistência.
2. Criar a entidade `Product` com os campos da SPEC e validações server-side apropriadas para nome, preço e estoque.
3. Criar `ApplicationDbContext`, expor o conjunto de produtos e registrar o contexto no container de dependências em `Program.cs`, lendo `DefaultConnection` da configuração.
4. Criar e aplicar a migration inicial de Products com Entity Framework Core, sem recriar pacotes que já existem no projeto.
5. Implementar `ProductsController` com ações assíncronas para Index, Details, Create, Edit e Delete (confirmação GET e exclusão POST). Tratar ausência de registros por ID, preservar valores submetidos em falhas de validação e não reportar sucesso se a gravação falhar.
6. Criar as Views Razor correspondentes, exibindo validações junto aos campos, situação do produto, navegação de cancelamento e confirmação com o nome do item.
7. Alterar a navegação no layout compartilhado para encaminhar Produtos à listagem e marcar a seção ativa; remover o mapeamento de Produtos da rota informativa `HomeController.ComingSoon`, mantendo os demais módulos futuros inalterados.
8. Atualizar `LEARNING.md` da F02 com decisões, conceitos de MVC, Model Binding, validação, EF Core e migrations. Atualizar `DEVELOPMENT-STATUS.md` para F02 somente após validar os critérios de conclusão.
9. Executar build e as verificações de persistência e interface listadas na estratégia de testes.

## 4. Arquivos previstos

### Criar

- `Models/Product.cs` — entidade com `Id`, `Name`, `Description`, `Price`, `StockQuantity` e `IsActive`, além das validações do produto.
- `Data/ApplicationDbContext.cs` — contexto e conjunto de produtos do EF Core.
- `Controllers/ProductsController.cs` — operações MVC para o CRUD e tratamento de registros inexistentes.
- `Views/Products/Index.cshtml` — listagem, estado vazio e ações.
- `Views/Products/Details.cshtml` — dados somente para leitura.
- `Views/Products/Create.cshtml` — formulário de cadastro.
- `Views/Products/Edit.cshtml` — formulário de edição.
- `Views/Products/Delete.cshtml` — confirmação explícita de exclusão.
- Migration inicial gerada pelo EF Core em `Migrations/` — esquema da entidade Product.

### Modificar

- `Program.cs` — registrar `ApplicationDbContext` com SQL Server.
- `appsettings.Development.json` ou configuração externa de desenvolvimento — fornecer `ConnectionStrings:DefaultConnection` para o LocalDB, quando disponível, sem credenciais versionadas. Não alterar o servidor ou instalar novas dependências sem confirmação caso o LocalDB não esteja disponível.
- `Views/Shared/_Layout.cshtml` — ligar Produtos ao controller e à listagem da F02 e manter a indicação da seção ativa.
- `Controllers/HomeController.cs` — deixar de apresentar Produtos como módulo “em breve”.
- `docs/02-features/F02-products/LEARNING.md` — registrar o aprendizado após a implementação.
- `docs/DEVELOPMENT-STATUS.md` — registrar F02 como concluída apenas após validação.

Não serão alterados arquivos fora desse escopo nem adicionadas dependências de frontend ou backend.

## 5. Componentes MVC e validação

- **Model:** `Product` representa os seis campos da SPEC. Validações apropriadas serão declaradas no servidor, usando Data Annotations e recursos do MVC.
- **Controller:** `ProductsController` consulta e persiste via EF Core; ações de leitura/edição/exclusão verificam o ID. Exclusões ocorrerão somente em POST com proteção antifalsificação.
- **Views:** formulários usam helpers Razor e mensagens de validação; a tela de detalhes não permitirá edição direta; a listagem padrão não inclui produtos inativos.
- **Persistência:** `ApplicationDbContext` será registrado por injeção de dependência. As operações de banco serão assíncronas quando disponíveis nos padrões do EF Core.
- **Feedback:** erros de validação mantêm os valores do formulário; operações bem-sucedidas retornam à página apropriada com mensagem; falhas de persistência não produzem mensagem de sucesso.
- **Layout:** as páginas reutilizam o layout da F01 e preservam a navegação existente dos módulos que ainda não foram implementados.

## 6. Estratégia de testes e validação

Como o repositório não possui projeto de testes, esta proposta não adiciona framework ou projeto de teste. A validação será feita com:

- `dotnet build` sem erros.
- Aplicação da migration no SQL Server de desenvolvimento selecionado.
- Verificação manual no navegador: lista vazia e preenchida; criação válida; detalhes; edição; cancelamento e confirmação de exclusão.
- Verificação de regras: nome ausente/em branco, preço zero ou negativo, estoque negativo e estoque zero; erros permanecem no formulário com mensagens adequadas.
- Verificação de situação: produto inativo não aparece na listagem padrão, mas sua situação aparece nos detalhes e pode ser alterada na edição.
- Verificação de IDs inexistentes para detalhes, edição e exclusão, sem confirmação falsa de sucesso.
- Verificação de segurança/semântica da exclusão: GET apresenta confirmação e não remove; POST confirmado remove e retorna à listagem.
- Reinício da aplicação e consulta dos registros para confirmar persistência.
- Inspeção da interface em desktop e largura móvel, utilizando o layout compartilhado e sem rolagem horizontal indevida.

## 7. Critérios de conclusão

- Todos os critérios de aceitação da SPEC para CRUD, validação, produtos inativos, mensagens, layout e persistência foram verificados.
- Migrations e operações CRUD funcionam na instância de desenvolvimento aprovada.
- `dotnet build` conclui sem erros.
- `LEARNING.md` e `DEVELOPMENT-STATUS.md` são atualizados após a validação, sem declarar a funcionalidade concluída antes disso.

## 8. Riscos, dependências e decisões pendentes

- **Instância SQL Server:** verificar antes da implementação se SQL Server LocalDB está disponível. Utilizá-lo se confirmado pelo ambiente; caso contrário, não instalar nem alterar a estratégia sem nova confirmação do usuário.
- **Situação inicial:** produto novo será ativo por padrão (`IsActive = true`) e o usuário poderá alterar a situação no cadastro e na edição.
- **Ferramenta de migrations:** os pacotes EF Core necessários já estão declarados, mas a disponibilidade/configuração da ferramenta `dotnet ef` ainda não foi verificada. Se não estiver disponível, confirmar a necessidade antes de instalar ferramenta ou dependência.
- **Documentação ausente:** roadmap e guidelines citados pelas instruções não foram encontrados; o plano se baseia na SPEC atual e nos documentos existentes de arquitetura, produto, stack, status e na implementação da F01. A ausência não impede este planejamento, mas padrões específicos ainda não documentados não serão presumidos.
- **Testes automatizados:** inexiste projeto de testes. A proposta mantém a validação manual e o build, sem adicionar infraestrutura de teste fora do escopo atual.

## Aprovação

- [x] Aprovado
- [ ] Aprovado com alterações
- [ ] Rejeitado

Decisões/comentários:

- Revisão incorporada: entidade completa, descrição persistida e editável, `IsActive = true` por padrão, inativos fora da listagem padrão e uso condicionado ao LocalDB.
- Aprovação final desta revisão necessária antes da implementação.

## Aditivo — Máscara de entrada do preço

**Status:** Implementado; validação integrada de model binding e persistência pendente.

### Objetivo e comportamento

Adicionar aos campos de preço das Views de cadastro e edição uma máscara monetária progressiva. O campo deverá começar em `0,00`; cada dígito digitado será tratado como um algarismo do valor em centavos (`1` → `0,01`, `12` → `0,12`, `123` → `1,23`). A apresentação utilizará vírgula decimal e não incluirá separador de milhar, para manter o valor compatível com a validação existente e com o model binding.

Ao submeter o formulário, o texto exibido deverá continuar sendo um número decimal compreensível pela cultura `pt-BR` configurada na aplicação. O model binder do ASP.NET Core converterá o valor para `decimal`, e o EF Core continuará persistindo-o na coluna `decimal(18,2)` existente. Não há mudança de entidade, migration ou formato de armazenamento prevista.

A máscara será uma melhoria progressiva em JavaScript puro. Cadastro e edição deverão inicializar corretamente tanto o valor zero quanto um preço já persistido. A entrada resultante deverá continuar compatível com as validações client-side e server-side; em erros de validação, o valor reapresentado deverá continuar legível e correto.

### Arquivos e etapas previstos

1. Adicionar a inicialização e formatação da máscara em `wwwroot/js/site.js`, sem afetar as interações atuais do menu.
2. Marcar os campos `Price` de `Views/Products/Create.cshtml` e `Views/Products/Edit.cshtml` para habilitar a máscara, mantendo-os utilizáveis sem JavaScript.
3. Ajustar `Views/Shared/_ValidationScriptsPartial.cshtml` somente se necessário para que a validação client-side aceite a vírgula e exatamente até duas casas decimais produzidas pela máscara.
4. Confirmar que o middleware de localização `pt-BR` já presente em `Program.cs` continua definindo a cultura usada pelo model binding; preservar alterações locais existentes nesse arquivo.
5. Atualizar este aditivo e `LEARNING.md` após implementar e validar os critérios; não alterar o schema nem criar migration.

### Validação prevista

- Executar `dotnet build`.
- Testar cadastro e edição com entrada de `1`, `12`, `123` e uma sequência maior, confirmando os valores exibidos (`0,01`, `0,12`, `1,23` e o correspondente valor com duas casas).
- Confirmar submissão e model binding para centavos, reais e valores com mais de um algarismo inteiro; conferir que o valor persistido mantém exatamente duas casas.
- Reabrir a edição e confirmar que valores existentes aparecem corretamente mascarados.
- Provocar erro de validação e confirmar que o valor é preservado sem conversão duplicada.
- Confirmar que preço zero continua rejeitado e que não há regressão na validação client-side.
- Verificar que, com JavaScript indisponível, o formulário continua permitindo enviar um preço decimal válido usando vírgula.

### Aprovação deste aditivo

- [x] Aprovado
- [ ] Aprovado com alterações
- [ ] Rejeitado

Decisões/comentários:

- Aprovado explicitamente pelo usuário antes da implementação.
- A máscara, a validação client-side e o build foram verificados. A validação ponta a ponta do POST/EF Core/SQL Server permanece pendente, sem alteração ou inserção de dados no banco durante esta sessão.
