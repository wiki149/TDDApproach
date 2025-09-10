var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


var policies = new List<Policy>
            {
                new Policy { Id = 1, Name = "Hausversicherung", Premium = 200 },
                new Policy { Id = 2, Name = "KFZ-Versicherung", Premium = 150 }
            };

string api1 = "https://restcountries.com/v3.1/name/deutschland";

string api2 = "https://jsonplaceholder.typicode.com/todos/1";

string api3 = "https://restcountries.com/v3.1/name/schweiz";

//GET
app.MapGet(api1, () => Results.Ok());

//CREATE
app.MapPost("/policies", (Policy policy) =>
{
    policies.Add(policy);
    return Results.Created();

});

//UPDATE

app.MapPut("/policies/{id:int}", (Policy updatedPolicy) =>
{
    try
    {
        Policy oldPolicy = policies.FirstOrDefault(x => x.Id == updatedPolicy.Id);
        if (oldPolicy != null)
        {
            oldPolicy.Name = updatedPolicy.Name;
            oldPolicy.Premium = updatedPolicy.Premium;

            return Results.Created();
        }
        else
        {
            return Results.Problem("There was an issue while updating this policy.");
        }
    }
    catch (System.Exception)
    {

        return Results.Problem("There was an issue while updating this policy.");
    }
});

//DELETE
app.MapDelete("/policies/{id:int}",(int id) =>
{
    var policyToDelete = policies.FirstOrDefault(x => x.Id == id);
    if (policyToDelete is not null)
    {
        policies.Remove(policyToDelete);
        return Results.Ok();
    }
    else
    {
        return Results.BadRequest("There was an issue deleting this policy.");
    }
});

//GET BY Id

app.MapGet("/policies/{id:int}", (int id) =>
{
    var returnedPolicy = policies.FirstOrDefault(x => x.Id == id);
    if (returnedPolicy is not null)
    {
        return Results.Ok();
    }
    else
    {
        return Results.Problem("The requested policy could not be found.");
    }

});

app.Run();

public class Policy
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Premium { get; set; }
}
