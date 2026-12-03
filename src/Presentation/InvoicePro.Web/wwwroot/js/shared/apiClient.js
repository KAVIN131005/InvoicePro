// Reusable AJAX fetch wrapper using centralized headers
export async function fetchJson(url) {
    const response = await fetch(url, {
        headers: {
            "X-Requested-With": "XMLHttpRequest",
            "Accept": "application/json"
        }
    });
    if (!response.ok) {
        throw new Error(`HTTP ${response.status}`);
    }
    return await response.json();
}
