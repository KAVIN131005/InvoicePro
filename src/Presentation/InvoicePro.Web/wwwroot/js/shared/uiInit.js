import { APP_CONSTANTS } from "../constants/app.constants.js";
import { UI_MESSAGES } from "../constants/ui.messages.js";

function applyTheme(theme) {
    document.documentElement.setAttribute("data-theme", theme);
    localStorage.setItem(APP_CONSTANTS.THEME_STORAGE_KEY, theme);
    const icon = document.getElementById("themeToggleIcon");
    if (icon) {
        icon.className = theme === APP_CONSTANTS.THEME_DARK
            ? "bi bi-sun-fill"
            : "bi bi-moon-stars-fill";
    }
}

document.addEventListener("DOMContentLoaded", () => {
    const savedTheme = localStorage.getItem(APP_CONSTANTS.THEME_STORAGE_KEY) || APP_CONSTANTS.THEME_LIGHT;
    applyTheme(savedTheme);

    const toggleBtn = document.getElementById("themeToggleBtn");
    if (toggleBtn) {
        toggleBtn.addEventListener("click", () => {
            const current = document.documentElement.getAttribute("data-theme") || APP_CONSTANTS.THEME_LIGHT;
            applyTheme(current === APP_CONSTANTS.THEME_LIGHT ? APP_CONSTANTS.THEME_DARK : APP_CONSTANTS.THEME_LIGHT);
        });
    }

    const sidebarToggle = document.getElementById("sidebarToggleBtn");
    const sidebar = document.getElementById("appSidebar");
    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener("click", () => sidebar.classList.toggle("show"));
    }

    if (window.jQuery && $.fn.DataTable) {
        $(".js-datatable").DataTable({ pageLength: APP_CONSTANTS.DEFAULT_PAGE_SIZE });
    }

    if (window.jQuery && $.fn.select2) {
        $(".js-select2").select2({ width: "100%" });
    }

    if (window.flatpickr) {
        flatpickr(".js-datepicker", { dateFormat: "Y-m-d" });
    }

    document.querySelectorAll(".js-confirm-delete").forEach(form => {
        form.addEventListener("submit", (e) => {
            e.preventDefault();
            if (!window.Swal) {
                form.submit();
                return;
            }
            Swal.fire({
                title: UI_MESSAGES.CONFIRM_DELETE_TITLE,
                text: UI_MESSAGES.CONFIRM_DELETE_TEXT,
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: UI_MESSAGES.CONFIRM_DELETE_BTN,
                cancelButtonText: UI_MESSAGES.CANCEL_BTN
            }).then(res => {
                if (res.isConfirmed) form.submit();
            });
        });
    });
});
