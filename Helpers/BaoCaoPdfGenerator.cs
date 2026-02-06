using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuanLyKhoHangAkg.ViewModels;

public class BaoCaoPdfGenerator
{
    public static byte[] Generate(List<BaoCaoNhapKhoVM> data)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                // Header: thông tin công ty
                page.Header().Stack(stack =>
                {
                    stack.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG").Bold().FontSize(16).AlignCenter();
                    stack.Item().Text("Địa chỉ: Khóm Hòa Long 1, Thị Trấn An Châu, Huyện Châu Thành, An Giang").Italic().AlignCenter();
                    stack.Item().Text("SĐT: (02966.50.9999) - 0968.767.333").Italic().AlignCenter();
                    stack.Item().PaddingTop(10).Text("📥 BÁO CÁO NHẬP KHO").Bold().FontSize(18).AlignCenter().FontColor(Colors.Blue.Medium);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(90);   // Ngày
                        columns.RelativeColumn(2);    // Tên sản phẩm
                        columns.ConstantColumn(50);   // SL
                        columns.ConstantColumn(80);   // Giá nhập
                        columns.ConstantColumn(100);  // Tổng tiền
                        columns.RelativeColumn(2);    // Nhà cung cấp
                        columns.RelativeColumn(2);    // Nhân viên
                        columns.RelativeColumn(3);    // Ghi chú
                    });

                    // Header table
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Ngày").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Sản phẩm").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignCenter().Text("SL").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Đơn giá").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Tổng tiền").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Nhà cung cấp").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Nhân viên").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Ghi chú").Bold();
                    });

                    // Dữ liệu
                    foreach (var item in data)
                    {
                        table.Cell().Element(CellStyle).Text(item.NgayNhap.ToString("dd/MM/yyyy"));
                        table.Cell().Element(CellStyle).Text(item.TenSanPham);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.SoLuong.ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text($"{item.GiaNhap:N0} đ");
                        table.Cell().Element(CellStyle).AlignRight().Text($"{item.SoLuong * item.GiaNhap:N0} đ");
                        table.Cell().Element(CellStyle).Text(item.TenNhaCungCap);
                        table.Cell().Element(CellStyle).Text(item.TenNhanVien);
                        table.Cell().Element(CellStyle).Text(item.GhiChu ?? "");
                    }
                });

                // Footer
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Ngày tạo báo cáo: ").SemiBold().FontSize(10).FontColor(Colors.Grey.Darken1);
                    text.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();

        static IContainer CellStyle(IContainer container) =>
            container.PaddingVertical(5).PaddingHorizontal(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
    }

    public static byte[] GenerateXuatKho(List<BaoCaoXuatKhoVM> data)
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                // Header công ty
                page.Header().Stack(stack =>
                {
                    stack.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG").Bold().FontSize(16).AlignCenter();
                    stack.Item().Text("Địa chỉ: Khóm Hòa Long 1, Thị Trấn An Châu, Huyện Châu Thành, An Giang").Italic().AlignCenter();
                    stack.Item().Text("SĐT: (02966.50.9999) - 0968.767.333").Italic().AlignCenter();
                    stack.Item().PaddingTop(10).Text("📤 BÁO CÁO XUẤT KHO").Bold().FontSize(18).AlignCenter().FontColor(Colors.Red.Medium);
                });

                // Nội dung chính
                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(90);    // Ngày
                        columns.RelativeColumn(2);     // Tên SP
                        columns.ConstantColumn(50);    // SL
                        columns.ConstantColumn(80);    // Giá bán
                        columns.ConstantColumn(100);   // Tổng tiền
                        columns.RelativeColumn(2);     // Khách hàng
                        columns.RelativeColumn(2);     // Nhân viên
                        columns.RelativeColumn(3);     // Ghi chú
                    });

                    // Header bảng
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Ngày").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Sản phẩm").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignCenter().Text("SL").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Đơn giá").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Tổng tiền").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Khách hàng").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Nhân viên").Bold();
                        header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Ghi chú").Bold();
                    });

                    // Dữ liệu
                    foreach (var item in data)
                    {
                        table.Cell().Element(CellStyle).Text(item.NgayXuat.ToString("dd/MM/yyyy"));
                        table.Cell().Element(CellStyle).Text(item.TenSanPham);
                        table.Cell().Element(CellStyle).AlignCenter().Text(item.SoLuong.ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text($"{item.GiaBan:N0} đ");
                        table.Cell().Element(CellStyle).AlignRight().Text($"{item.TongTien:N0} đ");
                        table.Cell().Element(CellStyle).Text(item.TenKhachHang);
                        table.Cell().Element(CellStyle).Text(item.TenNhanVien);
                        table.Cell().Element(CellStyle).Text(item.GhiChu ?? "");
                    }
                });

                // Footer ngày tạo
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Ngày tạo báo cáo: ").SemiBold().FontSize(10).FontColor(Colors.Grey.Darken1);
                    text.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();

        static IContainer CellStyle(IContainer container) =>
            container.PaddingVertical(5).PaddingHorizontal(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
    }

    public class BaoCaoTonKhoPdfGenerator
    {
        public static byte[] Generate(List<BaoCaoTonKhoVM> data)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    // Header: Thông tin công ty
                    page.Header().Stack(stack =>
                    {
                        stack.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG").Bold().FontSize(16).AlignCenter();
                        stack.Item().Text("Địa chỉ: Khóm Hòa Long 1, Thị Trấn An Châu, Huyện Châu Thành, An Giang").Italic().AlignCenter();
                        stack.Item().Text("SĐT: (02966.50.9999) - 0968.767.333").Italic().AlignCenter();
                        stack.Item().PaddingTop(10).Text("BÁO CÁO TỒN KHO").Bold().FontSize(18).AlignCenter().FontColor(Colors.Blue.Medium);
                    });

                    // Nội dung chính
                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80); // Mã SP
                            columns.RelativeColumn(2);  // Tên sản phẩm
                            columns.RelativeColumn();   // Danh mục
                            columns.ConstantColumn(60); // Đơn vị
                            columns.ConstantColumn(80); // Số lượng tồn
                            columns.ConstantColumn(100); // Cảnh báo

                        });

                        // Header table
                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten2).Text("Mã SP").Bold();
                            header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten2).Text("Tên sản phẩm").Bold();
                            header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten2).Text("Danh mục").Bold();
                            header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten2).Text("Đơn vị").Bold();
                            header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten2).Text("Tồn kho").Bold();
                            header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten2).Text("Cảnh báo").Bold();

                        });

                        // Dữ liệu
                        foreach (var item in data)
                        {
                            table.Cell().Element(CellStyle).Text(item.MaSanPham);
                            table.Cell().Element(CellStyle).Text(item.TenSanPham);
                            table.Cell().Element(CellStyle).Text(item.TenDanhMuc);
                            table.Cell().Element(CellStyle).AlignCenter().Text(item.DonVi);


                            var soLuongCell = table.Cell().Element(CellStyle).AlignCenter();

                            if (item.SoLuongTon < 5)
                                soLuongCell.Text(item.SoLuongTon.ToString()).FontColor(Colors.Red.Medium).Bold();
                            else
                                soLuongCell.Text(item.SoLuongTon.ToString());

                            var canhBaoCell = table.Cell().Element(CellStyle).AlignCenter();
                            if (item.SoLuongTon < 5)
                                canhBaoCell.Text("Sắp hết hàng").FontColor(Colors.Orange.Darken1).Bold();
                            else
                                canhBaoCell.Text("");
                        }
                    });

                    // Footer (tuỳ chọn)
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Ngày tạo báo cáo: ").SemiBold().FontSize(10).FontColor(Colors.Grey.Darken1);
                        text.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10).FontColor(Colors.Grey.Darken1);
                    });

                });
            }).GeneratePdf();
        }

        private static IContainer CellStyle(IContainer container)
        {
            return container.PaddingVertical(5).PaddingHorizontal(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
        }
    }

    //PHIẾU NHẬP KHO
    public class PhieuNhapPdfGenerator
    {
        public static byte[] Generate(NhapKhoVM model)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = new PhieuNhapDocument(model);
            return document.GeneratePdf();
        }

        private class PhieuNhapDocument : IDocument
        {
            private readonly NhapKhoVM model;

            public PhieuNhapDocument(NhapKhoVM model)
            {
                this.model = model;
            }

            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

            public void Compose(IDocumentContainer container)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Column(col =>
                        {
                            col.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG")
                                .FontSize(14).Bold().AlignCenter();
                            col.Item().Text("Địa chỉ: Khóm Hòa Long 1, Thị Trấn An Châu, Huyện Châu Thành, An Giang")
                                .FontSize(10).AlignCenter();
                            col.Item().Text("Điện thoại: (02966.50.9999) & 0968.767.333").FontSize(10).AlignCenter();
                            col.Item().PaddingVertical(5);
                            col.Item().Text($"PHIẾU NHẬP KHO")
                                .FontSize(20).Bold().AlignCenter().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Mã phiếu: {model.MaNhapKho}")
                                .FontSize(12).Italic().AlignCenter();
                        });

                    page.Content().Column(col =>
                    {
                        col.Spacing(5);

                        col.Item().Text($"Ngày nhập: {model.NgayNhap:dd/MM/yyyy}");
                        col.Item().Text($"Nhà cung cấp: {model.TenNhaCungCap}");
                        col.Item().Text($"Nhân viên nhập: {model.TenNhanVien}");

                        col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.ConstantColumn(60);
                                columns.ConstantColumn(100);
                                columns.RelativeColumn(3);

                            });

                            // Table Header
                            table.Header(header =>
                            {
                                header.Cell().Element(CellHeaderStyle).Text("Sản phẩm").Bold();
                                header.Cell().Element(CellHeaderStyle).AlignCenter().Text("Số lượng").Bold();
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Đơn giá").Bold();
                                header.Cell().Element(CellHeaderStyle).Text("Ghi chú").Bold();
                            });

                            // Table Content
                            foreach (var item in model.ChiTietNhapKho)
                            {
                                table.Cell().Element(CellStyle).Text(item.TenSanPham);
                                table.Cell().Element(CellStyle).AlignCenter().Text(item.SoLuong.ToString());
                                table.Cell().Element(CellStyle).AlignRight().Text($"{item.GiaNhap:N0} VND");
                                table.Cell().Element(CellStyle).Text(item.GhiChu ?? "");
                            }
                        });

                        col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        // Tổng tiền
                        decimal tongTien = model.ChiTietNhapKho.Sum(x => x.SoLuong * x.GiaNhap);
                        col.Item().AlignRight().Text($"Tổng tiền: {tongTien:N0} VND")
                            .FontSize(14).Bold().FontColor(Colors.Red.Medium);
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Trang ");
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            }

            // Style cho Cell trong Header Table
            static IContainer CellHeaderStyle(IContainer container) =>
                container
                    .PaddingVertical(5)
                    .PaddingHorizontal(5)
                    .Background(Colors.Grey.Lighten2)
                    .BorderBottom(1)
                    .BorderColor(Colors.Grey.Lighten1);

            // Style cho Cell bình thường
            static IContainer CellStyle(IContainer container) =>
                container
                    .PaddingVertical(4)
                    .PaddingHorizontal(4)
                    .BorderBottom(0.5f)
                    .BorderColor(Colors.Grey.Lighten3);
        }
    }

}

public class PhieuXuatPdfGenerator
{
    public static byte[] Generate(XuatKhoVM model)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = new PhieuXuatDocument(model);
        return document.GeneratePdf();
    }

    private class PhieuXuatDocument : IDocument
    {
        private readonly XuatKhoVM model;

        public PhieuXuatDocument(XuatKhoVM model)
        {
            this.model = model;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Column(col =>
                    {
                        col.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG")
                            .FontSize(14).Bold().AlignCenter();
                        col.Item().Text("Địa chỉ: Khóm Hòa Long 1, Thị Trấn An Châu, Huyện Châu Thành, An Giang")
                            .FontSize(10).AlignCenter();
                        col.Item().Text("Điện thoại: (02966.50.9999) & 0968.767.333").FontSize(10).AlignCenter();
                        col.Item().PaddingVertical(5);
                        col.Item().Text($"PHIẾU XUẤT KHO")
                            .FontSize(20).Bold().AlignCenter().FontColor(Colors.Blue.Medium);
                        col.Item().Text($"Mã phiếu: {model.MaXuatKho}")
                            .FontSize(12).Italic().AlignCenter();
                    });

                page.Content().Column(col =>
                {
                    col.Spacing(5);

                    col.Item().Text($"Ngày xuất: {model.NgayXuat:dd/MM/yyyy}");
                    col.Item().Text($"Khách hàng: {model.TenKhachHang}");
                    col.Item().Text($"Nhân viên xuất: {model.TenNhanVien}");

                    col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(100);
                            columns.RelativeColumn(3);
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeaderStyle).Text("Sản phẩm").Bold();
                            header.Cell().Element(CellHeaderStyle).AlignCenter().Text("Số lượng").Bold();
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Đơn giá").Bold();
                            header.Cell().Element(CellHeaderStyle).Text("Ghi chú").Bold();
                        });

                        // Table Content
                        foreach (var item in model.ChiTietXuatKho)
                        {
                            table.Cell().Element(CellStyle).Text(item.TenSanPham);
                            table.Cell().Element(CellStyle).AlignCenter().Text(item.SoLuong.ToString());
                            table.Cell().Element(CellStyle).AlignRight().Text($"{item.GiaBan:N0} VND");
                            table.Cell().Element(CellStyle).Text(item.GhiChu ?? "");
                        }
                    });

                    col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                    // Tổng tiền
                    decimal tongTien = model.ChiTietXuatKho.Sum(x => x.SoLuong * x.GiaBan);
                    col.Item().AlignRight().Text($"Tổng tiền: {tongTien:N0} VND")
                        .FontSize(14).Bold().FontColor(Colors.Red.Medium);
                });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Trang ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
            });
        }

        // Style cho Cell trong Header Table
        static IContainer CellHeaderStyle(IContainer container) =>
            container
                .PaddingVertical(5)
                .PaddingHorizontal(5)
                .Background(Colors.Grey.Lighten2)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten1);

        // Style cho Cell bình thường
        static IContainer CellStyle(IContainer container) =>
            container
                .PaddingVertical(4)
                .PaddingHorizontal(4)
                .BorderBottom(0.5f)
                .BorderColor(Colors.Grey.Lighten3);
    }

    public class BaoCaoTongXuatKhoPdfGenerator
    {
        public static byte[] Generate(List<XuatKhoVM> data)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    // Header
                    page.Header().Stack(stack =>
                    {
                        stack.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG").Bold().FontSize(16).AlignCenter();
                        stack.Item().PaddingTop(5).Text("BÁO CÁO TỔNG XUẤT KHO").Bold().FontSize(18).AlignCenter().FontColor(Colors.Blue.Medium);
                    });

                    page.Content().PaddingVertical(10).Stack(stack =>
                    {
                        foreach (var phieu in data)
                        {
                            // Thông tin phiếu nhập
                            stack.Item().PaddingBottom(5).Text($"Phiếu xuất: {phieu.MaXuatKho}  |  Ngày: {phieu.NgayXuat:dd/MM/yyyy}  |  NCC: {phieu.TenKhachHang}  |  NV: {phieu.TenNhanVien}")
                                .Bold().FontSize(12);

                            // Bảng chi tiết sản phẩm
                            stack.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.ConstantColumn(50);
                                    columns.ConstantColumn(80);
                                    columns.ConstantColumn(90);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Sản phẩm").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignCenter().Text("SL").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Đơn giá").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Tổng tiền").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Ghi chú").Bold();
                                });

                                foreach (var item in phieu.ChiTietXuatKho)
                                {
                                    table.Cell().Element(CellStyle).Text(item.TenSanPham);
                                    table.Cell().Element(CellStyle).AlignCenter().Text(item.SoLuong.ToString());
                                    table.Cell().Element(CellStyle).AlignRight().Text($"{item.GiaBan:N0} đ");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"{item.SoLuong * item.GiaBan:N0} đ");
                                    table.Cell().Element(CellStyle).Text(item.GhiChu ?? "");
                                }
                            });

                            // Khoảng cách giữa phiếu
                            stack.Item().PaddingBottom(10);
                        }
                    });

                    page.Footer().AlignCenter().Text($"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            }).GeneratePdf();

            static IContainer CellStyle(IContainer container) =>
                container.PaddingVertical(5).PaddingHorizontal(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
        }
    }

    public class BaoCaoTongNhapKhoPdfGenerator
    {
        public static byte[] Generate(List<NhapKhoVM> data)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    // Header
                    page.Header().Stack(stack =>
                    {
                        stack.Item().Text("CÔNG TY TNHH CÔNG NGHỆ AKG").Bold().FontSize(16).AlignCenter();
                        stack.Item().PaddingTop(5).Text("📥 BÁO CÁO TỔNG NHẬP KHO").Bold().FontSize(18).AlignCenter().FontColor(Colors.Blue.Medium);
                    });

                    page.Content().PaddingVertical(10).Stack(stack =>
                    {
                        foreach (var phieu in data)
                        {
                            // Thông tin phiếu nhập
                            stack.Item().PaddingBottom(5).Text($"Phiếu Nhập: {phieu.MaNhapKho}  |  Ngày: {phieu.NgayNhap:dd/MM/yyyy}  |  NCC: {phieu.TenNhaCungCap}  |  NV: {phieu.TenNhanVien}")
                                .Bold().FontSize(12);

                            // Bảng chi tiết sản phẩm
                            stack.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.ConstantColumn(50);
                                    columns.ConstantColumn(80);
                                    columns.ConstantColumn(90);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Sản phẩm").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignCenter().Text("SL").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Đơn giá").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).AlignRight().Text("Tổng tiền").Bold();
                                    header.Cell().Element(CellStyle).Background(Colors.Grey.Lighten3).Text("Ghi chú").Bold();
                                });

                                foreach (var item in phieu.ChiTietNhapKho)
                                {
                                    table.Cell().Element(CellStyle).Text(item.TenSanPham);
                                    table.Cell().Element(CellStyle).AlignCenter().Text(item.SoLuong.ToString());
                                    table.Cell().Element(CellStyle).AlignRight().Text($"{item.GiaNhap:N0} đ");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"{item.SoLuong * item.GiaNhap:N0} đ");
                                    table.Cell().Element(CellStyle).Text(item.GhiChu ?? "");
                                }
                            });

                            // Khoảng cách giữa phiếu
                            stack.Item().PaddingBottom(10);
                        }
                    });

                    page.Footer().AlignCenter().Text($"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            }).GeneratePdf();

            static IContainer CellStyle(IContainer container) =>
                container.PaddingVertical(5).PaddingHorizontal(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
        }
    }


    }