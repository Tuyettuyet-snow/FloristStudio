
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLiCuaHangHoa.DAL
{
    /// <summary>
    /// Một dòng sản phẩm được bán trong một đơn hàng.
    /// Dữ liệu mô phỏng từ DonHang và ChiTietDonHang.
    /// </summary>
    public sealed record SaleLine(
        DateTime Time,
        int OrderId,
        int ProductId,
        string ProductName,
        string? ImagePath,
        int Qty,
        decimal Price,
        decimal Cost);

    public sealed class DashboardRepository
    {
        public IReadOnlyList<SaleLine> GetSaleLines(DateTime from, DateTime to)
        {
            return Sample.Lines
                .Where(x => x.Time >= from && x.Time < to)
                .ToList();
        }

        public IReadOnlyList<DateTime> GetNewCustomerDates(DateTime from, DateTime to)
        {
            return Sample.CustomerDates
                .Where(x => x >= from && x < to)
                .ToList();
        }

        /// <summary>
        /// Kho dữ liệu mẫu dùng trong giai đoạn chưa kết nối Database.
        /// Dữ liệu được tạo một lần khi ứng dụng chạy.
        /// </summary>
        private static class Sample
        {
            public static readonly List<SaleLine> Lines = new();
            public static readonly List<DateTime> CustomerDates = new();

            static Sample()
            {
                (string Name, string? Image, decimal Price)[] products =
                {
                    ("Hoa hướng dương", @"flowers\huong_duong.png", 120000m),
                    ("Bó hoa trắng", @"flowers\bo_hoa_trang.png", 180000m),
                    ("Hoa hồng đỏ", @"flowers\hoa_hong_do.png", 250000m),
                    ("Hoa tulip", @"flowers\hoa_tulip.png", 160000m),
                    ("Hoa lan hồ điệp", @"flowers\hoa_lan.png", 450000m),
                    ("Hoa cúc họa mi", @"flowers\hoa_cuc.png", 90000m)
                };

                var random = new Random(7);
                int orderId = 1;

                // Tạo dữ liệu trong 71 ngày gần nhất.
                for (int day = 70; day >= 0; day--)
                {
                    DateTime date = DateTime.Today.AddDays(-day);

                    // Mỗi ngày có từ 2 đến 6 đơn hàng.
                    int orderCount = random.Next(2, 7);

                    for (int o = 0; o < orderCount; o++)
                    {
                        DateTime time = date
                            .AddHours(random.Next(7, 23))
                            .AddMinutes(random.Next(0, 60));

                        // Mỗi đơn có từ 1 đến 2 dòng sản phẩm.
                        int lineCount = random.Next(1, 3);

                        for (int k = 0; k < lineCount; k++)
                        {
                            int p = random.Next(products.Length);
                            var product = products[p];

                            int quantity = random.Next(1, 4);
                            decimal cost = product.Price * 0.6m;

                            Lines.Add(new SaleLine(
                                time,
                                orderId,
                                p + 1,
                                product.Name,
                                product.Image,
                                quantity,
                                product.Price,
                                cost));
                        }

                        orderId++;
                    }

                    // Mỗi ngày có từ 0 đến 2 khách hàng mới.
                    int customerCount = random.Next(0, 3);

                    for (int c = 0; c < customerCount; c++)
                    {
                        CustomerDates.Add(
                            date.AddHours(random.Next(7, 23)));
                    }
                }
            }
        }
    }
}
