using HomeAlone;
using HomeAlone.Lights;
using HomeAlone.Scheduler;
using Microsoft.Extensions.Options;
using Quartz;

// "--party" is a switch without a value, so keep it away from the configuration parser
const string PartyFlag = "--party";
bool party = args.Contains(PartyFlag, StringComparer.OrdinalIgnoreCase);
string[] hostArgs = [.. args.Where(arg => !arg.Equals(PartyFlag, StringComparison.OrdinalIgnoreCase))];

var builder = Host.CreateApplicationBuilder(hostArgs);
if (party)
    builder.Configuration["Application:Party"] = "true";

builder.Services.Configure<ApplicationSettings>(builder.Configuration.GetSection("Application"));

builder.Services.AddTransient<ActionSenderFactory>();
builder.Services.AddTransient<LightActionJob>();
builder.Services.AddSingleton<IConfigureOptions<QuartzOptions>, ScheduleConfigurator>(); 
builder.Services.AddQuartz();
builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

var host = builder.Build();
var settings = host.Services.GetRequiredService<IOptions<ApplicationSettings>>().Value;
host.Services.GetRequiredService<ILogger<Program>>()
    .LogInformation("Using schedule {Schedule}.", settings.ActiveJobsCsvPath);
await host.RunAsync();