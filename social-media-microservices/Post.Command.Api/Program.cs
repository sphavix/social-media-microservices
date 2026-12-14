using Confluent.Kafka;
using cqrs.core.Domain;
using cqrs.core.Handlers;
using cqrs.core.Infrastructure;
using cqrs.core.Producers;
using Post.Command.Api.Commands;
using Post.Command.Domain.Aggregates;
using Post.Command.Infrastructure.Configurations;
using Post.Command.Infrastructure.Dispatchers;
using Post.Command.Infrastructure.EventStores;
using Post.Command.Infrastructure.Handlers;
using Post.Command.Infrastructure.Producers;
using Post.Command.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.Configure<MongoDbConfig>(builder.Configuration.GetSection(nameof(MongoDbConfig)));
builder.Services.Configure<ProducerConfig>(builder.Configuration.GetSection(nameof(ProducerConfig)));

builder.Services.AddScoped<IEventStoreRepository, EventStoreRepository>();
builder.Services.AddScoped<IEventProducer, EventProducer>();
builder.Services.AddScoped<IEventStore, EventStore>();
builder.Services.AddScoped<IEventSourcingHandler<PostAggregate>, EventSourcingHandler>();
builder.Services.AddScoped<ICommandHandler, CommandHandler>();


// Register command handlers
var commandHandler = builder.Services.BuildServiceProvider().GetRequiredService<ICommandHandler>();
var dispatcher = new CommandDispatcher();
dispatcher.RegisterCommand<CreatePostCommand>(commandHandler.HandleAsync);
dispatcher.RegisterCommand<AddCommentCommand>(commandHandler.HandleAsync);
dispatcher.RegisterCommand<DeletePostCommand>(commandHandler.HandleAsync);
dispatcher.RegisterCommand<LikePostCommand>(commandHandler.HandleAsync);
dispatcher.RegisterCommand<RemoveCommentCommand>(commandHandler.HandleAsync);
dispatcher.RegisterCommand<UpdateCommentCommand>(commandHandler.HandleAsync);
dispatcher.RegisterCommand<UpdatePostCommand>(commandHandler.HandleAsync);

builder.Services.AddSingleton<ICommandDispatcher>(_ => dispatcher);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
