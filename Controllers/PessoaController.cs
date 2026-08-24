using EntregaLista1.Models;
using Microsoft.AspNetCore.Mvc;

namespace EntregaLista1.Controllers;

[ApiController]
[Route("api/pessoa")]
public class PessoaController : ControllerBase
{
    [HttpPost("calcular-imc")]
    public IActionResult CalcularImc([FromBody] Pessoa pessoa)
    {
        if (string.IsNullOrWhiteSpace(pessoa.Nome) || pessoa.Peso <= 0 || pessoa.Altura <= 0)
            return BadRequest("Informe nome, peso e altura com valores maiores que zero.");

        float imc = pessoa.Peso / (pessoa.Altura * pessoa.Altura);
        return Ok(new { pessoa.Nome, imc = Math.Round(imc, 2) });
    }

    [HttpGet("consulta-tabela-imc")]
    public IActionResult ConsultaTabelaImc(float imc)
    {
        if (imc <= 0)
            return BadRequest("O IMC deve ser maior que zero.");

        string descricao;
        if (imc < 18.5) descricao = "Abaixo do peso";
        else if (imc < 25) descricao = "Peso normal";
        else if (imc < 30) descricao = "Sobrepeso";
        else if (imc < 35) descricao = "Obesidade grau I";
        else if (imc < 40) descricao = "Obesidade grau II";
        else descricao = "Obesidade grau III";

        return Ok(new { imc, descricao });
    }
}
