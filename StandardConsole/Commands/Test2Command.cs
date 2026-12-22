// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using System;
using System.Threading;
using System.Threading.Tasks;
using SimpleCommandLine;

namespace StandardConsole;

/// <summary>
/// Writes the second sample command message.
/// </summary>
[SimpleCommand("test2")]
public class Test2Command : ISimpleCommand
{
    public Task Execute(string[] args, CancellationToken cancellationToken)
    {
        Console.WriteLine("Test command2:");
        return Task.CompletedTask;
    }
}
