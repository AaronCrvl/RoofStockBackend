using FluentValidation.TestHelper;
using RoofStockBackend.Database.Dados.Enums;
using RoofStockBackend.Database.Dados.Objetos;
using RoofStockBackend.Validadores;
using Xunit;

namespace RoofStockBackend.Tests;

public class MovimentacaoEstoqueValidatorTester
{
    private readonly VldrMovimentacaoEstoque validator = new();

    [Theory]
    [InlineData(eTipoMovimentacao.Saida)]
    [InlineData(eTipoMovimentacao.Entrada)]
    public void Validar_MovimentacaoComTipoValido(eTipoMovimentacao tipo)
    {
        var model = new MovimentacaoEstoque
        {
            ID_ESTOQUE = 1,
            ID_USUARIO = 1,
            TIPO_MOVIMENTACAO = (long)tipo
        };
        validator.TestValidate(model).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Validar_TipoMovimentacaoInvalido(long tipo)
    {
        var model = new MovimentacaoEstoque
        {
            ID_ESTOQUE = 1,
            ID_USUARIO = 1,
            TIPO_MOVIMENTACAO = tipo
        };
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.TIPO_MOVIMENTACAO);
    }
}
