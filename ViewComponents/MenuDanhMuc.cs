using Microsoft.AspNetCore.Mvc;
using QuanLyKhoHangAkg.Data;
using QuanLyKhoHangAkg.ViewModels;


namespace QLKH.ViewComponents
{
    public class MenuDanhMuc : ViewComponent
    {
        private readonly QuanLyKhoHangDbContext db;

        public MenuDanhMuc(QuanLyKhoHangDbContext context) => db = context;

        public IViewComponentResult Invoke()
        {
            var data = db.DanhMucs.Select(dm => new MnDanhMuc
            {
                MaDanhMuc = dm.MaDanhMuc,
                TenDanhMuc = dm.TenDanhMuc,
                Dem = dm.SanPhams.Count
            });
            return View("MenuDanhMuc",data);

        }
    }
}
