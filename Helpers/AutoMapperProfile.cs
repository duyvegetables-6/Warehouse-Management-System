using AutoMapper;
using QuanLyKhoHangAkg.Models;
using QuanLyKhoHangAkg.ViewModels;

namespace QuanLyKhoHangAkg.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile() {
            CreateMap<DangKyVM, NhanVien>();
            CreateMap<NhanVien, DangKyVM>();
            //   .ForMember(nv => nv.TenNhanVien, option => option.MapFrom(DangKyVM => DangKyVM.TenNhanVien))
            //  .ReverseMap();
        }
    }
}
