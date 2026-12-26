// Gợi ý bệnh nhân trong lúc gõ. Dùng cho ô nhập nằm trong thẻ có class goi-y:
//   data-url       địa chỉ WebMethod GoiY
//   data-mo-trang  chọn xong thì mở địa chỉ này kèm BenhNhanId, hoặc
//   data-nut-tim   chọn xong thì điền mã BN vào ô và bấm nút này
$(function () {
    var SO_KY_TU_TOI_THIEU = 2;
    var CHO = 300;      // mili giây

    $('.goi-y').each(function () { ganGoiY($(this)); });

    function ganGoiY(khung) {
        var oNhap = khung.find('input[type="text"]');
        var idBang = oNhap.attr('id') + '_goiY';
        var bang = $('<div class="list-group goi-y-danh-sach shadow d-none" role="listbox"></div>')
            .attr({ id: idBang, 'aria-label': 'Gợi ý bệnh nhân' }).appendTo(khung);
        var henGio = null;
        var yeuCau = null;
        var viTri = -1;     // gợi ý đang được tô bằng phím mũi tên, -1 là chưa có

        // Các thuộc tính này để phần mềm đọc màn hình biết đây là ô có danh sách gợi ý.
        oNhap.attr({ role: 'combobox', 'aria-autocomplete': 'list', 'aria-controls': idBang, 'aria-expanded': 'false' });

        oNhap.on('input', function () {
            dungCho();
            to(-1);
            var tuKhoa = oNhap.val().trim();
            if (tuKhoa.length < SO_KY_TU_TOI_THIEU) {
                dong();
                return;
            }
            // Mỗi phím gõ lại đặt lại đồng hồ, nên chỉ gửi khi đã ngừng gõ.
            henGio = setTimeout(function () { tai(tuKhoa); }, CHO);
        });

        oNhap.on('keydown', function (e) {
            var cacDong = bang.children('[role="option"]');
            var dangMo = !bang.hasClass('d-none');

            if ((e.key === 'ArrowDown' || e.key === 'ArrowUp') && dangMo && cacDong.length > 0) {
                e.preventDefault();     // không cho con trỏ nhảy về đầu hoặc cuối ô
                var buoc = e.key === 'ArrowDown' ? 1 : -1;
                to(viTri === -1 && buoc === -1 ? cacDong.length - 1 : (viTri + buoc + cacDong.length) % cacDong.length);
            } else if (e.key === 'Escape') {
                dungCho();
                dong();
            } else if (e.key === 'Enter') {
                if (dangMo && viTri >= 0) {
                    e.preventDefault();     // không để Enter bấm nút Tìm với từ khóa đang gõ dở
                    chon(cacDong.eq(viTri).data('benhNhan'));
                } else if (khung.data('moTrang')) {
                    e.preventDefault();     // trang này không có nút Tìm, Enter sẽ gửi form vô ích
                }
            }
        });

        oNhap.on('blur', function () {
            dungCho();
            dong();
        });

        // Nhấn chuột vào danh sách làm ô nhập mất focus và danh sách đóng trước khi kịp chọn.
        bang.on('mousedown', function (e) { e.preventDefault(); });
        bang.on('click', '[role="option"]', function () { chon($(this).data('benhNhan')); });

        // Hủy cả yêu cầu đang chạy, để kết quả cũ về trễ không đè lên kết quả mới.
        function dungCho() {
            clearTimeout(henGio);
            if (yeuCau) {
                yeuCau.abort();
                yeuCau = null;
            }
        }

        function tai(tuKhoa) {
            yeuCau = $.ajax({
                url: khung.data('url'),
                type: 'POST',       // từ khóa có thể là tên hoặc số điện thoại, không đưa lên địa chỉ
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                data: JSON.stringify({ tuKhoa: tuKhoa })
            }).done(function (res) {
                if (res.d.Loi) {
                    hienThongBao(res.d.Loi);
                } else {
                    hien(res.d.DanhSach);
                }
            }).fail(function (xhr, lyDo) {
                if (lyDo === 'abort') {
                    return;     // do dungCho hủy, không phải lỗi
                }
                // Hết phiên đăng nhập: mã 401, hoặc bị chuyển tới trang đăng nhập (mã 200 nhưng không phải JSON).
                hienThongBao(xhr.status === 401 || xhr.status === 200
                    ? 'Phiên đăng nhập đã hết. Vui lòng tải lại trang và đăng nhập lại.'
                    : 'Không lấy được gợi ý. Vui lòng thử lại.');
            });
        }

        function hien(danhSach) {
            if (danhSach.length === 0) {
                hienThongBao('Không tìm thấy bệnh nhân phù hợp.');
                return;
            }
            bang.empty();
            $.each(danhSach, function (i, bn) {
                // Dùng text() chứ không ghép chuỗi HTML, để tên có ký tự < không thành thẻ.
                $('<div class="list-group-item list-group-item-action" role="option"></div>')
                    .attr({ id: idBang + '_' + i, 'aria-selected': 'false' })
                    .append($('<div></div>').text(bn.HoTen))
                    .append($('<div class="small opacity-75"></div>').text(bn.MaBN + ' - ' + bn.NgaySinh + ' - ' + bn.SoDienThoai))
                    .data('benhNhan', bn)
                    .appendTo(bang);
            });
            mo();
        }

        function hienThongBao(noiDung) {
            bang.empty().append($('<div class="list-group-item text-muted"></div>').text(noiDung));
            mo();
        }

        function mo() {
            viTri = -1;
            bang.removeClass('d-none').scrollTop(0);
            oNhap.attr('aria-expanded', 'true').removeAttr('aria-activedescendant');
        }

        function dong() {
            to(-1);
            bang.addClass('d-none');
            oNhap.attr('aria-expanded', 'false');
        }

        function to(viTriMoi) {
            viTri = viTriMoi;
            bang.children('[role="option"]').removeClass('active').attr('aria-selected', 'false');
            oNhap.removeAttr('aria-activedescendant');
            if (viTri >= 0) {
                var dongChon = bang.children('[role="option"]').eq(viTri).addClass('active').attr('aria-selected', 'true');
                oNhap.attr('aria-activedescendant', dongChon.attr('id'));
                dongChon[0].scrollIntoView({ block: 'nearest' });
            }
        }

        function chon(benhNhan) {
            dungCho();
            dong();
            if (khung.data('moTrang')) {
                window.location.href = khung.data('moTrang') + benhNhan.BenhNhanId;
            } else {
                oNhap.val(benhNhan.MaBN);
                $(khung.data('nutTim')).trigger('click');
            }
        }
    }
});
