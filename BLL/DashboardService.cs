using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    public enum StatPeriod
    {
        Day,
        Week,
        Month
    }

    public enum Trend
    {
        Up,
        Down,
        Flat
    }

    public readonly record struct KpiItem(
        string Title,
        string ValueText,
        string BadgeText,
        Trend Trend);

    public readonly record struct ChartBarPoint(
        string Label,
        double Revenue,
        double Profit);

    public readonly record struct TopProductItem(
        int Rank,
        int ProductId,
        string ProductName,
        string? ImagePath);

    public sealed record DashboardSnapshot(
        string AvatarImagePath,
        IReadOnlyList<KpiItem> Kpis,
        IReadOnlyList<ChartBarPoint> ChartPoints,
        IReadOnlyList<TopProductItem> TopProducts);

    public sealed class DashboardService
    {
        public const int TopCount = 4;

        private static readonly int[] DayStartHours =
            { 6, 9, 12, 15, 18, 21 };

        private static readonly string[] WeekLabels =
            { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };

        private static readonly string[] MonthLabels =
            { "Tuần 1", "Tuần 2", "Tuần 3", "Tuần 4" };

        private static readonly CultureInfo Vi =
            new("vi-VN");

        private static readonly string[] DayLabels =
            DayStartHours
                .Select((hour, index) =>
                    $"{hour}-{(index + 1 < DayStartHours.Length
                        ? DayStartHours[index + 1]
                        : 24)}h")
                .ToArray();

        private readonly DashboardRepository _repository = new();

        public DashboardSnapshot GetDashboardSnapshot(
            StatPeriod period,
            DateTime? now = null)
        {
            DateTime today = (now ?? DateTime.Now).Date;

            var (from, to) = RangeOf(period, today, 0);
            var (prevFrom, _) = RangeOf(period, today, 1);

            var lines = _repository.GetSaleLines(prevFrom, to);
            var customerDates =
                _repository.GetNewCustomerDates(prevFrom, to);

            var currentLines = lines
                .Where(x => x.Time >= from && x.Time < to)
                .ToList();

            var previousLines = lines
                .Where(x => x.Time >= prevFrom && x.Time < from)
                .ToList();

            Totals current = Sum(currentLines);
            Totals previous = Sum(previousLines);

            int newCurrent = customerDates.Count(
                x => x >= from && x < to);

            int newPrevious = customerDates.Count(
                x => x >= prevFrom && x < from);

            var kpis = new[]
            {
                Kpi("Doanh thu", Money(current.Revenue),
                    current.Revenue, previous.Revenue),

                Kpi("Lợi nhuận", Money(current.Profit),
                    current.Profit, previous.Profit),

                Kpi("Đơn hàng",
                    current.Orders.ToString("N0", Vi),
                    current.Orders, previous.Orders),

                Kpi("Khách hàng mới",
                    newCurrent.ToString("N0", Vi),
                    newCurrent, newPrevious)
            };

            return new DashboardSnapshot(
                GetCurrentUserAvatarPath(),
                kpis,
                BuildChart(period, currentLines),
                BuildTop(currentLines));
        }

        private static string GetCurrentUserAvatarPath()
        {
            return string.IsNullOrWhiteSpace(UserSession.AvatarRelativePath)
                ? @"Logo\Profile.png"
                : UserSession.AvatarRelativePath;
        }

        // ================= BIỂU ĐỒ =================

        private static List<ChartBarPoint> BuildChart(
            StatPeriod period,
            List<SaleLine> lines)
        {
            string[] labels = LabelsOf(period);

            var revenue = new double[labels.Length];
            var profit = new double[labels.Length];

            foreach (var line in lines)
            {
                int index = BucketOf(period, line.Time);

                revenue[index] +=
                    (double)(line.Qty * line.Price);

                profit[index] +=
                    (double)(line.Qty * (line.Price - line.Cost));
            }

            return labels
                .Select((label, index) =>
                    new ChartBarPoint(
                        label,
                        revenue[index],
                        profit[index]))
                .ToList();
        }

        private static string[] LabelsOf(StatPeriod period)
        {
            return period switch
            {
                StatPeriod.Day => DayLabels,
                StatPeriod.Week => WeekLabels,
                _ => MonthLabels
            };
        }

        private static int BucketOf(
            StatPeriod period,
            DateTime time)
        {
            return period switch
            {
                StatPeriod.Day =>
                    Math.Max(
                        Array.FindLastIndex(
                            DayStartHours,
                            hour => hour <= time.Hour),
                        0),

                StatPeriod.Week => WeekIndex(time),

                _ => Math.Min(
                    (time.Day - 1) / 7,
                    MonthLabels.Length - 1)
            };
        }

        // ================= SẢN PHẨM BÁN CHẠY =================

        private static List<TopProductItem> BuildTop(
            List<SaleLine> lines)
        {
            return lines
                .GroupBy(x => x.ProductId)
                .Select(group => new
                {
                    Id = group.Key,
                    Name = group.First().ProductName,
                    Image = group
                        .Select(x => x.ImagePath)
                        .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)),
                    Sold = group.Sum(x => x.Qty)
                })
                .OrderByDescending(x => x.Sold)
                .ThenBy(x => x.Name, StringComparer.CurrentCulture)
                .Take(TopCount)
                .Select((x, index) =>
                    new TopProductItem(
                        index + 1,
                        x.Id,
                        x.Name,
                        x.Image))
                .ToList();
        }

        // ================= TỔNG SỐ LIỆU =================

        private readonly record struct Totals(
            decimal Revenue,
            decimal Profit,
            int Orders);

        private static Totals Sum(IEnumerable<SaleLine> lines)
        {
            decimal revenue = 0;
            decimal profit = 0;

            var orders = new HashSet<int>();

            foreach (var line in lines)
            {
                revenue += line.Qty * line.Price;

                profit += line.Qty *
                    (line.Price - line.Cost);

                orders.Add(line.OrderId);
            }

            return new Totals(
                revenue,
                profit,
                orders.Count);
        }

        private static string Money(decimal value)
        {
            return value.ToString("N0", Vi) + " đ";
        }

        private static KpiItem Kpi(
            string title,
            string valueText,
            decimal current,
            decimal previous)
        {
            int percent = (int)Math.Round(
                ChangePercent(current, previous),
                MidpointRounding.AwayFromZero);

            Trend trend = percent > 0
                ? Trend.Up
                : percent < 0
                    ? Trend.Down
                    : Trend.Flat;

            string badge =
                (percent > 0 ? "+" : "") + percent + "%";

            return new KpiItem(
                title,
                valueText,
                badge,
                trend);
        }

        private static double ChangePercent(
            decimal current,
            decimal previous)
        {
            if (previous == 0)
                return current == 0 ? 0 : 100;

            return (double)(
                (current - previous) / previous * 100m);
        }

        // ================= KHOẢNG THỜI GIAN =================

        private static (DateTime From, DateTime To) RangeOf(
            StatPeriod period,
            DateTime today,
            int back)
        {
            switch (period)
            {
                case StatPeriod.Day:
                    {
                        DateTime day = today.AddDays(-back);
                        return (day, day.AddDays(1));
                    }

                case StatPeriod.Week:
                    {
                        DateTime monday = today.AddDays(
                            -WeekIndex(today) - 7 * back);

                        return (monday, monday.AddDays(7));
                    }

                default:
                    {
                        DateTime first = new DateTime(
                            today.Year,
                            today.Month,
                            1).AddMonths(-back);

                        return (first, first.AddMonths(1));
                    }
            }
        }

        // Thứ 2 = 0, Chủ nhật = 6.
        private static int WeekIndex(DateTime time)
        {
            return ((int)time.DayOfWeek + 6) % 7;
        }
    }
}
