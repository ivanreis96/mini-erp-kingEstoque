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

## Pontos para estudar

- Diferença entre Data Annotations e validações customizadas.
- Ciclo de vida do DbContext por requisição.
- Migrações e evolução de um banco existente.
- Rastreamento e `AsNoTracking`.
- Proteção antifalsificação em formulários POST.