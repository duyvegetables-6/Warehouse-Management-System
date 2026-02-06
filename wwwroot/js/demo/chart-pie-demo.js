document.addEventListener("DOMContentLoaded", function () {
    var pieChartCanvas = document.getElementById("myPieChart");

    if (!pieChartCanvas) {
        console.error("Không tìm thấy phần tử myPieChart! Kiểm tra ID trong HTML.");
        return;
    }

    fetch("/api/thongke/so-luong-theo-danh-muc")
        .then(res => res.json())
        .then(data => {
            console.log("Dữ liệu từ API (Danh Mục):", data);

            var labels = data.map(item => item.TenDanhMuc);
            var values = data.map(item => item.TongSoLuong);

            var ctx = pieChartCanvas.getContext("2d");
            new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: labels,
                    datasets: [{
                        data: values,
                        backgroundColor: ['#4e73df', '#1cc88a', '#36b9cc'],
                    }],
                },
                options: {
                    maintainAspectRatio: false,
                    cutoutPercentage: 70,
                },
            });
        })
        .catch(error => console.error("Lỗi API (Danh Mục):", error));
});
