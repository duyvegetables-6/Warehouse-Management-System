document.addEventListener("DOMContentLoaded", function () {
    fetch("/api/thongke/tong-quan")
        .then(response => {
            if (!response.ok) throw new Error(`HTTP error! Status: ${response.status}`);
            return response.json();
        })
        .then(data => {
            console.log("Dữ liệu từ API (Tổng quan):", data);
            document.getElementById("tongSoLuong").textContent = data.TongSoLuong || 0;
            document.getElementById("tongDanhMuc").textContent = data.TongDanhMuc || 0;
            document.getElementById("tongNhaCungCap").textContent = data.TongNhaCungCap || 0;
        })
        .catch(error => console.error("Lỗi API (Tổng quan):", error));
});