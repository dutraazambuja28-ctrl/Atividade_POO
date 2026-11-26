namespace LocadoraApi.Models;

public abstract class Veiculo
{
    public const int PrazoLocacaoDias = 3;

    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int AnoFabricacao { get; set; }
    public DateTime? DataLocacao { get; set; }

    public abstract decimal CalcularDiaria();

    public virtual string Descricao()
    {
        return $"{Modelo} - placa {Placa} - ano {AnoFabricacao}";
    }
}
