namespace TechRent.Data
{
    /// <summary>
    /// Учётные записи, которые создаются/обновляются при инициализации БД.
    /// Значения задаются через user-secrets или переменные окружения
    /// (SeedAccounts__AdminEmail, SeedAccounts__AdminPassword и т.д.),
    /// чтобы не хранить пароли в исходниках.
    /// </summary>
    public sealed class SeedAccountsOptions
    {
        public const string SectionName = "SeedAccounts";

        public string? AdminEmail { get; set; }
        public string? AdminPassword { get; set; }

        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }

        public string? SupplierEmail { get; set; }
        public string? SupplierPassword { get; set; }
    }
}
