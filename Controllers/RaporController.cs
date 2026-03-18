using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ZimmetTakip.Data;
using ZimmetTakip.Models.Enums;


namespace ZimmetTakip.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RaporController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RaporController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/rapor/zimmet-fisi/{kullaniciId} → PDF
        [HttpGet("zimmet-fisi/{kullaniciId}")]
        public async Task<IActionResult> ZimmetFisi(int kullaniciId)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Id == kullaniciId);

            if (kullanici == null)
                return NotFound(new { message = "Personel bulunamadı." });

            var zimmetler = await _context.Zimmetler
                .Include(z => z.Urun).ThenInclude(u => u.Kategori)
                .Include(z => z.Veren)
                .Where(z => z.KullaniciId == kullaniciId && z.Durum == ZimmetDurum.Aktif)
                .ToListAsync();

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("ZİMMET FİŞİ")
                                    .FontSize(20).Bold().FontColor("#1e40af");
                                c.Item().Text($"Tarih: {DateTime.Now:dd.MM.yyyy}")
                                    .FontSize(10).FontColor("#64748b");
                            });
                        });
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#e2e8f0");
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        // Personel Bilgileri
                        col.Item().Background("#f8fafc").Padding(12).Column(c =>
                        {
                            c.Item().Text("PERSONEL BİLGİLERİ").FontSize(10).Bold().FontColor("#64748b");
                            c.Item().PaddingTop(6).Row(r =>
                            {
                                r.RelativeItem().Column(ic =>
                                {
                                    ic.Item().Text($"Ad Soyad: {kullanici.AdSoyad}").Bold();
                                    ic.Item().Text($"Email: {kullanici.Email}");
                                    ic.Item().Text($"Departman: {kullanici.Departman ?? "-"}");
                                });
                                r.RelativeItem().Column(ic =>
                                {
                                    ic.Item().Text($"Aktif Zimmet Sayısı: {zimmetler.Count}").Bold();
                                    ic.Item().Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
                                });
                            });
                        });

                        col.Item().PaddingTop(20).Text("ZİMMETLİ ÜRÜNLER")
                            .FontSize(12).Bold().FontColor("#1e40af");

                        col.Item().PaddingTop(8).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(30);
                                cols.RelativeColumn(3);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                            });

                            // Tablo başlıkları
                            table.Header(header =>
                            {
                                foreach (var baslik in new[] { "#", "Ürün Adı", "Kategori", "Seri No", "Alış Fiyatı", "Zimmet Tarihi" })
                                {
                                    header.Cell().Background("#1e40af").Padding(6)
                                        .Text(baslik).FontColor("#ffffff").Bold().FontSize(10);
                                }
                            });

                            // Tablo satırları
                            for (int i = 0; i < zimmetler.Count; i++)
                            {
                                var z = zimmetler[i];
                                var bg = i % 2 == 0 ? "#ffffff" : "#f8fafc";

                                table.Cell().Background(bg).Padding(6).Text((i + 1).ToString()).FontSize(10);
                                table.Cell().Background(bg).Padding(6).Text(z.Urun.Ad).FontSize(10);
                                table.Cell().Background(bg).Padding(6).Text(z.Urun.Kategori?.Ad ?? "-").FontSize(10);
                                table.Cell().Background(bg).Padding(6).Text(z.Urun.SeriNo ?? "-").FontSize(10);
                                table.Cell().Background(bg).Padding(6).Text($"₺{z.Urun.AlisFiyati:N2}").FontSize(10);
                                table.Cell().Background(bg).Padding(6).Text(z.ZimmetTarihi.ToString("dd.MM.yyyy")).FontSize(10);
                            }
                        });

                        // Toplam
                        col.Item().PaddingTop(12).AlignRight()
                            .Text($"Toplam Zimmet Değeri: ₺{zimmetler.Sum(z => z.Urun.AlisFiyati):N2}")
                            .Bold().FontSize(12).FontColor("#1e40af");

                        // İmza alanı
                        col.Item().PaddingTop(40).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().LineHorizontal(1).LineColor("#94a3b8");
                                c.Item().PaddingTop(4).Text("Teslim Alan").FontSize(10).FontColor("#64748b");
                                c.Item().Text(kullanici.AdSoyad).FontSize(10);
                            });
                            row.ConstantItem(60);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().LineHorizontal(1).LineColor("#94a3b8");
                                c.Item().PaddingTop(4).Text("Teslim Eden").FontSize(10).FontColor("#64748b");
                                c.Item().Text("Sistem Yöneticisi").FontSize(10);
                            });
                        });
                    });

                    page.Footer().AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Sayfa ").FontSize(9).FontColor("#94a3b8");
                            x.CurrentPageNumber().FontSize(9).FontColor("#94a3b8");
                            x.Span(" / ").FontSize(9).FontColor("#94a3b8");
                            x.TotalPages().FontSize(9).FontColor("#94a3b8");
                        });
                });
            });

            var pdfBytes = pdf.GeneratePdf();

            return File(pdfBytes, "application/pdf",
                $"zimmet-fisi-{kullanici.AdSoyad.Replace(" ", "-")}-{DateTime.Now:yyyyMMdd}.pdf");
        }

        // GET /api/rapor/excel → Excel
        [HttpGet("excel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExcelRapor()
        {
            var zimmetler = await _context.Zimmetler
                .Include(z => z.Urun).ThenInclude(u => u.Kategori)
                .Include(z => z.Kullanici)
                .Include(z => z.Veren)
                .OrderByDescending(z => z.ZimmetTarihi)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Zimmet Listesi");

            // Başlık satırı
            var basliklar = new[]
            {
            "ID", "Ürün", "Kategori", "Seri No", "Personel",
            "Departman", "Veren", "Zimmet Tarihi", "İade Tarihi",
            "Durum", "Alış Fiyatı", "Notlar"
        };

            for (int i = 0; i < basliklar.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = basliklar[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1e40af");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            // Veri satırları
            for (int i = 0; i < zimmetler.Count; i++)
            {
                var z = zimmetler[i];
                var row = i + 2;
                var bg = i % 2 == 0 ? XLColor.White : XLColor.FromHtml("#f8fafc");

                worksheet.Cell(row, 1).Value = z.Id;
                worksheet.Cell(row, 2).Value = z.Urun.Ad;
                worksheet.Cell(row, 3).Value = z.Urun.Kategori?.Ad ?? "-";
                worksheet.Cell(row, 4).Value = z.Urun.SeriNo ?? "-";
                worksheet.Cell(row, 5).Value = z.Kullanici.AdSoyad;
                worksheet.Cell(row, 6).Value = z.Kullanici.Departman ?? "-";
                worksheet.Cell(row, 7).Value = z.Veren.AdSoyad;
                worksheet.Cell(row, 8).Value = z.ZimmetTarihi.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 9).Value = z.IadeTarihi?.ToString("dd.MM.yyyy") ?? "-";
                worksheet.Cell(row, 10).Value = z.Durum == ZimmetDurum.Aktif ? "Aktif" : "İade Edildi";
                worksheet.Cell(row, 11).Value = z.Urun.AlisFiyati;
                worksheet.Cell(row, 12).Value = z.Notlar ?? "-";

                // Satır rengi
                worksheet.Row(row).Style.Fill.BackgroundColor = bg;

                // Durum rengi
                if (z.Durum == ZimmetDurum.Aktif)
                    worksheet.Cell(row, 10).Style.Font.FontColor = XLColor.FromHtml("#16a34a");
                else
                    worksheet.Cell(row, 10).Style.Font.FontColor = XLColor.FromHtml("#64748b");
            }

            // Kolon genişlikleri
            worksheet.Columns().AdjustToContents();

            // Kenarlıklar
            var aralik = worksheet.Range(1, 1, zimmetler.Count + 1, basliklar.Length);
            aralik.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            aralik.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            aralik.Style.Border.OutsideBorderColor = XLColor.FromHtml("#e2e8f0");
            aralik.Style.Border.InsideBorderColor = XLColor.FromHtml("#e2e8f0");

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"zimmet-raporu-{DateTime.Now:yyyyMMdd}.xlsx");
        }

        [HttpGet("zimmet-belgesi-pdf/{zimmetId}")]
        public async Task<IActionResult> ZimmetBelgesiPdf(int zimmetId)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var zimmet = await _context.Zimmetler
                .Include(z => z.Urun).ThenInclude(u => u.Kategori)
                .Include(z => z.Kullanici)
                .Include(z => z.Veren)
                .FirstOrDefaultAsync(z => z.Id == zimmetId);

            if (zimmet == null)
                return NotFound(new { message = "Zimmet bulunamadı." });

            var belgeNo = $"ZMT-{zimmet.ZimmetTarihi:yyyyMMdd}-{zimmet.Id:D3}";

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2.5f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Content().Column(col =>
                    {
                        // Başlık
                        col.Item().AlignCenter().Column(c =>
                        {
                            c.Item().Text("ZİMMET TESLİM BELGESİ")
                                .FontSize(20).Bold().FontColor("#1e40af");
                            c.Item().PaddingTop(6).Text($"Belge No: {belgeNo}")
                                .FontSize(10).FontColor("#64748b");
                            c.Item().Text($"Tarih: {zimmet.ZimmetTarihi:dd.MM.yyyy}")
                                .FontSize(10).FontColor("#64748b");
                        });

                        col.Item().PaddingTop(16).LineHorizontal(1).LineColor("#1e40af");
                        col.Item().PaddingTop(20);

                        // Ürün Bilgileri
                        col.Item().Background("#f1f5f9").Padding(16).Column(c =>
                        {
                            c.Item().Text("TESLİM EDİLEN ÜRÜN")
                                .FontSize(11).Bold().FontColor("#1e40af");

                            c.Item().PaddingTop(12).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.ConstantColumn(130);
                                    cols.RelativeColumn();
                                });

                                void Satir(string etiket, string deger)
                                {
                                    table.Cell().PaddingVertical(5)
                                        .Text(etiket).Bold().FontSize(10);
                                    table.Cell().PaddingVertical(5)
                                        .Text(deger).FontSize(10);
                                }

                                Satir("Ürün Adı", zimmet.Urun.Ad);
                                Satir("Marka / Model", $"{zimmet.Urun.Marka ?? "-"} / {zimmet.Urun.Model ?? "-"}");
                                Satir("Seri No", zimmet.Urun.SeriNo ?? "-");
                                Satir("Barkod No", zimmet.Urun.Barkod ?? "-");
                            });
                        });

                        col.Item().PaddingTop(20);

                        // Beyan metni
                        col.Item().Border(1).BorderColor("#cbd5e1").Padding(16).Column(c =>
                        {
                            c.Item().Text("BEYAN")
                                .FontSize(11).Bold().FontColor("#1e40af");
                            c.Item().PaddingTop(10).Text(
                                "Yukarıda özellikleri belirtilen demirbaş/zimmet malzemesini eksiksiz " +
                                "ve çalışır vaziyette teslim aldığımı beyan ederim.")
                                .FontSize(11).LineHeight(1.6f);
                        });

                        col.Item().PaddingTop(50);

                        // İmza alanı
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().LineHorizontal(1).LineColor("#94a3b8");
                                c.Item().PaddingTop(6).Text("Teslim Alan").FontSize(10).Bold();
                                c.Item().PaddingTop(2).Text(zimmet.Kullanici.AdSoyad).FontSize(10);
                                c.Item().Text(zimmet.Kullanici.Departman ?? "").FontSize(9).FontColor("#64748b");
                            });
                            row.ConstantItem(80);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().LineHorizontal(1).LineColor("#94a3b8");
                                c.Item().PaddingTop(6).Text("Teslim Eden").FontSize(10).Bold();
                                c.Item().PaddingTop(2).Text(zimmet.Veren.AdSoyad).FontSize(10);
                                c.Item().Text(zimmet.Veren.Departman ?? "").FontSize(9).FontColor("#64748b");
                            });
                        });
                    });

                    page.Footer().AlignCenter()
                        .Text(x =>
                        {
                            x.Span($"{belgeNo} — ").FontSize(9).FontColor("#94a3b8");
                            x.Span("Zimmet Takip Sistemi").FontSize(9).FontColor("#94a3b8");
                        });
                });
            });

            var pdfBytes = pdf.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"zimmet-belgesi-{belgeNo}.pdf");
        }

    }
}
