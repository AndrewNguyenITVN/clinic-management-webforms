// Dùng cho trang có UpdatePanel:
//   - khóa các nút trong lúc chờ máy chủ
//   - xong thì đặt con trỏ vào ô có data-nhap-tiep, và cuộn tới thông báo nếu có
//   - báo lỗi khi máy chủ trả về lỗi; nếu không, người dùng bấm nút mà không thấy gì xảy ra
$(function () {
    // Bộ script MsAjax của template thiếu các câu này nên tự hỏng khi gặp lỗi. Người dùng không thấy chúng.
    Sys.WebForms.Res = Sys.WebForms.Res || {
        PRM_ServerError: 'HTTP {0}',
        PRM_TimeoutError: 'Timeout',
        PRM_ParserError: '{0}',
        PRM_ParserErrorDetails: '{0} {1}'
    };

    var nutDangKhoa = $();
    var quanLy = Sys.WebForms.PageRequestManager.getInstance();

    // Bấm Lưu đơn thuốc khi dòng vừa thêm chưa về tới trình duyệt thì đơn sẽ thiếu dòng đó.
    quanLy.add_beginRequest(function () {
        nutDangKhoa = $('main input[type="submit"]:enabled').prop('disabled', true);
    });

    quanLy.add_endRequest(function (sender, args) {
        nutDangKhoa.prop('disabled', false);

        var loi = args.get_error();
        if (loi) {
            args.set_errorHandled(true);
            hienLoi(taoNoiDung(loi.httpStatusCode, args.get_response()));
        } else {
            // Không dùng Focus() trong code C#: hàm đó luôn cuộn trang để kéo ô nhập về mép dưới màn hình.
            $('main [data-nhap-tiep]').each(function () { this.focus({ preventScroll: true }); });
        }

        // Thông báo nằm ở đầu trang, còn người dùng đang ở chỗ vừa bấm nên có thể không thấy.
        var thongBao = $('#updThongBao .alert')[0];
        if (thongBao) {
            thongBao.scrollIntoView({ block: 'center' });
        }
    });

    function taoNoiDung(maHttp, phanHoi) {
        if (maHttp === 400) {
            return 'Nội dung có thẻ HTML như <b> nên bị chặn. Vui lòng sửa lại rồi bấm lần nữa.';
        }
        if (maHttp === 500) {
            // Máy chủ trả về nguyên trang Loi.aspx, trong đó có mã lỗi đã ghi vào log.
            var maLoi = $('<div>').append($.parseHTML(phanHoi.get_responseData())).find('#maLoi').text();
            return 'Có lỗi xảy ra, thao tác vừa rồi chưa được thực hiện. Vui lòng thử lại. Nếu vẫn lỗi, hãy đọc mã '
                + maLoi + ' cho quản trị viên.';
        }
        return 'Không nhận được trả lời từ máy chủ. Vui lòng kiểm tra mạng rồi thử lại.';
    }

    // Đặt vào đúng chỗ thông báo của Site.Master, nên lần bấm thành công kế tiếp sẽ tự xóa.
    function hienLoi(noiDung) {
        var hop = $('<div class="alert alert-dismissible alert-danger" role="alert"></div>')
            .text(noiDung)      // text() nên nội dung không thể thành mã HTML
            .append('<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Đóng"></button>');
        $('#updThongBao').empty().append(hop);
    }
});
