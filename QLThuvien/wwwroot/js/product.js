// wwwroot/js/datphong.js
document.addEventListener('DOMContentLoaded', function () {

    // Tìm tất cả các input giờ bắt đầu
    const timeInputs = document.querySelectorAll('input[type="time"][name="gioBatDau"]');

    timeInputs.forEach(startTimeInput => {
        // Thêm sự kiện 'change' cho mỗi input
        startTimeInput.addEventListener('change', function () {
            try {
                // Tìm input giờ kết thúc tương ứng trong cùng form modal
                const form = this.closest('form');
                if (!form) return;

                const endTimeInput = form.querySelector('input[type="time"][name="gioKetThuc"]');
                if (!endTimeInput) return;

                // Tách giờ và phút từ giá trị input
                const [hours, minutes] = this.value.split(':').map(Number);

                // Tạo một đối tượng Date (chỉ để tính toán thời gian, ngày không quan trọng)
                let endDate = new Date();
                endDate.setHours(hours);
                endDate.setMinutes(minutes);

                // Thêm 1 giờ (thời lượng đặt mặc định)
                endDate.setHours(endDate.getHours() + 1);

                // Định dạng lại thành chuỗi HH:mm
                const endHours = endDate.getHours().toString().padStart(2, '0');
                const endMinutes = endDate.getMinutes().toString().padStart(2, '0');

                const endTimeString = `${endHours}:${endMinutes}`;

                // Chỉ cập nhật nếu giờ kết thúc mới không vượt quá 21:00
                if (endTimeString <= "21:00") {
                    // Chỉ cập nhật nếu người dùng chưa nhập giờ kết thúc HOẶC giờ kết thúc cũ nhỏ hơn giờ bắt đầu mới
                    if (!endTimeInput.value || endTimeInput.value < this.value) {
                        endTimeInput.value = endTimeString;
                    }
                }

                // Đảm bảo giờ kết thúc không thể nhỏ hơn giờ bắt đầu
                endTimeInput.min = this.value;

            } catch (e) {
                console.error("Lỗi xử lý thời gian:", e);
            }
        });
    });
});

