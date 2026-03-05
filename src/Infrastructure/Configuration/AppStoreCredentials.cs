namespace AppStoreAnalytics.Infrastructure.Configuration;

public class AppStoreCredentials
{
    public GooglePlayCredentials GooglePlay { get; set; } = new();
    public AppleCredentials Apple { get; set; } = new();
    public HuaweiCredentials Huawei { get; set; } = new();
}

public class GooglePlayCredentials
{
    public string ApiKey { get; set; } = string.Empty;
    public string ServiceAccountJsonPath { get; set; } = string.Empty;
}

public class AppleCredentials
{
    public string IssuerId { get; set; } = string.Empty;
    public string KeyId { get; set; } = string.Empty;
    public string PrivateKeyPath { get; set; } = string.Empty;
}

public class HuaweiCredentials
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}
