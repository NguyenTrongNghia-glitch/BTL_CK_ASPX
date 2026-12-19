using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace PerfumeShop.Helpers
{
    public sealed class InvoiceLine
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public int VolumeMl { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get { return UnitPrice * Quantity; } }
    }

    public sealed class InvoiceData
    {
        public int OrderId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string ReceiverName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public string PaymentText { get; set; }
        public string Status { get; set; }
        public decimal Total { get; set; }
        public List<InvoiceLine> Lines { get; set; }
    }

    /// <summary>
    /// Tạo hóa đơn PDF (thư viện PDFsharp) và Excel (thư viện EPPlus 4.5.3.3) từ một đơn hàng.
    /// </summary>
    public static class InvoiceHelper
    {
        // ===== Thông tin cửa hàng in trên hóa đơn (đổi theo cửa hàng thật) =====
        public const string ShopName = "PERFUMESHOP";
        public const string ShopAddress = "123 Đường Mẫu, Phường 1, Quận 1, TP. Hồ Chí Minh";
        public const string ShopPhone = "0900 000 000";
        public const string ShopEmail = "support@perfumeshop.local";

        // Đơn chưa bị hủy (Chờ xác nhận, Đang giao, Đã giao thành công, Hoàn thành) mới có hóa đơn; Yêu cầu hủy và Đã hủy thì không
        public static bool CanInvoice(string status)
        {
            status = (status ?? "").Trim();
            return status == ShopHelper.ST_PENDING || status == ShopHelper.ST_SHIPPING
                || status == ShopHelper.ST_DELIVERED || status == ShopHelper.ST_COMPLETED;
        }

        public static string FileName(InvoiceData d, string ext)
        {
            return "HoaDon_" + d.InvoiceNo + "." + ext;
        }

        /// <summary>Đọc đơn hàng của đúng người dùng này; trả về null nếu không có hoặc không phải đơn của họ.</summary>
        public static InvoiceData Load(int orderId, int userId)
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var o = db.Orders.Where(x => x.OrderId == orderId && x.UserId == userId).FirstOrDefault();
                if (o == null) return null;

                var rows = db.OrderDetails
                    .Where(x => x.OrderId == orderId)
                    .OrderBy(x => x.OrderDetailId)
                    .Select(x => new
                    {
                        x.Quantity,
                        x.UnitPrice,
                        x.ProductVariant.VolumeMl,
                        Name = x.ProductVariant.Product.Name,
                        Brand = x.ProductVariant.Product.Brand.BrandName
                    })
                    .ToList();

                var d = new InvoiceData
                {
                    OrderId = o.OrderId,
                    InvoiceNo = "HD" + o.OrderId.ToString("D6"),
                    OrderDate = o.OrderDate,
                    ReceiverName = o.ReceiverName,
                    Phone = o.Phone,
                    Address = o.Address,
                    Note = o.Note,
                    PaymentText = ShopHelper.PaymentText(o.PaymentMethod),
                    Status = (o.Status ?? "").Trim(),
                    Total = o.TotalAmount,
                    Lines = new List<InvoiceLine>()
                };

                int i = 1;
                foreach (var r in rows)
                {
                    d.Lines.Add(new InvoiceLine
                    {
                        Index = i++,
                        Name = r.Name,
                        Brand = r.Brand,
                        VolumeMl = r.VolumeMl,
                        Quantity = r.Quantity,
                        UnitPrice = r.UnitPrice
                    });
                }
                return d;
            }
        }

        // =====================================================================
        //  PDF
        // =====================================================================

        public static byte[] BuildPdf(InvoiceData d)
        {
            const double PageH = 842, M = 40, CW = 515;

            var doc = new PdfDocument();
            doc.Info.Title = "Hóa đơn " + d.InvoiceNo;
            doc.Info.Author = ShopName;

            // Unicode + nhúng font để hiển thị đúng tiếng Việt
            var opt = new XPdfFontOptions(PdfFontEncoding.Unicode, PdfFontEmbedding.Always);
            var fBrand = new XFont("Arial", 18, XFontStyle.Bold, opt);
            var fTitle = new XFont("Arial", 20, XFontStyle.Bold, opt);
            var fHead = new XFont("Arial", 9.5, XFontStyle.Bold, opt);
            var fBold = new XFont("Arial", 10, XFontStyle.Bold, opt);
            var fText = new XFont("Arial", 10, XFontStyle.Regular, opt);
            var fSmall = new XFont("Arial", 9, XFontStyle.Regular, opt);
            var fTotal = new XFont("Arial", 13, XFontStyle.Bold, opt);

            var ink = new XSolidBrush(XColor.FromArgb(31, 36, 48));
            var gold = new XSolidBrush(XColor.FromArgb(169, 131, 74));
            var gray = new XSolidBrush(XColor.FromArgb(107, 107, 107));
            var white = new XSolidBrush(XColor.FromArgb(255, 255, 255));
            var linePen = new XPen(XColor.FromArgb(207, 200, 187), 0.75);
            var inkPen = new XPen(XColor.FromArgb(31, 36, 48), 1.2);

            // Độ rộng các cột: STT, Sản phẩm, Thương hiệu, Dung tích, SL, Đơn giá, Thành tiền (tổng 515)
            double[] cw = { 26, 150, 80, 46, 30, 88, 95 };
            double[] cx = new double[cw.Length];
            double acc = M;
            for (int i = 0; i < cw.Length; i++) { cx[i] = acc; acc += cw[i]; }

            PdfPage page = null;
            XGraphics g = null;
            double y = 0;

            Action newPage = () =>
            {
                if (g != null) g.Dispose();
                page = doc.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                g = XGraphics.FromPdfPage(page);
                y = M;
            };

            Action tableHeader = () =>
            {
                g.DrawRectangle(ink, new XRect(M, y, CW, 22));
                string[] heads = { "STT", "Sản phẩm", "Thương hiệu", "Dung tích", "SL", "Đơn giá", "Thành tiền" };
                XStringFormat[] fm =
                {
                    XStringFormats.TopCenter, XStringFormats.TopLeft, XStringFormats.TopLeft, XStringFormats.TopCenter,
                    XStringFormats.TopCenter, XStringFormats.TopRight, XStringFormats.TopRight
                };
                for (int i = 0; i < heads.Length; i++)
                {
                    g.DrawString(heads[i], fHead, white, new XRect(cx[i] + 4, y + 5, cw[i] - 8, 14), fm[i]);
                }
                y += 22;
            };

            Action<string, string> info = (label, value) =>
            {
                var vl = Wrap(g, value, fText, CW - 95);
                g.DrawString(label, fBold, ink, new XPoint(M, y), XStringFormats.TopLeft);
                for (int i = 0; i < vl.Count; i++)
                {
                    g.DrawString(vl[i], fText, ink, new XPoint(M + 95, y + i * 13), XStringFormats.TopLeft);
                }
                y += Math.Max(1, vl.Count) * 13 + 4;
            };

            newPage();

            // ----- Đầu hóa đơn -----
            g.DrawString(ShopName, fBrand, gold, new XPoint(M, y), XStringFormats.TopLeft);
            g.DrawString(ShopAddress, fSmall, gray, new XPoint(M, y + 26), XStringFormats.TopLeft);
            g.DrawString("Hotline: " + ShopPhone + "  |  Email: " + ShopEmail, fSmall, gray, new XPoint(M, y + 39), XStringFormats.TopLeft);

            g.DrawString("HÓA ĐƠN", fTitle, ink, new XRect(M, y, CW, 26), XStringFormats.TopRight);
            g.DrawString("Số: " + d.InvoiceNo, fText, ink, new XRect(M, y + 28, CW, 14), XStringFormats.TopRight);
            g.DrawString("Ngày: " + d.OrderDate.ToString("dd/MM/yyyy HH:mm"), fText, ink, new XRect(M, y + 42, CW, 14), XStringFormats.TopRight);

            y += 66;
            g.DrawLine(inkPen, M, y, M + CW, y);
            y += 14;

            // ----- Thông tin khách hàng -----
            info("Người nhận:", d.ReceiverName);
            info("Điện thoại:", d.Phone);
            info("Địa chỉ:", d.Address);
            if (!string.IsNullOrWhiteSpace(d.Note)) info("Ghi chú:", d.Note);
            info("Thanh toán:", d.PaymentText);
            y += 10;

            // ----- Bảng sản phẩm -----
            tableHeader();
            foreach (var l in d.Lines)
            {
                var nameLines = Wrap(g, l.Name, fText, cw[1] - 8);
                var brandLines = Wrap(g, l.Brand, fText, cw[2] - 8);
                int n = Math.Max(nameLines.Count, brandLines.Count);
                double rh = Math.Max(22, n * 13 + 9);

                if (y + rh > PageH - 60)
                {
                    newPage();
                    tableHeader();
                }

                g.DrawString(l.Index.ToString(), fText, ink, new XRect(cx[0], y + 5, cw[0], 14), XStringFormats.TopCenter);
                for (int i = 0; i < nameLines.Count; i++)
                    g.DrawString(nameLines[i], fText, ink, new XPoint(cx[1] + 4, y + 5 + i * 13), XStringFormats.TopLeft);
                for (int i = 0; i < brandLines.Count; i++)
                    g.DrawString(brandLines[i], fText, gray, new XPoint(cx[2] + 4, y + 5 + i * 13), XStringFormats.TopLeft);
                g.DrawString(l.VolumeMl + "ml", fText, ink, new XRect(cx[3], y + 5, cw[3], 14), XStringFormats.TopCenter);
                g.DrawString(l.Quantity.ToString(), fText, ink, new XRect(cx[4], y + 5, cw[4], 14), XStringFormats.TopCenter);
                g.DrawString(ShopHelper.Money(l.UnitPrice), fText, ink, new XRect(cx[5] + 4, y + 5, cw[5] - 8, 14), XStringFormats.TopRight);
                g.DrawString(ShopHelper.Money(l.LineTotal), fBold, ink, new XRect(cx[6] + 4, y + 5, cw[6] - 8, 14), XStringFormats.TopRight);

                y += rh;
                g.DrawLine(linePen, M, y, M + CW, y);
            }

            // ----- Tổng cộng + lời cảm ơn -----
            if (y + 90 > PageH - M) newPage();
            y += 12;
            g.DrawString("TỔNG CỘNG", fTotal, ink, new XRect(M, y, CW - 140, 20), XStringFormats.TopRight);
            g.DrawString(ShopHelper.Money(d.Total), fTotal, gold, new XRect(M + CW - 140, y, 140 - 4, 20), XStringFormats.TopRight);
            y += 44;

            g.DrawString("Cảm ơn quý khách đã mua hàng tại " + ShopName + "!", fText, ink, new XRect(M, y, CW, 14), XStringFormats.TopCenter);
            g.DrawString("Hóa đơn được tạo tự động từ hệ thống, không cần chữ ký và đóng dấu.", fSmall, gray, new XRect(M, y + 18, CW, 14), XStringFormats.TopCenter);

            g.Dispose();

            using (var ms = new MemoryStream())
            {
                doc.Save(ms, false);
                return ms.ToArray();
            }
        }

        /// <summary>Ngắt dòng theo độ rộng thật của chữ trong PDF.</summary>
        private static List<string> Wrap(XGraphics g, string text, XFont font, double maxWidth)
        {
            var lines = new List<string>();
            if (string.IsNullOrEmpty(text)) { lines.Add(""); return lines; }

            foreach (var para in text.Replace("\r", "").Split('\n'))
            {
                string cur = "";
                foreach (var word in para.Split(' '))
                {
                    string test = cur == "" ? word : cur + " " + word;
                    if (cur == "" || g.MeasureString(test, font).Width <= maxWidth) cur = test;
                    else { lines.Add(cur); cur = word; }
                }
                lines.Add(cur);
            }
            return lines;
        }

        // =====================================================================
        //  EXCEL (.xlsx)
        // =====================================================================

        public static byte[] BuildExcel(InvoiceData d)
        {
            var ink = Color.FromArgb(31, 36, 48);
            var gold = Color.FromArgb(169, 131, 74);
            const string moneyFmt = "#,##0 \"₫\"";

            using (var pck = new ExcelPackage())
            {
                var ws = pck.Workbook.Worksheets.Add("Hóa đơn");
                ws.Cells.Style.Font.Name = "Arial";
                ws.Cells.Style.Font.Size = 10;

                double[] widths = { 6, 36, 24, 12, 8, 16, 18 };
                for (int i = 0; i < widths.Length; i++) ws.Column(i + 1).Width = widths[i];

                int r = 1;

                ws.Cells[r, 1].Value = ShopName;
                ws.Cells[r, 1].Style.Font.Size = 16;
                ws.Cells[r, 1].Style.Font.Bold = true;
                ws.Cells[r, 1].Style.Font.Color.SetColor(gold);
                r++;
                ws.Cells[r++, 1].Value = ShopAddress;
                ws.Cells[r++, 1].Value = "Hotline: " + ShopPhone + "  |  Email: " + ShopEmail;
                r++;

                ws.Cells[r, 1, r, 7].Merge = true;
                ws.Cells[r, 1].Value = "HÓA ĐƠN BÁN HÀNG";
                ws.Cells[r, 1].Style.Font.Size = 16;
                ws.Cells[r, 1].Style.Font.Bold = true;
                ws.Cells[r, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                r++;

                ws.Cells[r, 1, r, 7].Merge = true;
                ws.Cells[r, 1].Value = "Số: " + d.InvoiceNo + "   |   Ngày: " + d.OrderDate.ToString("dd/MM/yyyy HH:mm");
                ws.Cells[r, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                r += 2;

                Action<string, string> info = (label, value) =>
                {
                    ws.Cells[r, 1, r, 2].Merge = true;
                    ws.Cells[r, 1].Value = label;
                    ws.Cells[r, 1].Style.Font.Bold = true;
                    ws.Cells[r, 3, r, 7].Merge = true;
                    ws.Cells[r, 3].Value = value ?? "";
                    ws.Cells[r, 3].Style.WrapText = true;
                    r++;
                };

                info("Người nhận:", d.ReceiverName);
                info("Điện thoại:", d.Phone);
                info("Địa chỉ:", d.Address);
                if (!string.IsNullOrWhiteSpace(d.Note)) info("Ghi chú:", d.Note);
                info("Thanh toán:", d.PaymentText);
                r++;

                // ----- Bảng sản phẩm -----
                string[] heads = { "STT", "Sản phẩm", "Thương hiệu", "Dung tích", "SL", "Đơn giá", "Thành tiền" };
                int headRow = r;
                for (int i = 0; i < heads.Length; i++) ws.Cells[r, i + 1].Value = heads[i];
                var hr = ws.Cells[r, 1, r, 7];
                hr.Style.Font.Bold = true;
                hr.Style.Font.Color.SetColor(Color.White);
                hr.Style.Fill.PatternType = ExcelFillStyle.Solid;
                hr.Style.Fill.BackgroundColor.SetColor(ink);
                hr.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                hr.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                r++;

                int firstData = r;
                foreach (var l in d.Lines)
                {
                    ws.Cells[r, 1].Value = l.Index;
                    ws.Cells[r, 2].Value = l.Name;
                    ws.Cells[r, 3].Value = l.Brand;
                    ws.Cells[r, 4].Value = l.VolumeMl;
                    ws.Cells[r, 4].Style.Numberformat.Format = "0\"ml\"";
                    ws.Cells[r, 5].Value = l.Quantity;
                    ws.Cells[r, 6].Value = (double)l.UnitPrice;
                    ws.Cells[r, 6].Style.Numberformat.Format = moneyFmt;
                    ws.Cells[r, 7].Value = (double)l.LineTotal;
                    ws.Cells[r, 7].Style.Numberformat.Format = moneyFmt;

                    ws.Cells[r, 2, r, 3].Style.WrapText = true;
                    ws.Cells[r, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[r, 4, r, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[r, 1, r, 7].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    r++;
                }

                // Kẻ viền toàn bộ bảng (tiêu đề + các dòng)
                var table = ws.Cells[headRow, 1, r - 1, 7];
                table.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                table.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                table.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                table.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                // ----- Tổng cộng -----
                ws.Cells[r, 1, r, 6].Merge = true;
                ws.Cells[r, 1].Value = "TỔNG CỘNG";
                ws.Cells[r, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[r, 7].Value = (double)d.Total;
                ws.Cells[r, 7].Style.Numberformat.Format = moneyFmt;
                var tr = ws.Cells[r, 1, r, 7];
                tr.Style.Font.Bold = true;
                tr.Style.Font.Size = 12;
                ws.Cells[r, 7].Style.Font.Color.SetColor(gold);
                r += 2;

                ws.Cells[r, 1, r, 7].Merge = true;
                ws.Cells[r, 1].Value = "Cảm ơn quý khách đã mua hàng tại " + ShopName + "!";
                ws.Cells[r, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // In ra giấy A4, vừa chiều ngang
                ws.PrinterSettings.PaperSize = ePaperSize.A4;
                ws.PrinterSettings.FitToPage = true;
                ws.PrinterSettings.FitToWidth = 1;
                ws.PrinterSettings.FitToHeight = 0;

                return pck.GetAsByteArray();
            }
        }
    }
}
