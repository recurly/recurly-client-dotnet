using System;
using FluentAssertions;
using Xunit;

namespace Recurly.Test
{
    public class SystemTest
    {
        [RecurlyFact(TestEnvironment.Type.Integration)]
        public void Environment_variables_are_present_and_correct()
        {
            Environment.GetEnvironmentVariable(SettingsFixture.ApiKeyEnvVar).Should().NotBeNullOrEmpty();
            Environment.GetEnvironmentVariable(SettingsFixture.SubdomainEnvVar).Should().NotBeNullOrEmpty();
        }
    }
}