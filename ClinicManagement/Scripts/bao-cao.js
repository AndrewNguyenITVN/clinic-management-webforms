// Trang báo cáo: gọi WebMethod lấy số liệu rồi vẽ lại biểu đồ, không tải lại trang.
$(function () {
    var MAU = '#0d6efd';    // màu chính của Bootstrap; mỗi biểu đồ chỉ có một chuỗi số liệu nên chỉ cần một màu
    var bieuDoNgay = taoBieuDo('bieuDoNgay', 'line');
    var bieuDoKhoa = taoBieuDo('bieuDoKhoa', 'bar');

    $('#btnXem').on('click', taiSoLieu);
    taiSoLieu();

    function taiSoLieu() {
        // Khóa nút trong lúc chờ, để kết quả cũ về trễ không đè lên kết quả mới.
        $('#btnXem').prop('disabled', true);
        $('#thongBaoLoi').addClass('d-none');

        $.ajax({
            url: $('#baoCao').data('url'),
            type: 'POST',
            contentType: 'application/json; charset=utf-8',     // thiếu dòng này thì ASP.NET không chạy WebMethod
            dataType: 'json',
            data: JSON.stringify({ tuNgay: $('#txtTuNgay').val(), denNgay: $('#txtDenNgay').val() })
        }).done(function (res) {
            // ASP.NET bọc kết quả của WebMethod trong thuộc tính d.
            if (res.d.Loi) {
                hienLoi(res.d.Loi);
            } else {
                hienSoLieu(res.d.SoLieu);
            }
        }).fail(function (xhr) {
            // Hết phiên đăng nhập: nhận mã 401, hoặc bị chuyển tới trang đăng nhập (mã 200 nhưng không phải JSON).
            hienLoi(xhr.status === 401 || xhr.status === 200
                ? 'Phiên đăng nhập đã hết. Vui lòng tải lại trang và đăng nhập lại.'
                : 'Không lấy được số liệu. Vui lòng thử lại.');
        }).always(function () {
            $('#btnXem').prop('disabled', false);
        });
    }

    function hienSoLieu(soLieu) {
        var tong = 0;
        $.each(soLieu.TheoNgay, function (i, ngay) { tong += ngay.SoLuot; });
        $('#tongSoLuot').text(tong === 0
            ? 'Không có lượt khám nào trong khoảng ngày này.'
            : 'Tổng số ' + tong.toLocaleString('vi-VN') + ' lượt khám, không tính lượt đã hủy.');

        // Nhiều ngày thì bỏ chấm tròn cho đỡ rối; ít ngày thì cần chấm, vì một điểm không vẽ được thành đường.
        bieuDoNgay.data.datasets[0].pointRadius = soLieu.TheoNgay.length > 31 ? 0 : 4;
        capNhat(bieuDoNgay, soLieu.TheoNgay);
        capNhat(bieuDoKhoa, soLieu.TheoKhoa);
        hienBangThuoc(soLieu.TopThuoc);
    }

    function capNhat(bieuDo, danhSach) {
        bieuDo.data.labels = $.map(danhSach, function (x) { return x.Nhan; });
        bieuDo.data.datasets[0].data = $.map(danhSach, function (x) { return x.SoLuot; });
        bieuDo.update();
    }

    function hienBangThuoc(danhSach) {
        var $bang = $('#bangThuoc').empty();
        if (danhSach.length === 0) {
            $bang.append($('<tr>').append($('<td colspan="3" class="text-muted">').text('Không có đơn thuốc nào.')));
        }
        $.each(danhSach, function (i, thuoc) {
            // Dùng text() thay vì ghép chuỗi HTML, để tên thuốc không thể chứa mã độc.
            $bang.append($('<tr>').append(
                $('<td>').text(thuoc.TenThuoc),
                $('<td class="text-end">').text(thuoc.SoDon),
                $('<td class="text-end">').text(thuoc.TongSoLuong.toLocaleString('vi-VN') + ' ' + thuoc.DonViTinh.toLowerCase())));
        });
    }

    function hienLoi(noiDung) {
        $('#thongBaoLoi').text(noiDung).removeClass('d-none');
    }

    function taoBieuDo(id, loai) {
        return new Chart(document.getElementById(id), {
            type: loai,
            data: {
                labels: [],
                datasets: [{ label: 'Số lượt khám', data: [], borderColor: MAU, backgroundColor: MAU, borderWidth: 2, maxBarThickness: 60, borderRadius: 4 }]
            },
            options: {
                maintainAspectRatio: false,                     // cao theo khung chứa, không theo tỉ lệ
                animation: false,                               // biểu đồ tạo lúc chưa có số liệu, để hiệu ứng thì khoảng 1 giây đầu hình bị méo
                interaction: { mode: 'index', intersect: false },   // rê chuột gần điểm nào hiện số của điểm đó
                plugins: { legend: { display: false } },
                scales: {
                    x: {
                        grid: { display: false },
                        ticks: {
                            maxRotation: 0,
                            autoSkipPadding: 16,
                            callback: function (giaTri) {
                                var nhan = this.getLabelForValue(giaTri);
                                return loai === 'line' ? nhan.substring(0, 5) : nhan;   // ngày chỉ hiện dd/MM cho gọn
                            }
                        }
                    },
                    y: { beginAtZero: true, ticks: { precision: 0 } }   // số lượt là số nguyên
                }
            }
        });
    }
});
