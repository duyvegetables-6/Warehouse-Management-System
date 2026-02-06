using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using QuanLyKhoHangAkg.Models;

namespace QuanLyKhoHangAkg.Data;

public partial class QuanLyKhoHangDbContext : DbContext
{
    public QuanLyKhoHangDbContext()
    {
    }

    public QuanLyKhoHangDbContext(DbContextOptions<QuanLyKhoHangDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietNhapKho> ChiTietNhapKhos { get; set; }

    public virtual DbSet<ChiTietXuatKho> ChiTietXuatKhos { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<HoatDongNhanVien> HoatDongNhanViens { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<NhapKho> NhapKhos { get; set; }

    public virtual DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<XuatKho> XuatKhos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=MayTinhCuaDuy; Initial Catalog=QuanLyKhoHang;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietNhapKho>(entity =>
        {
            entity.HasKey(e => new { e.MaNhapKho, e.MaSanPham }).HasName("PK__ChiTietN__7FCC5D120B541ED6");

            entity.HasOne(d => d.MaNhapKhoNavigation).WithMany(p => p.ChiTietNhapKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietNhapKho_NhapKho");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietNhapKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietNhapKho_SanPham");
        });

        modelBuilder.Entity<ChiTietXuatKho>(entity =>
        {
            entity.HasKey(e => new { e.MaXuatKho, e.MaSanPham }).HasName("PK__ChiTietX__37E642ACE2781B3A");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietXuatKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietXuatKho_SanPham");

            entity.HasOne(d => d.MaXuatKhoNavigation).WithMany(p => p.ChiTietXuatKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietXuatKho_XuatKho");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.MaDanhMuc).HasName("PK__DanhMuc__B37508875D5374C2");
        });

        modelBuilder.Entity<HoatDongNhanVien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HoatDong__3214EC07530D31EA");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.HoatDongNhanViens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoatDongN__MaNha__2EA5EC27");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKhachHang).HasName("PK__KhachHan__88D2F0E5EAFB4260");

            entity.Property(e => e.LoaiKhachHang).HasDefaultValue("Cá nhân");
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.HasKey(e => e.MaNhaCungCap).HasName("PK__NhaCungC__53DA92052C406780");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien).HasName("PK__NhanVien__77B2CA470C5FDB66");

            entity.Property(e => e.HieuLuc).HasDefaultValue(true);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<NhapKho>(entity =>
        {
            entity.HasKey(e => e.MaNhapKho).HasName("PK__NhapKho__B06029509AEB1ADC");

            entity.Property(e => e.NgayNhap).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.MaNhaCungCapNavigation).WithMany(p => p.NhapKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NhapKho_NhaCungCap");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.NhapKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NhapKho_NhanVien");
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Password__3214EC0783828B43");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SanPham__FAC7442D04FE59EF");

            entity.Property(e => e.SoLuongTon).HasDefaultValue(0);

            entity.HasOne(d => d.MaDanhMucNavigation).WithMany(p => p.SanPhams)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPham__MaDanhM__0C85DE4D");

            entity.HasOne(d => d.MaNhaCungCapNavigation).WithMany(p => p.SanPhams)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPham__MaNhaCu__0D7A0286");
        });

        modelBuilder.Entity<XuatKho>(entity =>
        {
            entity.HasKey(e => e.MaXuatKho).HasName("PK__XuatKho__F84A36EE24C1FCDF");

            entity.Property(e => e.NgayXuat).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.XuatKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XuatKho_KhachHang");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.XuatKhos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_XuatKho_NhanVien");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
