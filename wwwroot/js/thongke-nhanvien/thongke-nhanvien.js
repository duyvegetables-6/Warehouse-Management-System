document.addEventListener("DOMContentLoaded", function () {
    fetch("/api/ThongKeNhanVien/so-luong-nhap-xuat")
        .then(response => response.json())
        .then(data => {
            if (data.length > 0) {
                hienThiBieuDo(data);
            }
        });

    fetch("/api/ThongKeNhanVien/nhan-vien-xuat-kho-nhieu-nhat")
        .then(response => response.json())
        .then(data => {
            if (data) {
                document.getElementById("nhanVienNhapXuatNhieuNhat").innerText = `${data.HoTen} (${data.TongSoLuong} sản phẩm)`;
            }
        });

    fetch("/api/ThongKeNhanVien/nhan-vien-nhap-kho-nhieu-nhat")
        .then(response => response.json())
        .then(data => {
            if (data) {
                document.getElementById("nhanVienNhapKhoNhieuNhat").innerText = `${data.HoTen} (${data.TongNhapKho} sản phẩm)`;
            }
        });
    fetch("/api/ThongKeNhanVien/so-nhan-vien-hieu-luc")
        .then(response => response.json())
        .then(data => {
            if (data && typeof data.SoNhanVienHieuLuc === "number") {
                document.getElementById("soNhanVienHieuLuc").innerText = `${data.SoNhanVienHieuLuc} nhân viên`;
            }
        });

});

function hienThiBieuDo(data) {
    const labels = data.map(item => item.HoTen);
    const nhapKhoData = data.map(item => item.TongNhapKho || 0);
    const xuatKhoData = data.map(item => item.TongXuatKho || 0);

    const ctx = document.getElementById("bieuDoNhanVien").getContext("2d");
    new Chart(ctx, {
        type: "bar",
        data: {
            labels: labels,
            datasets: [
                {
                    label: "Nhập kho",
                    data: nhapKhoData,
                    backgroundColor: "rgba(54, 162, 235, 0.6)",
                },
                {
                    label: "Xuất kho",
                    data: xuatKhoData,
                    backgroundColor: "rgba(255, 99, 132, 0.6)",
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { position: "top" },
                title: { display: true, text: "Số lượng nhập/xuất kho theo nhân viên" }
            },
            scales: {
                x: {
                    ticks: {
                        autoSkip: false, 
                        maxRotation: 45, 
                        minRotation: 45
                    }
                },
                y: { beginAtZero: true }
            }
        }
    });
}
