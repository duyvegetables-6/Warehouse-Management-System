// Khởi tạo DataTable với cấu hình ngôn ngữ
$(document).ready(function () {
    $('#dataTable').DataTable({
        "language": {
            "emptyTable": "Không có dữ liệu", // Khi bảng không có dữ liệu
            "zeroRecords": "Không tìm thấy bản ghi nào phù hợp", // Khi tìm kiếm không có kết quả
            "info": "Hiển thị _START_ đến _END_ của _TOTAL_ mục",
            "infoEmpty": "Không có dữ liệu để hiển thị",
            "lengthMenu": "Hiển thị _MENU_ mục",
            "search": "Tìm kiếm:",
            "paginate": {
                "first": "Đầu tiên",
                "last": "Cuối cùng",
                "next": "Tiếp",
                "previous": "Trước"
            }
        }
    });
});
