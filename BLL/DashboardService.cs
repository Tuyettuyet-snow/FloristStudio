
#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.BLL
{
    // =============================================================
    // 1. ENUM VÀ MODEL DASHBOARD
    // =============================================================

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
        Trend Trend
    );

    public readonly record struct ChartBarPoint(
        string Label,
        double Revenue,
        double Profit
    );

    public readonly record struct TopProductItem(
        int Rank,
        int ProductId,
        string ProductName,
        string? ImagePath
    );

    public sealed record DashboardSnapshot(
        string AvatarImagePath,
        IReadOnlyList<KpiItem> Kpis,
        IReadOnlyList<ChartBarPoint> ChartPoints,
        IReadOnlyList<TopProductItem> TopProducts
    );

    // =============================================================
    // 2. DASHBOARD SERVICE
    // =============================================================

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
            CultureInfo.GetCultureInfo("vi-VN");

        private static readonly string[] DayLabels =
            DayStartHours
                .Select((hour, index) =>
                    $"{hour}-{(index + 1 < DayStartHours.Length
                        ? DayStartHours[index + 1]
                        : 24)}h")
                .ToArray();

        private readonly DashboardRepository _repository = new();

        // Lấy khách hàng thật từ tầng BLL.
        private readonly KhachHangBLL _khachHangBLL = new();

        // =========================================================
        // 3. LẤY DỮ LIỆU DASHBOARD
        // =========================================================

        public DashboardSnapshot GetDashboardSnapshot(
            StatPeriod period,
            DateTime? now = null)
        {
            DateTime today = (now ?? DateTime.Now).Date;

            // Khoảng thời gian hiện tại.
            var (from, to) = RangeOf(period, today, 0);

            // Khoảng thời gian liền trước.
            var (prevFrom, _) = RangeOf(period, today, 1);

            // -----------------------------------------------------
            // 3.1. LẤY DỮ LIỆU BÁN HÀNG
            // -----------------------------------------------------

            var lines = _repository.GetSaleLines(prevFrom, to);

            var currentLines = lines
                .Where(x => x.Time >= from && x.Time < to)
                .ToList();

            var previousLines = lines
                .Where(x => x.Time >= prevFrom && x.Time < from)
                .ToList();

            // -----------------------------------------------------
            // 3.2. TÍNH DOANH THU, LỢI NHUẬN, ĐƠN HÀNG
            // -----------------------------------------------------

            Totals current = Sum(currentLines);
            Totals previous = Sum(previousLines);

            // -----------------------------------------------------
            // 3.3. LẤY NGÀY TẠO KHÁCH HÀNG
            // -----------------------------------------------------

            // Không dùng SoDon để tính khách hàng mới trên dashboard.
            // Mỗi khách hàng được đếm theo NgayTao của chính họ.

            var customerDates = _khachHangBLL
                .LayTatCaKhachHang()
                .Where(kh => kh.NgayTao != DateTime.MinValue)
                .Select(kh => kh.NgayTao)
                .ToList();

            // Khách hàng được tạo trong kỳ hiện tại.
            int newCurrent = customerDates.Count(
                ngay => ngay >= from && ngay < to
            );

            // Khách hàng được tạo trong kỳ trước.
            int newPrevious = customerDates.Count(
                ngay => ngay >= prevFrom && ngay < from
            );

            // -----------------------------------------------------
            // 3.4. TẠO CÁC KPI
            // -----------------------------------------------------

            var kpis = new List<KpiItem>
            {
                Kpi(
                    "Doanh thu",
                    Money(current.Revenue),
                    current.Revenue,
                    previous.Revenue
                ),

                Kpi(
                    "Lợi nhuận",
                    Money(current.Profit),
                    current.Profit,
                    previous.Profit
                ),

                Kpi(
                    "Đơn hàng",
                    current.Orders.ToString("N0", Vi),
                    current.Orders,
                    previous.Orders
                ),

                Kpi(
                    "Khách hàng mới",
                    newCurrent.ToString("N0", Vi),
                    newCurrent,
                    newPrevious
                )
            };

            // -----------------------------------------------------
            // 3.5. TRẢ VỀ SNAPSHOT
            // -----------------------------------------------------

            return new DashboardSnapshot(
                GetCurrentUserAvatarPath(),
                kpis,
                BuildChart(period, currentLines),
                BuildTop(currentLines)
            );
        }

        // =========================================================
        // 4. LẤY AVATAR NGƯỜI DÙNG
        // =========================================================

        private static string GetCurrentUserAvatarPath()
        {
            return string.IsNullOrWhiteSpace(
                UserSession.AvatarRelativePath)
                ? @"Logo\Profile.png"
                : UserSession.AvatarRelativePath;
        }

        // =========================================================
        // 5. TẠO DỮ LIỆU BIỂU ĐỒ
        // =========================================================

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
                        profit[index]
                    ))
                .ToList();
        }

        private static string[] LabelsOf(StatPeriod period)
        {
            return period switch
            {
                StatPeriod.Day => DayLabels,
                StatPeriod.Week => WeekLabels,
                StatPeriod.Month => MonthLabels,
                _ => DayLabels
            };
        }

        private static int BucketOf(
            StatPeriod period,
            DateTime time)
        {
            switch (period)
            {
                case StatPeriod.Day:
                {
                    int index = Array.FindLastIndex(
                        DayStartHours,
                        hour => hour <= time.Hour
                    );

                    // Các giao dịch trước 6h được đưa vào mốc đầu.
                    return Math.Max(index, 0);
                }

                case StatPeriod.Week:
                {
                    return WeekIndex(time);
                }

                case StatPeriod.Month:
                default:
                {
                    // Tuần 1: ngày 1-7
                    // Tuần 2: ngày 8-14
                    // Tuần 3: ngày 15-21
                    // Tuần 4: ngày 22 đến cuối tháng

                    return Math.Min(
                        (time.Day - 1) / 7,
                        MonthLabels.Length - 1
                    );
                }
            }
        }

        // =========================================================
        // 6. SẢN PHẨM BÁN CHẠY
        // =========================================================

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
                        .FirstOrDefault(
                            x => !string.IsNullOrWhiteSpace(x)
                        ),

                    Sold = group.Sum(x => x.Qty)
                })
                .OrderByDescending(x => x.Sold)
                .ThenBy(
                    x => x.Name,
                    StringComparer.CurrentCulture
                )
                .Take(TopCount)
                .Select((x, index) =>
                    new TopProductItem(
                        index + 1,
                        x.Id,
                        x.Name,
                        x.Image
                    ))
                .ToList();
        }

        // =========================================================
        // 7. TÍNH TỔNG DOANH THU, LỢI NHUẬN, ĐƠN HÀNG
        // =========================================================

        private readonly record struct Totals(
            decimal Revenue,
            decimal Profit,
            int Orders
        );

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
                orders.Count
            );
        }

        // =========================================================
        // 8. ĐỊNH DẠNG TIỀN
        // =========================================================

        private static string Money(decimal value)
        {
            return value.ToString("N0", Vi) + " đ";
        }

        // =========================================================
        // 9. TẠO KPI VÀ TÍNH PHẦN TRĂM THAY ĐỔI
        // =========================================================

        private static KpiItem Kpi(
            string title,
            string valueText,
            decimal current,
            decimal previous)
        {
            int percent = (int)Math.Round(
                ChangePercent(current, previous),
                MidpointRounding.AwayFromZero
            );

            Trend trend = percent > 0
                ? Trend.Up
                : percent < 0
                    ? Trend.Down
                    : Trend.Flat;

            string badge =
                (percent > 0 ? "+" : "") +
                percent.ToString(Vi) +
                "%";

            return new KpiItem(
                title,
                valueText,
                badge,
                trend
            );
        }

        private static double ChangePercent(
            decimal current,
            decimal previous)
        {
            if (previous == 0)
                return current == 0 ? 0 : 100;

            return (double)(
                (current - previous) / Math.Abs(previous) * 100m
            );
        }

        // =========================================================
        // 10. XÁC ĐỊNH KHOẢNG THỜI GIAN
        // =========================================================

        private static (DateTime From, DateTime To) RangeOf(
            StatPeriod period,
            DateTime today,
            int back)
        {
            switch (period)
            {
                // -------------------------------------------------
                // HÔM NAY / NGÀY TRƯỚC
                // -------------------------------------------------

                case StatPeriod.Day:
                {
                    DateTime day = today.Date.AddDays(-back);

                    return (
                        day,
                        day.AddDays(1)
                    );
                }

                // -------------------------------------------------
                // TUẦN NÀY / TUẦN TRƯỚC
                // -------------------------------------------------

                case StatPeriod.Week:
                {
                    DateTime date = today.Date;

                    DateTime monday = date.AddDays(
                        -WeekIndex(date) - 7 * back
                    );

                    return (
                        monday,
                        monday.AddDays(7)
                    );
                }

                // -------------------------------------------------
                // THÁNG NÀY / THÁNG TRƯỚC
                // -------------------------------------------------

                case StatPeriod.Month:
                default:
                {
                    DateTime first = new DateTime(
                        today.Year,
                        today.Month,
                        1
                    ).AddMonths(-back);

                    return (
                        first,
                        first.AddMonths(1)
                    );
                }
            }
        }

        // =========================================================
        // 11. XÁC ĐỊNH THỨ TRONG TUẦN
        // =========================================================

        // Thứ 2 = 0
        // Thứ 3 = 1
        // ...
        // Chủ nhật = 6

        private static int WeekIndex(DateTime time)
        {
            return ((int)time.DayOfWeek + 6) % 7;
        }
    }
}
