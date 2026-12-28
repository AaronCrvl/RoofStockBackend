using FluentValidation.TestHelper;
using RoofStockBackend.Database.Dados.Objetos;
using RoofStockBackend.Validadores;
using Xunit;

namespace RoofStockBackend.Tests;

public class ItemMovimentacaoEstoqueValidatorTester
{
    private readonly VldrItemMovimentacaoEstoque validator;

    public ItemMovimentacaoEstoqueValidatorTester()
    {
        validator = new VldrItemMovimentacaoEstoque();
    }

    [Fact]
    public void Validar_CriaçãoItemMovimentacao()
    {
        ItemMovimentacaoEstoque model = new ItemMovimentacaoEstoque(1, 1, 10, 1, 1);
        validator.TestValidate(model).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validar_MovimentacaoZerada()
    {
        ItemMovimentacaoEstoque model = new ItemMovimentacaoEstoque(1, 1, 0, 1, 1);
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.QN_MOVIMENTACAO);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    public void Validar_Cortesias(int cortesias)
    {
        ItemMovimentacaoEstoque model = new ItemMovimentacaoEstoque(1, 1, 0, cortesias, 1);
        validator.TestValidate(model).ShouldHaveValidationErrorFor( item => item.CORTESIAS);
    }
}
