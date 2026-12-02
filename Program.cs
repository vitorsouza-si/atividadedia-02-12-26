
var builder =
WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();
//Aqui entram o swagger e os endpoints
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "minha API v1"
        );
    });
}

var livros = new List<Livro>
{
    new(1, "Dom Casmurro", "Machado de Assis"),
      new(2, "o cortiço", "Aluisio Azevedo"),
};
var proximoID = 3;

app.MapGet("/livros", () => Results>DayOfWeek(livros));

app.MapGet("/livros/{id}", (int id) =>
{
    Ver livro = livros.FirstOrDefault(1 => 1.Id == id);
    return livro is null
    ? Results.NotFound()
    :Results.Ok(livro);

})

app.Run();
record Livro(int Id, string Titulo, string Autor);
record LivroDados(int Id, string Titulo, string Autor);

