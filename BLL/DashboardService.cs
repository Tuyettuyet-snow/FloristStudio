using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public enum StatPeriod { Day, Week, Month }
    public enum Trend { Up, Down, Flat }

    public readonly record struct KpiItem(string Title, string ValueText, string BadgeText, Trend Trend);

   
    public readonly record struct ChartBarPoint(string Label, double Revenue, double Profit);

    public readonly record struct TopProductItem(int Rank, int ProductId, string ProductName, string? ImagePath);

    public sealed record DashboardSnapshot(
        string AvatarImagePath,
        IReadOnlyList<KpiItem> Kpis,
        IReadOnlyList<ChartBarPoint> ChartPoints,
        IReadOnlyList<TopProductItem> TopProducts);

    public sealed class DashboardService
    {
        // ===== CẤU HÌNH =====
        public const int TopCount = 4;
        private static readonly int[] DayStartHours = { 6, 9, 12, 15, 18, 21 };                        // 6-9h, 9-12h, ..., 21-24h
        private static readonly string[] WeekLabels = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };    // Thứ 2 đến Chủ nhật
        private static readonly string[] MonthLabels = { "Tuần 1", "Tuần 2", "Tuần 3", "Tuần 4" };     // ngày 1-7, 8-14, 15-21, 22-hết tháng

        private static readonly CultureInfo Vi = new("vi-VN");
        private static readonly string[] DayLabels = DayStartHours
            .Select((h, i) => $"{h}-{(i + 1 < DayStartHours.Length ? DayStartHours[i + 1] : 24)}h").ToArray();

        private readonly DashboardRepository _repository = new();

        /// <summary>Tính toàn bộ dữ liệu Trang chủ cho một kỳ. now chỉ để kiểm thử, mặc định là giờ hiện tại.</summary>
        public DashboardSnapshot GetDashboardSnapshot(StatPeriod period, DateTime? now = null)
        {
            DateTime today = (now ?? DateTime.Now).Date;
            var (from, to) = RangeOf(period, today, 0);         
            var (prevFrom, _) = RangeOf(period, today, 1);      

            
            var lines = _repository.GetSaleLines(prevFrom, to);
            var customerDates = _repository.GetNewCustomerDates(prevFrom, to);

            var cur = lines.Where(l => l.Time >= from && l.Time < to).ToList();
            Totals a = Sum(cur), b = Sum(lines.Where(l => l.Time >= prevFrom && l.Time < from));
            int newCur = customerDates.Count(d => d >= from && d < to);
            int newPrev = customerDates.Count(d => d >= prevFrom && d < from);

            var kpis = new[]
            {
                Kpi("Doanh thu", Money(a.Revenue), a.Revenue, b.Revenue),
                Kpi("Lợi nhuận", Money(a.Profit), a.Profit, b.Profit),
                Kpi("Đơn hàng", a.Orders.ToString("N0", Vi), a.Orders, b.Orders),
                Kpi("Khách hàng mới", newCur.ToString("N0", Vi), newCur, newPrev),
            };

            return new DashboardSnapshot(GetCurrentUserAvatarPath(), kpis, BuildChart(period, cur), BuildTop(cur));
        }
        // đồng bộ trang chủ - hồ sơ ảnh đại diẹn 
        private static string GetCurrentUserAvatarPath()
        {
            return string.IsNullOrWhiteSpace(UserSession.AvatarRelativePath)
                ? @"Logo\Profile.png"
                : UserSession.AvatarRelativePath;
        }

        // ----- Biểu đồ -----


        private static List<ChartBarPoint> BuildChart(StatPeriod period, List<SaleLine> lines)
        {
            string[] labels = LabelsOf(period);
            var revenue = new double[labels.Length];
            var profit = new double[labels.Length];
            foreach (var l in lines)
            {
                int i = BucketOf(period, l.Time);
                revenue[i] += (double)(l.Qty * l.Price);
                profit[i] += (double)(l.Qty * (l.Price - l.Cost));
            }
            return labels.Select((label, i) => new ChartBarPoint(label, revenue[i], profit[i])).ToList();
        }

        private static string[] LabelsOf(StatPeriod period) => period switch
        {
            StatPeriod.Day => DayLabels,
            StatPeriod.Week => WeekLabels,
            _ => MonthLabels
        };

        
        private static int BucketOf(StatPeriod period, DateTime t) => period switch
        {
            StatPeriod.Day => Math.Max(Array.FindLastIndex(DayStartHours, h => h <= t.Hour), 0),
            StatPeriod.Week => WeekIndex(t),
            _ => Math.Min((t.Day - 1) / 7, MonthLabels.Length - 1)
        };

        // ----- Sản phẩm bán chạy -----
        private static List<TopProductItem> BuildTop(List<SaleLine> lines) =>
            lines.GroupBy(l => l.ProductId)
                 .Select(g => (Id: g.Key, Name: g.First().ProductName, Image: g.Select(x => x.ImagePath).FirstOrDefault(x => x != null), Sold: g.Sum(x => x.Qty)))
                 .OrderByDescending(t => t.Sold).ThenBy(t => t.Name, StringComparer.CurrentCulture)
                 .Take(TopCount)
                 .Select((t, i) => new TopProductItem(i + 1, t.Id, t.Name, t.Image))
                 .ToList();

        // ----- Số liệu tổng -----

        private readonly record struct Totals(decimal Revenue, decimal Profit, int Orders);
        private static Totals Sum(IEnumerable<SaleLine> lines)
        {
            decimal revenue = 0, profit = 0;
            var orders = new HashSet<int>();
            foreach (var l in lines)
            {
                revenue += l.Qty * l.Price;
                profit += l.Qty * (l.Price - l.Cost);
                orders.Add(l.OrderId);
            }
            return new Totals(revenue, profit, orders.Count);
        }

        private static string Money(decimal value) => value.ToString("N0", Vi) + " đ";

        private static KpiItem Kpi(string title, string valueText, decimal current, decimal previous)
        {
            int pct = (int)Math.Round(ChangePercent(current, previous), MidpointRounding.AwayFromZero);
            Trend trend = pct > 0 ? Trend.Up : pct < 0 ? Trend.Down : Trend.Flat;
            return new KpiItem(title, valueText, (pct > 0 ? "+" : "") + pct + "%", trend);
        }
        private static double ChangePercent(decimal current, decimal previous) =>
            previous == 0 ? (current == 0 ? 0 : 100) : (double)((current - previous) / previous * 100m);

        // ----- Khoảng thời gian ---
        private static (DateTime From, DateTime To) RangeOf(StatPeriod period, DateTime today, int back)
        {
            switch (period)
            {
                case StatPeriod.Day:
                    var day = today.AddDays(-back);
                    return (day, day.AddDays(1));
                case StatPeriod.Week:
                    var monday = today.AddDays(-WeekIndex(today) - 7 * back);
                    return (monday, monday.AddDays(7));
                default:
                    var first = new DateTime(today.Year, today.Month, 1).AddMonths(-back);
                    return (first, first.AddMonths(1));
            }
        }

        /// <summary>Thứ 2 = 0 ... Chủ nhật = 6.</summary>
        private static int WeekIndex(DateTime t) => ((int)t.DayOfWeek + 6) % 7;
    }
}