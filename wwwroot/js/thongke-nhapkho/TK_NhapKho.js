document.addEventListener("DOMContentLoaded", function () {
    var barChartCanvas = document.getElementById("barChartNhapKho");
    let chartInstance = null; // Biến để lưu trữ instance của biểu đồ

    if (!barChartCanvas) {
        console.error("Không tìm thấy phần tử barChartNhapKho! Kiểm tra ID trong HTML.");
        return;
    }

    setupYearDropdown();
    setupMonthDropdown();

    let selectYear = document.getElementById("selectYear");
    let selectMonth = document.getElementById("selectMonth");

    if (selectYear && selectMonth) {
        selectYear.addEventListener("change", fetchStatistics);
        selectMonth.addEventListener("change", fetchStatistics);
    } else {
        console.error("Không tìm thấy selectYear hoặc selectMonth!");
    }

    function setupYearDropdown() {
        let selectYear = document.getElementById("selectYear");
        let currentYear = new Date().getFullYear();

        for (let year = 2020; year <= currentYear + 2; year++) {
            let option = document.createElement("option");
            option.value = year;
            option.textContent = `Năm ${year}`;
            selectYear.appendChild(option);
        }
        selectYear.value = currentYear; // Chọn mặc định năm hiện tại
    }

    function setupMonthDropdown() {
        let selectMonth = document.getElementById("selectMonth");
        selectMonth.value = new Date().getMonth() + 1; // Mặc định là tháng hiện tại
    }

    fetchStatistics();

    async function fetchStatistics() {
        try {
            let selectedYear = document.getElementById("selectYear").value;
            let selectedMonth = document.getElementById("selectMonth").value;

            // Lấy dữ liệu tổng số lần nhập kho
            let responseTongSoLan = await fetch(`/api/TK_NhapKho/tong-so-lan-nhap-kho?year=${selectedYear}&month=${selectedMonth}`);
            if (!responseTongSoLan.ok) {
                throw new Error(`Lỗi khi gọi API tong-so-lan-nhap-kho: ${responseTongSoLan.status}`);
            }
            let tongSoLanData = await responseTongSoLan.json();
            console.log("Phản hồi từ API tong-so-lan-nhap-kho:", tongSoLanData);

            // Lấy dữ liệu tổng số lượng nhập
            let responseTongSoLuong = await fetch(`/api/TK_NhapKho/tong-so-luong-nhap?year=${selectedYear}&month=${selectedMonth}`);
            if (!responseTongSoLuong.ok) {
                throw new Error(`Lỗi khi gọi API tong-so-luong-nhap: ${responseTongSoLuong.status}`);
            }
            let tongSoLuongData = await responseTongSoLuong.json();
            console.log("Phản hồi từ API tong-so-luong-nhap:", tongSoLuongData);

            // Lấy dữ liệu cho biểu đồ
            let response = await fetch(`/api/TK_NhapKho/gia-tri-nhap-kho-theo-ncc?year=${selectedYear}&month=${selectedMonth}`);
            if (!response.ok) {
                throw new Error(`Lỗi khi gọi API gia-tri-nhap-kho-theo-ncc: ${response.status}`);
            }
            let data = await response.json();
            console.log("Phản hồi từ API gia-tri-nhap-kho-theo-ncc:", data);

            // Kiểm tra và cập nhật tổng số lần nhập kho
            const tongSoLanElement = document.getElementById("tongSoLanNhapKho");
            if (tongSoLanElement) {
                if (tongSoLanData && typeof tongSoLanData.TongSoLanNhapKho === "number") {
                    tongSoLanElement.textContent = tongSoLanData.TongSoLanNhapKho;
                } else {
                    tongSoLanElement.textContent = "Không có dữ liệu";
                    console.warn("API tong-so-lan-nhap-kho không trả về dữ liệu hợp lệ.");
                }
            } else {
                console.error("Không tìm thấy phần tử tongSoLanNhapKho!");
            }

            // Kiểm tra và cập nhật tổng số lượng nhập
            const tongSoLuongElement = document.getElementById("tongSoLuongNhap");
            if (tongSoLuongElement) {
                if (tongSoLuongData && typeof tongSoLuongData.TongSoLuongNhap === "number") {
                    tongSoLuongElement.textContent = tongSoLuongData.TongSoLuongNhap;
                } else {
                    tongSoLuongElement.textContent = "Không có dữ liệu";
                    console.warn("API tong-so-luong-nhap không trả về dữ liệu hợp lệ.");
                }
            } else {
                console.error("Không tìm thấy phần tử tongSoLuongNhap!");
            }

            // Hủy biểu đồ cũ nếu tồn tại
            if (chartInstance) {
                chartInstance.destroy();
            }

            // Kiểm tra dữ liệu cho biểu đồ
            if (!data || !Array.isArray(data) || data.length === 0) {
                console.warn("API gia-tri-nhap-kho-theo-ncc không trả về dữ liệu hợp lệ.");
                const barChartContainer = document.getElementById("barChartContainer");
                if (barChartContainer) {
                    barChartContainer.innerHTML = '<p class="text-center text-muted">Không có dữ liệu nhập kho để hiển thị.</p>';
                }
                return;
            }

            let labels = data.map(item => item.TenNhaCungCap);
            let values = data.map(item => item.TongGiaTriNhap);

            var ctx = barChartCanvas.getContext("2d");
            chartInstance = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Giá trị nhập kho',
                        data: values,
                        backgroundColor: ['#4e73df', '#1cc88a', '#36b9cc'],
                    }],
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: {
                            ticks: {
                                autoSkip: false,
                                maxRotation: 45,
                                minRotation: 45,
                            }
                        },
                        y: {
                            beginAtZero: true,
                        }
                    }
                },
            });

        } catch (error) {
            console.error("Lỗi API (Nhập Kho):", error);
            const tongSoLanElement = document.getElementById("tongSoLanNhapKho");
            const tongSoLuongElement = document.getElementById("tongSoLuongNhap");
            if (tongSoLanElement) tongSoLanElement.textContent = "Lỗi khi tải dữ liệu";
            if (tongSoLuongElement) tongSoLuongElement.textContent = "Lỗi khi tải dữ liệu";
            const barChartContainer = document.getElementById("barChartContainer");
            if (barChartContainer) {
                barChartContainer.innerHTML = '<p class="text-center text-danger">Lỗi khi tải dữ liệu biểu đồ.</p>';
            }
        }
    }
});