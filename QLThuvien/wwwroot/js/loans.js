document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".preview-fine").forEach(btn => {
        btn.addEventListener("click", async (e) => {
            var id = btn.getAttribute("data-loan");
            if (!id) return;
            try {
                const res = await fetch(`/Loans/PreviewFine?muonTraId=${encodeURIComponent(id)}`);
                const data = await res.json();
                if (data && data.ok) {
                    const span = document.querySelector(".fine-display[data-loan='" + id + "']");
                    if (span) span.textContent = new Intl.NumberFormat('vi-VN').format(data.fine) + " ?";
                } else {
                    alert("Không th? l?y thông tin ti?n ph?t.");
                }
            } catch (ex) {
                console.error(ex);
                alert("L?i khi g?i server.");
            }
        });
    });
});