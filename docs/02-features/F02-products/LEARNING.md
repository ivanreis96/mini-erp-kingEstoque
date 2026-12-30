# F02 - Aprendizado: Gerenciamento de Produtos

## Resumo

A F02 adicionou o CRUD persistido de produtos ao KingEstoque. O módulo utiliza ASP.NET Core MVC, Razor, Entity Framework Core e SQL Server Express.

## Arquivos principais

- `Models/Product.cs`: entidade com os seis campos da SPEC e validações server-side.
- `Data/ApplicationDbContext.cs`: contexto EF Core e configuração da tabela Products.
- `Controllers/ProductsController.cs`: coordena listagem, detalhes, cadastro, edição e exclusão.
- `Views/Products/*.cshtml`: interface Razor das operações.
- `Migrations/`: migration inicial da tabela Products.
- `Program.cs`: registra o DbContext e a conexão SQL Server.
- `wwwroot/js/site.js`: máscara progressiva para digitar o preço como centavos.
- `Views/Shared/_ValidationScriptsPartial.cshtml`: valida números e intervalos com vírgula decimal no navegador.

## Conceitos utilizados

### Entidade e Data Annotations

`Product` representa uma linha da tabela. `[Required]`, `[Range]` e `[StringLength]` validam dados no servidor antes da persistência.

### Controller e Model Binding

O ASP.NET Core vincula os campos enviados pelo formulário às propriedades de `Product`. O Controller verifica `ModelState.IsValid` e devolve a View com os valores digitados quando há erro.

### Entity Framework Core

`ApplicationDbContext` representa a sessão de acesso ao banco. `DbSet<Product>` permite consultar e modificar produtos. `SaveChangesAsync` grava as alterações.

### Migration

A migration cria a tabela `Products`, configura tamanhos, precisão decimal e o valor padrão ativo.

### Exclusão segura

O GET apenas abre uma confirmação. O POST exige token antifalsificação e somente a action POST executa a remoção física.

## Fluxo de uma requisição

1. O navegador chama uma action de `ProductsController`.
2. O MVC aplica o route/model binding.
3. A action valida dados ou consulta o DbContext.
4. O EF Core gera comandos SQL.
5. O Controller retorna uma View ou redireciona.
6. Razor gera o HTML final no servidor.

### Entrada progressiva de preço

Os formulários de cadastro e edição marcam o campo de preço com `data-currency-input`. O JavaScript identifica esse atributo, conserva somente os algarismos digitados e os apresenta como reais e centavos, sempre com vírgula e duas casas. Assim, digitar `1`, `2` e `3` em sequência apresenta `0,01`, `0,12` e `1,23`.

A máscara altera somente a apresentação no navegador. O formulário envia um valor como `1,23`; com a cultura `pt-BR` aplicada à requisição, o model binder do ASP.NET Core converte esse texto para `decimal`. O Entity Framework Core continua persistindo a propriedade na coluna SQL Server `decimal(18,2)`, portanto não foi necessária uma migration.

A validação client-side também precisa entender a vírgula: a regra de número aceita até duas casas decimais, e a regra de intervalo converte a vírgula para ponto somente para comparar numericamente os limites. A validação server-side de `Product.Price` continua sendo a autoridade final.

## Pontos para estudar

- Diferença entre Data Annotations e validações customizadas.
- Ciclo de vida do DbContext por requisição.
- Migrações e evolução de um banco existente.
- Rastreamento e `AsNoTracking`.
- Proteção antifalsificação em formulários POST.
- Eventos `input` e `focus`, posição do cursor e máscaras de entrada progressivas.
- Diferença entre cultura de apresentação/model binding (`pt-BR`) e precisão decimal da coluna SQL.