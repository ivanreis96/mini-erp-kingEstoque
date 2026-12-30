# F02 - Gerenciamento de Produtos

## Status

Concluída — implementada e validada.

## 1. Objetivo

Implementar o módulo de gerenciamento de produtos do KingEstoque, permitindo cadastrar, consultar, editar e excluir produtos.

Esta será a primeira funcionalidade do projeto com persistência real de dados, utilizando SQL Server e Entity Framework Core.

O módulo deverá servir como base de aprendizado para:
- Desenvolvimento com ASP.NET Core MVC.
- Criação e utilização de Models.
- Comunicação entre Controllers e Views.
- Criação de formulários Razor.
- Model Binding.
- Validação de dados com Data Annotations.
- Persistência com Entity Framework Core.
- Operações CRUD.
- Organização e manutenção de aplicações web.

## 2. Escopo funcional

O módulo deverá permitir:

- Listar produtos cadastrados.
- Visualizar os detalhes de um produto.
- Cadastrar novos produtos.
- Editar produtos existentes.
- Excluir produtos mediante confirmação.
- Validar os dados enviados pelos formulários.
- Persistir as informações no banco de dados.
- Exibir mensagens de sucesso e de validação.
- Permitir a navegação entre as operações do módulo.

## 3. Campos do produto

A entidade Product deverá possuir os seguintes campos:

| Campo | Tipo esperado | Obrigatório | Descrição |
|---|---|---|---|
| Id | int | Sim | Identificador único gerado pelo sistema |
| Name | string | Sim | Nome do produto |
| Description | string | Não | Descrição do produto |
| Price | decimal | Sim | Preço unitário de venda |
| StockQuantity | int | Sim | Quantidade disponível em estoque |
| IsActive | bool | Sim | Indica se o produto está ativo |

Os tipos e as configurações definitivas deverão seguir as convenções do projeto e ser avaliados durante o planejamento técnico.

## 4. Regras de negócio

### 4.1 Nome

- O nome do produto é obrigatório.
- Não deve ser permitido cadastrar produtos com nome vazio ou contendo apenas espaços.
- O sistema deverá apresentar uma mensagem de validação quando o nome não for informado corretamente.

### 4.2 Descrição

- A descrição é opcional.
- A ausência de descrição não deve impedir o cadastro ou a edição.

### 4.3 Preço

- O preço é obrigatório.
- O preço deverá ser maior que zero.
- Valores inválidos deverão ser rejeitados pelo servidor.
- A interface deverá apresentar uma mensagem de validação adequada.
- Os campos de preço no cadastro e na edição deverão exibir a entrada em reais com vírgula decimal e duas casas, iniciando em `0,00`.
- A entrada será progressiva: os dígitos digitados da direita para a esquerda preenchem centavos primeiro (por exemplo, `1` resulta em `0,01`, `12` em `0,12` e `123` em `1,23`).
- Ao enviar o formulário, o valor deverá ser vinculado como `decimal`, preservando as duas casas decimais; a máscara visual não deverá alterar o valor numérico persistido.

### 4.4 Estoque

- A quantidade em estoque é obrigatória.
- O estoque inicial poderá ser zero.
- Não serão permitidas quantidades negativas.

### 4.5 Situação do produto

- Produtos poderão estar ativos ou inativos.
- Produtos inativos não deverão aparecer na listagem padrão.
- A situação deverá ser apresentada nos detalhes do produto.
- A edição deverá permitir alterar a situação do produto.

### 4.6 Exclusão

- A exclusão deverá exigir confirmação do usuário.
- O sistema deverá informar qual produto será excluído.
- Após a confirmação, o produto deverá deixar de existir no cadastro.
- O sistema deverá apresentar uma mensagem de sucesso após a exclusão.
- Caso a operação não possa ser concluída, o sistema deverá informar o problema sem apresentar uma confirmação falsa de sucesso.

A exclusão será considerada uma operação de remoção do cadastro, não uma simples desativação.

## 5. Listagem de produtos

A página de listagem deverá:

- Exibir os produtos cadastrados.
- Apresentar os principais dados de cada produto.
- Permitir acesso aos detalhes do produto.
- Permitir iniciar a edição de um produto.
- Permitir iniciar a exclusão de um produto.
- Exibir somente produtos ativos por padrão.
- Apresentar uma mensagem informativa quando não houver produtos cadastrados ou disponíveis para exibição.
- Disponibilizar uma ação para cadastrar um novo produto.

Dados esperados na listagem:

- Nome.
- Preço.
- Quantidade em estoque.
- Situação.
- Ações disponíveis.

Não é necessário implementar paginação, filtros avançados ou ordenação personalizada nesta etapa.

## 6. Cadastro de produtos

A página de cadastro deverá:

- Apresentar um formulário com os campos do produto.
- Permitir informar nome, descrição, preço e estoque inicial.
- Permitir definir a situação do produto.
- Validar os dados enviados.
- Preservar os valores preenchidos quando houver erros de validação, sempre que possível.
- Apresentar mensagens de erro próximas aos campos correspondentes.
- Permitir cancelar a operação e retornar à listagem.
- Salvar o produto no banco de dados após validação bem-sucedida.
- Redirecionar o usuário para uma página adequada após o cadastro.
- Exibir uma mensagem de sucesso após a conclusão.

## 7. Edição de produtos

A página de edição deverá:

- Carregar os dados do produto selecionado.
- Permitir alterar os campos editáveis.
- Validar os dados enviados.
- Preservar o identificador original do produto.
- Impedir a edição de produtos inexistentes.
- Apresentar mensagens de validação.
- Salvar as alterações no banco de dados.
- Exibir uma mensagem de sucesso após a atualização.

## 8. Detalhes do produto

A página de detalhes deverá:

- Exibir as informações cadastradas do produto.
- Permitir retornar à listagem.
- Disponibilizar acesso à edição.
- Apresentar a situação do produto.
- Não permitir alterações diretamente na página de detalhes.

## 9. Exclusão de produtos

A operação de exclusão deverá:

- Identificar o produto selecionado.
- Apresentar uma tela ou mecanismo de confirmação.
- Exibir o nome do produto que será excluído.
- Permitir cancelar a operação.
- Executar a exclusão somente após confirmação.
- Retornar à listagem após a conclusão.
- Informar o resultado da operação ao usuário.

A implementação deverá evitar que uma simples navegação para uma URL execute uma exclusão sem confirmação explícita.

## 10. Validação

A funcionalidade deverá utilizar validação server-side.

As validações deverão contemplar:

- Nome obrigatório.
- Preço maior que zero.
- Estoque não negativo.
- Tipos e formatos válidos para os campos.
- Identificação de produtos inexistentes nas operações de consulta, edição e exclusão.

Quando apropriado, deverão ser utilizadas Data Annotations e recursos de validação do ASP.NET Core MVC.

A validação JavaScript poderá ser utilizada como complemento de experiência do usuário, mas nunca substituir a validação do servidor.

## 11. Persistência

Os dados dos produtos deverão ser armazenados em SQL Server.

A persistência deverá utilizar Entity Framework Core, respeitando a versão compatível com .NET 10.

O módulo deverá permitir:

- Criar registros.
- Consultar registros.
- Atualizar registros.
- Excluir registros.

As alterações deverão persistir após o encerramento e reinício da aplicação.

A implementação deverá considerar a estrutura de banco de dados já existente no projeto e evitar recriar configurações desnecessárias.

## 12. Requisitos técnicos

- C#.
- ASP.NET Core MVC.
- .NET 10.
- Razor Views.
- Entity Framework Core 10.
- SQL Server.
- HTML5.
- CSS3.
- JavaScript puro, quando necessário.
- Reutilização do layout compartilhado existente.
- Respeito à arquitetura MVC.
- Validação server-side.
- Uso de migrations para evolução do banco, conforme a estratégia definida no projeto.

Não deverão ser introduzidos frameworks frontend adicionais.

## 13. Interface e experiência do usuário

A interface deverá:

- Seguir a identidade visual definida na F01.
- Utilizar o layout compartilhado do KingEstoque.
- Apresentar formulários claros e organizados.
- Disponibilizar ações de navegação intuitivas.
- Exibir mensagens de sucesso, erro e validação.
- Evitar navegação para páginas inexistentes.
- Manter consistência visual entre listagem, cadastro, edição e detalhes.

A interface deverá ser utilizável em desktop e dispositivos menores, respeitando a responsividade definida na F01.

## 14. Critérios de aceitação

A funcionalidade será considerada concluída quando:

- [ ] A aplicação permitir listar produtos persistidos no banco.
- [ ] A aplicação permitir visualizar detalhes de um produto.
- [ ] A aplicação permitir cadastrar um produto.
- [ ] A aplicação permitir editar um produto.
- [ ] A aplicação permitir excluir um produto mediante confirmação.
- [ ] O nome do produto for validado como obrigatório.
- [ ] O preço não aceitar valores iguais ou menores que zero.
- [ ] Cadastro e edição exibirem a máscara `0,00` e deslocarem os dígitos digitados para as casas decimais conforme a regra de entrada progressiva.
- [ ] O valor mascarado ser convertido e persistido como decimal com duas casas, incluindo após erro de validação e reexibição do formulário.
- [ ] O estoque não aceitar valores negativos.
- [ ] Produtos inativos não aparecerem na listagem padrão.
- [ ] Os dados persistirem no SQL Server.
- [ ] Os formulários apresentarem mensagens de validação.
- [ ] As operações apresentarem mensagens adequadas de sucesso ou erro.
- [ ] A funcionalidade respeitar a arquitetura MVC.
- [ ] A interface utilizar o layout compartilhado.
- [ ] O projeto compilar sem erros.
- [ ] Os testes e validações previstos no plano forem executados.
- [ ] A documentação de aprendizado for atualizada.

## 15. Fora do escopo

Não fazem parte desta funcionalidade:

- Categorias de produtos.
- Cadastro de fornecedores.
- Imagens de produtos.
- Código de barras.
- Importação ou exportação de planilhas.
- Histórico de movimentações de estoque.
- Controle de entrada e saída de estoque.
- Alertas automáticos de estoque baixo.
- Integração com vendas.
- Integração com clientes.
- Controle de permissões.
- Autenticação e autorização.
- Paginação.
- Filtros avançados.
- Relatórios.
- Dashboard com dados reais.

Esses recursos poderão ser considerados em funcionalidades futuras.

## 16. Objetivos de aprendizado

Ao concluir esta funcionalidade, o usuário deverá compreender:

- Como uma entidade C# representa um produto.
- Como ASP.NET Core MVC organiza Controllers, Models e Views.
- Como Razor gera HTML no servidor.
- Como formulários enviam dados ao Controller.
- Como funciona Model Binding.
- Como Data Annotations são utilizadas para validação.
- Como o Controller recebe e valida dados.
- Como Entity Framework Core realiza operações CRUD.
- Como o DbContext representa a sessão de trabalho com o banco.
- Como migrations evoluem a estrutura do banco.
- Como uma máscara de entrada no navegador mantém a apresentação monetária separada do valor decimal vinculado no servidor.
- Como a aplicação consulta, cria, atualiza e exclui registros.
- Como tratar erros e apresentar mensagens ao usuário.
- Como separar responsabilidades sem criar abstrações desnecessárias.

## 17. Orientação para o planejamento

O SDD Planner deverá:

1. Consultar a documentação geral do KingEstoque.
2. Inspecionar a estrutura atual do projeto.
3. Verificar se já existe configuração de banco de dados.
4. Verificar os pacotes e versões do Entity Framework Core.
5. Identificar a abordagem de persistência mais adequada à arquitetura atual.
6. Avaliar os arquivos necessários para a funcionalidade.
7. Identificar dúvidas ou decisões técnicas que precisam de aprovação.
8. Criar o PLAN.md detalhado.
9. Apresentar o plano para revisão.
10. Aguardar aprovação explícita antes de qualquer implementação.

Esta especificação não autoriza automaticamente a implementação.

O plano deverá ser revisado e aprovado antes que o Implementation Agent execute qualquer alteração no código-fonte.
