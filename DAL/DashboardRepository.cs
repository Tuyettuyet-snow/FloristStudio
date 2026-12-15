using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLiCuaHangHoa.DAL
{
    /// <summary>Một dòng bán hàng = 1 sản phẩm trong 1 đơn hàng đã hoàn thành.</summary>
    /// <param name="Time">Giờ đặt đơn (DonHang.NgayDat)</param>
    /// <param name="OrderId">Mã đơn (DonHang.MaDonHang)</param>
    /// <param name="ProductId">Mã sản phẩm</param>
    /// <param name="ProductName">Tên sản phẩm</param>
    /// <param name="ImagePath">Ảnh sản phẩm, ví dụ @"flowers\huong_duong.png" (có thể null)</param>
    /// <param name="Qty">Số lượng bán</param>
    /// <param name="Price">Giá bán lúc bán (ChiTietDonHang.DonGia)</param>
    /// <param name="Cost">Giá vốn lúc bán (ChiTietDonHang.GiaVon)</param>
    public sealed record SaleLine(DateTime Time, int OrderId, int ProductId, string ProductName, string? ImagePath,
                                  int Qty, decimal Price, decimal Cost);

    public sealed class DashboardRepository
    {
       
        public IReadOnlyList<SaleLine> GetSaleLines(DateTime from, DateTime to)
        {
            return Sample.Lines.Where(l => l.Time >= from && l.Time < to).ToList();
        }

        public IReadOnlyList<DateTime> GetNewCustomerDates(DateTime from, DateTime to)
        {
            return Sample.CustomerDates.Where(d => d >= from && d < to).ToList();
        }

        private static class Sample
        {
            public static readonly List<SaleLine> Lines = new();
            public static readonly List<DateTime> CustomerDates = new();

            static Sample()
            {
                (string Name, string? Image, decimal Price)[] products =
                {
                    ("Hoa hướng dương", @"flowers\huong_duong.png", 120000m),
                    ("Bó hoa trắng",    @"flowers\bo_hoa_trang.png", 180000m),
                    ("Hoa hồng đỏ",     null, 250000m),
                    ("Hoa tulip",       null, 160000m),
                    ("Hoa lan hồ điệp", null, 450000m),
                    ("Hoa cúc họa mi",  null, 90000m),
                };
                var rnd = new Random(7);
                int orderId = 1;
                for (int day = 70; day >= 0; day--)
                {
                    var date = DateTime.Today.AddDays(-day);
                    for (int o = rnd.Next(2, 7); o > 0; o--)
                    {
                        var time = date.AddHours(rnd.Next(7, 23)).AddMinutes(rnd.Next(60));
                        for (int k = rnd.Next(1, 3); k > 0; k--)
                        {
                            int p = rnd.Next(products.Length);
                            Lines.Add(new SaleLine(time, orderId, p + 1, products[p].Name, products[p].Image,
                                                   rnd.Next(1, 4), products[p].Price, products[p].Price * 0.6m));
                        }
                        orderId++;
                    }
                    for (int c = rnd.Next(0, 3); c > 0; c--)                         // 0-2 khách mới mỗi ngày
                        CustomerDates.Add(date.AddHours(rnd.Next(7, 23)));
                }
            }
        }
    }
}