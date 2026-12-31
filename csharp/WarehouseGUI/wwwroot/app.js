/* app.js — Frontend logic for the Warehouse Simulation Dashboard
   All data is fetched from the C# ASP.NET backend via fetch() calls.
   The C++ logic is preserved 1-to-1 in the C# services. */

const API = '/api';

// ─────────────────────────────────────────────────────────────
// ACTION LOG
// ─────────────────────────────────────────────────────────────

function addLog(message, type = 'info') {
    const log = document.getElementById('action-log');
    const now = new Date();
    const h = String(now.getHours()).padStart(2, '0');
    const m = String(now.getMinutes()).padStart(2, '0');
    const s = String(now.getSeconds()).padStart(2, '0');

    const entry = document.createElement('div');
    entry.className = `log-entry log-${type}`;
    entry.innerHTML = `
        <span class="log-time">${h}:${m}:${s}</span>
        <span class="log-text">${escapeHtml(message)}</span>`;

    // Newest logs at the top
    log.prepend(entry);

    // Keep at most 60 entries to avoid memory bloat
    const entries = log.querySelectorAll('.log-entry');
    if (entries.length > 60) entries[entries.length - 1].remove();
}

function clearLog() {
    document.getElementById('action-log').innerHTML = '';
    addLog('Log cleared.', 'info');
}

// ─────────────────────────────────────────────────────────────
// TOAST NOTIFICATIONS
// ─────────────────────────────────────────────────────────────

function showToast(message, type = 'info') {
    document.querySelector('.toast')?.remove();

    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;
    toast.textContent = message;
    document.body.appendChild(toast);

    setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(10px)';
        toast.style.transition = 'all 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 3500);
}

// ─────────────────────────────────────────────────────────────
// MODAL HELPERS
// ─────────────────────────────────────────────────────────────

function openModal(id) {
    // When opening the shipment modal, populate the parent zone dropdown
    if (id === 'shipment-modal') refreshZoneDropdown();
    document.getElementById(id).classList.add('active');
}

function closeModal(id) {
    document.getElementById(id).classList.remove('active');
}

function closeModalOnOverlay(event, id) {
    if (event.target === event.currentTarget) closeModal(id);
}

// ─────────────────────────────────────────────────────────────
// ORDERS — Linked List operations
// ─────────────────────────────────────────────────────────────

async function loadOrders() {
    try {
        const res = await fetch(`${API}/orders`);
        if (!res.ok) throw new Error();
        const orders = await res.json();
        renderOrderQueue(orders);
    } catch {
        addLog('Could not load orders from server.', 'error');
    }
}

function renderOrderQueue(orders) {
    const container = document.getElementById('order-queue');
    const badge     = document.getElementById('order-count');

    badge.textContent = orders.length;

    if (orders.length === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <span class="empty-icon">📭</span>
                <p>No pending orders</p>
            </div>`;
        return;
    }

    container.innerHTML = orders.map((order, idx) => `
        <div class="order-card ${idx === 0 ? 'next-order' : ''}">
            <div class="order-priority">
                ${idx === 0 ? '⚡ PICK NEXT' : `#${idx + 1} in queue`}
            </div>
            <div class="order-customer">${escapeHtml(order.customerName)}</div>
            <div class="order-product">📦 ${escapeHtml(order.requestedProduct)}</div>
            <div class="order-qty">Qty: ${order.quantity}</div>
        </div>`
    ).join('');
}

async function placeOrder() {
    const customerName     = document.getElementById('customer-name').value.trim();
    const requestedProduct = document.getElementById('order-product').value.trim();
    const quantity         = parseInt(document.getElementById('order-qty').value) || 1;

    if (!customerName || !requestedProduct) {
        showToast('Please fill in both fields.', 'warning');
        return;
    }

    try {
        const res = await fetch(`${API}/orders`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ customerName, requestedProduct, quantity })
        });
        const data = await res.json();

        closeModal('order-modal');
        document.getElementById('customer-name').value  = '';
        document.getElementById('order-product').value  = '';

        addLog(`Order placed — ${customerName} requested '${requestedProduct}'`, 'info');
        showToast(`Order queued for ${customerName}!`, 'info');
        await loadOrders();
    } catch {
        showToast('Failed to place order. Is the server running?', 'error');
    }
}

async function processNextOrder() {
    try {
        const res = await fetch(`${API}/orders/process`, { method: 'POST' });
        const data = await res.json();

        if (data.success) {
            addLog(data.message, 'success');
            showToast(data.message, 'success');
        } else {
            addLog(data.message || 'No pending orders.', 'warning');
            showToast(data.message || 'No pending orders.', 'warning');
        }

        await loadOrders();
        await loadWarehouse();  // Refresh tree to show updated quantity
    } catch {
        addLog('Failed to process order. Is the server running?', 'error');
        showToast('Server error. Try again.', 'error');
    }
}

// ─────────────────────────────────────────────────────────────
// WAREHOUSE — Binary Tree operations
// ─────────────────────────────────────────────────────────────

async function loadWarehouse() {
    try {
        const res = await fetch(`${API}/warehouse`);
        if (!res.ok) throw new Error();
        const tree = await res.json();
        renderWarehouseTree(tree);
    } catch {
        addLog('Could not load warehouse data from server.', 'error');
    }
}

function renderWarehouseTree(rootNode) {
    const container = document.getElementById('warehouse-tree');
    const badge     = document.getElementById('zone-count');

    if (!rootNode) {
        container.innerHTML = `
            <div class="empty-state">
                <span class="empty-icon">🏗️</span>
                <p>No zones added yet</p>
                <small>Add a shipment to build the warehouse</small>
            </div>`;
        badge.textContent = '0 zones';
        return;
    }

    // Count total nodes so the badge is accurate
    let count = 0;
    function countNodes(n) {
        if (!n) return;
        count++;
        countNodes(n.left);
        countNodes(n.right);
    }
    countNodes(rootNode);
    badge.textContent = `${count} zone${count !== 1 ? 's' : ''}`;

    container.innerHTML = '';
    container.appendChild(buildTreeElement(rootNode));
}

// Recursively constructs the visual tree DOM
function buildTreeElement(node) {
    if (!node) return document.createDocumentFragment();

    const wrapper = document.createElement('div');
    wrapper.className = 'tree-node';

    const inStock = node.quantity > 0;
    const card = document.createElement('div');
    card.className = `zone-card ${inStock ? 'in-stock' : 'out-stock'}`;
    card.innerHTML = `
        <span class="zone-name">📍 ${escapeHtml(node.zoneName)}</span>
        <span class="zone-product">${escapeHtml(node.productName)}</span>
        <span class="zone-qty ${inStock ? 'qty-ok' : 'qty-zero'}">Qty: ${node.quantity}</span>`;
    wrapper.appendChild(card);

    // Add children if they exist
    if (node.left || node.right) {
        const children = document.createElement('div');
        children.className = 'tree-children';

        if (node.left) {
            const lbl = document.createElement('div');
            lbl.className = 'tree-branch-label';
            lbl.textContent = '← Left';
            children.appendChild(lbl);
            children.appendChild(buildTreeElement(node.left));
        }

        if (node.right) {
            const lbl = document.createElement('div');
            lbl.className = 'tree-branch-label';
            lbl.textContent = 'Right →';
            if (node.left) lbl.style.marginTop = '6px';
            children.appendChild(lbl);
            children.appendChild(buildTreeElement(node.right));
        }

        wrapper.appendChild(children);
    }

    return wrapper;
}

// Populate the Parent Zone dropdown in the Add Shipment modal
async function refreshZoneDropdown() {
    try {
        const res   = await fetch(`${API}/warehouse/zones`);
        const zones = await res.json();

        const select        = document.getElementById('parent-zone');
        const parentSection = document.getElementById('parent-section');

        select.innerHTML = '<option value="">-- Select Parent Zone --</option>';
        zones.forEach(name => {
            const opt = document.createElement('option');
            opt.value       = name;
            opt.textContent = name;
            select.appendChild(opt);
        });

        // If no zones exist yet, hide the parent/direction controls
        // (the first zone is always the root — same as C++ base case)
        parentSection.style.display = zones.length === 0 ? 'none' : 'block';
    } catch {
        addLog('Could not load zone list for dropdown.', 'error');
    }
}

async function addShipment() {
    const zoneName     = document.getElementById('zone-name').value.trim();
    const productName  = document.getElementById('product-name').value.trim();
    const qty          = parseInt(document.getElementById('product-qty').value) || 0;
    const parentZone   = document.getElementById('parent-zone').value;
    const directionEl  = document.querySelector('input[name="direction"]:checked');
    const direction    = directionEl?.value ?? null;

    if (!zoneName || !productName) {
        showToast('Zone name and product name are required.', 'warning');
        return;
    }

    try {
        const res = await fetch(`${API}/warehouse/zone`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                zoneName,
                productName,
                quantity: qty,
                parentZoneName: parentZone || null,
                direction: direction
            })
        });

        const data = await res.json();

        if (res.ok) {
            closeModal('shipment-modal');
            // Clear inputs for next use
            document.getElementById('zone-name').value    = '';
            document.getElementById('product-name').value = '';
            document.getElementById('product-qty').value  = '';
            if (directionEl) directionEl.checked = false;

            addLog(data.message, 'success');
            showToast(data.message, 'success');
            await loadWarehouse();
        } else {
            showToast(data.message, 'error');
            addLog(data.message, 'error');
        }
    } catch {
        addLog('Failed to add zone. Is the server running?', 'error');
        showToast('Server error. Try again.', 'error');
    }
}

// ─────────────────────────────────────────────────────────────
// UTILITIES
// ─────────────────────────────────────────────────────────────

// Prevent XSS when rendering user-provided text in the DOM
function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// ─────────────────────────────────────────────────────────────
// INIT
// ─────────────────────────────────────────────────────────────

window.addEventListener('load', async () => {
    addLog('Warehouse system initialized. Ready.', 'info');
    await loadOrders();
    await loadWarehouse();
});
