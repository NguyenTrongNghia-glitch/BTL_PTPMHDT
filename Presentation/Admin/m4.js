// Dữ liệu mẫu, chưa nối database. Tải lại trang là mất thay đổi.
const HOMESTAYS = [
  { id: 1, name: 'Family Garden House', type: 'Nhà nguyên căn · Bãi Dứa', price: 1800000 },
  { id: 2, name: 'Sunset Beach Villa', type: 'Villa · Chí Linh', price: 3200000 },
  { id: 3, name: 'An Nhien Homestay', type: 'Homestay · Bãi Sau', price: 1300000 },
  { id: 4, name: 'Blue Ocean Apartment', type: 'Căn hộ · Bãi Sau', price: 1900000 },
  { id: 5, name: 'Minimalist Coastal Studio', type: 'Căn hộ · Bãi Sau', price: 700000 },
];

// 15 ngày đầu tháng 01/2027 cho bảng ngang gọn rõ
const ADMIN_DAYS = Array.from({ length: 15 }, (_, i) => i + 1);

let BOOKINGS = [
  { id: 19, homestayId: 1, customer: 'Nguyễn Trọng Nghĩa', checkIn: '2027-01-03', checkOut: '2027-01-05', status: 'confirmed', note: 'Đã thanh toán QR' },
  { id: 18, homestayId: 2, customer: 'Nguyễn Trọng Nghĩa', checkIn: '2027-01-04', checkOut: '2027-01-07', status: 'pending', note: 'Chờ xác nhận cọc' },
  { id: 17, homestayId: 2, customer: 'Phạm Quỳnh Anh', checkIn: '2027-01-09', checkOut: '2027-01-11', status: 'confirmed', note: 'Khách quen' },
  { id: 16, homestayId: 3, customer: 'Phạm Thị Hồng Tươi', checkIn: '2027-01-02', checkOut: '2027-01-04', status: 'pending', note: 'Yêu cầu nhận sớm' },
  { id: 15, homestayId: 4, customer: 'Trần Thị Bình', checkIn: '2027-01-06', checkOut: '2027-01-08', status: 'confirmed', note: 'Đã thu đủ' },
  { id: 14, homestayId: 5, customer: 'Bảo trì máy lạnh', checkIn: '2027-01-05', checkOut: '2027-01-07', status: 'locked', note: 'Khóa phòng bảo trì' },
  { id: 13, homestayId: 1, customer: 'Sơn lại phòng khách', checkIn: '2027-01-11', checkOut: '2027-01-13', status: 'locked', note: 'Sửa chữa định kỳ' },
];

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
  page: 'calendar',
  calendarMode: 'admin',
  selectedHomestayId: 1,
  userCheckIn: '2027-01-06',
  userCheckOut: '2027-01-08',
  selectedChatId: 'CHAT-01',
  chatFilter: 'all',
  chatSearch: '',
};

const fmtMoney = (n) => Number(n || 0).toLocaleString('vi-VN') + ' đ';
const esc = (s) => String(s).replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);
const pad2 = (n) => String(n).padStart(2, '0');
const dayToDate = (d) => `2027-01-${pad2(d)}`;
const diffNights = (a, b) => (!a || !b) ? 0 : Math.max(0, Math.round((new Date(b) - new Date(a)) / 86400000));

// Công thức chống trùng lịch: NhanMoi < TraCu && TraMoi > NhanCu
const isOverlap = (in1, out1, in2, out2) => in1 < out2 && out1 > in2;
const getBookingForCell = (hsId, ds) => BOOKINGS.find(b => b.homestayId === hsId && ds >= b.checkIn && ds < b.checkOut);

function showToast(msg, type = 'success') {
  const colors = { success: 'bg-emerald-600 text-white', error: 'bg-rose-600 text-white', warning: 'bg-amber-500 text-white', info: 'bg-brand text-white' };
  const el = document.createElement('div');
  el.className = `${colors[type] || colors.info} px-4 py-3 rounded-xl shadow-lg text-xs font-semibold flex items-center gap-2 transition-all duration-300`;
  el.innerHTML = `<span class="flex-1">${msg}</span><button type="button" onclick="this.parentElement.remove()" class="font-bold opacity-80 hover:opacity-100">×</button>`;
  document.getElementById('toastContainer').appendChild(el);
  setTimeout(() => { el.style.opacity = '0'; setTimeout(() => el.remove(), 300); }, 3500);
}

function copyText(txt) {
  const ta = document.createElement('textarea');
  ta.value = txt;
  document.body.appendChild(ta);
  ta.select();
  try { document.execCommand('copy'); showToast(`Đã sao chép mã: ${txt}`, 'info'); } catch (e) {}
  document.body.removeChild(ta);
}

function openModal(html) {
  document.getElementById('appModalContent').innerHTML = html;
  const m = document.getElementById('appModal');
  m.classList.remove('hidden');
  m.classList.add('flex');
}
function closeModal() {
  const m = document.getElementById('appModal');
  m.classList.add('hidden');
  m.classList.remove('flex');
}

function setCalendarMode(mode) {
  state.calendarMode = mode;
  render();
}

// =========================================================================
// 3. TRANG 1: LỊCH PHÒNG (PHONG CÁCH 2)
// =========================================================================
function openCellModal(homestayId, dateStr) {
  const hs = HOMESTAYS.find(h => h.id === homestayId);
  const b = getBookingForCell(homestayId, dateStr);
  if (b) {
    openModal(`
      <div class="p-5 border-b border-line flex items-center justify-between">
        <div>
          <h3 class="font-bold text-slate-800">${b.status === 'locked' ? 'Ngày đang khóa phòng' : `Chi tiết đơn đặt #${b.id}`}</h3>
          <p class="text-xs text-slate-400">${hs.name} · ${dateStr}</p>
        </div>
        <button type="button" onclick="closeModal()" class="w-8 h-8 rounded-full hover:bg-slate-100 font-bold">×</button>
      </div>
      <div class="p-5 space-y-3 text-sm">
        <div class="flex justify-between py-2 border-b border-line"><span class="text-slate-500">Trạng thái</span>
          <span class="px-2.5 py-0.5 rounded-full text-xs font-bold ${b.status==='confirmed'?'bg-emerald-100 text-emerald-700':b.status==='pending'?'bg-amber-100 text-amber-700':'bg-slate-200 text-slate-700'}">
            ${b.status==='confirmed'?'Đã xác nhận':b.status==='pending'?'Chờ xác nhận':'Khóa phòng'}
          </span>
        </div>
        <div class="flex justify-between py-2 border-b border-line"><span class="text-slate-500">Khách / Lý do</span><span class="font-semibold text-slate-800">${esc(b.customer)}</span></div>
        <div class="flex justify-between py-2 border-b border-line"><span class="text-slate-500">Thời gian</span><span class="font-medium">${b.checkIn} → ${b.checkOut}</span></div>
        <div class="flex justify-between py-2"><span class="text-slate-500">Ghi chú</span><span class="text-slate-600">${b.note || '-'}</span></div>
        <div class="pt-3 flex justify-end gap-2">
          ${b.status === 'locked' ? `<button type="button" onclick="unlockBooking(${b.id})" class="px-4 py-2 rounded-xl bg-brand text-white text-xs font-bold hover:bg-brand-dark">Mở khóa ngày</button>` : ''}
          ${b.status === 'pending' ? `<button type="button" onclick="confirmBooking(${b.id})" class="px-4 py-2 rounded-xl bg-emerald-600 text-white text-xs font-bold hover:bg-emerald-700">Xác nhận đơn</button>` : ''}
          <button type="button" onclick="closeModal()" class="px-4 py-2 rounded-xl border border-line text-xs font-semibold">Đóng</button>
        </div>
      </div>
    `);
  } else {
    openModal(`
      <div class="p-5 border-b border-line flex items-center justify-between">
        <div>
          <h3 class="font-bold text-slate-800">Khóa ngày phòng (Bảo trì / Sửa chữa)</h3>
          <p class="text-xs text-slate-400">${hs.name} · Ngày ${dateStr}</p>
        </div>
        <button type="button" onclick="closeModal()" class="w-8 h-8 rounded-full hover:bg-slate-100 font-bold">×</button>
      </div>
      <div class="p-5 space-y-3 text-sm">
        <label class="block">
          <span class="text-xs font-semibold text-slate-600">Lý do khóa phòng</span>
          <input id="lockReasonInput" type="text" value="Bảo trì, vệ sinh phòng" class="mt-1 w-full px-3 py-2 rounded-xl border border-line text-sm focus:outline-none focus:ring-2 focus:ring-brand/30" />
        </label>
        <div class="pt-2 flex justify-end gap-2">
          <button type="button" onclick="closeModal()" class="px-4 py-2 rounded-xl border border-line text-xs font-semibold">Hủy</button>
          <button type="button" onclick="lockSingleDay(${homestayId}, '${dateStr}')" class="px-4 py-2 rounded-xl bg-slate-700 text-white text-xs font-bold hover:bg-slate-800">Khóa ngày này</button>
        </div>
      </div>
    `);
  }
}

function lockSingleDay(hsId, ds) {
  const reason = document.getElementById('lockReasonInput')?.value || 'Bảo trì';
  const next = new Date(ds); next.setDate(next.getDate() + 1);
  BOOKINGS.push({ id: Math.floor(Math.random() * 900) + 100, homestayId: hsId, customer: reason, checkIn: ds, checkOut: next.toISOString().slice(0, 10), status: 'locked', note: 'Khóa thủ công' });
  closeModal();
  showToast(`Đã khóa phòng ngày ${ds}.`, 'warning');
  render();
}
function unlockBooking(id) {
  BOOKINGS = BOOKINGS.filter(b => b.id !== id);
  closeModal();
  showToast('Đã mở khóa ngày phòng.', 'success');
  render();
}
function confirmBooking(id) {
  const b = BOOKINGS.find(x => x.id === id);
  if (b) b.status = 'confirmed';
  closeModal();
  showToast(`Đã xác nhận đơn #${id}.`, 'success');
  render();
}

function selectUserDate(ds) {
  if (!state.userCheckIn || (state.userCheckIn && state.userCheckOut)) {
    state.userCheckIn = ds; state.userCheckOut = '';
  } else if (ds > state.userCheckIn) {
    state.userCheckOut = ds;
  } else {
    state.userCheckIn = ds;
  }
  render();
}

function submitUserBooking() {
  const hsId = Number(state.selectedHomestayId);
  const { userCheckIn: ci, userCheckOut: co } = state;
  if (!ci || !co || co <= ci) {
    showToast('Vui lòng chọn ngày trả phòng sau ngày nhận phòng.', 'warning');
    return;
  }
  // Kiểm tra chống trùng lịch: NhanMoi < TraCu && TraMoi > NhanCu
  const conflict = BOOKINGS.find(b => b.homestayId === hsId && isOverlap(ci, co, b.checkIn, b.checkOut));
  if (conflict) {
    showToast(`❌ Trùng lịch! Phòng đã có lịch (${conflict.checkIn} → ${conflict.checkOut}). Vui lòng chọn ngày khác.`, 'error');
    return;
  }
  const newId = Math.max(...BOOKINGS.map(b => b.id)) + 1;
  BOOKINGS.unshift({ id: newId, homestayId: hsId, customer: 'Khách đặt Online', checkIn: ci, checkOut: co, status: 'pending', note: 'Đặt từ trang User' });
  showToast(`✅ Đặt phòng #${newId} thành công! Đã kiểm tra chống trùng lịch.`, 'success');
  render();
}

function renderCalendarPage() {
  const tabs = `
    <div class="flex flex-wrap items-center justify-between gap-3 mb-4">
      <div class="inline-flex bg-white border border-line rounded-xl p-1 shadow-sm">
        <button type="button" onclick="setCalendarMode('admin')" class="px-4 py-2 rounded-lg text-xs font-bold transition ${state.calendarMode==='admin'?'bg-brand text-white':'text-slate-600 hover:bg-slate-50'}">Phía Admin (Lưới phòng)</button>
        <button type="button" onclick="setCalendarMode('user')" class="px-4 py-2 rounded-lg text-xs font-bold transition ${state.calendarMode==='user'?'bg-brand text-white':'text-slate-600 hover:bg-slate-50'}">Phía User (Đặt phòng chi tiết)</button>
      </div>
      <div class="flex flex-wrap items-center gap-3 text-xs font-medium text-slate-600">
        <span class="flex items-center gap-1.5"><span class="w-3 h-3 rounded-full bg-amber-300"></span> Chờ xác nhận</span>
        <span class="flex items-center gap-1.5"><span class="w-3 h-3 rounded-full bg-emerald-400"></span> Đã xác nhận</span>
        <span class="flex items-center gap-1.5"><span class="w-3 h-3 rounded-full bg-slate-300"></span> Khóa phòng</span>
      </div>
    </div>
  `;

  if (state.calendarMode === 'user') {
    const hs = HOMESTAYS.find(h => h.id === Number(state.selectedHomestayId));
    const nights = diffNights(state.userCheckIn, state.userCheckOut);
    const total = nights * hs.price;
    const daysInJan = Array.from({ length: 31 }, (_, i) => i + 1);
    return `${tabs}
      <div class="grid grid-cols-1 lg:grid-cols-3 gap-5">
        <div class="lg:col-span-2 admin-card p-5">
          <div class="flex flex-wrap items-center justify-between gap-3 mb-4">
            <div>
              <h3 class="font-bold text-slate-800 text-[15px]">Lịch trống tháng 01/2027</h3>
              <p class="text-xs text-slate-400">Không hiển thị thông tin người đã đặt</p>
            </div>
            <select onchange="state.selectedHomestayId=this.value; render();" class="px-3 py-2 rounded-xl border border-line text-xs font-semibold bg-white">
              ${HOMESTAYS.map(h => `<option value="${h.id}" ${h.id===Number(state.selectedHomestayId)?'selected':''}>${h.name} (${fmtMoney(h.price)}/đêm)</option>`).join('')}
            </select>
          </div>
          <div class="grid grid-cols-7 gap-1.5 text-center text-[11px] font-bold text-slate-400 mb-2">
            <div>T2</div><div>T3</div><div>T4</div><div>T5</div><div>T6</div><div>T7</div><div>CN</div>
          </div>
          <div class="grid grid-cols-7 gap-1.5">
            ${Array(4).fill('<div></div>').join('')}
            ${daysInJan.map(d => {
              const ds = dayToDate(d);
              const busy = !!getBookingForCell(hs.id, ds);
              const sel = state.userCheckIn && state.userCheckOut && ds >= state.userCheckIn && ds <= state.userCheckOut;
              return `<button type="button" ${busy ? 'disabled' : `onclick="selectUserDate('${ds}')"`}
                class="h-10 rounded-xl text-xs font-semibold border transition ${
                  busy ? 'bg-slate-100 text-slate-300 border-slate-100 cursor-not-allowed line-through' :
                  sel ? 'bg-brand text-white border-brand shadow-sm' :
                  'bg-white text-slate-700 border-line hover:border-brand hover:text-brand'
                }">${d}</button>`;
            }).join('')}
          </div>
        </div>
        <div class="admin-card p-5 flex flex-col justify-between space-y-4">
          <div class="space-y-3">
            <div>
              <div class="font-bold text-base text-slate-800">${hs.name}</div>
              <div class="text-xs text-slate-400">${hs.type}</div>
              <div class="text-sm font-extrabold text-brand mt-1">${fmtMoney(hs.price)} / đêm</div>
            </div>
            <div class="grid grid-cols-2 gap-2">
              <label class="text-xs"><span class="text-slate-500 font-medium">Ngày nhận</span>
                <input type="date" value="${state.userCheckIn}" onchange="state.userCheckIn=this.value; render();" class="mt-1 w-full px-2.5 py-2 rounded-xl border border-line text-xs font-semibold" />
              </label>
              <label class="text-xs"><span class="text-slate-500 font-medium">Ngày trả</span>
                <input type="date" value="${state.userCheckOut}" onchange="state.userCheckOut=this.value; render();" class="mt-1 w-full px-2.5 py-2 rounded-xl border border-line text-xs font-semibold" />
              </label>
            </div>
            <div class="bg-surface rounded-xl p-3.5 text-xs space-y-1.5">
              <div class="flex justify-between"><span class="text-slate-500">Số đêm</span><span class="font-bold text-slate-800">${nights} đêm</span></div>
              <div class="flex justify-between pt-1 border-t border-line"><span class="text-slate-500">Tạm tính</span><span class="font-extrabold text-brand text-base">${fmtMoney(total)}</span></div>
            </div>
            <div class="text-[11px] bg-brand-light/70 border border-brand/20 rounded-xl p-2.5 text-slate-600">
              Công thức chống trùng: <code class="font-bold text-brand">NhanMoi &lt; TraCu &amp;&amp; TraMoi &gt; NhanCu</code>
            </div>
          </div>
          <button type="button" onclick="submitUserBooking()" class="w-full py-2.5 rounded-xl bg-brand text-white text-sm font-bold hover:bg-brand-dark transition">Đặt phòng</button>
        </div>
      </div>
    `;
  }

  return `${tabs}
    <div class="admin-card overflow-hidden">
      <div class="p-4 border-b border-line">
        <h3 class="font-bold text-slate-800 text-[15px]">Lưới lịch phòng dạng Timeline (Tháng 01/2027)</h3>
        <p class="text-xs text-slate-400">Bấm vào ô để xem chi tiết đơn đặt phòng hoặc khóa/mở khóa ngày bảo trì</p>
      </div>
      <div class="overflow-x-auto">
        <table class="w-full min-w-[820px] border-collapse">
          <thead>
            <tr class="bg-slate-50 text-[11px] font-bold text-slate-500 border-b border-line">
              <th class="text-left px-4 py-3 w-56 sticky left-0 bg-slate-50 z-10">Homestay</th>
              ${ADMIN_DAYS.map(d => `<th class="px-1 py-3 text-center w-12">${pad2(d)}/01</th>`).join('')}
            </tr>
          </thead>
          <tbody class="divide-y divide-line">
            ${HOMESTAYS.map(h => `
              <tr class="hover:bg-slate-50/40">
                <td class="px-4 py-3 sticky left-0 bg-white z-10 border-r border-line/60">
                  <div class="font-bold text-xs text-slate-800">${h.name}</div>
                  <div class="text-[11px] text-slate-400">${fmtMoney(h.price)}/đêm</div>
                </td>
                ${ADMIN_DAYS.map(d => {
                  const ds = dayToDate(d);
                  const b = getBookingForCell(h.id, ds);
                  let cls = 'bg-slate-50 hover:bg-brand-light text-slate-300';
                  let label = '+';
                  if (b?.status === 'confirmed') { cls = 'bg-emerald-100 border border-emerald-300 text-emerald-800'; label = '#' + b.id; }
                  if (b?.status === 'pending') { cls = 'bg-amber-100 border border-amber-300 text-amber-800'; label = '#' + b.id; }
                  if (b?.status === 'locked') { cls = 'bg-slate-200 border border-slate-300 text-slate-600'; label = 'Khóa'; }
                  return `<td class="p-1.5">
                    <button type="button" onclick="openCellModal(${h.id}, '${ds}')" title="${b ? esc(b.customer) : 'Trống - bấm để khóa ngày'}"
                      class="w-full h-7 rounded-full text-[10.5px] font-bold flex items-center justify-center transition hover:scale-105 ${cls}">${label}</button>
                  </td>`;
                }).join('')}
              </tr>
            `).join('')}
          </tbody>
        </table>
      </div>
    </div>
  `;
}

// =========================================================================
// 5. TRANG 3: CHAT AI (ADMIN - PHONG CÁCH 5)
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
            ${[['all','Tất cả'],['need_support','Cần hỗ trợ'],['ai_reply','AI'],['resolved','Đã xử lý']].map(([k,l]) => `
              <button type="button" onclick="state.chatFilter='${k}'; render();" class="px-2 py-1 rounded-full text-[10.5px] font-bold ${state.chatFilter===k?'bg-brand text-white':'bg-slate-100 text-slate-600'}">${l}</button>
            `).join('')}
          </div>
        </div>
        <div class="divide-y divide-line overflow-y-auto max-h-[460px]">
          ${list.map(c => `
            <div onclick="state.selectedChatId='${c.id}'; render();" class="p-3.5 cursor-pointer transition ${c.id===active.id?'bg-brand-light/60 border-l-4 border-brand':'hover:bg-slate-50'}">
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
            <option value="ai_reply" ${active.status==='ai_reply'?'selected':''}>AI đang trả lời</option>
            <option value="need_support" ${active.status==='need_support'?'selected':''}>Cần hỗ trợ</option>
            <option value="resolved" ${active.status==='resolved'?'selected':''}>Đã xử lý</option>
          </select>
        </div>
        <div class="flex-1 p-4 space-y-3 overflow-y-auto bg-surface/60 max-h-[380px]">
          ${active.messages.map(m => {
            const right = m.sender !== 'customer';
            const cls = m.sender === 'customer' ? 'bg-white border border-line text-slate-700' : m.sender === 'ai' ? 'bg-sky-50 border border-sky-200 text-sky-900' : 'bg-brand text-white';
            return `<div class="flex flex-col ${right?'items-end':'items-start'}">
              <div class="max-w-[82%] px-3.5 py-2.5 rounded-2xl text-xs shadow-sm ${cls}">
                <div class="text-[10px] font-bold opacity-75 mb-0.5">${m.sender==='customer'?active.customer:m.sender==='ai'?'Trợ lý AI':'Admin'}</div>${esc(m.text)}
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
  const pages = { calendar: renderCalendarPage, chat: renderChatPage };
  main.innerHTML = pages[state.page]();
  if (keep) { const el = main.querySelector(`[data-keep="${keep}"]`); if (el) { el.focus(); el.setSelectionRange(pos, pos); } }
}

document.addEventListener('DOMContentLoaded', () => {
  const box = document.getElementById('m4');
  state.page = box.dataset.page;
  // Trang nằm trong form của ASP.NET: Enter không được gửi form
  box.addEventListener('keydown', e => { if (e.key === 'Enter' && e.target.tagName === 'INPUT') e.preventDefault(); });
  render();
});
