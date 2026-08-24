namespace EntregaLista1.Models;

public class Produto
{
    public string Nome { get; set; } = string.Empty;
    public float Peso { get; set; }
    public float Altura { get; set; }
    public float Largura { get; set; }
    public float Comprimento { get; set; }
    public string Uf { get; set; } = string.Empty;
}
