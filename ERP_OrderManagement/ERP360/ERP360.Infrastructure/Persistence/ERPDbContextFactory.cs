using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text.Json;

namespace ERP360.Infrastructure.Persistence
{
    // Design-time factory for EF Core tools
    public class ERPDbContextFactory : IDesignTimeDbContextFactory<ERPDbContext>
    {
        public ERPDbContext CreateDbContext(string[] args)
        {
            // Try to locate appsettings.json by searching upward from the current directory
            string? connection = null;

            string? settingsPath = null;
            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "appsettings.json");
                if (File.Exists(candidate))
                {
                    settingsPath = candidate;
                    break;
                }
                dir = dir.Parent;
            }

            // If not found, also try AppContext.BaseDirectory (when tools run from build output)
            if (settingsPath == null)
            {
                dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null)
                {
                    var candidate = Path.Combine(dir.FullName, "appsettings.json");
                    if (File.Exists(candidate))
                    {
                        settingsPath = candidate;
                        break;
                    }
                    dir = dir.Parent;
                }
            }

            // If still not found, locate the solution root (look for .sln or .slnx) and search for appsettings.json there
            if (settingsPath == null)
            {
                var searchDir = new DirectoryInfo(Directory.GetCurrentDirectory());
                DirectoryInfo? solutionDir = null;
                while (searchDir != null)
                {
                    try
                    {
                        if (searchDir.GetFiles("*.slnx").Length > 0 || searchDir.GetFiles("*.sln").Length > 0)
                        {
                            solutionDir = searchDir;
                            break;
                        }
                    }
                    catch
                    {
                        // ignore permission issues
                    }
                    searchDir = searchDir.Parent;
                }

                if (solutionDir != null)
                {
                    try
                    {
                        var matches = Directory.GetFiles(solutionDir.FullName, "appsettings.json", SearchOption.AllDirectories);
                        if (matches.Length > 0)
                        {
                            // Prefer the one inside a project folder (first match is acceptable)
                            settingsPath = matches[0];
                        }
                    }
                    catch
                    {
                        // ignore IO errors
                    }
                }
            }

            if (settingsPath != null)
            {
                try
                {
                    using var stream = File.OpenRead(settingsPath);
                    using var doc = JsonDocument.Parse(stream);
                    if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                        cs.TryGetProperty("DefaultConnection", out var connVal))
                    {
                        connection = connVal.GetString();
                    }
                }
                catch
                {
                    // ignore parse errors and fall back to env var
                }
            }

            connection ??= Environment.GetEnvironmentVariable("DefaultConnection")
                          ?? Environment.GetEnvironmentVariable("ERP360_CONNECTION");

            if (string.IsNullOrEmpty(connection))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Set it in appsettings.json or the DefaultConnection / ERP360_CONNECTION environment variable.");

            var optionsBuilder = new DbContextOptionsBuilder<ERPDbContext>();
            optionsBuilder.UseSqlServer(connection, b => b.MigrationsAssembly(typeof(ERPDbContext).Assembly.FullName));

            return new ERPDbContext(optionsBuilder.Options);
        }
    }
}
