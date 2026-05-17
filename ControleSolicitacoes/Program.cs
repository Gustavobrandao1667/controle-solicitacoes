var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "root"
});
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Lista em memoria para manter o projeto simples.
var solicitacoes = new List<Solicitacao>
{
    new(1, "Compra notebook", "Joao", "Pendente"),
    new(2, "Liberar acesso ao sistema", "Maria", "Concluida")
};

var proximoId = 3;

IResult ListarSolicitacoes()
{
    return Results.Ok(solicitacoes);
}

IResult CriarSolicitacao(SolicitacaoEntrada entrada)
{
    if (string.IsNullOrWhiteSpace(entrada.Titulo) || string.IsNullOrWhiteSpace(entrada.Status))
    {
        return Results.BadRequest(new { mensagem = "Os campos titulo e status sao obrigatorios." });
    }

    var novaSolicitacao = new Solicitacao(
        proximoId++,
        entrada.Titulo.Trim(),
        entrada.Solicitante?.Trim() ?? "",
        entrada.Status.Trim()
    );

    solicitacoes.Add(novaSolicitacao);

    return Results.Created($"/solicitacoes/{novaSolicitacao.Id}", novaSolicitacao);
}

IResult AtualizarStatus(int id, AtualizarStatusEntrada entrada)
{
    if (string.IsNullOrWhiteSpace(entrada.Status))
    {
        return Results.BadRequest(new { mensagem = "O campo status e obrigatorio." });
    }

    var solicitacao = solicitacoes.FirstOrDefault(s => s.Id == id);

    if (solicitacao is null)
    {
        return Results.NotFound(new { mensagem = "Solicitacao nao encontrada." });
    }

    solicitacao.Status = entrada.Status.Trim();

    return Results.Ok(solicitacao);
}

app.MapGet("/solicitacoes", ListarSolicitacoes);
app.MapPost("/solicitacoes", CriarSolicitacao);
app.MapPut("/solicitacoes/{id:int}", AtualizarStatus);

// Rotas com acento, como foi pedido no enunciado.
app.MapGet("/solicita\u00e7\u00f5es", ListarSolicitacoes);
app.MapPost("/solicita\u00e7\u00f5es", CriarSolicitacao);
app.MapPut("/solicita\u00e7\u00f5es/{id:int}", AtualizarStatus);

app.Run();

public class Solicitacao
{
    public Solicitacao(int id, string titulo, string solicitante, string status)
    {
        Id = id;
        Titulo = titulo;
        Solicitante = solicitante;
        Status = status;
    }

    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Solicitante { get; set; }
    public string Status { get; set; }
}

public class SolicitacaoEntrada
{
    public string? Titulo { get; set; }
    public string? Solicitante { get; set; }
    public string? Status { get; set; }
}

public class AtualizarStatusEntrada
{
    public string? Status { get; set; }
}
