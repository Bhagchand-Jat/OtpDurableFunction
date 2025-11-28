namespace OtpDurableFunction.Infrastructure.Dataverse
{
    public class DataverseOptions
    {
        public string TenantId { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public bool AutoCreateMissingLookups { get; set; } = true;
    }
}
