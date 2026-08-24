using EntregaLista1.Models;
using Microsoft.AspNetCore.Mvc;

namespace EntregaLista1.Controllers;

[ApiController]
[Route("api/frete")]
public class FreteController : ControllerBase
{
    private const decimal TaxaPorCm3 = 1.00m;

    [HttpPost("calcular")]
    public IActionResult Calcular([FromBody] Produto produto)
    {
        if (string.IsNullOrWhiteSpace(produto.Nome) || produto.Peso <= 0 || produto.Altura <= 0 || produto.Largura <= 0 || produto.Comprimento <= 0)
            return BadRequest("Preencha nome, peso, altura, largura e comprimento com valores maiores que zero.");

        decimal volume = (decimal)produto.Altura * (decimal)produto.Largura * (decimal)produto.Comprimento;
        decimal tarifaUf = ObterTarifa(produto.Uf);
        decimal valorFrete = (volume * TaxaPorCm3) + tarifaUf;

        return Ok(new { produto.Nome, produto.Peso, uf = produto.Uf.ToUpper(), volumeCm3 = Math.Round(volume, 2), tarifaUf, valorFrete = Math.Round(valorFrete, 2) });
    }

    private static decimal ObterTarifa(string? uf)
    {
        return uf?.Trim().ToUpper() switch
        {
            "SP" => 50.00m,
            "RJ" => 60.00m,
            "MG" => 55.00m,
            _ => 70.00m
        };
    }
}
