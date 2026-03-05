using System.Text;

namespace bengkel.Helpers
{
    /// <summary>
    /// Helper untuk export data ke file CSV.
    /// Tidak memerlukan library eksternal — menggunakan StringBuilder + SaveFileDialog.
    /// </summary>
    public static class ExportHelper
    {
        /// <summary>
        /// Export isi DataTable ke CSV. Menampilkan SaveFileDialog untuk memilih lokasi file.
        /// </summary>
        public static void ExportToCsv(System.Data.DataTable dt, string defaultFileName)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk diexport.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title    = "Simpan sebagai CSV",
                Filter   = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = defaultFileName + "_" + DateTime.Now.ToString("yyyyMMdd"),
                DefaultExt = "csv"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();

                // BOM for Excel UTF-8 compatibility
                sb.Append('\uFEFF');

                // Header row
                sb.AppendLine(string.Join(",",
                    dt.Columns.Cast<System.Data.DataColumn>()
                              .Select(c => QuoteCsv(c.ColumnName))));

                // Data rows
                foreach (System.Data.DataRow row in dt.Rows)
                    sb.AppendLine(string.Join(",",
                        row.ItemArray.Select(v => QuoteCsv(v?.ToString() ?? ""))));

                File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));

                MessageBox.Show($"File berhasil disimpan:\n{dlg.FileName}",
                                "Export Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogError("Error export CSV", ex);
                MessageBox.Show("Gagal menyimpan file: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Export dari DataGridView.
        /// Jika DataSource adalah DataTable (semua baris), gunakan DataTable.
        /// Fallback: baca langsung dari baris grid yang terlihat.
        /// </summary>
        public static void ExportGridToCsv(DataGridView dgv, string defaultFileName)
        {
            if (dgv.DataSource is System.Data.DataTable dt)
            {
                ExportToCsv(dt, defaultFileName);
                return;
            }

            // Fallback: build DataTable from visible grid rows
            var dtFallback = BuildDataTableFromGrid(dgv);
            if (dtFallback.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk diexport.", "Export",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ExportToCsv(dtFallback, defaultFileName);
        }

        /// <summary>Build a DataTable from visible DataGridView columns and rows.</summary>
        private static System.Data.DataTable BuildDataTableFromGrid(DataGridView dgv)
        {
            var dt = new System.Data.DataTable();
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Visible) dt.Columns.Add(col.HeaderText);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                var values = dgv.Columns.Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .Select(c => row.Cells[c.Index].FormattedValue?.ToString() ?? "")
                    .ToArray<object>();
                dt.Rows.Add(values);
            }
            return dt;
        }

        // ───── Private helpers ─────

        private static string QuoteCsv(string s) => $"\"{s.Replace("\"", "\"\"")}\"";
    }
}
