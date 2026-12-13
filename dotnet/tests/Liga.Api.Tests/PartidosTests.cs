using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosTests
{
    [Fact]
    public async Task CA1_crea_un_partido_valido_y_devuelve_201()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var cliente = factory.CreateClient();
        var nuevoPartido = new { fecha = 4, local = "camba-cua", visitante = "mandiyu", golesLocal = 2, golesVisitante = 1 };

        var respuesta = await cliente.PostAsJsonAsync("/partidos", nuevoPartido);
        var creado = await respuesta.Content.ReadFromJsonAsync<Partido>();

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(creado);
        Assert.Equal(13, creado.Id);
        Assert.Equal("camba-cua", creado.Local);
        Assert.Equal(2, creado.GolesLocal);
    }

    [Fact]
    public async Task CA2_rechaza_un_partido_invalido_con_400()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var cliente = factory.CreateClient();
        var partidoInvalido = new { fecha = 4, local = "camba-cua", visitante = "camba-cua", golesLocal = 1, golesVisitante = 0 };

        var respuesta = await cliente.PostAsJsonAsync("/partidos", partidoInvalido);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(cuerpo.GetProperty("error").GetString()));
    }

    [Fact]
    public async Task CA3_devuelve_los_partidos_de_un_equipo_ordenados()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var cliente = factory.CreateClient();

        var respuesta = await cliente.GetAsync("/equipos/camba-cua/partidos");
        var partidos = await respuesta.Content.ReadFromJsonAsync<Partido[]>();

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.NotNull(partidos);
        Assert.Equal(3, partidos.Length);
        Assert.Equal(new[] { 1, 6, 9 }, partidos.Select(p => p.Id));
    }

    [Fact]
    public async Task CA4_devuelve_404_si_el_equipo_no_existe()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var cliente = factory.CreateClient();

        var respuesta = await cliente.GetAsync("/equipos/no-existe/partidos");
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal("Equipo no encontrado", cuerpo.GetProperty("error").GetString());
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task HU1_cargar_resultado_y_verlo_al_consultar_el_equipo()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var cliente = factory.CreateClient();
        var nuevoPartido = new { fecha = 4, local = "boca-unidos", visitante = "curupay", golesLocal = 3, golesVisitante = 1 };

        var respuestaCarga = await cliente.PostAsJsonAsync("/partidos", nuevoPartido);
        var creado = await respuestaCarga.Content.ReadFromJsonAsync<Partido>();
        var partidos = await cliente.GetFromJsonAsync<Partido[]>("/equipos/boca-unidos/partidos");

        Assert.Equal(HttpStatusCode.Created, respuestaCarga.StatusCode);
        Assert.NotNull(creado);
        Assert.Contains(partidos!, p => p.Id == creado.Id && p.GolesLocal == 3 && p.GolesVisitante == 1);
    }
}
