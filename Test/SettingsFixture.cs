using System;
using Recurly.Configuration;

namespace Recurly.Test
{
    public class SettingsFixture
    {
        public const string ApiKeyEnvVar = "RECURLY_API_KEY";
        public const string PrivateKeyEnvVar = "RECURLY_PRIVATE_KEY";
        public const string SubdomainEnvVar = "RECURLY_SUBDOMAIN";

        internal static Settings TestSettings
        {
            get
            {
                // Credentials are not committed to the repository.
                // The private key is unused by the client, so an empty
                // default keeps unit tests runnable without credentials.
                var apiKey = Environment.GetEnvironmentVariable(ApiKeyEnvVar) ?? string.Empty;
                var subdomain = Environment.GetEnvironmentVariable(SubdomainEnvVar) ?? string.Empty;
                var privateKey = Environment.GetEnvironmentVariable(PrivateKeyEnvVar) ?? string.Empty;

                var returnSettings = new Settings();
                returnSettings.Initialize(apiKey, subdomain, privateKey, 50);
                return returnSettings;
            }
        }
    }
}
