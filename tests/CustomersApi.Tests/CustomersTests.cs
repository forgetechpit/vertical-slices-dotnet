using System.Net;
using System.Net.Http.Json;
using CustomersApi.Features.Customers.CreateCustomer;
using CustomersApi.Features.Customers.GetCustomerById;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CustomersApi.Tests;

public class CustomersTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static object Novo(string email) => new { name = "Ana", email };

    [Fact]
    public async Task Create_valido_responde_201_e_o_cliente_pode_ser_consultado()
    {
        var client = factory.CreateClient();

        var criado = await client.PostAsJsonAsync("/customers", Novo("ana1@exemplo.com"));
        var resultado = await criado.Content.ReadFromJsonAsync<CreateCustomerResult>();

        Assert.Equal(HttpStatusCode.Created, criado.StatusCode);

        var cliente = await client.GetFromJsonAsync<CustomerResponse>($"/customers/{resultado!.Id}");
        Assert.Equal("ana1@exemplo.com", cliente!.Email);
    }

    [Fact]
    public async Task Create_invalido_responde_400_com_erros_do_FluentValidation()
    {
        var client = factory.CreateClient();

        var resposta = await client.PostAsJsonAsync("/customers", new { name = "", email = "nao-e-email" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.Contains("Name", corpo);
        Assert.Contains("Email", corpo);
    }

    [Fact]
    public async Task Create_com_email_repetido_responde_409()
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/customers", Novo("repetido@exemplo.com"));

        var segunda = await client.PostAsJsonAsync("/customers", Novo("REPETIDO@exemplo.com"));

        Assert.Equal(HttpStatusCode.Conflict, segunda.StatusCode);
    }

    [Fact]
    public async Task GetById_inexistente_responde_404()
    {
        var client = factory.CreateClient();

        var resposta = await client.GetAsync($"/customers/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
