// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Arc.Threading;
using Arc.Unit;

namespace StandardConsole;

/// <summary>
/// Configures console commands, logging, and application lifecycle services.
/// </summary>
public class ConsoleUnit : UnitBase, IUnitPreparable, IUnitExecutable
{
    /// <summary>
    /// Builds the application's service container and logging configuration.
    /// </summary>
    public class Builder : UnitBuilder<Product>
    {// Builder class for customizing dependencies.
        public Builder()
            : base()
        {
            // Configuration for Unit.
            this.Configure(context =>
            {
                context.AddSingleton<ConsoleUnit>();
                context.RegisterInstanceCreation<ConsoleUnit>();

                // Command
                context.AddCommand(typeof(TestCommand));
                context.AddCommand(typeof(Test2Command));

                // Log filter
                context.AddSingleton<ExampleLogFilter>();

                // Logger
                context.ClearLogOutputResolvers();
                context.AddLogOutputResolver(x =>
                {// Log source/level -> Resolver() -> Output/filter
                    if (x.LogLevel <= LogLevel.Debug)
                    {
                        x.SetOutput<ConsoleLogOutput>();
                        return;
                    }

                    x.SetOutput<ConsoleAndFileLogOutput>();

                    if (x.LogSourceType == typeof(TestCommand))
                    {
                        x.SetFilter<ExampleLogFilter>();
                    }
                });
            });

            this.PostConfigure(context =>
            {
                context.DataDirectory = "test";

                var logfile = "Logs/Log.txt";
                context.SetOptions(context.GetOrCreateOptions<FileLogOutputOptions>() with
                {
                    FilePath = Path.Combine(context.DataDirectory, logfile),
                    MaxLogCapacityInMegabytes = 2,
                    ClearLogsAtStartup = false,
                });
            });
        }
    }

    /// <summary>
    /// Runs configured commands and coordinates the application lifecycle.
    /// </summary>
    public class Product : UnitProduct // Unit class for customizing behaviors.
    {
        /// <summary>
        /// Contains the command-line arguments for an application run.
        /// </summary>
        /// <param name="Arguments">The command-line arguments to parse.</param>
        public record RunParameters(string Arguments);

        public Product(UnitContext context)
            : base(context)
        {
        }

        public Task RunAsync(RunParameters parameters)
        {
            // await SimpleParser.ParseAndRunAsync(this.Context.CommandTypes, "example -string test", parserOptions);
            return Arc.Internal.CommandRunner.RunAsync(this.Context, parameters.Arguments);
        }
    }

    private class ExampleLogFilter : ILogFilter
    {
        public LogWriter? Filter(LogFilterContext context)
        {// Log source/Event id/LogLevel -> Filter() -> ILog
            if (context.LogSourceType == typeof(TestCommand))
            {
                // return null; // No log
                if (context.LogLevel == LogLevel.Error)
                {
                    return context.LogService.GetWriter<ConsoleAndFileLogOutput>(LogLevel.Fatal); // Error -> Fatal
                }
                else if (context.LogLevel == LogLevel.Fatal)
                {
                    return context.LogService.GetWriter<ConsoleAndFileLogOutput>(LogLevel.Error); // Fatal -> Error
                }
            }

            return context.OriginalWriter;
        }
    }

    public ConsoleUnit(UnitContext context, ILogger<ConsoleUnit> logger, UnitOptions options)
        : base(context)
    {
        this.logger = logger;
        this.options = options;
    }

    Task IUnitPreparable.PrepareAsync(UnitContext unitContext, CancellationToken cancellationToken)
    {
        this.logger.GetWriter()?.Write("Unit prepared.");
        this.logger.GetWriter()?.Write($"Program: {this.options.ProgramDirectory}");
        this.logger.GetWriter()?.Write($"Data: {this.options.DataDirectory}");
        return Task.CompletedTask;
    }

    Task IUnitExecutable.StartAsync(UnitContext unitContext, CancellationToken cancellationToken)
    {
        this.logger.GetWriter()?.Write("Unit started.");
        return Task.CompletedTask;
    }

    Task IUnitExecutable.StopAsync(UnitContext unitContext, CancellationToken cancellationToken)
    {
        this.logger.GetWriter()?.Write("Unit stopped.");
        return Task.CompletedTask;
    }

    Task IUnitExecutable.TerminateAsync(UnitContext unitContext, CancellationToken cancellationToken)
    {
        this.logger.GetWriter()?.Write("Unit terminated.");
        return Task.CompletedTask;
    }

    private readonly ILogger<ConsoleUnit> logger;
    private readonly UnitOptions options;
}
