namespace bengkel.Helpers
{
    public static class Validator
    {
        public static bool IsValidString(string? value, int minLength = 1)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Length >= minLength;
        }

        public static bool IsValidNumber(string? value, out decimal result)
        {
            result = 0;
            return decimal.TryParse(value, out result) && result >= 0;
        }

        public static bool IsValidInteger(string? value, out int result)
        {
            result = 0;
            return int.TryParse(value, out result) && result >= 0;
        }

        public static bool IsValidPrice(decimal value)
        {
            return value > 0;
        }

        public static bool IsValidStock(int value)
        {
            return value >= 0;
        }

        public static void ShowError(string message, string title = "Validasi Error")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowSuccess(string message, string title = "Sukses")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message, string title = "Peringatan")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool ConfirmAction(string message, string title = "Konfirmasi")
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
