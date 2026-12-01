using System.Globalization;
using AssuranceService.Application.DTOs;
using AssuranceService.Application.Common;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using QRCoder;

namespace AssuranceService.Api.Pdf;

public sealed class AssuranceCertificatePdf
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");
    private static readonly object FontLock = new();

    public string VerificationUrl { get; }

    public AssuranceCertificatePdf(IConfiguration? configuration = null)
    {
        VerificationUrl = configuration?["Certificates:VerificationUrl"] ?? "https://example.com";
        if (!Uri.TryCreate(VerificationUrl, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
            throw new InvalidOperationException("Le lien du certificat doit être une adresse HTTP ou HTTPS.");
        lock (FontLock)
            GlobalFontSettings.FontResolver ??= new CertificateFontResolver();
    }

    public byte[] Generate(AssuranceDetailDto a, OrganisationDto? insurer = null, byte[]? logoBytes = null)
    {
        using var document = new PdfDocument();
        document.Info.Title = $"Certificat d'assurance {Value(a.NumeroCert)}";
        var page = document.AddPage();
        page.Size = PdfSharp.PageSize.A4;
        using var g = XGraphics.FromPdfPage(page);
        const double left = 17, width = 561, half = width / 2;
        var middle = left + half;
        var right = left + width;
        var pen = new XPen(XColors.Black, 0.55);
        var regular = new XFont("CertificateSans", 8.3);
        var bold = new XFont("CertificateSans", 10, XFontStyleEx.Bold);
        var insurerName = Value(insurer?.Name ?? a.Assureur);
        var contact = string.Join("\n", new[] {
            string.IsNullOrWhiteSpace(insurer?.Adresse) ? null : "Adresse: " + insurer.Adresse.Trim(),
            string.IsNullOrWhiteSpace(insurer?.Telephone) ? null : "Tél: " + insurer.Telephone.Trim(),
            string.IsNullOrWhiteSpace(insurer?.Email) ? null : "Email: " + insurer.Email.Trim()
        }.Where(value => value is not null));
        double y = 15;

        // Keep all geometry in PDF points. Row heights expand with actual dossier text.
        List<string> Lines(string text, double cellWidth, XFont font)
        {
            var result = new List<string>();
            foreach (var paragraph in text.Replace("\r", "").Split('\n'))
            {
                var line = "";
                foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (g.MeasureString(line.Length == 0 ? word : line + " " + word, font).Width <= cellWidth)
                        line = line.Length == 0 ? word : line + " " + word;
                    else
                    {
                        if (line.Length > 0) result.Add(line);
                        line = "";
                        foreach (var ch in word)
                        {
                            if (g.MeasureString(line + ch, font).Width > cellWidth && line.Length > 0)
                            { result.Add(line); line = ""; }
                            line += ch;
                        }
                    }
                }
                result.Add(line);
            }
            return result;
        }
        void Text(string text, double x, double top, double w, double h, XFont? font = null, bool center = false)
        {
            font ??= regular;
            var lines = Lines(text, w - 10, font);
            // Long values remain visible; they are never truncated silently.
            while ((lines.Count - 1) * font.Size * 1.45 + font.Size > h - 5 && font.Size > 6)
            {
                font = new XFont("CertificateSans", font.Size - .25, font.Style);
                lines = Lines(text, w - 10, font);
            }
            if ((lines.Count - 1) * font.Size * 1.45 + font.Size > h - 5)
                throw new InvalidOperationException("Le contenu du certificat dépasse l'espace disponible. Réduisez les descriptions avant impression.");
            for (var i = 0; i < lines.Count; i++)
                g.DrawString(lines[i], font, XBrushes.Black,
                    new XRect(x + 5, top + 3 + i * font.Size * 1.45, w - 10, font.Size * 1.45),
                    center ? XStringFormats.TopCenter : XStringFormats.TopLeft);
        }
        void Line(double x1, double y1, double x2, double y2) => g.DrawLine(pen, x1, y1, x2, y2);
        using var pattern = Asset("pattern.png");
        void Background(double top, double h)
        {
            var state = g.Save();
            g.IntersectClip(new XRect(left, top, width, h));
            for (double px = left; px < right; px += 45)
                for (double py = top; py < top + h; py += 45)
                    g.DrawImage(pattern, px, py, 45, 45);
            g.Restore(state);
            g.DrawRectangle(pen, left, top, width, h);
        }
        void Pair(string l, string r, double minimum = 31)
        {
            var h = Math.Max(minimum, Math.Max(Lines(l, half - 10, regular).Count, Lines(r, half - 10, regular).Count) * 12.1 + 7);
            Background(y, h); Line(middle, y, middle, y + h);
            Text(l, left, y, half, h); Text(r, middle, y, half, h); y += h;
        }

        const double headerHeight = 102;
        Background(y, headerHeight); Line(middle, y, middle, y + headerHeight);
        if (logoBytes is { Length: > 0 })
        {
            using var logoStream = new MemoryStream(logoBytes);
            using var logo = XImage.FromStream(logoStream);
            var scale = Math.Min(112 / logo.PointWidth, 48 / logo.PointHeight);
            g.DrawImage(logo, left + 12, y + 3, logo.PointWidth * scale, logo.PointHeight * scale);
        }
        else Text(insurerName, left + 7, y + 5, half - 14, 48, bold);
        Text(contact, left + 7, y + 54, half - 7, 48, new XFont("CertificateSans", 9));
        DrawQr(g, VerificationUrl, right - 94, y + 6, 82);
        y += headerHeight;
        Background(y, 67);
        var certificateX = left + 410;
        Line(certificateX, y, certificateX, y + 67);
        Text("CERTIFICAT D’ASSURANCE FACULTES À\nL’IMPORTATION", left + 7, y + 2, 403, 62, new XFont("CertificateSans", 18, XFontStyleEx.Bold));
        Text("N°: " + Value(a.NumeroCert), certificateX, y, right - certificateX, 19, new XFont("CertificateSans", 10));
        Line(certificateX, y + 18, right, y + 18);
        Text("Sauf indication contraire, le présent certificat est établi en un seul exemplaire ORIGINAL.", certificateX + 7, y + 21, right - certificateX - 14, 46, regular, true);
        y += 67;

        var insured = "Assuré agissant tant pour son compte que pour le compte de qui il appartiendra : " + Value(a.ImportateurNom);
        var insuredHeight = Math.Max(33, Lines(insured, half - 5, bold).Count * 14.5 + 6);
        Background(y, insuredHeight); Line(middle, y, middle, y + insuredHeight);
        var dateX = right - 94;
        Line(dateX, y, dateX, y + insuredHeight);
        Text(insured, left - 4, y, half + 4, insuredHeight, bold);
        Text("Application à la police n°: " + Value(a.NoPolice), middle, y + 1, dateX - middle, insuredHeight - 1);
        var issued = a.Visas.Where(v => v.VisaOK && v.DateVisa.HasValue).Select(v => v.DateVisa).Max() ?? a.ModifierLe ?? a.CreerLe;
        Text("Date: " + Date(issued), dateX, y + 1, 94, insuredHeight - 1);
        y += insuredHeight;

        var goods = $"Marchandises (nature et nombre de colis): Désignation: {Value(a.Designation)}, nature: {Value(a.Nature)}, Conditionnement: {Value(a.Conditionnement)} {a.Description}";
        var goodsHeight = Math.Max(46, Lines(goods, half - 10, regular).Count * 12.1 + 7);
        Background(y, goodsHeight); Line(middle, y, middle, y + goodsHeight);
        Text(goods, left + 7, y, half - 7, goodsHeight);
        var split = middle + 129;
        Line(split, y, split, y + 23); Line(middle, y + 23, right, y + 23);
        Text("Poids: " + (a.MasseBruteTotale > 0 ? Number(a.MasseBruteTotale) : Value(a.MasseBrute)) + " kg", middle, y, 129, 23, bold, true);
        Text("N°: " + Value(a.NumeroBL ?? a.NumeroLTA ?? a.NumeroLV), split, y, right - split, 23);
        Text("Marques: " + Value(a.Marque), middle, y + 23, half, goodsHeight - 23); y += goodsHeight;
        Pair($"Navire et/ou autre moyen de transport: Nom: {Value(a.NomNavire ?? a.NomTransporteur)} Type: {Value(a.TypeNavire)}",
            $"Voyage : (lieu de transit ou transbordement éventuel): {a.Transit}\n{Value(a.PaysProvenance)} / {Value(a.PortEmbarquementCode ?? a.AeroportEmbarquement)} => {Value(a.PaysDestination)} / {Value(a.PortDebarquementCode ?? a.AeroportDebarquement)}");
        Pair("En cas d’avaries à destination pour les constatations s’adresser à: " + insurerName,
            "Pour le paiement des dommages susceptibles d’être mis à la charge des assureurs, adresser le dossier complet à : " + insurerName);
        var amount = a.ValeurFCFA ?? a.ValeurXAFTotale;
        Pair("Valeur d’assurance (en chiffres): " + Number(amount) + " XAF", "(En lettres / letters): " + AmountInWords(amount));
        Pair("Conditions générales", "Date de début du voyage: " + Date(a.DateDebut), 17);
        var bottomTop = y;
        const double bottomHeight = 184;
        Background(y, bottomHeight); Line(middle, y, middle, y + bottomHeight);
        Text("RESUME DES PRINCIPALES CONDITIONS\nD’ASSURANCE", left + 9, y, half - 18, 38, new XFont("CertificateSans", 12, XFontStyleEx.Bold), true);
        DrawQr(g, BuildDetailsQrPayload(a, insurerName), left + (half - 105) / 2, y + 42, 105);
        Text("DECOMPTE DE PRIME", middle, y + 11, half, 25, regular, true);
        y += 38; Line(middle, y, right, y);
        var rateX = middle + 129; var amountX = middle + 199;
        Line(rateX, y, rateX, y + 79); Line(amountX, y, amountX, bottomTop + bottomHeight);
        Text("R.O / O.R.", middle, y + 13, 129, 19);
        Text("TAUX / RATE", rateX, y + 9, 70, 23, new XFont("CertificateSans", 7), true);
        Text("MONTANT / AMOUNT", amountX, y + 3, right - amountX, 29, new XFont("CertificateSans", 7), true);
        y += 32; Line(middle, y, right, y);
        var prime = a.Primes.OrderByDescending(p => p.CreerLe).FirstOrDefault();
        Text("R.G / W.R.", middle, y, 129, 30);
        Text(Number(prime?.Taux) + " %", rateX, y, 70, 30, new XFont("CertificateSans", 10));
        Text(Number(amount) + " XAF", amountX, y, right - amountX, 30, new XFont("CertificateSans", 10));
        y += 30; Line(middle, y, right, y);
        Text("Surprime", middle, y, 129, 17); y += 17; Line(middle, y, right, y);
        var totals = new[] {
            ("Prime nette / Net premium", Number(prime?.PrimeNette)),
            ("Accessoires / Accessories", prime?.Accessoires?.ToString("0.############################", CultureInfo.InvariantCulture) ?? "-"),
            ("Taxe / Tax", Number(prime?.Taxe)),
            ("Prime Totale / Total Premium", Number(prime?.PrimeTotale)) };
        foreach (var (label, value) in totals)
        {
            Text(label, middle, y, 199, 16.75);
            Text(value + " XAF", amountX, y, right - amountX, 16.75, new XFont("CertificateSans", 10));
            y += 16.75; Line(amountX, y, right, y);
        }
        Line(left, y - 17, middle, y - 17);
        Text("Référence DAI " + string.Join(", ", a.Declarations.Select(d => d.NumeroDI)), left, y - 17, half, 17, new XFont("CertificateSans", 7));
        Text("Toute indemnité pour perte ou avaries sera payée, dans les conditions générales prévues et remises entre les mains du porteur de l’original du certificat d’assurance et des pièces justificatives de la réclamation.", left - 5, y + 1, width + 10, 32, new XFont("CertificateSans", 8));
        if (y > 730) throw new InvalidOperationException("Les informations du certificat dépassent une page. Réduisez les descriptions avant impression.");
        Line(71, 769, 524, 769);
        Text("L’authenticité de ce certificat d’assurance est garantie par la plateforme électronique GUOT - SEG", 66, 769, 463, 22, new XFont("CertificateSans", 10), true);
        using var output = new MemoryStream();
        document.Save(output, false);
        return output.ToArray();
    }

    public static string BuildDetailsQrPayload(AssuranceDetailDto assurance, string? insurerName = null)
    {
        var visa = assurance.Visas.Where(v => v.VisaOK)
            .OrderByDescending(v => v.DateVisa ?? v.ModifierLe ?? v.CreerLe).FirstOrDefault();
        string Clean(string? value) => string.IsNullOrWhiteSpace(value) ? "Non renseigné"
            : string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        var signer = visa?.SignataireNom;
        if (string.Equals(signer?.Trim(), "System", StringComparison.OrdinalIgnoreCase)) signer = null;
        return string.Join("\n", new[] {
            "CERTIFICAT D'ASSURANCE",
            "Signataire: " + Clean(signer),
            "Certificat: " + Clean(assurance.NumeroCert),
            "Police: " + Clean(assurance.NoPolice),
            "Importateur: " + Clean(assurance.ImportateurNom),
            "NIU: " + Clean(assurance.ImportateurNIU),
            "Assureur: " + Clean(insurerName ?? assurance.Assureur),
            "Date de signature: " + (visa?.DateVisa?.ToString("dd/MM/yyyy", French) ?? "Non renseignée")
        });
    }

    private static void DrawQr(XGraphics graphics, string payload, double x, double y, double size)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M, forceUtf8: true);
        var modules = data.ModuleMatrix;
        var unit = size / modules.Count;
        // The matrix includes the four-module quiet zone. Keep it white, including over the background pattern.
        graphics.DrawRectangle(XBrushes.White, x, y, size, size);
        for (var row = 0; row < modules.Count; row++)
            for (var column = 0; column < modules.Count; column++)
                if (modules[row][column])
                    graphics.DrawRectangle(XBrushes.Black, x + column * unit, y + row * unit, unit, unit);
    }

    private static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
    private static string Number(decimal? value) => value?.ToString("0.############################", CultureInfo.InvariantCulture) ?? "-";
    private static string Date(DateTime? value) => value?.ToString("d/M/yyyy", French) ?? "-";
    private static XImage Asset(string name)
    {
        using var source = typeof(AssuranceCertificatePdf).Assembly.GetManifestResourceStream("AssuranceService.Api.Pdf.Assets." + name)
            ?? throw new InvalidOperationException("Ressource du certificat introuvable : " + name);
        var bytes = new MemoryStream(); source.CopyTo(bytes); bytes.Position = 0;
        return XImage.FromStream(bytes);
    }
    public static string AmountInWords(decimal amount)
    {
        var integer = decimal.Truncate(amount);
        if (integer > long.MaxValue || integer < 0) return Number(amount) + " francs CFA";
        var fraction = (amount - integer).ToString("0.############################", CultureInfo.InvariantCulture);
        var words = Words((long)integer);
        if (fraction.Contains('.')) words += " virgule " + string.Join(" ", fraction.Split('.')[1].Select(c => Words(c - '0')));
        return char.ToUpperInvariant(words[0]) + words[1..] + " francs CFA";
    }
    private static string Words(long n)
    {
        string[] units = ["zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf", "dix", "onze", "douze", "treize", "quatorze", "quinze", "seize"];
        if (n < 17) return units[n];
        if (n < 20) return "dix-" + units[n - 10];
        if (n < 70) { string[] tens = ["", "", "vingt", "trente", "quarante", "cinquante", "soixante"]; return tens[n / 10] + (n % 10 == 0 ? "" : n % 10 == 1 ? " et un" : "-" + Words(n % 10)); }
        if (n < 80) return "soixante" + (n == 71 ? " et " : "-") + Words(n - 60);
        if (n < 100) return n == 80 ? "quatre-vingts" : "quatre-vingt-" + Words(n - 80);
        if (n < 1000) return (n / 100 == 1 ? "cent" : Words(n / 100) + " cent" + (n % 100 == 0 ? "s" : "")) + (n % 100 == 0 ? "" : " " + Words(n % 100));
        foreach (var (scale, label) in new[] { (1_000_000_000_000_000_000L, "trillion"), (1_000_000_000_000_000L, "billiard"), (1_000_000_000_000L, "billion"), (1_000_000_000L, "milliard"), (1_000_000L, "million"), (1000L, "mille") })
            if (n >= scale) return (scale == 1000 && n / scale == 1 ? "mille" : (scale == 1000 ? BeforeThousand(Words(n / scale)) : Words(n / scale)) + " " + label + (scale != 1000 && n / scale > 1 ? "s" : "")) + (n % scale == 0 ? "" : " " + Words(n % scale));
        return "";
    }
    private static string BeforeThousand(string words) => words.EndsWith("cents", StringComparison.Ordinal) || words.EndsWith("vingts", StringComparison.Ordinal) ? words[..^1] : words;
    private sealed class CertificateFontResolver : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic) => new(bold ? "LiberationSans-Bold" : "LiberationSans-Regular", false, italic);
        public byte[] GetFont(string faceName)
        {
            using var stream = typeof(AssuranceCertificatePdf).Assembly.GetManifestResourceStream($"AssuranceService.Api.Pdf.Fonts.{faceName}.ttf") ?? throw new InvalidOperationException("Police du certificat introuvable.");
            using var output = new MemoryStream(); stream.CopyTo(output); return output.ToArray();
        }
    }
}
