namespace Liga.Api.Endpoints;

public static class PartidosEndpoints
{
    private const int FechaMinima = 1;
    private const int GolesMinimos = 0;
    private const int PrimerId = 1;
    private const string RutaPartidos = "/partidos";
    private const string RutaPartidosEquipo = "/equipos/{id}/partidos";
    private const string ErrorEquipoNoEncontrado = "Equipo no encontrado";
    private const string ErrorEquiposInvalidos = "Los equipos local y visitante deben existir";
    private const string ErrorEquiposIguales = "El equipo local y el visitante deben ser distintos";
    private const string ErrorFechaInvalida = "La fecha debe ser mayor o igual a 1";
    private const string ErrorGolesInvalidos = "Los goles deben ser mayores o iguales a 0";

    public static WebApplication MapPartidos(this WebApplication app, Equipo[] equipos, List<Partido> partidos)
    {
        app.MapPost(RutaPartidos, (NuevoPartidoRequest entrada) => CrearPartido(entrada, equipos, partidos));
        app.MapGet(RutaPartidosEquipo, (string id) => ObtenerPartidosDeEquipo(id, equipos, partidos));
        return app;
    }

    private static IResult CrearPartido(NuevoPartidoRequest entrada, Equipo[] equipos, List<Partido> partidos)
    {
        var error = ValidarNuevoPartido(entrada, equipos);
        if (error is not null)
            return Results.BadRequest(new { error });

        var siguienteId = partidos.Count == 0 ? PrimerId : partidos.Max(p => p.Id) + 1;
        var nuevo = new Partido(siguienteId, entrada.Fecha, entrada.Local, entrada.Visitante, entrada.GolesLocal, entrada.GolesVisitante);
        partidos.Add(nuevo);

        return Results.Created($"{RutaPartidos}/{nuevo.Id}", nuevo);
    }

    private static IResult ObtenerPartidosDeEquipo(string id, Equipo[] equipos, List<Partido> partidos)
    {
        if (!ExisteEquipo(equipos, id))
            return Results.NotFound(new { error = ErrorEquipoNoEncontrado });

        var resultado = partidos
            .Where(p => p.Local == id || p.Visitante == id)
            .OrderBy(p => p.Fecha)
            .ThenBy(p => p.Id)
            .ToArray();

        return Results.Ok(resultado);
    }

    private static string? ValidarNuevoPartido(NuevoPartidoRequest entrada, Equipo[] equipos)
    {
        if (entrada.Fecha < FechaMinima)
            return ErrorFechaInvalida;
        if (!ExisteEquipo(equipos, entrada.Local) || !ExisteEquipo(equipos, entrada.Visitante))
            return ErrorEquiposInvalidos;
        if (entrada.Local == entrada.Visitante)
            return ErrorEquiposIguales;
        if (entrada.GolesLocal is null || entrada.GolesVisitante is null || entrada.GolesLocal < GolesMinimos || entrada.GolesVisitante < GolesMinimos)
            return ErrorGolesInvalidos;

        return null;
    }

    private static bool ExisteEquipo(Equipo[] equipos, string? id) =>
        !string.IsNullOrWhiteSpace(id) && equipos.Any(e => e.Id == id);
}

internal record NuevoPartidoRequest(int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);
