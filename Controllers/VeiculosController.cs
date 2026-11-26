using LocadoraApi.Models;
using LocadoraApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoRepository _repository;

    public VeiculosController(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        var resultado = _repository.ObterTodos().Select(v => new
        {
            id = v.Id,
            tipo = v.GetType().Name,
            placa = v.Placa,
            modelo = v.Modelo,
            anofabricacao = v.AnoFabricacao,
            descricao = v.Descricao(),
            diaria = v.CalcularDiaria()
        });

        return Ok(resultado);
    }

    [HttpPost("carro")]
    public IActionResult CadastrarCarro([FromBody] Carro carro)
    {
        if (string.IsNullOrWhiteSpace(carro.Placa))
            return BadRequest("RV01: a placa é obrigatória.");

        if (string.IsNullOrWhiteSpace(carro.Modelo))
            return BadRequest("RV02: o modelo é obrigatório.");

        var anoMaximo = DateTime.Now.Year + 1;
        if (carro.AnoFabricacao < 1900 || carro.AnoFabricacao > anoMaximo)
            return BadRequest($"RV03: o ano de fabricação deve estar entre 1900 e {anoMaximo}.");

        if (carro.NumeroPortas < 2 || carro.NumeroPortas > 5)
            return BadRequest("RV04: o número de portas deve estar entre 2 e 5.");

        _repository.Adicionar(carro);

        return CreatedAtAction(nameof(Listar), carro);
    }

    [HttpGet("{id}/valor")]
    public IActionResult ObterValor(int id)
    {
        var veiculo = _repository.ObterPorId(id);
        if (veiculo == null)
            return NotFound($"Veículo com Id {id} não encontrado.");

        var hoje = DateTime.Today;

        var diaria = veiculo.CalcularDiaria();
        var diasLocados = veiculo.DataLocacao.HasValue
            ? Math.Max(0, (hoje - veiculo.DataLocacao.Value.Date).Days)
            : 0;
        var valorTotal = diaria * diasLocados;

        return Ok(new
        {
            id = veiculo.Id,
            placa = veiculo.Placa,
            dataLocacao = veiculo.DataLocacao,
            dataDevolucaoPrevista = veiculo.DataLocacao?.AddDays(Veiculo.PrazoLocacaoDias),
            diaria,
            diasLocados,
            valorTotal
        });
    }
}
