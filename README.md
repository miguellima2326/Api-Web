# Lista 1 - Desenvolvimento Web

## Como executar

```bash
dotnet run
```

Teste com Postman ou Insomnia.

## Rotas

POST `/api/pessoa/calcular-imc`

```json
{
  "nome": "Maria",
  "peso": 60,
  "altura": 1.65
}
```

GET `/api/pessoa/consulta-tabela-imc?imc=22.04`

POST `/api/frete/calcular`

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

## Respostas teóricas

O model representa os dados da aplicação. O controller recebe a requisição, executa a regra de negócio e devolve uma resposta. A herança de `ControllerBase` disponibiliza recursos de API como `Ok()`, `BadRequest()` e `NotFound()`.

Ao digitar uma URL no navegador, ele faz uma requisição GET para buscar informações. Um POST envia dados e precisa ser feito por formulário, JavaScript, Postman ou Insomnia.

| Ação | Verbo HTTP |
|---|---|
| Criar aula | POST |
| Remover material | DELETE |
| Listar disciplinas | GET |
| Listar alunos | GET |
| Atualizar material | PUT |
| Lançar nota | POST |

`Ok()` retorna 200 e indica sucesso. `BadRequest()` retorna 400 e indica dados inválidos. `NotFound()` retorna 404 e indica que o recurso não foi encontrado.

Em `https://minhaapi.com.br/api/vendas`, `https://` é o protocolo seguro, `minhaapi.com.br` é o domínio da API e `/api/vendas` é a rota do recurso vendas.

O frete é calculado por `volume = altura × largura × comprimento` e `valor do frete = volume × R$ 1,00 + tarifa da UF`.
