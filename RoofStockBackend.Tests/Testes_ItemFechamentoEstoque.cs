using FluentValidation.TestHelper;
using RoofStockBackend.Database.Dados.Objetos;
using RoofStockBackend.Validadores;
using Xunit;

namespace RoofStockBackend.Tests;

public class ItemFechamentoEstoqueValidatorTester
{
    private readonly VldrItemFechamentoEstoque validator = new();

    [Fact]
    public void Validar_ItemComDadosValidos()
    {
        validator.TestValidate(CriarItemValido()).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validar_FechamentoIdInvalido(int id)
    {
        var model = CriarItemValido();
        model.ID_FECHAMENTO = id;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.ID_FECHAMENTO);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validar_ProdutoIdInvalido(int id)
    {
        var model = CriarItemValido();
        model.ID_PRODUTO = id;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.ID_PRODUTO);
    }

    [Fact]
    public void Validar_CortesiaIgualOuMaiorQueQuantidadeFinal()
    {
        var model = CriarItemValido();
        model.QN_CORTESIAS = model.QN_FINAL;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.QN_CORTESIAS);
    }

    [Fact]
    public void Validar_QuebraIgualOuMaiorQueQuantidadeFinal()
    {
        var model = CriarItemValido();
        model.QN_QUEBRAS = model.QN_FINAL;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.QN_QUEBRAS);
    }

    [Fact]
    public void Validar_DivergenciaZeradaQuandoNaoMarcada()
    {
        var model = CriarItemValido();
        model.QN_DIVERGENCIA = 0;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.QN_DIVERGENCIA);
    }

    [Fact]
    public void Validar_DivergenciaMarcada()
    {
        var model = CriarItemValido();
        model.QN_DIVERGENCIA = 1;
        model.IN_DIVERGENCIA = true;
        validator.TestValidate(model).ShouldNotHaveValidationErrorFor(item => item.QN_DIVERGENCIA);
    }

    private static ItemFechamentoEstoque CriarItemValido() => new()
    {
        ID_FECHAMENTO = 1,
        ID_PRODUTO = 1,
        QN_FINAL = 10,
        QN_CORTESIAS = 1,
        QN_QUEBRAS = 1,
        QN_DIVERGENCIA = 1,
        IN_DIVERGENCIA = false
    };
}
