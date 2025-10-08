
using Polly;
using Polly.Extensions.Http;
using System;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("JokeServiceClient", client =>
{
    client.BaseAddress = new Uri("https://official-joke-api.appspot.com");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    //client.Timeout = TimeSpan.FromSeconds(30);
}).AddTransientHttpErrorPolicy(policyBuilder =>
    policyBuilder.CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 3,
        durationOfBreak: TimeSpan.FromSeconds(15)
    )
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/Joke", async (IHttpClientFactory httpClientFactory) =>
{
    CircuitBreakerLearning.JokeService jokeService = new CircuitBreakerLearning.JokeService(httpClientFactory);
    
    var response = await jokeService.GetRandomJokes();
    return Results.Ok(response);
});

app.Run();


