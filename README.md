# Recurly .NET Client

The Official .NET [Recurly API](https://dev.recurly.com/docs/getting-started) client library.

Compatible with Recurly API v2.

Versions >= 1.13.0 of this library are targeted against .NET v4.7.
Versions < 1.13.0 are targeted against .NET v3.5.

## Installation

If you use [NuGet](http://www.nuget.org/), simply run the following:

```sh
PM> Install-Package recurly-api-client
```

You may also visit our [Releases](https://github.com/recurly/recurly-client-net/releases) page to
download the latest version. Then add the `Recurly.dll` as a
[reference](http://msdn.microsoft.com/en-us/library/hh708954.aspx) to your solution.

Alternatively, you can use use [git](http://git-scm.com/) to work with the latest changes in **development**.

```sh
git clone git://github.com/recurly/recurly-client-net.git C:\path\to\recurly
```

For more information about getting started with git, please check out the
[Github Guide for Windows](http://github.com/guides/using-git-and-github-for-the-windows-for-newbies).

## Configuration

To configure the library, you will need your [API Key and site subdomain](https://app.recurly.com/go/developer/api_access).
The recommended way to configure the library is to statically initialize it:

```csharp
// pageSize is optional and defaults to 200
Recurly.Configuration.SettingsManager.Initialize(apiKey, subdomain, privateKey, pageSize);
```

```csharp
// requestTimeoutMilliseconds is optional and defaults to null
Recurly.Configuration.SettingsManager.Initialize(apiKey, subdomain, privateKey, pageSize, requestTimeoutMilliseconds);
```

We recommend doing this for compatibility with newer .NET frameworks as well as security. We also recommend you encrypt
your api key at rest or use a secrets service. *You should not store your api key in plain text on your system.*

#### Configuration Security Note

If you are using the legacy method of configuring with `app.config` or `web.config`, we strongly recommend updating your
updating your application to use the above method.

## Client Documentation

The API documentation is available on our [developer docs site](https://dev.recurly.com/docs/getting-started). Examples can be found there for each API endpoint.

## .NET core and standard support

Although we do not officially support .NET core or standard at this moment, it is possible to use this library
from those applications. One method is to vendor the source code, build the dll, and link directly to it from
your project.

To build the library you can now use msbuild:

```bash
msbuild /p:Configuration=Release Recurly.sln
```

To use the dll, you can reference it in your `.csproj` file:

```xml
<ItemGroup>
  <Reference Include="Recurly">
    <HintPath>{pathToRecurlyLibrary}/Library/bin/Release/Recurly.dll</HintPath>
  </Reference>
</ItemGroup>
```

## Overview Usage

### Creating Resources

To create a resource, initialize it, set the desired parameters, then call `Create()`.
The instance will be auto-updated with the new details from the server. Here is an
example of creating an [Account](https://dev.recurly.com/docs/create-an-account):

```c#
var account = new Account("123")
{
  FirstName = "John",
  LastName = "Smith"
};
account.Create();
Console.WriteLine(account.CreatedAt);
```

### Fetching Resources

All resources have some kind of identifier. The API docs site should help you understand how to reference
the resource you want. In the case of the `Account`, we can reference it by `AccountCode`. Call `Get` on a
resource class to fetch the resource with the given identifier.

```c#
var account = Accounts.Get("123");
```

### Pagination

Sometimes, if you wish to enumerate many resources on the server, you will need to make multiple HTTP calls to the server.
This is called pagination. Pagination in this library is handled by the `RecurlyList` class. An instance of this class can be
created by calling `List()` on the plural-named resource class (e.g. `Account` -> `Accounts`). For example, suppose we wish to
iterate over every account on our site:

```c#
// returns a RecurlyList instance
var accounts = Accounts.List();

// while the server still has accounts to give
while (accounts.Any())
{
  // iterate through each account in this "page"
  foreach (var account in accounts)
    Console.WriteLine(account);

  // fetch the next "page" of accounts
  accounts = accounts.Next;
}
```

It's also possible to sort and/or filter this stream of resources by passing in parameters to the `List()` method and
using the `FilterCriteria` class. Here is an example of sorting and filtering accounts:

```c#
var filter = FilterCriteria.Instance               // create the instance
        .WithOrder(FilterCriteria.Order.Desc)      // order the results in "descending" order
        .WithSort(FilterCriteria.Sort.UpdatedAt)   // sort by the `UpdatedAt` property
        .WithBeginTime(new DateTime(2017, 1, 1))   // filter out any accounts updated before January 1st, 2017
        .WithEndTime(DateTime.UtcNow);             // filter accounts updated to this moment (could be any date after `BeginTime`)

// The first parameter of Accounts.List allows you to filter by the `State` of the account.
// In this case, let's only look at `Active` accounts.
var accounts = Accounts.List(Account.AccountState.Active, filter);
foreach (var account in accounts)
{
    Console.Write(account.AccountCode + ": ");
    Console.WriteLine(account.UpdatedAt);
}
```

Every `List()` method takes a `FilterCriteria` as the final parameter, but differs in the endpoint specific filters.
The best way to learn about this is by looking at the source code or the code docs.

## Testing

The test suite can be run using the `scripts/test` script. This script provides some optional configuration that can be viewed by passing the `-h` flag:

```
$ ./scripts/test -h
Supported Options:

  -R     Use the Release build configuration (Debug is used by default).
  -r     Output test results to test-report.html file.
  -c     Test class to run. Cannot be used with -m option.
  -m     Test method to run. Cannot be used with -c option.
  -h     Print this help.

Example:
  ./scripts/test -m SettingsTest.ValidDomainTest
  ./scripts/test -c SettingsTest -r
```

Integration tests run against a live Recurly site. Set the following environment variables before running the test suite:

```
RECURLY_API_KEY      # API key for the test site
RECURLY_SUBDOMAIN    # Subdomain of the test site
RECURLY_PRIVATE_KEY  # Optional. The private key is unused by the client.
```

The GitHub Actions workflow sets these variables from repository secrets.

## Support

Looking for help? Please contact [support@recurly.com](mailto:support@recurly.com) or visit
[support.recurly.com](https://support.recurly.com).

It's also acceptable to post a question, problem, or request as a GitHub issue on this repository and the developers
will try to get back to you in a timely manner.
