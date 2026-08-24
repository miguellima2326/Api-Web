# Lista 1 - Desenvolvimento Web

Nesta atividade eu criei uma API simples em ASP.NET Core. Ela possui uma parte para calcular o IMC de uma pessoa e outra para calcular o valor de um frete.

## Como executei o projeto

Depois de baixar o projeto, abri a pasta no Visual Studio e executei a API. Também é possível executar pelo terminal com o comando:

```bash
dotnet run
```

## Como testei no Postman

Eu usei o Postman para testar as rotas. Primeiro deixei a API executando e copiei a URL exibida no terminal. No meu caso, usei `http://localhost:5078` como início das URLs.

### Cálculo de IMC

No Postman criei uma requisição com o método POST e usei a URL:

```text
http://localhost:5078/api/pessoa/calcular-imc
```

Na aba Body selecionei a opção raw, JSON, e enviei:

```json
{
  "nome": "Maria",
  "peso": 60,
  "altura": 1.65
}
```

O resultado retornado foi o nome da pessoa e o IMC calculado.

### Consulta da tabela de IMC

Para consultar a descrição do IMC, criei uma requisição GET com a URL:

```text
http://localhost:5078/api/pessoa/consulta-tabela-imc?imc=22.04
```

O retorno foi a descrição `Peso normal`.

### Cálculo de frete

Criei outra requisição POST e usei a URL:

```text
http://localhost:5078/api/frete/calcular
```

Na aba Body selecionei raw, JSON, e enviei:

```json
{
  "nome": "Caixa",
  "peso": 2.5,
  "altura": 10,
  "largura": 20,
  "comprimento": 30,
  "uf": "MG"
}
```

O retorno mostrou o volume, a tarifa da UF e o valor final do frete.

## Respostas teóricas

O model representa os dados da aplicação. O controller recebe a requisição, executa a regra de negócio e devolve uma resposta. A herança de `ControllerBase` disponibiliza recursos de API como `Ok()`, `BadRequest()` e `NotFound()`.

Quando digitamos uma URL no navegador, ele faz uma requisição GET para buscar informações. Uma requisição POST envia dados e precisa ser feita por formulário, JavaScript, Postman ou outra ferramenta.

| Ação | Verbo HTTP |
|---|---|
| Criar aula | POST |
| Remover material | DELETE |
| Listar disciplinas | GET |
| Listar alunos | GET |
| Atualizar material | PUT |
| Lançar nota | POST |

`Ok()` retorna 200 e indica sucesso. `BadRequest()` retorna 400 e indica dados inválidos. `NotFound()` retorna 404 e indica que o recurso não foi encontrado.

Na URL `https://minhaapi.com.br/api/vendas`, `https://` é o protocolo seguro, `minhaapi.com.br` é o domínio da API e `/api/vendas` é a rota do recurso vendas.

O frete é calculado por `volume = altura × largura × comprimento` e `valor do frete = volume × R$ 1,00 + tarifa da UF`.
