using System.Configuration;

namespace bengkel.Helpers
{
    /// <summary>
    /// Menyimpan dan membaca konfigurasi aplikasi dari App.config (appSettings).
    /// </summary>
    public static class AppSettings
    {
        private const string KeyCompanyName    = "company.name";
        private const string KeyCompanyAddress = "company.address";
        private const string KeyCompanyPhone   = "company.phone";
        private const string KeyCompanyEmail   = "company.email";
        private const string KeyCompanyCity    = "company.city";

        // ── Default values ─────────────────────────────────────────────────
        private const string DefaultName    = "Bengkel Maju Jaya";
        private const string DefaultAddress = "Jl. Raya No. 1";
        private const string DefaultPhone   = "0800-000-0000";
        private const string DefaultEmail   = "";
        private const string DefaultCity    = "Kota";

        // ── Read ───────────────────────────────────────────────────────────
        public static string CompanyName    => Read(KeyCompanyName,    DefaultName);
        public static string CompanyAddress => Read(KeyCompanyAddress, DefaultAddress);
        public static string CompanyPhone   => Read(KeyCompanyPhone,   DefaultPhone);
        public static string CompanyEmail   => Read(KeyCompanyEmail,   DefaultEmail);
        public static string CompanyCity    => Read(KeyCompanyCity,    DefaultCity);

        /// <summary>Returns "Nama — Jl. Alamat, Kota" for use in print headers.</summary>
        public static string CompanyFullAddress =>
            string.IsNullOrWhiteSpace(CompanyCity)
                ? CompanyAddress
                : $"{CompanyAddress}, {CompanyCity}";

        // ── Write ──────────────────────────────────────────────────────────
        public static void SaveCompanyInfo(
            string name, string address, string city,
            string phone, string email)
        {
            Write(KeyCompanyName,    name.Trim());
            Write(KeyCompanyAddress, address.Trim());
            Write(KeyCompanyCity,    city.Trim());
            Write(KeyCompanyPhone,   phone.Trim());
            Write(KeyCompanyEmail,   email.Trim());

            try
            {
                var cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                foreach (var kv in new[]
                {
                    (KeyCompanyName,    name.Trim()),
                    (KeyCompanyAddress, address.Trim()),
                    (KeyCompanyCity,    city.Trim()),
                    (KeyCompanyPhone,   phone.Trim()),
                    (KeyCompanyEmail,   email.Trim()),
                })
                {
                    if (cfg.AppSettings.Settings[kv.Item1] == null)
                        cfg.AppSettings.Settings.Add(kv.Item1, kv.Item2);
                    else
                        cfg.AppSettings.Settings[kv.Item1].Value = kv.Item2;
                }
                cfg.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
            catch (Exception ex)
            {
                Logger.LogError("Gagal menyimpan settings ke App.config", ex);
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private static readonly Dictionary<string, string> _cache = new();

        private static string Read(string key, string defaultValue)
        {
            if (_cache.TryGetValue(key, out var cached)) return cached;
            var val = ConfigurationManager.AppSettings[key];
            var result = string.IsNullOrWhiteSpace(val) ? defaultValue : val;
            _cache[key] = result;
            return result;
        }

        private static void Write(string key, string value)
        {
            _cache[key] = value; // update in-memory cache immediately
        }
    }
}
