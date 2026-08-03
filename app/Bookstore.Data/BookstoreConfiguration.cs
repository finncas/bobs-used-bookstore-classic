using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace BobsBookstoreClassic.Data
{
    public sealed class BookstoreConfiguration
    {
        private static readonly Lazy<BookstoreConfiguration> Lazy = new Lazy<BookstoreConfiguration>(() => new BookstoreConfiguration());
        private static BookstoreConfiguration Instance => Lazy.Value;

        private readonly Dictionary<string, string> _appSettings = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _connectionStrings = new Dictionary<string, string>();

        private BookstoreConfiguration()
        {
        }

        /// <summary>
        /// Initializes the configuration from an IConfiguration instance.
        /// Call this once at application startup (e.g., in Program.cs or DI setup)
        /// after building the configuration.
        /// </summary>
        public static void Initialize(IConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            // Load app settings from the configuration (e.g., appsettings.json "AppSettings" section or root keys)
            var appSettingsSection = configuration.GetSection("AppSettings");
            if (appSettingsSection.Exists())
            {
                foreach (var child in appSettingsSection.GetChildren())
                {
                    Instance._appSettings[child.Key] = child.Value;
                }
            }

            // Also load root-level keys (flat configuration) as app settings
            foreach (var child in configuration.GetChildren())
            {
                // Skip sections that have children (they are not simple key-value pairs)
                if (!child.GetChildren().Any() && child.Value != null)
                {
                    if (!Instance._appSettings.ContainsKey(child.Key))
                    {
                        Instance._appSettings[child.Key] = child.Value;
                    }
                }
            }

            // Environment variables override configuration file values
            foreach (var key in Instance._appSettings.Keys.ToList())
            {
                var envValue = Environment.GetEnvironmentVariable(key);
                if (envValue != null)
                {
                    Instance._appSettings[key] = envValue;
                }
            }

            // Load connection strings from the "ConnectionStrings" section
            var connectionStringsSection = configuration.GetSection("ConnectionStrings");
            if (connectionStringsSection.Exists())
            {
                foreach (var child in connectionStringsSection.GetChildren())
                {
                    Instance._connectionStrings[child.Key] = child.Value;
                }
            }
        }

        public static void AddSetting(string key, string value)
        {
            Instance._appSettings[key] = value;
        }

        public static string GetSetting(string key)
        {
            return Instance._appSettings[key];
        }

        public static T GetSetting<T>(string key)
        {
            var value = Instance._appSettings[key];
            return (T)Convert.ChangeType(value, typeof(T));
        }

        public static void AddConnectionString(string key, string value)
        {
            Instance._connectionStrings[key] = value;
        }

        public static string GetConnectionString(string key)
        {
            return Instance._connectionStrings[key];
        }
    }
}
