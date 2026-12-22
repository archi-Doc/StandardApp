// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System.Threading.Tasks;
using Arc.Unit;
using Microsoft.Extensions.DependencyInjection;
using SimpleCommandLine;

namespace Arc.Internal;

/// <summary>
/// Runs commands and coordinates shutdown for the sample applications.
/// </summary>
internal static class CommandRunner
{
    internal static async Task RunAsync(UnitContext context, string arguments)
    {
        try
        {
            context.CreateInstances();
            await context.SendPrepareAsync();
            await context.SendStartAsync();
            try
            {
                var options = SimpleParserOptions.Standard with
                {
                    ServiceProvider = context.ServiceProvider,
                    RequireCommandName = false,
                    RejectUnknownOptionNames = true,
                };

                await SimpleParser.ParseAndExecute(context.CommandTypes, arguments, options);
            }
            finally
            {
                await context.SendStopAsync();
            }
        }
        finally
        {
            await context.SendTerminateAsync();
        }
    }

    internal static async Task ShutdownAsync(UnitContext context)
    {
        try
        {
            context.ExecutionRoot.RequestTermination();
            await context.ExecutionRoot.WaitForTerminationAsync();
        }
        finally
        {
            if (context.ServiceProvider.GetService<LogUnit>() is { } logger)
            {
                await logger.FlushAndTerminateAsync();
            }
        }
    }
}
