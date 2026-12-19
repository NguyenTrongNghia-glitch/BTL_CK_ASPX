using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace PerfumeShop.Helpers
{
    /// <summary>Doanh thu của một ngày hoặc một tháng.</summary>
    public sealed class RevenueRow
    {
        public DateTime Start { get; set; }
        public string Label { get; set; }
        public int Orders { get; set; }
        public int Items { get; set; }
        public decimal Revenue { get; set; }      // doanh thu ĐÃ THANH TOÁN (chỉ đơn "Hoàn thành", theo ngày xác nhận thanh toán)
        public decimal AllRevenue { get; set; }   // TỔNG doanh thu = đã thanh toán + đơn chưa hoàn thành (theo ngày đặt)
    }

    public sealed class RevenueReport
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public bool ByMonth { get; set; }
        public List<RevenueRow> Rows { get; set; }          // đủ mọi ngày/tháng trong khoảng (kể cả kỳ không có đơn)
        public decimal TotalRevenue { get; set; }           // đã thanh toán
        public decimal AllRevenue { get; set; }             // tổng (gồm chưa thanh toán)
        public int TotalOrders { get; set; }
        public int TotalItems { get; set; }
        public decimal AvgOrder { get; set; }
        public int PendingOrders { get; set; }               // chưa hoàn thành (chờ xác nhận / đang giao / đã giao): có trong Tổng, chưa có trong Đã thanh toán
        public decimal PendingAmount { get; set; }
        public int CancelRequestOrders { get; set; }         // yêu cầu hủy: không tính
        public int CancelledOrders { get; set; }             // đã hủy: không tính

        public string GroupText { get { return ByMonth ? "Theo tháng" : "Theo ngày"; } }
        public string PeriodText { get { return From.ToString("dd/MM/yyyy") + " - " + To.ToString("dd/MM/yyyy"); } }

        /// <summary>Chỉ các kỳ có đơn hàng (dùng cho bảng trên màn hình và file xuất).</summary>
        public List<RevenueRow> RowsWithOrders { get { return Rows.Where(r => r.Orders > 0 || r.AllRevenue > 0).ToList(); } }
    }

    /// <summary>Hai con số cộng dồn toàn thời gian, dùng cho các thẻ trên Dashboard.</summary>
    public sealed class RevenueTotals
    {
        public decimal AllRevenue { get; set; }
        public decimal PaidRevenue { get; set; }
    }

    /// <summary>
    /// Báo cáo doanh thu theo ngày / tháng trong một khoảng thời gian + xuất PDF / Excel.
    /// QUY ƯỚC (Dashboard và trang Doanh thu đều dùng chung class này):
    ///   - Doanh thu đã thanh toán = chỉ đơn "Hoàn thành", tính theo ngày admin xác nhận thanh toán (Orders.PaidAt)
    ///   - Tổng doanh thu        = đã thanh toán + đơn chưa hoàn thành ("Chờ xác nhận", "Đang giao", "Đã giao thành công"),
    ///                             phần chưa hoàn thành tính theo ngày đặt hàng (OrderDate)
    ///   - Đơn "Yêu cầu hủy" và "Đã hủy" không tính vào cả hai.
    /// </summary>
    public static class RevenueHelper
    {
        // Lấy từ ShopHelper (nơi định nghĩa chữ trạng thái duy nhất)
        public const string ST_COMPLETED = ShopHelper.ST_COMPLETED;
        public const string ST_PENDING = ShopHelper.ST_PENDING;
        public const string ST_SHIPPING = ShopHelper.ST_SHIPPING;
        public const string ST_DELIVERED = ShopHelper.ST_DELIVERED;
        public const string ST_CANCEL_REQ = ShopHelper.ST_CANCEL_REQ;
        public const string ST_CANCELLED = ShopHelper.ST_CANCELLED;

        public const int MaxDaysByDay = 366;
        public const int MaxYears = 5;

        /// <summary>Đơn đã thanh toán (tính vào "Doanh thu đã thanh toán").</summary>
        public static bool IsPaid(string status)
        {
            return status == ST_COMPLETED;
        }

        /// <summary>Đơn được tính vào "Tổng doanh thu" (chưa thanh toán + đã thanh toán).</summary>
        public static bool IsCounted(string status)
        {
            return status == ST_COMPLETED || status == ST_PENDING || status == ST_SHIPPING || status == ST_DELIVERED;
        }

        /// <summary>Tổng doanh thu và doanh thu đã thanh toán của toàn bộ đơn (cho thẻ Dashboard).</summary>
        public static RevenueTotals GetTotals()
        {
            using (var db = new PerfumeShopDBEntities())
            {
                var t = new RevenueTotals();
                t.PaidRevenue = db.Orders
                    .Where(o => o.Status == ST_COMPLETED)
                    .Sum(o => (decimal?)o.TotalAmount) ?? 0;
                t.AllRevenue = db.Orders
                    .Where(o => o.Status == ST_COMPLETED || o.Status == ST_PENDING || o.Status == ST_SHIPPING || o.Status == ST_DELIVERED)
                    .Sum(o => (decimal?)o.TotalAmount) ?? 0;
                return t;
            }
        }

        /// <summary>Trả về null nếu hợp lệ, ngược lại trả về nội dung lỗi.</summary>
        public static string Validate(DateTime from, DateTime to, bool byMonth)
        {
            if (to.Date < from.Date) return "Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.";

            double days = (to.Date - from.Date).TotalDays + 1;
            if (days > 366 * MaxYears) return "Khoảng thời gian tối đa là " + MaxYears + " năm.";
            if (!byMonth && days > MaxDaysByDay)
                return "Xem theo ngày chỉ được tối đa " + MaxDaysByDay + " ngày. Hãy chọn \"Theo tháng\" hoặc rút ngắn khoảng thời gian.";
            return null;
        }

        public static RevenueReport Build(DateTime from, DateTime to, bool byMonth)
        {
            from = from.Date;
            to = to.Date;
            DateTime end = to.AddDays(1);

            var rep = new RevenueReport { From = from, To = to, ByMonth = byMonth, Rows = new List<RevenueRow>() };

            Func<DateTime, DateTime> key = byMonth
                ? (Func<DateTime, DateTime>)(d => new DateTime(d.Year, d.Month, 1))
                : (d => d.Date);

            // Tạo sẵn mọi kỳ (kể cả kỳ không có đơn) để biểu đồ liền mạch
            DateTime cur = key(from), last = key(to);
            while (cur <= last)
            {
                rep.Rows.Add(new RevenueRow { Start = cur, Label = byMonth ? cur.ToString("MM/yyyy") : cur.ToString("dd/MM/yyyy") });
                cur = byMonth ? cur.AddMonths(1) : cur.AddDays(1);
            }
            var map = rep.Rows.ToDictionary(r => r.Start);

            using (var db = new PerfumeShopDBEntities())
            {
                // Lấy đơn đặt trong khoảng (cho phần chưa hoàn thành, đơn hủy) hoặc thanh toán trong khoảng (cho phần đã thanh toán)
                var orders = db.Orders
                    .Where(o => (o.OrderDate >= from && o.OrderDate < end)
                             || (o.PaidAt != null && o.PaidAt >= from && o.PaidAt < end))
                    .Select(o => new { o.OrderId, o.OrderDate, o.PaidAt, o.TotalAmount, o.Status })
                    .ToList();

                var orderKey = new Dictionary<int, DateTime>();   // đơn đã thanh toán -> kỳ ghi nhận doanh thu
                foreach (var o in orders)
                {
                    string st = (o.Status ?? "").Trim();
                    bool orderedInRange = o.OrderDate >= from && o.OrderDate < end;

                    if (IsPaid(st))
                    {
                        // Ghi nhận theo ngày xác nhận thanh toán (đơn cũ chưa có PaidAt thì lấy ngày đặt)
                        DateTime paidDate = o.PaidAt ?? o.OrderDate;
                        if (paidDate >= from && paidDate < end)
                        {
                            DateTime k = key(paidDate);
                            var row = map[k];
                            row.Orders++;
                            row.Revenue += o.TotalAmount;
                            row.AllRevenue += o.TotalAmount;
                            orderKey[o.OrderId] = k;
                        }
                    }
                    else if (IsCounted(st))
                    {
                        // Chưa hoàn thành: tính vào Tổng doanh thu theo ngày đặt
                        if (orderedInRange)
                        {
                            map[key(o.OrderDate)].AllRevenue += o.TotalAmount;
                            rep.PendingOrders++;
                            rep.PendingAmount += o.TotalAmount;
                        }
                    }
                    else if (orderedInRange && st == ST_CANCEL_REQ)
                    {
                        rep.CancelRequestOrders++;
                    }
                    else if (orderedInRange && st == ST_CANCELLED)
                    {
                        rep.CancelledOrders++;
                    }
                }

                // Số sản phẩm bán ra của các đơn đã thanh toán trong khoảng
                var paidIds = orderKey.Keys.ToList();
                var items = db.OrderDetails
                    .Where(d => paidIds.Contains(d.OrderId))
                    .Select(d => new { d.OrderId, d.Quantity })
                    .ToList();

                foreach (var it in items)
                {
                    DateTime k;
                    if (orderKey.TryGetValue(it.OrderId, out k)) map[k].Items += it.Quantity;
                }
            }

            rep.TotalRevenue = rep.Rows.Sum(r => r.Revenue);
            rep.AllRevenue = rep.Rows.Sum(r => r.AllRevenue);
            rep.TotalOrders = rep.Rows.Sum(r => r.Orders);
            rep.TotalItems = rep.Rows.Sum(r => r.Items);
            rep.AvgOrder = rep.TotalOrders > 0 ? rep.TotalRevenue / rep.TotalOrders : 0;
            return rep;
        }

        public static string FileName(RevenueReport r, string ext)
        {
            return "BaoCaoDoanhThu_" + r.From.ToString("yyyyMMdd") + "_" + r.To.ToString("yyyyMMdd") + "." + ext;
        }

        // =====================================================================
        //  PDF
        // =====================================================================

        public static byte[] BuildPdf(RevenueReport r)
        {
            const double PageH = 842, M = 40, CW = 515;

            var doc = new PdfDocument();
            doc.Info.Title = "Báo cáo doanh thu " + r.PeriodText;
            doc.Info.Author = InvoiceHelper.ShopName;

            var opt = new XPdfFontOptions(PdfFontEncoding.Unicode, PdfFontEmbedding.Always);
            var fBrand = new XFont("Arial", 16, XFontStyle.Bold, opt);
            var fTitle = new XFont("Arial", 18, XFontStyle.Bold, opt);
            var fHead = new XFont("Arial", 9.5, XFontStyle.Bold, opt);
            var fBold = new XFont("Arial", 10, XFontStyle.Bold, opt);
            var fText = new XFont("Arial", 10, XFontStyle.Regular, opt);
            var fSmall = new XFont("Arial", 9, XFontStyle.Regular, opt);
            var fBig = new XFont("Arial", 13, XFontStyle.Bold, opt);

            var ink = new XSolidBrush(XColor.FromArgb(31, 36, 48));
            var gold = new XSolidBrush(XColor.FromArgb(169, 131, 74));
            var gray = new XSolidBrush(XColor.FromArgb(107, 107, 107));
            var white = new XSolidBrush(XColor.FromArgb(255, 255, 255));
            var soft = new XSolidBrush(XColor.FromArgb(246, 241, 234));
            var linePen = new XPen(XColor.FromArgb(207, 200, 187), 0.75);
            var inkPen = new XPen(XColor.FromArgb(31, 36, 48), 1.2);

            // Cột bảng: Kỳ, Đơn đã TT, SP bán ra, Tổng doanh thu, Đã thanh toán (tổng 515)
            double[] cw = { 105, 75, 85, 125, 125 };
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
                string[] heads = { r.ByMonth ? "Tháng" : "Ngày", "Đơn đã TT", "SP bán ra", "Tổng doanh thu", "Đã thanh toán" };
                XStringFormat[] fm = { XStringFormats.TopLeft, XStringFormats.TopRight, XStringFormats.TopRight, XStringFormats.TopRight, XStringFormats.TopRight };
                for (int i = 0; i < heads.Length; i++)
                    g.DrawString(heads[i], fHead, white, new XRect(cx[i] + 6, y + 5, cw[i] - 12, 14), fm[i]);
                y += 22;
            };

            newPage();

            // ----- Đầu báo cáo -----
            g.DrawString(InvoiceHelper.ShopName, fBrand, gold, new XPoint(M, y), XStringFormats.TopLeft);
            g.DrawString(InvoiceHelper.ShopAddress, fSmall, gray, new XPoint(M, y + 24), XStringFormats.TopLeft);
            g.DrawString("BÁO CÁO DOANH THU", fTitle, ink, new XRect(M, y, CW, 24), XStringFormats.TopRight);
            g.DrawString("Kỳ báo cáo: " + r.PeriodText + "  (" + r.GroupText.ToLowerInvariant() + ")", fText, ink, new XRect(M, y + 26, CW, 14), XStringFormats.TopRight);
            g.DrawString("Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fSmall, gray, new XRect(M, y + 41, CW, 14), XStringFormats.TopRight);
            y += 62;
            g.DrawLine(inkPen, M, y, M + CW, y);
            y += 14;

            // ----- Tóm tắt (2 x 2) -----
            Action<double, double, string, string> box = (bx, by, label, value) =>
            {
                g.DrawRectangle(soft, new XRect(bx, by, CW / 2 - 6, 40));
                g.DrawString(label, fSmall, gray, new XPoint(bx + 10, by + 7), XStringFormats.TopLeft);
                g.DrawString(value, fBig, ink, new XPoint(bx + 10, by + 20), XStringFormats.TopLeft);
            };
            box(M, y, "Tổng doanh thu (gồm chưa thanh toán)", ShopHelper.Money(r.AllRevenue));
            box(M + CW / 2 + 6, y, "Doanh thu đã thanh toán", ShopHelper.Money(r.TotalRevenue));
            box(M, y + 48, "Số đơn đã thanh toán", r.TotalOrders.ToString("N0", ShopHelper.Vi));
            box(M + CW / 2 + 6, y + 48, "Giá trị trung bình mỗi đơn đã thanh toán", ShopHelper.Money(r.AvgOrder));
            y += 100;

            g.DrawString("Đã thanh toán = đơn Hoàn thành, theo ngày xác nhận thanh toán. Tổng = đã thanh toán + đơn chưa hoàn thành (theo ngày đặt).", fSmall, gray, new XPoint(M, y), XStringFormats.TopLeft);
            y += 22;

            // ----- Bảng chi tiết -----
            var rows = r.RowsWithOrders;
            if (rows.Count == 0)
            {
                g.DrawString("Không có đơn hàng nào được tính doanh thu trong khoảng thời gian này.", fText, ink, new XPoint(M, y), XStringFormats.TopLeft);
            }
            else
            {
                tableHeader();
                foreach (var row in rows)
                {
                    if (y + 22 > PageH - 90)
                    {
                        newPage();
                        tableHeader();
                    }

                    g.DrawString(row.Label, fText, ink, new XRect(cx[0] + 6, y + 5, cw[0] - 12, 14), XStringFormats.TopLeft);
                    g.DrawString(row.Orders.ToString("N0", ShopHelper.Vi), fText, ink, new XRect(cx[1] + 6, y + 5, cw[1] - 12, 14), XStringFormats.TopRight);
                    g.DrawString(row.Items.ToString("N0", ShopHelper.Vi), fText, ink, new XRect(cx[2] + 6, y + 5, cw[2] - 12, 14), XStringFormats.TopRight);
                    g.DrawString(ShopHelper.Money(row.AllRevenue), fText, ink, new XRect(cx[3] + 6, y + 5, cw[3] - 12, 14), XStringFormats.TopRight);
                    g.DrawString(ShopHelper.Money(row.Revenue), fBold, ink, new XRect(cx[4] + 6, y + 5, cw[4] - 12, 14), XStringFormats.TopRight);
                    y += 22;
                    g.DrawLine(linePen, M, y, M + CW, y);
                }

                // Dòng tổng
                if (y + 30 > PageH - M) newPage();
                g.DrawRectangle(soft, new XRect(M, y, CW, 24));
                g.DrawString("TỔNG CỘNG", fBold, ink, new XRect(cx[0] + 6, y + 6, cw[0] - 12, 14), XStringFormats.TopLeft);
                g.DrawString(r.TotalOrders.ToString("N0", ShopHelper.Vi), fBold, ink, new XRect(cx[1] + 6, y + 6, cw[1] - 12, 14), XStringFormats.TopRight);
                g.DrawString(r.TotalItems.ToString("N0", ShopHelper.Vi), fBold, ink, new XRect(cx[2] + 6, y + 6, cw[2] - 12, 14), XStringFormats.TopRight);
                g.DrawString(ShopHelper.Money(r.AllRevenue), fBold, ink, new XRect(cx[3] + 6, y + 6, cw[3] - 12, 14), XStringFormats.TopRight);
                g.DrawString(ShopHelper.Money(r.TotalRevenue), fBold, gold, new XRect(cx[4] + 6, y + 6, cw[4] - 12, 14), XStringFormats.TopRight);
                y += 24;
            }

            g.Dispose();

            using (var ms = new MemoryStream())
            {
                doc.Save(ms, false);
                return ms.ToArray();
            }
        }

        // =====================================================================
        //  EXCEL (.xlsx)
        // =====================================================================

        public static byte[] BuildExcel(RevenueReport r)
        {
            var ink = Color.FromArgb(31, 36, 48);
            var gold = Color.FromArgb(169, 131, 74);
            const string moneyFmt = "#,##0 \"₫\"";

            using (var pck = new ExcelPackage())
            {
                var ws = pck.Workbook.Worksheets.Add("Doanh thu");
                ws.Cells.Style.Font.Name = "Arial";
                ws.Cells.Style.Font.Size = 10;

                double[] widths = { 18, 14, 16, 24, 24 };
                for (int i = 0; i < widths.Length; i++) ws.Column(i + 1).Width = widths[i];

                int row = 1;

                ws.Cells[row, 1].Value = InvoiceHelper.ShopName;
                ws.Cells[row, 1].Style.Font.Size = 16;
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(gold);
                row++;
                ws.Cells[row++, 1].Value = InvoiceHelper.ShopAddress;
                row++;

                ws.Cells[row, 1, row, 5].Merge = true;
                ws.Cells[row, 1].Value = "BÁO CÁO DOANH THU";
                ws.Cells[row, 1].Style.Font.Size = 16;
                ws.Cells[row, 1].Style.Font.Bold = true;
                ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row++;

                ws.Cells[row, 1, row, 5].Merge = true;
                ws.Cells[row, 1].Value = "Kỳ báo cáo: " + r.PeriodText + "  (" + r.GroupText.ToLowerInvariant() + ")";
                ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row++;

                ws.Cells[row, 1, row, 5].Merge = true;
                ws.Cells[row, 1].Value = "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "  |  Đã thanh toán = đơn Hoàn thành (theo ngày xác nhận thanh toán); Tổng = đã thanh toán + đơn chưa hoàn thành (theo ngày đặt)";
                ws.Cells[row, 1].Style.Font.Italic = true;
                ws.Cells[row, 1].Style.Font.Color.SetColor(Color.Gray);
                ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row += 2;

                // ----- Tóm tắt -----
                Action<string, object, string> sum = (label, value, fmt) =>
                {
                    ws.Cells[row, 1, row, 2].Merge = true;
                    ws.Cells[row, 1].Value = label;
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 3, row, 4].Merge = true;
                    ws.Cells[row, 3].Value = value;
                    if (fmt != null) ws.Cells[row, 3].Style.Numberformat.Format = fmt;
                    ws.Cells[row, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    row++;
                };
                sum("Tổng doanh thu (gồm chưa thanh toán)", (double)r.AllRevenue, moneyFmt);
                sum("Doanh thu đã thanh toán", (double)r.TotalRevenue, moneyFmt);
                sum("Số đơn đã thanh toán", r.TotalOrders, "#,##0");
                sum("Sản phẩm bán ra (đơn đã thanh toán)", r.TotalItems, "#,##0");
                sum("Giá trị trung bình mỗi đơn đã thanh toán", (double)r.AvgOrder, moneyFmt);
                row++;

                // ----- Bảng chi tiết -----
                string[] heads = { r.ByMonth ? "Tháng" : "Ngày", "Đơn đã thanh toán", "SP bán ra", "Tổng doanh thu", "Doanh thu đã thanh toán" };
                int headRow = row;
                for (int i = 0; i < heads.Length; i++) ws.Cells[row, i + 1].Value = heads[i];
                var hr = ws.Cells[row, 1, row, 5];
                hr.Style.Font.Bold = true;
                hr.Style.Font.Color.SetColor(Color.White);
                hr.Style.Fill.PatternType = ExcelFillStyle.Solid;
                hr.Style.Fill.BackgroundColor.SetColor(ink);
                hr.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                row++;

                foreach (var d in r.RowsWithOrders)
                {
                    ws.Cells[row, 1].Value = d.Label;
                    ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[row, 2].Value = d.Orders;
                    ws.Cells[row, 2].Style.Numberformat.Format = "#,##0";
                    ws.Cells[row, 3].Value = d.Items;
                    ws.Cells[row, 3].Style.Numberformat.Format = "#,##0";
                    ws.Cells[row, 4].Value = (double)d.AllRevenue;
                    ws.Cells[row, 4].Style.Numberformat.Format = moneyFmt;
                    ws.Cells[row, 5].Value = (double)d.Revenue;
                    ws.Cells[row, 5].Style.Numberformat.Format = moneyFmt;
                    row++;
                }

                // Dòng tổng
                ws.Cells[row, 1].Value = "TỔNG CỘNG";
                ws.Cells[row, 2].Value = r.TotalOrders;
                ws.Cells[row, 2].Style.Numberformat.Format = "#,##0";
                ws.Cells[row, 3].Value = r.TotalItems;
                ws.Cells[row, 3].Style.Numberformat.Format = "#,##0";
                ws.Cells[row, 4].Value = (double)r.AllRevenue;
                ws.Cells[row, 4].Style.Numberformat.Format = moneyFmt;
                ws.Cells[row, 5].Value = (double)r.TotalRevenue;
                ws.Cells[row, 5].Style.Numberformat.Format = moneyFmt;
                var tr = ws.Cells[row, 1, row, 5];
                tr.Style.Font.Bold = true;
                tr.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tr.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(246, 241, 234));
                ws.Cells[row, 5].Style.Font.Color.SetColor(gold);

                var table = ws.Cells[headRow, 1, row, 5];
                table.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                table.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                table.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                table.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                // Giữ tiêu đề bảng khi cuộn, in A4 vừa chiều ngang
                ws.View.FreezePanes(headRow + 1, 1);
                ws.PrinterSettings.PaperSize = ePaperSize.A4;
                ws.PrinterSettings.FitToPage = true;
                ws.PrinterSettings.FitToWidth = 1;
                ws.PrinterSettings.FitToHeight = 0;
                ws.PrinterSettings.RepeatRows = ws.Cells[headRow + ":" + headRow];

                return pck.GetAsByteArray();
            }
        }
    }
}
