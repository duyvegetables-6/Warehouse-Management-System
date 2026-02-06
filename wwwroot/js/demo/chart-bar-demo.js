document.addEventListener("DOMContentLoaded", function () {
    fetch("/api/thongke/so-luong-theo-danh-muc")
        .then(res => res.json())
        .then(data => {
            console.log("Dữ liệu nhận từ API:", data); // Debug API

            var labels = data.map(item => item.TenDanhMuc);
            var values = data.map(item => item.TongSoLuong);

            console.log("Labels:", labels);
            console.log("Values:", values);

            var barChartCanvas = document.getElementById("myBarChart");

            if (!barChartCanvas) {
                console.error("Không tìm thấy phần tử myBarChart! Kiểm tra ID trong HTML.");
                return;
            }

            var ctx = barChartCanvas.getContext("2d");
            new Chart(ctx, {
                type: "bar",
                data: {
                    labels: labels,
                    datasets: [{
                        label: "Số lượng tồn kho",
                        data: values,
                        backgroundColor: ["#4e73df", "#1cc88a", "#36b9cc", "#f6c23e"],
                        borderColor: ["#4e73df", "#1cc88a", "#36b9cc", "#f6c23e"],
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            });
        })
        .catch(error => console.error("Lỗi API:", error));
});
