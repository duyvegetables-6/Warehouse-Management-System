
fetch("https://localhost:7187/api/thongke") // Thay bằng API thực tế
        .then(response => {
        console.log("Response:", response);
    return response.text(); // Lấy dữ liệu dưới dạng text
        })
        .then(data => {
        console.log("Dữ liệu từ API:", data);

            // Kiểm tra nếu dữ liệu bắt đầu bằng dấu '<', có thể là HTML lỗi
    if (data.trim().startsWith("<")) {
        console.error("Lỗi: API trả về HTML thay vì JSON.");
    return;
            }

    try {
                const jsonData = JSON.parse(data); // Chuyển về JSON
    document.getElementById("tongSoLuong").textContent = jsonData.tongSoLuong;
    document.getElementById("tongDanhMuc").textContent = jsonData.tongDanhMuc;
    document.getElementById("tongNhaCungCap").textContent = jsonData.tongNhaCungCap;
            } catch (error) {
        console.error("Lỗi khi parse JSON:", error);
            }
        })
        .catch(error => console.error("Lỗi khi lấy dữ liệu:", error));

