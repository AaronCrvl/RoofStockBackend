using FluentValidation.TestHelper;
using RoofStockBackend.Database.Dados.Objetos;
using RoofStockBackend.Validadores;
using Xunit;

namespace RoofStockBackend.Tests;

public class EstoqueValidatorTester
{
    private readonly VldrEstoque validator = new();

    [Fact]
    public void Validar_EstoqueComDadosValidos()
    {
        var model = new Estoque { TX_NOME = "Estoque", ID_RESPONSAVEL = 0 };
        validator.TestValidate(model).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("AB")]
    public void Validar_NomeCurto(string nome)
    {
        var model = new Estoque { TX_NOME = nome, ID_RESPONSAVEL = 1 };
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.TX_NOME);
    }

    [Fact]
    public void Validar_ResponsavelDefinido()
    {
        var model = new Estoque { TX_NOME = "Estoque", ID_RESPONSAVEL = 1 };
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.ID_RESPONSAVEL);
    }
}
