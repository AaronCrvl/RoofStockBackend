using FluentValidation.TestHelper;
using RoofStockBackend.Database.Dados.Objetos;
using RoofStockBackend.Validadores;
using Xunit;

namespace RoofStockBackend.Tests;

public class ProdutoValidatorTester
{
    private readonly VldrProduto validator = new();

    [Fact]
    public void Validar_ProdutoComDadosAceitosPelasRegrasAtuais()
    {
        validator.TestValidate(ProdutoAceito()).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("AB")]
    [InlineData("NomeMaiorQue15Chars")]
    public void Validar_NomeComTamanhoInvalido(string nome)
    {
        var model = ProdutoAceito();
        model.TX_NOME = nome;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.TX_NOME);
    }

    [Fact]
    public void Validar_ValorNaoZeradoQuandoForaDePromocao()
    {
        var model = ProdutoAceito();
        model.VALOR = 10;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.VALOR);
    }

    [Fact]
    public void Validar_MarcaDiferenteDeZero()
    {
        var model = ProdutoAceito();
        model.ID_MARCA = 1;
        validator.TestValidate(model).ShouldHaveValidationErrorFor(item => item.ID_MARCA);
    }

    private static Produto ProdutoAceito() => new()
    {
        TX_NOME = "Cafe",
        VALOR = 0,
        IN_PROMOCAO = false,
        ID_MARCA = 0
    };
}
