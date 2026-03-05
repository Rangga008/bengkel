using System.Drawing.Printing;
using bengkel.Forms;
using bengkel.Models;

namespace bengkel.Helpers
{
    /// <summary>
    /// Helper untuk mencetak nota penjualan, purchase order, dan estimasi biaya
    /// menggunakan System.Drawing.Printing (built-in, no external packages).
    /// </summary>
    public static class PrintHelper
    {
        private static string Company => AppSettings.CompanyName;
        private static string Address => AppSettings.CompanyFullAddress;
        private static string Phone   => $"Telp: {AppSettings.CompanyPhone}";
        private const float Margin = 40f;

        // ── Fonts & Brushes ─────────────────────────────────────────────────
        private static readonly Font FntTitle   = new("Segoe UI", 14F, FontStyle.Bold);
        private static readonly Font FntH2      = new("Segoe UI", 11F, FontStyle.Bold);
        private static readonly Font FntSub     = new("Segoe UI", 9F);
        private static readonly Font FntBold    = new("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Font FntSection = new("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline);
        private static readonly Font FntSmall   = new("Segoe UI", 8F);
        private static readonly Brush BrushDark   = new SolidBrush(Color.FromArgb(44,  62,  80));
        private static readonly Brush BrushGray   = new SolidBrush(Color.FromArgb(120, 120, 120));
        private static readonly Brush BrushHeader = new SolidBrush(Color.FromArgb(44,  62,  80));
        private static readonly Brush BrushBlue   = new SolidBrush(Color.FromArgb(25,  70, 140));
        private static readonly Pen   PenLine  = new(Color.FromArgb(180, 180, 180), 0.5f);
        private static readonly Pen   PenThick = new(Color.FromArgb(44,  62,  80),  2f);
        private static readonly Pen   PenMed   = new(Color.FromArgb(44,  62,  80),  1f);

        // ────────────────────────────────────────────────────────────────────
        //  PENJUALAN  (portrait – invoice style)
        // ────────────────────────────────────────────────────────────────────
        public static void PrintPenjualan(
            Penjualan pj,
            List<DetailPenjualanSparepart> spareparts,
            List<DetailPenjualanService> services)
        {
            var doc = new PrintDocument();
            doc.PrintPage += (_, e) => DrawPenjualan(e.Graphics!, e.PageBounds, pj, spareparts, services);
            ShowPrintDialog(doc, $"Nota Penjualan – {pj.NoPenjualan}", defaultLandscape: false);
        }

        private static void DrawPenjualan(
            Graphics g, Rectangle bounds,
            Penjualan pj,
            List<DetailPenjualanSparepart> spareparts,
            List<DetailPenjualanService> services)
        {
            float pw = bounds.Width;
            if (pw < 400) { DrawPenjualanStruk(g, bounds, pj, spareparts, services); return; }
            float y  = Margin;
            var sfR = new StringFormat { Alignment = StringAlignment.Far };

            // ── Company + Invoice header ─────────────────────────────────────
            g.DrawString(Company, FntTitle, BrushDark, Margin, y);
            g.DrawString("SERVICE INVOICE", FntH2, BrushBlue,
                         new RectangleF(0, y, pw - Margin, 22), sfR);
            y += 22;
            g.DrawString(Address, FntSub, BrushGray, Margin, y);
            g.DrawString($"No: {pj.NoPenjualan}", FntBold, BrushDark,
                         new RectangleF(0, y, pw - Margin, 18), sfR);
            y += 16;
            g.DrawString(Phone, FntSub, BrushGray, Margin, y);
            g.DrawString($"Tanggal: {pj.TanggalPenjualan:dd/MM/yyyy}", FntSub, BrushDark,
                         new RectangleF(0, y, pw - Margin, 18), sfR);
            y += 20;
            g.DrawLine(PenThick, Margin, y, pw - Margin, y); y += 10;

            // ── Customer info ────────────────────────────────────────────────
            DrawInfoRow(g, ref y, Margin, "Customer",   pj.NamaCustomer    ?? "-");
            DrawInfoRow(g, ref y, Margin, "Telepon",    pj.TeleponCustomer ?? "-");
            DrawInfoRow(g, ref y, Margin, "No. Plat",   pj.NomorPlat       ?? "-");
            if (!string.IsNullOrWhiteSpace(pj.Keterangan))
                DrawInfoRow(g, ref y, Margin, "Keterangan", pj.Keterangan!);
            y += 8;
            g.DrawLine(PenLine, Margin, y, pw - Margin, y); y += 10;

            // ── Jasa / Labour table ──────────────────────────────────────────
            if (services.Count > 0)
            {
                DrawBanner(g, ref y, Margin, pw - 2 * Margin, "JASA / LABOUR");
                DrawTable(g, ref y, pw,
                    services.Select(s => new[]
                    {
                        s.NamaService, s.Jumlah.ToString(),
                        $"Rp {s.BiayaJasa:N0}", $"Rp {s.Subtotal:N0}"
                    }).ToArray(),
                    new[] { "Jasa / Labour", "Qty", "Biaya", "Subtotal" },
                    new[] { 0.50f, 0.10f, 0.20f, 0.20f });
            }

            // ── Sparepart table ──────────────────────────────────────────────
            if (spareparts.Count > 0)
            {
                DrawBanner(g, ref y, Margin, pw - 2 * Margin, "SPAREPART");
                DrawTable(g, ref y, pw,
                    spareparts.Select(s => new[]
                    {
                        s.NamaSparepart, s.Jumlah.ToString(),
                        $"Rp {s.HargaJual:N0}", $"Rp {s.Subtotal:N0}"
                    }).ToArray(),
                    new[] { "Nama Sparepart", "Qty", "Harga Jual", "Subtotal" },
                    new[] { 0.50f, 0.10f, 0.20f, 0.20f });
            }

            // ── Totals ───────────────────────────────────────────────────────
            DrawTotals(g, ref y, pw, new (string, decimal)[]
            {
                ("Subtotal Jasa",      pj.SubtotalJasa),
                ("Subtotal Sparepart", pj.SubtotalSparepart),
                ("Diskon",             pj.Diskon),
                ("TOTAL",              pj.TotalBiaya),
            });

            // ── Signatures ───────────────────────────────────────────────────
            DrawSignaturesRow(g, ref y, pw, new[] { "Customer", "Service Advisor" });
            DrawFooter(g, ref y, pw);
        }

        // ────────────────────────────────────────────────────────────────────
        //  PEMBELIAN  (portrait)
        // ────────────────────────────────────────────────────────────────────
        public static void PrintPembelian(Pembelian pb, List<DetailPembelian> details)
        {
            var doc = new PrintDocument();
            doc.PrintPage += (_, e) => DrawPembelian(e.Graphics!, e.PageBounds, pb, details);
            ShowPrintDialog(doc, $"Purchase Order – {pb.NoPembelian}");
        }

        private static void DrawPembelian(Graphics g, Rectangle bounds, Pembelian pb, List<DetailPembelian> details)
        {
            float pw = bounds.Width;
            if (pw < 400) { DrawPembelianStruk(g, bounds, pb, details); return; }
            float y  = Margin;
            DrawPageHeader(g, ref y, pw, "PURCHASE ORDER", pb.NoPembelian,
                           pb.TanggalPembelian.ToString("dd/MM/yyyy"));
            DrawInfoRow(g, ref y, Margin, "Supplier", pb.NamaSupplier ?? "-");
            DrawInfoRow(g, ref y, Margin, "Status",   pb.StatusText);
            y += 8;
            g.DrawLine(PenLine, Margin, y, pw - Margin, y); y += 10;
            DrawBanner(g, ref y, Margin, pw - 2 * Margin, "DETAIL ITEM");
            DrawTable(g, ref y, pw,
                details.Select(d => new[]
                {
                    d.NamaSparepart, d.Jumlah.ToString(),
                    $"Rp {d.HargaBeli:N0}", $"Rp {d.Subtotal:N0}"
                }).ToArray(),
                new[] { "Nama Sparepart", "Qty", "Harga Beli", "Subtotal" },
                new[] { 0.46f, 0.10f, 0.22f, 0.22f });
            DrawTotals(g, ref y, pw, new (string, decimal)[]
            {
                ("Subtotal", pb.Subtotal),
                ("Diskon",   pb.Diskon),
                ("PPN",      pb.PPN),
                ("TOTAL",    pb.TotalBiaya),
            });
            DrawFooter(g, ref y, pw);
        }

        // ────────────────────────────────────────────────────────────────────
        //  STRUK THERMAL NARROW  (pw < 400 pts ≈ 80 mm paper)
        // ────────────────────────────────────────────────────────────────────
        private static readonly Font FntStruk    = new("Courier New", 8F);
        private static readonly Font FntStrukBold = new("Courier New", 8F, FontStyle.Bold);

        private static void DrawPenjualanStruk(
            Graphics g, Rectangle bounds,
            Penjualan pj,
            List<DetailPenjualanSparepart> spareparts,
            List<DetailPenjualanService> services)
        {
            const float m = 6f;
            float pw = bounds.Width;
            float cw = pw - 2 * m;
            float y  = m;
            var sfC = new StringFormat { Alignment = StringAlignment.Center };
            var sfR = new StringFormat { Alignment = StringAlignment.Far };
            var rfull = new RectangleF(m, y, cw, 14);

            void Line(string s, Font f, bool center = false)
            {
                rfull = new RectangleF(m, y, cw, 14);
                g.DrawString(s, f, BrushDark, rfull, center ? sfC : new StringFormat());
                y += 13;
            }
            void LR(string left, string right, Font f)
            {
                g.DrawString(left, f, BrushDark, m, y);
                g.DrawString(right, f, BrushDark, new RectangleF(m, y, cw, 13), sfR);
                y += 13;
            }
            void Hr() { g.DrawLine(PenLine, m, y, pw - m, y); y += 5; }
            void Dashes() { Line(new string('-', 32), FntStruk, center: true); }

            Line(Company, FntStrukBold, center: true);
            Line(Address, FntStruk, center: true);
            Line(Phone, FntStruk, center: true);
            Dashes();
            Line("SERVICE INVOICE", FntStrukBold, center: true);
            LR($"No : {pj.NoPenjualan}", pj.TanggalPenjualan.ToString("dd/MM/yy"), FntStruk);
            LR($"Cust: {pj.NamaCustomer ?? "-"}", $"Plat: {pj.NomorPlat ?? "-"}", FntStruk);
            Dashes();

            if (services.Count > 0)
            {
                Line("-- JASA --", FntStrukBold, center: true);
                foreach (var s in services)
                {
                    Line(s.NamaService.Length > 28 ? s.NamaService[..28] : s.NamaService, FntStruk);
                    LR($"  {s.Jumlah} x Rp{s.BiayaJasa:N0}", $"Rp{s.Subtotal:N0}", FntStruk);
                }
                Dashes();
            }
            if (spareparts.Count > 0)
            {
                Line("-- SPAREPART --", FntStrukBold, center: true);
                foreach (var s in spareparts)
                {
                    Line(s.NamaSparepart.Length > 28 ? s.NamaSparepart[..28] : s.NamaSparepart, FntStruk);
                    LR($"  {s.Jumlah} x Rp{s.HargaJual:N0}", $"Rp{s.Subtotal:N0}", FntStruk);
                }
                Dashes();
            }

            if (pj.SubtotalJasa > 0)    LR("Sub Jasa    :", $"Rp{pj.SubtotalJasa:N0}", FntStruk);
            if (pj.SubtotalSparepart > 0) LR("Sub Part    :", $"Rp{pj.SubtotalSparepart:N0}", FntStruk);
            if (pj.Diskon > 0) LR("Diskon      :", $"Rp{pj.Diskon:N0}", FntStruk);
            Hr();
            LR("TOTAL       :", $"Rp{pj.TotalBiaya:N0}", FntStrukBold);
            Dashes();
            Line("Terima kasih atas kepercayaan Anda.", FntStruk, center: true);
        }

        private static void DrawPembelianStruk(
            Graphics g, Rectangle bounds,
            Pembelian pb, List<DetailPembelian> details)
        {
            const float m = 6f;
            float pw = bounds.Width;
            float cw = pw - 2 * m;
            float y  = m;
            var sfC = new StringFormat { Alignment = StringAlignment.Center };
            var sfR = new StringFormat { Alignment = StringAlignment.Far };

            void Line(string s, Font f, bool center = false)
            {
                g.DrawString(s, f, BrushDark, new RectangleF(m, y, cw, 14),
                             center ? sfC : new StringFormat());
                y += 13;
            }
            void LR(string left, string right, Font f)
            {
                g.DrawString(left, f, BrushDark, m, y);
                g.DrawString(right, f, BrushDark, new RectangleF(m, y, cw, 13), sfR);
                y += 13;
            }
            void Hr() { g.DrawLine(PenLine, m, y, pw - m, y); y += 5; }
            void Dashes() { Line(new string('-', 32), FntStruk, center: true); }

            Line(Company, FntStrukBold, center: true);
            Line(Address, FntStruk, center: true);
            Dashes();
            Line("PURCHASE ORDER", FntStrukBold, center: true);
            LR($"No : {pb.NoPembelian}", pb.TanggalPembelian.ToString("dd/MM/yy"), FntStruk);
            Line($"Supplier: {pb.NamaSupplier ?? "-"}", FntStruk);
            Dashes();
            foreach (var d in details)
            {
                Line(d.NamaSparepart.Length > 28 ? d.NamaSparepart[..28] : d.NamaSparepart, FntStruk);
                LR($"  {d.Jumlah} x Rp{d.HargaBeli:N0}", $"Rp{d.Subtotal:N0}", FntStruk);
            }
            Dashes();
            LR("Subtotal    :", $"Rp{pb.Subtotal:N0}", FntStruk);
            if (pb.Diskon > 0) LR("Diskon      :", $"Rp{pb.Diskon:N0}", FntStruk);
            if (pb.PPN    > 0) LR("PPN         :", $"Rp{pb.PPN:N0}", FntStruk);
            Hr();
            LR("TOTAL       :", $"Rp{pb.TotalBiaya:N0}", FntStrukBold);
            Dashes();
        }

        // ────────────────────────────────────────────────────────────────────
        //  ESTIMASI  (portrait – same layout family as Pembelian)
        // ────────────────────────────────────────────────────────────────────
        public static void PrintEstimasi(
            Estimasi est,
            List<DetailEstimasiSparepart> spareparts,
            List<DetailEstimasiService> services)
        {
            var doc = new PrintDocument();
            doc.PrintPage += (_, e) => DrawEstimasi(e.Graphics!, e.PageBounds, est, spareparts, services);
            ShowPrintDialog(doc, $"Estimasi Biaya – {est.NoEstimasi}", defaultLandscape: false);
        }

        private static void DrawEstimasi(
            Graphics g, Rectangle bounds,
            Estimasi est,
            List<DetailEstimasiSparepart> spareparts,
            List<DetailEstimasiService> services)
        {
            float pw = bounds.Width;
            float y  = Margin;

            // ── Header (same pattern as Pembelian) ───────────────────────────
            DrawPageHeader(g, ref y, pw, "ESTIMASI BIAYA SERVICE",
                           est.NoEstimasi, est.TanggalEstimasi.ToString("dd/MM/yyyy"));

            // ── Customer / vehicle info ──────────────────────────────────────
            DrawInfoRow(g, ref y, Margin, "Customer",   est.NamaCustomer    ?? "-");
            DrawInfoRow(g, ref y, Margin, "Telepon",    est.TeleponCustomer ?? "-");
            DrawInfoRow(g, ref y, Margin, "No. Polisi", est.NomorPlat       ?? "-");
            DrawInfoRow(g, ref y, Margin, "Keluhan",    est.Keluhan         ?? "-");
            DrawInfoRow(g, ref y, Margin, "Status",     est.StatusText);
            if (!string.IsNullOrWhiteSpace(est.Keterangan))
                DrawInfoRow(g, ref y, Margin, "Keterangan", est.Keterangan!);
            y += 8;
            g.DrawLine(PenLine, Margin, y, pw - Margin, y); y += 10;

            // ── Jasa table ───────────────────────────────────────────────────
            if (services.Count > 0)
            {
                DrawBanner(g, ref y, Margin, pw - 2 * Margin, "JASA / SERVICE");
                DrawTable(g, ref y, pw,
                    services.Select(s => new[]
                    {
                        s.NamaService, s.Jumlah.ToString(),
                        $"Rp {s.BiayaJasa:N0}", $"Rp {s.Subtotal:N0}"
                    }).ToArray(),
                    new[] { "Nama Jasa / Service", "Qty", "Biaya", "Subtotal" },
                    new[] { 0.52f, 0.10f, 0.19f, 0.19f });
            }

            // ── Sparepart table ──────────────────────────────────────────────
            if (spareparts.Count > 0)
            {
                DrawBanner(g, ref y, Margin, pw - 2 * Margin, "SPAREPART");
                DrawTable(g, ref y, pw,
                    spareparts.Select(s => new[]
                    {
                        s.NamaSparepart, s.Jumlah.ToString(),
                        $"Rp {s.HargaJual:N0}", $"Rp {s.Subtotal:N0}"
                    }).ToArray(),
                    new[] { "Nama Sparepart", "Qty", "Harga Jual", "Subtotal" },
                    new[] { 0.52f, 0.10f, 0.19f, 0.19f });
            }

            // ── Totals ───────────────────────────────────────────────────────
            DrawTotals(g, ref y, pw, new (string, decimal)[]
            {
                ("Total Jasa",      est.SubtotalJasa),
                ("Total Sparepart", est.SubtotalSparepart),
                ("GRAND TOTAL",     est.EstimasiTotal),
            });

            // ── Signatures: Teknisi | Part Man | Service Advisor ─────────────
            DrawSignaturesRow(g, ref y, pw, new[] { "Teknisi", "Part Man", "Service Advisor" });
            DrawFooter(g, ref y, pw);
        }

        // ────────────────────────────────────────────────────────────────────
        //  LAPORAN (landscape DataTable)
        // ────────────────────────────────────────────────────────────────────
        public static void PrintReport(string title, string subtitle, System.Data.DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk dicetak.", "Print",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var doc = new PrintDocument();
            doc.DefaultPageSettings.Landscape = true;
            doc.PrintPage += (_, e) => DrawReport(e.Graphics!, e.PageBounds, title, subtitle, dt);
            ShowPrintDialog(doc, "Laporan – " + title, defaultLandscape: true);
        }

        private static void DrawReport(
            Graphics g, Rectangle bounds,
            string title, string subtitle, System.Data.DataTable dt)
        {
            float pw = bounds.Width;
            float y  = Margin;
            DrawPageHeader(g, ref y, pw, title.ToUpper(), subtitle, DateTime.Now.ToString("dd/MM/yyyy"));

            int colCount = dt.Columns.Count;
            float tableW = pw - 2 * Margin;
            float colW   = tableW / colCount;
            const float hdrH = 22f, rH = 18f;

            g.FillRectangle(BrushHeader, Margin, y, tableW, hdrH);
            float cx = Margin + 4;
            foreach (System.Data.DataColumn col in dt.Columns)
            { g.DrawString(col.ColumnName, FntBold, Brushes.White, cx, y + 4); cx += colW; }
            y += hdrH;

            using var brushAlt = new SolidBrush(Color.FromArgb(245, 248, 250));
            int ri = 0;
            foreach (System.Data.DataRow row in dt.Rows)
            {
                if (ri++ % 2 == 1) g.FillRectangle(brushAlt, Margin, y, tableW, rH);
                cx = Margin + 4;
                for (int c = 0; c < colCount; c++)
                {
                    string val = row[c]?.ToString() ?? "";
                    if (dt.Columns[c].DataType != typeof(string) && decimal.TryParse(val, out decimal dv))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Far };
                        g.DrawString($"{dv:N0}", FntSub, BrushDark,
                                     new RectangleF(cx - 4, y, colW - 4, rH), sf);
                    }
                    else g.DrawString(val, FntSub, BrushDark, cx, y + 1);
                    cx += colW;
                }
                y += rH;
            }
            g.DrawLine(PenLine, Margin, y, pw - Margin, y); y += 6;
            g.DrawString($"Total: {dt.Rows.Count} data   |   Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm}",
                         FntSub, BrushGray, Margin, y);
        }

        // ────────────────────────────────────────────────────────────────────
        //  DRAWING PRIMITIVES
        // ────────────────────────────────────────────────────────────────────

        /// <summary>Company name + doc type/no/date header block.</summary>
        private static void DrawPageHeader(
            Graphics g, ref float y, float pw,
            string docType, string docNo, string docDate)
        {
            var sfR = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString(Company, FntTitle, BrushDark, Margin, y);
            g.DrawString($"No: {docNo}", FntBold, BrushDark,
                         new RectangleF(0, y, pw - Margin, 18), sfR);
            y += 22;
            g.DrawString(Address, FntSub, BrushGray, Margin, y);
            g.DrawString($"Tgl: {docDate}", FntSub, BrushDark,
                         new RectangleF(0, y, pw - Margin, 18), sfR);
            y += 16;
            g.DrawString(Phone, FntSub, BrushGray, Margin, y);
            y += 20;
            g.DrawLine(PenThick, Margin, y, pw - Margin, y); y += 8;

            var banner = new RectangleF(Margin, y, pw - 2 * Margin, 28);
            g.FillRectangle(BrushHeader, banner);
            g.DrawString(docType, FntBold, Brushes.White, new PointF(Margin + 8, y + 6));
            y += 36;
        }

        private static void DrawInfoRow(Graphics g, ref float y, float x, string label, string value)
        {
            g.DrawString(label + ":", FntBold, BrushDark, x, y);
            g.DrawString(value,       FntSub,  BrushDark, x + 90, y);
            y += 16;
        }

        /// <summary>Dark navy banner strip with white title text.</summary>
        private static void DrawBanner(Graphics g, ref float y, float x, float w, string title)
        {
            var banner = new RectangleF(x, y, w, 22);
            g.FillRectangle(BrushHeader, banner);
            g.DrawString(title, FntBold, Brushes.White, new PointF(x + 6, y + 5));
            y += 22;
        }

        /// <summary>Full-width table from Margin to pw-Margin.</summary>
        private static void DrawTable(
            Graphics g, ref float y, float pw,
            string[][] rows, string[] headers, float[] colRatios)
        {
            float tableW = pw - 2 * Margin;
            const float rowH = 20f, hdrH = 22f;
            float x0 = Margin;
            float[] colW = colRatios.Select(r => r * tableW).ToArray();

            g.FillRectangle(BrushHeader, x0, y, tableW, hdrH);
            float cx = x0 + 4;
            foreach (var (hdr, w) in headers.Zip(colW))
            { g.DrawString(hdr, FntBold, Brushes.White, cx, y + 4); cx += w; }
            y += hdrH;

            using var brushAlt = new SolidBrush(Color.FromArgb(245, 248, 250));
            for (int r = 0; r < rows.Length; r++)
            {
                if (r % 2 == 1) g.FillRectangle(brushAlt, x0, y, tableW, rowH);
                cx = x0 + 4;
                for (int c = 0; c < rows[r].Length; c++)
                {
                    if (c > 0)
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Far };
                        g.DrawString(rows[r][c], FntSub, BrushDark,
                                     new RectangleF(cx - 4, y, colW[c] - 4, rowH), sf);
                    }
                    else g.DrawString(rows[r][c], FntSub, BrushDark, cx, y + 2);
                    cx += colW[c];
                }
                y += rowH;
            }
            g.DrawLine(PenLine, x0, y, x0 + tableW, y); y += 6;
        }

        /// <summary>Table within a sub-column (for 2-column landscape layout).</summary>
        private static void DrawTwoColTable(
            Graphics g, ref float y, float x0, float tableW,
            string[][] rows, string[] headers, float[] colRatios)
        {
            const float rowH = 19f, hdrH = 21f;
            float[] colW = colRatios.Select(r => r * tableW).ToArray();

            g.FillRectangle(BrushHeader, x0, y, tableW, hdrH);
            float cx = x0 + 4;
            foreach (var (hdr, w) in headers.Zip(colW))
            { g.DrawString(hdr, FntBold, Brushes.White, cx, y + 4); cx += w; }
            y += hdrH;

            using var brushAlt = new SolidBrush(Color.FromArgb(245, 248, 250));
            for (int r = 0; r < rows.Length; r++)
            {
                if (r % 2 == 1) g.FillRectangle(brushAlt, x0, y, tableW, rowH);
                cx = x0 + 4;
                for (int c = 0; c < rows[r].Length; c++)
                {
                    bool rightAlign = c > 0 &&
                        (rows[r][c].StartsWith("Rp") || int.TryParse(rows[r][c], out _) && c == rows[r].Length - 1);
                    if (rightAlign)
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Far };
                        g.DrawString(rows[r][c], FntSmall, BrushDark,
                                     new RectangleF(cx - 4, y, colW[c] - 4, rowH), sf);
                    }
                    else g.DrawString(rows[r][c], FntSmall, BrushDark, cx, y + 2);
                    cx += colW[c];
                }
                y += rowH;
            }
            g.DrawLine(PenLine, x0, y, x0 + tableW, y); y += 6;
        }

        private static void DrawTotals(
            Graphics g, ref float y, float pw,
            (string Label, decimal Value)[] totals)
        {
            const float totalAreaW = 270f;
            float labelX = pw - Margin - totalAreaW;
            float rightX = pw - Margin;
            y += 10;
            for (int i = 0; i < totals.Length; i++)
            {
                var (lbl, val) = totals[i];
                bool last = i == totals.Length - 1;
                var fnt  = last ? FntBold : FntSub;
                var brsh = last ? BrushDark : BrushGray;
                if (last)
                {
                    g.DrawLine(new Pen(Color.FromArgb(44, 62, 80), 1.5f),
                               labelX, y, rightX, y);
                    y += 4;
                }
                g.DrawString(lbl + ":", fnt, brsh, labelX, y);
                var sf = new StringFormat { Alignment = StringAlignment.Far };
                g.DrawString($"Rp {val:N0}", fnt, brsh,
                             new RectangleF(labelX, y, rightX - labelX, 18), sf);
                y += 18;
            }
        }

        private static void DrawSignaturesRow(
            Graphics g, ref float y, float pw, string[] labels)
        {
            y += 24;
            int n = labels.Length;
            float sigW = (pw - 2 * Margin - (n - 1) * 16) / n;
            for (int i = 0; i < n; i++)
            {
                float sx = Margin + i * (sigW + 16);
                g.DrawString(labels[i] + ",", FntSub, BrushGray, sx, y);
                g.DrawLine(PenLine, sx, y + 52, sx + sigW, y + 52);
            }
            y += 62;
        }

        private static void DrawFooter(Graphics g, ref float y, float pw)
        {
            y += 14;
            g.DrawLine(PenLine, Margin, y, pw - Margin, y); y += 6;
            g.DrawString("Terima kasih atas kepercayaan Anda.", FntSub, BrushGray, Margin, y);
            y += 14;
            g.DrawString($"Dicetak: {DateTime.Now:dd/MM/yyyy HH:mm}",
                         FntSub, BrushGray, Margin, y);
        }

        // ────────────────────────────────────────────────────────────────────
        //  DIALOG / PRINT / SAVE PDF
        // ────────────────────────────────────────────────────────────────────
        private static void ShowPrintDialog(
            PrintDocument doc, string title, bool defaultLandscape = false)
        {
            using var opts = new PrintOptionsForm(defaultLandscape);
            if (opts.ShowDialog() != DialogResult.OK) return;

            if (opts.SelectedPaperSize != null)
                doc.DefaultPageSettings.PaperSize = opts.SelectedPaperSize;
            doc.DefaultPageSettings.Landscape = opts.IsLandscape;

            if (opts.WantSavePdf)
            {
                SaveAsPdf(doc, title);
                return;
            }

            if (opts.WantPreview)
            {
                var preview = new PrintPreviewDialog
                {
                    Document      = doc,
                    Width         = 1000,
                    Height        = 800,
                    StartPosition = FormStartPosition.CenterScreen,
                    Text          = "Preview – " + title
                };
                preview.ShowDialog();
            }
            else
            {
                using var pd = new PrintDialog { Document = doc, UseEXDialog = true };
                if (pd.ShowDialog() == DialogResult.OK) doc.Print();
            }
        }

        /// <summary>
        /// Print to "Microsoft Print to PDF" (built-in Windows 10+ printer)
        /// and save the result to a user-chosen file – no external packages.
        /// </summary>
        private static void SaveAsPdf(PrintDocument doc, string title)
        {
            using var sfd = new SaveFileDialog
            {
                Title      = "Simpan sebagai PDF",
                Filter     = "PDF Files (*.pdf)|*.pdf",
                FileName   = SanitizeFileName(title) + ".pdf",
                DefaultExt = "pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            const string pdfPrinter = "Microsoft Print to PDF";
            string origPrinter   = doc.PrinterSettings.PrinterName;
            bool   origToFile    = doc.PrinterSettings.PrintToFile;
            string origFileName  = doc.PrinterSettings.PrintFileName ?? "";

            try
            {
                doc.PrinterSettings.PrinterName = pdfPrinter;
                if (!doc.PrinterSettings.IsValid)
                {
                    MessageBox.Show(
                        "Printer 'Microsoft Print to PDF' tidak ditemukan.\n" +
                        "Pastikan fitur tersebut sudah aktif di Windows.",
                        "Gagal Simpan PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                doc.PrinterSettings.PrintToFile  = true;
                doc.PrinterSettings.PrintFileName = sfd.FileName;
                doc.Print();
                MessageBox.Show($"PDF berhasil disimpan:\n{sfd.FileName}",
                                "Simpan PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                doc.PrinterSettings.PrinterName  = origPrinter;
                doc.PrinterSettings.PrintToFile   = origToFile;
                doc.PrinterSettings.PrintFileName  = origFileName;
            }
        }

        private static string SanitizeFileName(string name) =>
            string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
    }
}
