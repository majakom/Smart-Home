using Microsoft.Extensions.Options;

namespace SmartHome.Infrastructure.InfluxDb.Configuration;

public sealed class InfluxDbOptionsValidator : IValidateOptions<InfluxDbOptions>
{
    public ValidateOptionsResult Validate(string? name, InfluxDbOptions options)
    {
        List<string> errors = [];

        if (!Uri.TryCreate(options.Url, UriKind.Absolute, out Uri? url)
            || (url.Scheme != Uri.UriSchemeHttps && url.Scheme != Uri.UriSchemeHttp))
        {
            errors.Add("InfluxDB URL must be an absolute HTTP or HTTPS URL.");
        }

        if (string.IsNullOrWhiteSpace(options.Organization))
            errors.Add("InfluxDB organization is required.");

        if (string.IsNullOrWhiteSpace(options.Bucket))
            errors.Add("InfluxDB bucket is required.");

        if (string.IsNullOrWhiteSpace(options.Token))
            errors.Add("InfluxDB token is required.");

        return errors.Count > 0
            ? ValidateOptionsResult.Fail(errors)
            : ValidateOptionsResult.Success;
    }
}
