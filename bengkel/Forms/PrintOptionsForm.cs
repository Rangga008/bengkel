using System.Drawing.Printing;

namespace bengkel.Forms
{
    /// <summary>
    /// Dialog pengaturan cetak: ukuran kertas, orientasi, dan mode cetak.
    /// </summary>
    public class PrintOptionsForm : Form
    {
        // ── Result Properties ────────────────────────────────────────────────
        public PaperSize? SelectedPaperSize { get; private set; }
        public bool       IsLandscape       { get; private set; }
        public bool       WantPreview       { get; private set; }
        public bool       WantSavePdf       { get; private set; }

        // ── Paper definitions (hundredths of an inch) ────────────────────────
        private static readonly PaperSize PaperA4      = new("A4",              827, 1169);
        private static readonly PaperSize PaperF4      = new("F4 / Folio",      827, 1299);
        private static readonly PaperSize PaperStruk   = new("Struk Thermal",   315,  600);
        private static readonly PaperSize PaperKontinu = new("Kertas Kontinu",  950, 1100);

        // ── Controls ─────────────────────────────────────────────────────────
        private readonly RadioButton _rbA4, _rbF4, _rbStruk, _rbKontinu;
        private readonly RadioButton _rbPortrait, _rbLandscape;
        private readonly Button      _btnPrint, _btnPreview, _btnSavePdf, _btnCancel;

        // ── Colours ──────────────────────────────────────────────────────────
        private static readonly Color CNavy    = Color.FromArgb(15,  32,  65);
        private static readonly Color CCrimson = Color.FromArgb(214, 40,  57);
        private static readonly Color CBg      = Color.FromArgb(240, 244, 250);

        public PrintOptionsForm(bool defaultLandscape = false)
        {
            // ── Form shell ───────────────────────────────────────────────────
            Text            = "Pengaturan Cetak";
            ClientSize      = new Size(394, 390);
            MinimizeBox     = false;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;
            BackColor       = CBg;
            Font            = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;

            // ── Header banner ────────────────────────────────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = CNavy };
            header.Controls.Add(new Label
            {
                Text      = "Pengaturan Cetak",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 12F, FontStyle.Bold),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(12, 0, 0, 0)
            });
            Controls.Add(header);

            // ── Paper size group (top=56, height=152) ────────────────────────
            var grpPaper = new GroupBox
            {
                Text      = "Ukuran Kertas",
                Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location  = new Point(12, 56),
                Size      = new Size(370, 152),
                BackColor = Color.White
            };
            _rbA4      = MakeRadio("A4  (210 × 297 mm)",           grpPaper, 12,  28, true);
            _rbF4      = MakeRadio("F4 / Folio  (210 × 330 mm)",   grpPaper, 12,  56, false);
            _rbStruk   = MakeRadio("Struk Thermal  (80 mm)",        grpPaper, 12,  84, false);
            _rbKontinu = MakeRadio("Kertas Kontinu  (dot-matrix)",  grpPaper, 12, 112, false);
            Controls.Add(grpPaper);

            // ── Orientation group (top=220, height=68) ───────────────────────
            var grpOrientation = new GroupBox
            {
                Text      = "Orientasi",
                Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location  = new Point(12, 220),
                Size      = new Size(370, 68),
                BackColor = Color.White
            };
            _rbPortrait  = MakeRadio("Portrait",  grpOrientation, 12,  28, !defaultLandscape);
            _rbLandscape = MakeRadio("Landscape", grpOrientation, 152, 28,  defaultLandscape);
            Controls.Add(grpOrientation);

            // disable landscape when receipt-type paper is selected
            _rbA4.CheckedChanged      += (_, _) => SyncOrientation();
            _rbF4.CheckedChanged      += (_, _) => SyncOrientation();
            _rbStruk.CheckedChanged   += (_, _) => SyncOrientation();
            _rbKontinu.CheckedChanged += (_, _) => SyncOrientation();

            // ── Bottom button bar ────────────────────────────────────────────
            var pnlBtns = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 96,
                BackColor = Color.FromArgb(220, 228, 240)
            };

            // Row 1: Cetak + Preview
            _btnPrint   = MakeActionBtn("🖨 Cetak",      CNavy,                        Color.FromArgb(25,  50, 100),  10, 10);
            _btnPreview = MakeActionBtn("👁 Preview",    Color.FromArgb(55, 95, 160),  Color.FromArgb(35,  75, 140), 134, 10);
            // Row 2: Simpan PDF + Batal
            _btnSavePdf = MakeActionBtn("💾 Simpan PDF", Color.FromArgb(192,  0,   0),  Color.FromArgb(140,  0,   0),  10, 52);
            _btnCancel  = MakeActionBtn("✕ Batal",       Color.FromArgb(120,120,120),  Color.FromArgb(80,  80,  80), 134, 52);

            _btnPrint.Click   += (_, _) => { Collect(false, false); DialogResult = DialogResult.OK;     Close(); };
            _btnPreview.Click += (_, _) => { Collect(true,  false); DialogResult = DialogResult.OK;     Close(); };
            _btnSavePdf.Click += (_, _) => { Collect(false, true);  DialogResult = DialogResult.OK;     Close(); };
            _btnCancel.Click  += (_, _) => {                        DialogResult = DialogResult.Cancel; Close(); };

            pnlBtns.Controls.AddRange(new Control[] { _btnPrint, _btnPreview, _btnSavePdf, _btnCancel });
            Controls.Add(pnlBtns);

            SyncOrientation();
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private void SyncOrientation()
        {
            bool isReceipt = _rbStruk.Checked || _rbKontinu.Checked;
            _rbPortrait.Enabled  = !isReceipt;
            _rbLandscape.Enabled = !isReceipt;
            if (isReceipt) _rbPortrait.Checked = true;
        }

        private void Collect(bool wantPreview, bool wantSavePdf = false)
        {
            SelectedPaperSize = _rbA4.Checked    ? PaperA4
                              : _rbF4.Checked    ? PaperF4
                              : _rbStruk.Checked ? PaperStruk
                                                 : PaperKontinu;
            IsLandscape = _rbLandscape.Checked;
            WantPreview = wantPreview;
            WantSavePdf = wantSavePdf;
        }

        private static RadioButton MakeRadio(
            string text, GroupBox parent, int x, int y, bool check)
        {
            var rb = new RadioButton
            {
                Text      = text,
                Location  = new Point(x, y),
                AutoSize  = true,
                Checked   = check,
                Font      = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(30, 30, 30)
            };
            parent.Controls.Add(rb);
            return rb;
        }

        private static Button MakeActionBtn(
            string text, Color back, Color hover, int x, int y)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(116, 34),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (_, _) => btn.BackColor = hover;
            btn.MouseLeave += (_, _) => btn.BackColor = back;
            return btn;
        }
    }
}
