using Microsoft.EntityFrameworkCore;
using Retail.Application;
using Retail.Domain;
using Retail.Infrastructure;
using Prometheus;
using System.Text.Json.Serialization;
var b=WebApplication.CreateBuilder(args);
b.Services.AddEndpointsApiExplorer(); b.Services.AddSwaggerGen();
b.Services.ConfigureHttpJsonOptions(o=>o.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues:false)));
b.Services.AddDbContext<OrderDb>(o=>o.UseNpgsql(b.Configuration.GetConnectionString("Orders")));
b.Services.AddScoped<IOrderStore,OrderStore>();
b.Services.AddProblemDetails();
var app=b.Build();
app.UseExceptionHandler(); app.UseSwagger(); app.UseSwaggerUI(); app.UseHttpMetrics();
var created=Metrics.CreateCounter("retail_orders_created_total","Orders successfully created");
var transitions=Metrics.CreateCounter("retail_order_transitions_total","Successful status transitions",new CounterConfiguration{LabelNames=new[]{"status"}});
using(var scope=app.Services.CreateScope()) { await scope.ServiceProvider.GetRequiredService<OrderDb>().Database.EnsureCreatedAsync(); }
app.MapGet("/health/live",()=>Results.Ok(new {status="alive"}));
app.MapGet("/health",async (IOrderStore s,CancellationToken ct)=>await s.Ready(ct)?Results.Ok(new {status="ready"}):Results.StatusCode(503));
app.MapMetrics();
app.MapGet("/api/orders",async (IOrderStore s,CancellationToken ct)=>await s.List(ct));
app.MapGet("/api/orders/{id:guid}",async (Guid id,IOrderStore s,CancellationToken ct)=>await s.Find(id,ct) is Order o?Results.Ok(o):Results.NotFound());
app.MapPost("/api/orders",async (CreateOrder input,IOrderStore s,CancellationToken ct)=>{
 try {var o=new Order(input.Product,input.Quantity,input.UnitPrice); await s.Add(o,ct); created.Inc(); return Results.Created($"/api/orders/{o.Id}",o);} catch(ArgumentException e){return Results.BadRequest(new {error=e.Message});}
});
app.MapPut("/api/orders/{id:guid}/status",async (Guid id,UpdateStatus input,IOrderStore s,CancellationToken ct)=>{
 var o=await s.Find(id,ct); if(o is null)return Results.NotFound();
 try{o.ChangeStatus(input.Status);await s.Save(ct);transitions.WithLabels(input.Status.ToString()).Inc();return Results.Ok(o);}catch(InvalidOperationException e){return Results.Conflict(new {error=e.Message});}catch(DbUpdateConcurrencyException){return Results.Conflict();}
});
app.MapDelete("/api/orders/{id:guid}",async (Guid id,IOrderStore s,CancellationToken ct)=>{var o=await s.Find(id,ct);if(o is null)return Results.NotFound();if(o.Status!=OrderStatus.Pending)return Results.Conflict();try{await s.Delete(o,ct);return Results.NoContent();}catch(DbUpdateConcurrencyException){return Results.Conflict();}});
app.Run();
record CreateOrder(string Product,int Quantity,decimal UnitPrice);
record UpdateStatus(OrderStatus Status);
