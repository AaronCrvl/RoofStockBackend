using FluentValidation.TestHelper;
using RoofStockBackend.Database.Dados.Objetos;
using RoofStockBackend.Validadores;
using Xunit;

namespace RoofStockBackend.Tests;

public class FechamentoEstoqueValidatorTester
{
    private readonly VldrFechamentoEstoque validator = new();

    [Fact]
    public void Validar_FechamentoComDatas()
    {
        var model = new FechamentoEstoque
        {
            DT_FECHAMENTO = new DateTime(2026, 1, 10),
            DT_INICIO_PERIODO = new DateTime(2026, 1, 1),
            DT_FINAL_PERIODO = new DateTime(2026, 1, 9)
        };
        validator.TestValidate(model).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validar_DatasNaoInformadas()
    {
        var result = validator.TestValidate(new FechamentoEstoque());
        result.ShouldHaveValidationErrorFor(item => item.DT_FECHAMENTO);
        result.ShouldHaveValidationErrorFor(item => item.DT_INICIO_PERIODO);
        result.ShouldHaveValidationErrorFor(item => item.DT_FINAL_PERIODO);
    }
}
