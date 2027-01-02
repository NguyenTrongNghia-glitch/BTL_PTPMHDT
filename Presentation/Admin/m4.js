// Dữ liệu mẫu, chưa nối database. Tải lại trang là mất thay đổi.
let CHATS = [
    {
        id: 'CHAT-01',
        customer: 'Phạm Quỳnh Anh',
        initials: 'QA',
        email: 'quynhanh.pham@gmail.com',
        phone: '0912 345 678',
        lastMsg: 'Cho em hỏi Sunset Beach Villa còn trống 04/01 không ạ?',
        time: '18:20',
        status: 'need_support',
        orders: [
            { id: '#17', homestay: 'Sunset Beach Villa', date: '09/01 → 11/01/2027', total: 6400000, status: 'Đã xác nhận' },
            { id: '#14', homestay: 'Blue Ocean Apartment', date: '26/12 → 29/12/2026', total: 5700000, status: 'Đã hoàn thành' },
        ],
        messages: [
            { sender: 'customer', text: 'Chào shop, em muốn đặt Sunset Beach Villa ngày 04/01 đến 06/01/2027.', time: '18:15' },
            { sender: 'ai', text: 'Dạ chào chị Quỳnh Anh! Em kiểm tra thấy Sunset Beach Villa đang có đơn chờ xác nhận từ 04/01 → 07/01. Em đã chuyển Admin hỗ trợ chị ngay ạ.', time: '18:16' },
            { sender: 'customer', text: 'Cho em hỏi Sunset Beach Villa còn trống 04/01 không ạ?', time: '18:20' },
        ]
    },
    {
        id: 'CHAT-02',
        customer: 'Nguyễn Trọng Nghĩa',
        initials: 'TN',
        email: 'nghianguyen1006d@gmail.com',
        phone: '0939 892 963',
        lastMsg: 'AI: Bạn có thể nhập mã TET2027 để giảm 15% tối đa 500.000đ.',
        time: '17:52',
        status: 'ai_reply',
        orders: [
            { id: '#19', homestay: 'Family Garden House', date: '03/01 → 05/01/2027', total: 3600000, status: 'Đã xác nhận' },
            { id: '#18', homestay: 'Sunset Beach Villa', date: '04/01 → 07/01/2027', total: 9600000, status: 'Chờ xác nhận' },
        ],
        messages: [
            { sender: 'customer', text: 'Hệ thống có mã giảm giá nào đang áp dụng cho tháng 1 không?', time: '17:50' },
            { sender: 'ai', text: 'Dạ hiện có mã TET2027 (giảm 15% tối đa 500.000đ cho đơn từ 1.500.000đ) và CHAOHE300 (giảm 300.000đ cho đơn từ 2.000.000đ) ạ!', time: '17:52' },
        ]
    },
    {
        id: 'CHAT-03',
        customer: 'Phạm Thị Hồng Tươi',
        initials: 'HT',
        email: 'hongtuoi.pham@gmail.com',
        phone: '0987 654 321',
        lastMsg: 'Em muốn hủy đơn #16 vì có việc đột xuất ạ.',
        time: '17:30',
        status: 'need_support',
        orders: [
            { id: '#16', homestay: 'An Nhien Homestay', date: '02/01 → 04/01/2027', total: 2600000, status: 'Chờ xác nhận' },
        ],
        messages: [
            { sender: 'customer', text: 'Em muốn hủy đơn #16 vì có việc đột xuất ạ.', time: '17:30' },
            { sender: 'ai', text: 'Em đã ghi nhận yêu cầu hủy đơn #16 và gắn cờ Cần hỗ trợ để Admin duyệt nhanh nhất ạ.', time: '17:31' },
        ]
    },
    {
        id: 'CHAT-04',
        customer: 'Trần Thị Bình',
        initials: 'TB',
        email: 'binhtran.vungtau@gmail.com',
        phone: '0903 111 222',
        lastMsg: 'Cảm ơn admin đã gửi hóa đơn nhé!',
        time: '16:15',
        status: 'resolved',
        orders: [
            { id: '#15', homestay: 'Blue Ocean Apartment', date: '06/01 → 08/01/2027', total: 3800000, status: 'Đã hoàn thành' },
        ],
        messages: [
            { sender: 'customer', text: 'Bên mình có xuất hóa đơn cho đơn #15 không ạ?', time: '16:02' },
            { sender: 'admin', text: 'Dạ chào chị Bình, em đã gửi hóa đơn thanh toán vào email binhtran.vungtau@gmail.com rồi ạ.', time: '16:10' },
            { sender: 'customer', text: 'Cảm ơn admin đã gửi hóa đơn nhé!', time: '16:15' },
        ]
    }
];

// =========================================================================
// 2. TRẠNG THÁI & TIỆN ÍCH
// =========================================================================
let state = {
    selectedChatId: 'CHAT-01',
    chatFilter: 'all',
    chatSearch: '',
};

const fmtMoney = (n) => Number(n || 0).toLocaleString('vi-VN') + ' đ';
const esc = (s) => String(s).replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);
function showToast(msg, type = 'success') {
    const colors = { success: 'bg-emerald-600 text-white', error: 'bg-rose-600 text-white', warning: 'bg-amber-500 text-white', info: 'bg-brand text-white' };
    const el = document.createElement('div');
    el.className = `${colors[type] || colors.info} px-4 py-3 rounded-xl shadow-lg text-xs font-semibold flex items-center gap-2 transition-all duration-300`;
    el.innerHTML = `<span class="flex-1">${msg}</span><button type="button" onclick="this.parentElement.remove()" class="font-bold opacity-80 hover:opacity-100">×</button>`;
    document.getElementById('toastContainer').appendChild(el);
    setTimeout(() => { el.style.opacity = '0'; setTimeout(() => el.remove(), 300); }, 3500);
}

// =========================================================================
// 3. CHAT AI (ADMIN)
// =========================================================================
function sendAdminReply() {
    const input = document.getElementById('adminChatInput');
    const text = (input?.value || '').trim();
    if (!text) return;
    const chat = CHATS.find(c => c.id === state.selectedChatId);
    if (chat) {
        chat.messages.push({ sender: 'admin', text, time: '18:27' });
        chat.lastMsg = 'Admin: ' + text; chat.time = '18:27';
        showToast('Đã gửi tin nhắn cho khách hàng.', 'success');
        render();
    }
}

function changeChatStatus(st) {
    const chat = CHATS.find(c => c.id === state.selectedChatId);
    if (chat) { chat.status = st; showToast('Đã cập nhật trạng thái cuộc trò chuyện.', 'info'); render(); }
}

function renderChatPage() {
    const meta = {
        ai_reply: { label: 'AI đang trả lời', cls: 'bg-brand-light text-brand' },
        need_support: { label: 'Cần hỗ trợ', cls: 'bg-rose-100 text-rose-700' },
        resolved: { label: 'Đã xử lý', cls: 'bg-emerald-100 text-emerald-700' },
    };
    const needCount = CHATS.filter(c => c.status === 'need_support').length;
    const badgeEl = document.getElementById('sidebarNeedSupportBadge');
    if (badgeEl) badgeEl.textContent = needCount;

    const list = CHATS.filter(c => {
        const q = state.chatSearch.trim().toLowerCase();
        return (state.chatFilter === 'all' || c.status === state.chatFilter) && (!q || c.customer.toLowerCase().includes(q));
    });
    const active = CHATS.find(c => c.id === state.selectedChatId) || CHATS[0];

    return `
    <div class="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-4">
      <div class="admin-card p-4"><div class="text-xs text-slate-500">Tổng cuộc chat</div><div class="text-2xl font-extrabold text-slate-800 mt-1">${CHATS.length}</div></div>
      <div class="admin-card p-4"><div class="text-xs text-slate-500">Chat hôm nay</div><div class="text-2xl font-extrabold text-brand mt-1">4</div></div>
      <div class="admin-card p-4"><div class="text-xs text-slate-500">Cần hỗ trợ</div><div class="text-2xl font-extrabold text-rose-600 mt-1">${needCount}</div></div>
    </div>
    <div class="grid grid-cols-1 xl:grid-cols-12 gap-4 min-h-[540px]">
      <!-- Cột trái -->
      <div class="xl:col-span-3 admin-card flex flex-col overflow-hidden">
        <div class="p-3 border-b border-line space-y-2">
          <input type="text" value="${state.chatSearch}" data-keep="chat" oninput="state.chatSearch=this.value; render();" placeholder="Tìm tên khách..." class="w-full px-3 py-1.5 rounded-xl border border-line text-xs" />
          <div class="flex flex-wrap gap-1">
            ${[['all', 'Tất cả'], ['need_support', 'Cần hỗ trợ'], ['ai_reply', 'AI'], ['resolved', 'Đã xử lý']].map(([k, l]) => `
              <button type="button" onclick="state.chatFilter='${k}'; render();" class="px-2 py-1 rounded-full text-[10.5px] font-bold ${state.chatFilter === k ? 'bg-brand text-white' : 'bg-slate-100 text-slate-600'}">${l}</button>
            `).join('')}
          </div>
        </div>
        <div class="divide-y divide-line overflow-y-auto max-h-[460px]">
          ${list.map(c => `
            <div onclick="state.selectedChatId='${c.id}'; render();" class="p-3.5 cursor-pointer transition ${c.id === active.id ? 'bg-brand-light/60 border-l-4 border-brand' : 'hover:bg-slate-50'}">
              <div class="flex justify-between items-center"><span class="font-bold text-xs text-slate-800">${c.customer}</span><span class="text-[10px] text-slate-400">${c.time}</span></div>
              <div class="text-[11px] text-slate-500 truncate mt-0.5">${esc(c.lastMsg)}</div>
              <span class="inline-block mt-1 px-2 py-0.5 rounded-full text-[10px] font-bold ${meta[c.status].cls}">${meta[c.status].label}</span>
            </div>
          `).join('')}
        </div>
      </div>
      <!-- Cột giữa -->
      <div class="xl:col-span-6 admin-card flex flex-col overflow-hidden">
        <div class="p-4 border-b border-line flex flex-wrap items-center justify-between gap-2">
          <div><div class="font-bold text-sm text-slate-800">${active.customer}</div><div class="text-[11px] text-slate-400">${active.id}</div></div>
          <select onchange="changeChatStatus(this.value)" class="px-2.5 py-1.5 rounded-xl border border-line text-xs font-semibold">
            <option value="ai_reply" ${active.status === 'ai_reply' ? 'selected' : ''}>AI đang trả lời</option>
            <option value="need_support" ${active.status === 'need_support' ? 'selected' : ''}>Cần hỗ trợ</option>
            <option value="resolved" ${active.status === 'resolved' ? 'selected' : ''}>Đã xử lý</option>
          </select>
        </div>
        <div class="flex-1 p-4 space-y-3 overflow-y-auto bg-surface/60 max-h-[380px]">
          ${active.messages.map(m => {
        const right = m.sender !== 'customer';
        const cls = m.sender === 'customer' ? 'bg-white border border-line text-slate-700' : m.sender === 'ai' ? 'bg-sky-50 border border-sky-200 text-sky-900' : 'bg-brand text-white';
        return `<div class="flex flex-col ${right ? 'items-end' : 'items-start'}">
              <div class="max-w-[82%] px-3.5 py-2.5 rounded-2xl text-xs shadow-sm ${cls}">
                <div class="text-[10px] font-bold opacity-75 mb-0.5">${m.sender === 'customer' ? active.customer : m.sender === 'ai' ? 'Trợ lý AI' : 'Admin'}</div>${esc(m.text)}
              </div>
              <span class="text-[10px] text-slate-400 mt-0.5 px-1">${m.time}</span>
            </div>`;
    }).join('')}
        </div>
        <div class="p-3 border-t border-line bg-white flex gap-2">
          <input id="adminChatInput" onkeydown="if(event.key==='Enter') sendAdminReply()" type="text" placeholder="Nhập phản hồi của Admin..." class="flex-1 px-3.5 py-2 rounded-xl border border-line text-xs focus:outline-none focus:ring-2 focus:ring-brand/30" />
          <button type="button" onclick="sendAdminReply()" class="px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark">Gửi</button>
        </div>
      </div>
      <!-- Cột phải -->
      <div class="xl:col-span-3 admin-card p-4 space-y-4">
        <div class="text-center pb-3 border-b border-line">
          <div class="w-12 h-12 rounded-2xl bg-brand-light text-brand font-extrabold flex items-center justify-center mx-auto">${active.initials}</div>
          <div class="font-bold text-sm text-slate-800 mt-2">${active.customer}</div>
          <div class="text-[11px] text-slate-500 mt-0.5">${active.email}</div>
          <div class="text-[11px] font-semibold text-slate-700">${active.phone}</div>
        </div>
        <div>
          <div class="text-xs font-bold text-slate-700 mb-2">Các đơn đã đặt (${active.orders.length})</div>
          <div class="space-y-2">
            ${active.orders.map(o => `
              <div class="p-2.5 rounded-xl bg-surface border border-line text-[11px]">
                <div class="flex justify-between font-bold text-brand"><span>${o.id}</span><span>${fmtMoney(o.total)}</span></div>
                <div class="font-semibold text-slate-700">${o.homestay}</div>
                <div class="text-slate-400">${o.date} · ${o.status}</div>
              </div>
            `).join('')}
          </div>
        </div>
      </div>
    </div>
  `;
}

function render() {
    const main = document.getElementById('m4Main');
    // Giữ con trỏ trong ô tìm kiếm khi vẽ lại
    const old = document.activeElement, keep = old && old.dataset ? old.dataset.keep : null;
    const pos = keep ? old.selectionStart : 0;
    main.innerHTML = renderChatPage();
    if (keep) { const el = main.querySelector(`[data-keep="${keep}"]`); if (el) { el.focus(); el.setSelectionRange(pos, pos); } }
}

document.addEventListener('DOMContentLoaded', () => {
    const box = document.getElementById('m4');
    // Trang nằm trong form của ASP.NET: Enter không được gửi form
    box.addEventListener('keydown', e => { if (e.key === 'Enter' && e.target.tagName === 'INPUT') e.preventDefault(); });
    render();
});
