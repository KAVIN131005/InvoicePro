import { APP_CONSTANTS } from "../constants/app.constants.js";
import { API_ROUTES } from "../constants/api.routes.js";
import { UI_MESSAGES } from "../constants/ui.messages.js";
import { fetchJson } from "../shared/apiClient.js";

function debounce(fn, delay) {
    let timer;
    return (...args) => {
        clearTimeout(timer);
        timer = setTimeout(() => fn(...args), delay);
    };
}

export function initLiveSearch(inputId, tableBodyId, endpointKey, rowRenderer) {
    const input = document.getElementById(inputId);
    const tbody = document.getElementById(tableBodyId);
    if (!input || !tbody) return;

    const runSearch = debounce(async () => {
        const q = encodeURIComponent(input.value.trim());
        try {
            const items = await fetchJson(`${API_ROUTES[endpointKey]}?q=${q}`);
            if (!items || items.length === 0) {
                tbody.innerHTML = `<tr><td colspan="6" class="text-center text-muted">${UI_MESSAGES.SEARCH_NO_RESULTS}</td></tr>`;
                return;
            }
            tbody.innerHTML = items.map(rowRenderer).join("");
        } catch {
            tbody.innerHTML = `<tr><td colspan="6" class="text-center text-danger">${UI_MESSAGES.SEARCH_ERROR}</td></tr>`;
        }
    }, APP_CONSTANTS.DEBOUNCE_DELAY_MS);

    input.addEventListener("input", runSearch);
}

window.InvoiceProSearch = { initLiveSearch, APP_CONSTANTS };
