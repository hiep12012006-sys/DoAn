(() => {
    'use strict';

    const $ = s => document.querySelector(s);
    const $$ = s => [...document.querySelectorAll(s)];
    if (!$('#app')) return;

    const type = window.SITE_TYPE || 'grocery';
    const data = window.SITE_DATA || [];
    const currency = n => Number(n || 0).toLocaleString('vi-VN') + 'đ';

    let state = {
        category: 'Tất cả',
        search: '',
        sort: 'default',
        max: ''
    };

    // Khởi tạo tồn kho mặc định từ SQL nếu chưa có trong localStorage
    const defaultStock = {};
    data.forEach(item => {
        defaultStock[item.id] = (item.id === 1 ? 150 : item.id === 5 ? 200 : item.id === 9 ? 240 : (30 + item.id * 3));
    });

    // Khởi tạo đơn hàng mẫu đồng bộ với SQL QLTH_Web
    const defaultOrders = [
        {
            id: 1,
            code: 'DH2026110101',
            name: 'Trần Thị Mai',
            phone: '0987654321',
            email: 'maitran@gmail.com',
            address: 'Số 15 ngõ 42 Triều Khúc, Thanh Xuân, Hà Nội',
            payment: 'COD - Thanh toán khi nhận hàng',
            date: '10/11/2026',
            status: 'Hoàn tất',
            total: 213000,
            note: 'Giao giờ hành chính, gọi trước khi đến',
            items: [{ id: 1, qty: 10 }, { id: 6, qty: 6 }, { id: 17, qty: 1 }, { id: 16, qty: 1 }]
        },
        {
            id: 2,
            code: 'DH2026111002',
            name: 'Lê Hoàng Nam',
            phone: '0905123456',
            email: 'namle@gmail.com',
            address: '182 Lê Duẩn, TP. Vinh, Nghệ An',
            payment: 'Chuyển khoản ngân hàng',
            date: '13/11/2026',
            status: 'Đang xử lý',
            total: 241000,
            note: 'Giao trước 18h tối',
            items: [{ id: 9, qty: 12 }, { id: 13, qty: 1 }, { id: 11, qty: 1 }, { id: 23, qty: 2 }]
        },
        {
            id: 3,
            code: 'DH2026111503',
            name: 'Trần Thị Mai',
            phone: '0987654321',
            email: 'maitran@gmail.com',
            address: 'Số 15 ngõ 42 Triều Khúc, Thanh Xuân, Hà Nội',
            payment: 'COD - Thanh toán khi nhận hàng',
            date: '15/11/2026',
            status: 'Chờ xác nhận',
            total: 200000,
            note: 'Gạo ST25 túi nguyên seal',
            items: [{ id: 30, qty: 1 }]
        }
    ];

    let cart = JSON.parse(localStorage.getItem(type + '_cart') || '[]');
    let orders = JSON.parse(localStorage.getItem(type + '_orders') || JSON.stringify(defaultOrders));
    let stock = JSON.parse(localStorage.getItem(type + '_stock') || JSON.stringify(defaultStock));

    const page = document.body.dataset.page || 'index';

    function save() {
        localStorage.setItem(type + '_cart', JSON.stringify(cart));
        localStorage.setItem(type + '_orders', JSON.stringify(orders));
        localStorage.setItem(type + '_stock', JSON.stringify(stock));
    }

    function toast(s) {
        let el = $('#toast');
        if (!el) return;
        el.textContent = s;
        el.style.display = 'block';
        clearTimeout(window._tt);
        window._tt = setTimeout(() => el.style.display = 'none', 2800);
    }

    function item(id) {
        return data.find(x => x.id === Number(id));
    }

    function link(id) {
        return 'chi-tiet.html?id=' + id;
    }

    function count() {
        let c = $('#cartcount');
        if (c) c.textContent = cart.reduce((s, x) => s + x.qty, 0);
    }

    function card(x) {
        let remaining = stock[x.id] !== undefined ? stock[x.id] : (30 + x.id * 3);
        return `
        <article class="product">
            <a class="pic" href="${link(x.id)}">
                <img src="${x.img}" loading="lazy" alt="${escapeHtml(x.name)}" onerror="this.style.opacity='.12'">
                <span class="tag">Giá tại tiệm</span>
            </a>
            <div class="info">
                <div class="muted">${escapeHtml(x.category)} · Bán lẻ</div>
                <a href="${link(x.id)}"><h3>${escapeHtml(x.name)}</h3></a>
                <div class="price">${currency(x.price)}</div>
                <div class="muted">Có sẵn · Còn <b>${remaining}</b> sản phẩm</div>
                <button class="btn small" data-add="${x.id}">+ Thêm vào giỏ</button>
            </div>
        </article>`;
    }

    function filtered() {
        let a = data.filter(x => {
            const matchCat = (state.category === 'Tất cả' || x.category === state.category);
            const matchSearch = (!state.search || x.name.toLowerCase().includes(state.search.toLowerCase()) || x.category.toLowerCase().includes(state.search.toLowerCase()));
            const matchMax = (!state.max || x.price <= Number(state.max));
            return matchCat && matchSearch && matchMax;
        });

        if (state.sort === 'asc') a.sort((a, b) => a.price - b.price);
        if (state.sort === 'desc') a.sort((a, b) => b.price - a.price);
        if (state.sort === 'new') a.sort((a, b) => b.id - a.id);
        return a;
    }

    function productGrid(limit) {
        let a = filtered();
        let target = $('#results');
        if (target) {
            target.innerHTML = a.length ? a.slice(0, limit || a.length).map(card).join('') : '<div class="empty">Không tìm thấy sản phẩm phù hợp. Hãy thử bộ lọc khác.</div>';
        }
        let n = $('#resultcount');
        if (n) n.textContent = a.length + ' sản phẩm';
    }

    function cats() {
        return ['Tất cả', ...new Set(data.map(x => x.category))];
    }

    function title(s, sub = '') {
        return `
        <div class="page-title">
            <div class="breadcrumb">Trang chủ / ${s}</div>
            <h1>${s}</h1>
            <span class="muted">${sub}</span>
        </div>`;
    }

    function home() {
        let catshtml = cats().map(c => `<button class="chip ${c === 'Tất cả' ? 'active' : ''}" data-cat="${c}">${c}</button>`).join('');
        $('#app').innerHTML = `
        <div class="shell">
            <div class="layout">
                <aside class="sidebar">
                    <h3>☰ Danh mục mua sắm</h3>
                    ${cats().map(c => `<a class="sideitem" href="cua-hang.html?cat=${encodeURIComponent(c)}">${c} →</a>`).join('')}
                    <div class="sidehead">Hỗ trợ khách hàng</div>
                    <a class="sideitem" href="tai-khoan.html">Đơn hàng của tôi</a>
                    <a class="sideitem" href="gio-hang.html">Giỏ hàng của tôi</a>
                </aside>
                <main>
                    <section class="hero">
                        <div class="copy">
                            <div class="eyebrow">TAPHOA247 · HÀNG THIẾT YẾU MỖI NGÀY</div>
                            <h1>Tạp hóa đầu ngõ, đặt hàng tiện khỏi phải chạy đi.</h1>
                            <p>Mì gói, nước ngọt, bánh kẹo, dầu ăn, bột giặt và đủ thứ đồ dùng trong nhà. Mua lẻ hay mua theo thùng đều tiện, giao nhanh tận nhà.</p>
                            <a class="btn" href="cua-hang.html">Mua sắm ngay →</a>
                        </div>
                        <img src="https://images.unsplash.com/photo-1604719312566-8912e9227c6a?w=1000&q=85" alt="TapHoa247" />
                    </section>
                    <div class="bannerstrip">
                        <span>✓ Đồ dùng thiết yếu hằng ngày</span>
                        <span>✓ Giao nhanh quanh khu phố</span>
                        <span>✓ Giá bình dân, rõ ràng</span>
                        <span>✓ Nhận hàng kiểm tra thanh toán</span>
                    </div>
                    <div class="section-title">
                        <h2>Mua sắm theo danh mục</h2>
                        <span>${data.length} mặt hàng</span>
                    </div>
                    <div class="chips">${catshtml}</div>
                    <div class="section-title">
                        <h2>Sản phẩm bán chạy</h2>
                        <a class="link" href="cua-hang.html">Xem tất cả →</a>
                    </div>
                    <div class="products" id="results"></div>
                    <div class="section-title">
                        <h2>Thêm lựa chọn cho gia đình</h2>
                    </div>
                    <div class="products" id="more"></div>
                </main>
            </div>
        </div>`;
        productGrid(12);
        let moreEl = $('#more');
        if (moreEl) moreEl.innerHTML = data.slice(12, 20).map(card).join('');
    }

    function listing() {
        let query = new URLSearchParams(location.search);
        state.category = query.get('cat') || 'Tất cả';
        $('#app').innerHTML = `
        <div class="shell">
            ${title('Tất cả sản phẩm', 'Mua sắm nhanh với hàng trăm nhu yếu phẩm thiết yếu mỗi ngày')}
            <div class="layout">
                <aside class="sidebar">
                    <h3>Bộ lọc sản phẩm</h3>
                    <div class="sidehead">Danh mục</div>
                    ${cats().map(c => `<button class="sideitem ${c === state.category ? 'active' : ''}" data-cat="${c}" style="width:100%;text-align:left;border:0;background:transparent">${c}</button>`).join('')}
                    <div class="sidehead">Giá tối đa (VNĐ)</div>
                    <select class="field" id="maxprice">
                        <option value="">Không giới hạn</option>
                        ${[20000, 30000, 50000, 100000, 200000].map(x => `<option value="${x}">${currency(x)}</option>`).join('')}
                    </select>
                    <div class="notice">
                        Miễn phí vận chuyển cho đơn hàng từ 200.000đ trong bán kính 3km!
                    </div>
                </aside>
                <main>
                    <div class="toolbar">
                        <b id="resultcount"></b>
                        <div class="filterline">
                            <select id="sort">
                                <option value="default">Đề xuất</option>
                                <option value="asc">Giá thấp đến cao</option>
                                <option value="desc">Giá cao đến thấp</option>
                                <option value="new">Mới cập nhật</option>
                            </select>
                        </div>
                    </div>
                    <div class="products" id="results"></div>
                </main>
            </div>
        </div>`;
        productGrid();
    }

    function detail() {
        let x = item(new URLSearchParams(location.search).get('id')) || data[0];
        let remaining = stock[x.id] !== undefined ? stock[x.id] : (30 + x.id * 3);
        $('#app').innerHTML = `
        <div class="shell">
            ${title(x.name, x.category)}
            <div class="detail">
                <img src="${x.img}" alt="${escapeHtml(x.name)}">
                <div>
                    <div class="eyebrow">HÀNG CHỌN LỌC · CHÍNH HÃNG</div>
                    <h1>${escapeHtml(x.name)}</h1>
                    <div class="muted">Nhóm: <b>${escapeHtml(x.category)}</b> · Tồn kho: <b>${remaining}</b> sản phẩm</div>
                    <div class="price">${currency(x.price)}</div>
                    <p>Hàng chính hãng, nguồn gốc rõ ràng, đóng gói tiêu chuẩn. Hạn sử dụng luôn mới, phục vụ nhu cầu sinh hoạt hàng ngày của mọi gia đình.</p>
                    <div class="filterline">
                        <input class="field" type="number" id="qty" min="1" max="${remaining || 50}" value="1" style="width:90px">
                        <button class="btn" data-add="${x.id}">+ Thêm vào giỏ</button>
                        <a class="btn secondary" href="gio-hang.html">Xem giỏ hàng</a>
                    </div>
                    <div class="panel">
                        <h2>Thông tin chi tiết</h2>
                        <p>Danh mục: <b>${escapeHtml(x.category)}</b>. Quy cách đóng gói tiêu chuẩn theo nhà sản xuất. Quý khách vui lòng kiểm tra kỹ sản phẩm khi nhận hàng trước khi thanh toán.</p>
                    </div>
                </div>
            </div>
            <div class="section-title">
                <h2>Có thể bạn cũng thích</h2>
            </div>
            <div class="products">
                ${data.filter(y => y.id !== x.id && y.category === x.category).slice(0, 4).map(card).join('')}
            </div>
        </div>`;
    }

    function cartPage() {
        let rows = cart.map(y => {
            let x = item(y.id);
            return x ? `
            <tr>
                <td>
                    <img src="${x.img}" width="64" height="52" style="object-fit:cover;border-radius:6px;vertical-align:middle;margin-right:12px">
                    <b>${escapeHtml(x.name)}</b>
                </td>
                <td>${currency(x.price)}</td>
                <td>
                    <input class="field" type="number" min="1" max="99" style="width:76px" value="${y.qty}" data-qty="${x.id}">
                </td>
                <td><b>${currency(x.price * y.qty)}</b></td>
                <td><button class="btn secondary small" data-remove="${x.id}">Xóa</button></td>
            </tr>` : '';
        }).join('');

        let subtotal = cart.reduce((s, y) => s + (item(y.id)?.price || 0) * y.qty, 0);

        $('#app').innerHTML = `
        <div class="shell">
            ${title('Giỏ hàng của bạn')}
            <div class="panel">
                <h2>${cart.length} mặt hàng trong giỏ</h2>
                ${rows ? `
                <table>
                    <thead>
                        <tr>
                            <th>Sản phẩm</th>
                            <th>Đơn giá</th>
                            <th>Số lượng</th>
                            <th>Thành tiền</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>${rows}</tbody>
                </table>
                <div class="toolbar" style="margin-top:24px">
                    <b>Tổng tiền hàng: <span style="color:var(--accent);font-size:20px">${currency(subtotal)}</span></b>
                    <a class="btn" href="thanh-toan.html">Tiến hành thanh toán →</a>
                </div>` : `
                <div class="empty">
                    Giỏ hàng của bạn đang trống.<br><br>
                    <a class="btn" href="cua-hang.html">Khám phá sản phẩm ngay →</a>
                </div>`}
            </div>
        </div>`;
    }

    function form() {
        return `
        <form id="orderform">
            <div class="formgrid">
                <label>Họ và tên người nhận *
                    <input class="field" name="name" required placeholder="Ví dụ: Nguyễn Văn A">
                </label>
                <label>Số điện thoại nhận hàng *
                    <input class="field" name="phone" required pattern="[0-9]{9,11}" placeholder="Ví dụ: 0912345678">
                </label>
                <label>Email liên hệ
                    <input class="field" name="email" type="email" placeholder="email@example.com">
                </label>
                <label>Phương thức thanh toán *
                    <select class="field" name="payment">
                        <option value="COD - Thanh toán khi nhận hàng">COD - Thanh toán khi nhận hàng</option>
                        <option value="Chuyển khoản ngân hàng">Chuyển khoản ngân hàng (VietQR)</option>
                        <option value="Ví điện tử (Momo / ZaloPay)">Ví điện tử (Momo / ZaloPay)</option>
                    </select>
                </label>
                <label class="wide">Địa chỉ nhận hàng cụ thể *
                    <input class="field" name="address" required placeholder="Số nhà, ngõ/ngách, tên đường, phường/xã...">
                </label>
                <label class="wide">Ghi chú giao hàng
                    <textarea class="field" name="note" rows="3" placeholder="Giao giờ hành chính, gọi trước khi đến..."></textarea>
                </label>
            </div>
            <p class="muted" style="margin-top:14px">Thông tin đơn hàng được đồng bộ và lưu trữ trên hệ thống cơ sở dữ liệu TapHoa247.</p>
            <button class="btn" type="submit" style="width:100%;padding:14px;font-size:15px;margin-top:10px">Xác nhận đặt hàng</button>
        </form>`;
    }

    function checkout() {
        let subtotal = cart.reduce((s, y) => s + (item(y.id)?.price || 0) * y.qty, 0);
        let shipFee = subtotal >= 200000 || subtotal === 0 ? 0 : 15000;
        let total = subtotal + shipFee;

        $('#app').innerHTML = `
        <div class="shell">
            ${title('Thanh toán đơn hàng', 'Vui lòng kiểm tra thông tin giao hàng và xác nhận đặt hàng')}
            <div class="detail">
                <div class="panel">
                    <h2>Thông tin giao hàng</h2>
                    ${form()}
                </div>
                <div class="panel">
                    <h2>Đơn hàng của bạn (${cart.length} mặt hàng)</h2>
                    ${cart.length ? `
                    <div style="max-height:300px;overflow-y:auto;margin-bottom:15px">
                        ${cart.map(y => {
                            let p = item(y.id);
                            return `<div style="display:flex;justify-content:space-between;padding:8px 0;border-bottom:1px dashed var(--border)">
                                <span>${escapeHtml(p?.name || '')} × <b>${y.qty}</b></span>
                                <b>${currency((p?.price || 0) * y.qty)}</b>
                            </div>`;
                        }).join('')}
                    </div>
                    <div style="padding-top:10px;font-size:13px">
                        <div style="display:flex;justify-content:space-between;margin-bottom:6px">
                            <span class="muted">Tạm tính:</span>
                            <span>${currency(subtotal)}</span>
                        </div>
                        <div style="display:flex;justify-content:space-between;margin-bottom:6px">
                            <span class="muted">Phí giao hàng:</span>
                            <span>${shipFee === 0 ? '<b style="color:var(--accent)">Miễn phí</b>' : currency(shipFee)}</span>
                        </div>
                        <hr style="border:0;border-top:1px solid var(--border);margin:12px 0">
                        <div style="display:flex;justify-content:space-between;font-size:18px">
                            <b>Tổng thanh toán:</b>
                            <b style="color:var(--accent)">${currency(total)}</b>
                        </div>
                    </div>` : `
                    <div class="empty">Chưa có sản phẩm nào trong giỏ.<br><a href="cua-hang.html" class="link">Mua sắm ngay →</a></div>
                    `}
                </div>
            </div>
        </div>`;
    }

    function account() {
        let mine = orders;
        let userName = localStorage.getItem(type + '_name') || 'Trần Thị Mai';
        let userPhone = localStorage.getItem(type + '_phone') || '0987654321';

        $('#app').innerHTML = `
        <div class="shell">
            ${title('Tài khoản & Lịch sử đơn hàng', 'Quản lý thông tin cá nhân và theo dõi tình trạng các đơn hàng')}
            <div class="panel">
                <h2>Thông tin khách hàng</h2>
                <div style="display:flex;gap:15px;flex-wrap:wrap;align-items:flex-end">
                    <label style="flex:1;min-width:200px">Họ và tên
                        <input id="profile" class="field" value="${escapeHtml(userName)}" placeholder="Tên của bạn">
                    </label>
                    <label style="flex:1;min-width:200px">Số điện thoại
                        <input id="profilephone" class="field" value="${escapeHtml(userPhone)}" placeholder="Số điện thoại">
                    </label>
                    <button class="btn" id="saveprofile">Lưu thông tin</button>
                </div>
            </div>
            <div class="panel">
                <h2>Lịch sử đơn hàng (${mine.length})</h2>
                ${tableOrders(mine)}
            </div>
        </div>`;
    }

    function tableOrders(a) {
        if (!a || !a.length) return '<div class="empty">Chưa có giao dịch nào.</div>';
        return `
        <table>
            <thead>
                <tr>
                    <th>Mã đơn</th>
                    <th>Khách hàng</th>
                    <th>SĐT / Địa chỉ</th>
                    <th>Ngày tạo</th>
                    <th>Tổng tiền</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                ${a.map(o => `
                <tr>
                    <td><b>${escapeHtml(o.code || '#' + o.id)}</b></td>
                    <td>${escapeHtml(o.name)}</td>
                    <td><small>${escapeHtml(o.phone)}<br>${escapeHtml(o.address || '')}</small></td>
                    <td>${escapeHtml(o.date)}</td>
                    <td><b style="color:var(--accent)">${currency(o.total)}</b></td>
                    <td><span class="status ${o.status === 'Hoàn tất' ? 'done' : o.status === 'Đang xử lý' ? 'process' : ''}">${escapeHtml(o.status)}</span></td>
                    <td>
                        <button class="btn small secondary" data-status="${o.id}">Đổi trạng thái</button>
                    </td>
                </tr>`).join('')}
            </tbody>
        </table>`;
    }

    function escapeHtml(s) {
        return String(s || '').replace(/[&<>"']/g, c => ({
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#39;'
        }[c]));
    }

    function admin() {
        let nav = `
        <aside class="adminnav">
            <b>QUẢN TRỊ CỬA HÀNG</b>
            <a href="admin.html">▦ Tổng quan</a>
            <a href="admin-san-pham.html">▤ Quản lý sản phẩm & tồn kho</a>
            <a href="admin-don-hang.html">▤ Quản lý đơn hàng</a>
            <a href="cua-hang.html">↗ Xem cửa hàng</a>
        </aside>`;

        let completedTotal = orders.filter(x => x.status === 'Hoàn tất').reduce((s, o) => s + (o.total || 0), 0);
        let inner = '';

        if (page === 'admin') {
            inner = `
            <h1>Tổng quan kinh doanh</h1>
            <p class="muted">Hệ thống đồng bộ dữ liệu cửa hàng TapHoa247</p>
            <div class="stats">
                <div class="stat"><small>Tổng sản phẩm</small><b>${data.length}</b></div>
                <div class="stat"><small>Tổng đơn hàng</small><b>${orders.length}</b></div>
                <div class="stat"><small>Doanh thu đã thu</small><b>${currency(completedTotal)}</b></div>
                <div class="stat"><small>Đơn chờ xử lý</small><b>${orders.filter(x => x.status === 'Chờ xác nhận').length}</b></div>
            </div>
            <div class="panel">
                <h2>Đơn hàng mới nhất</h2>
                ${tableOrders(orders.slice().reverse().slice(0, 8))}
            </div>
            <div class="panel">
                <h2>Thao tác nhanh</h2>
                <a class="btn" href="admin-san-pham.html">Quản lý sản phẩm & tồn kho</a> 
                <a class="btn secondary" href="admin-don-hang.html">Xem tất cả đơn hàng</a>
            </div>`;
        } else if (page === 'admin-san-pham') {
            inner = `
            <h1>Quản lý sản phẩm & tồn kho</h1>
            <div class="panel">
                <h2>Danh sách ${data.length} mặt hàng đang kinh doanh</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Mã</th>
                            <th>Tên sản phẩm</th>
                            <th>Danh mục</th>
                            <th>Giá bán</th>
                            <th>Tồn kho (sửa trực tiếp)</th>
                            <th>Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${data.map(x => `
                        <tr>
                            <td>#${x.id}</td>
                            <td><b>${escapeHtml(x.name)}</b></td>
                            <td>${escapeHtml(x.category)}</td>
                            <td>${currency(x.price)}</td>
                            <td>
                                <input class="field" type="number" min="0" style="width:100px" data-stock="${x.id}" value="${stock[x.id] !== undefined ? stock[x.id] : (30 + x.id * 3)}">
                            </td>
                            <td>
                                <a href="chi-tiet.html?id=${x.id}" class="btn secondary small">Xem chi tiết</a>
                            </td>
                        </tr>`).join('')}
                    </tbody>
                </table>
            </div>`;
        } else {
            inner = `
            <h1>Quản lý đơn hàng</h1>
            <div class="panel">
                <h2>Danh sách tất cả ${orders.length} đơn hàng</h2>
                ${tableOrders(orders.slice().reverse())}
            </div>`;
        }

        $('#app').innerHTML = `
        <div class="adminwrap">
            <div class="shell">
                <div class="adminlayout">
                    ${nav}
                    <main>${inner}</main>
                </div>
            </div>
        </div>`;
    }

    function render() {
        if (page === 'index') home();
        else if (page === 'cua-hang') listing();
        else if (page === 'chi-tiet') detail();
        else if (page === 'gio-hang') cartPage();
        else if (page === 'thanh-toan') checkout();
        else if (page === 'tai-khoan') account();
        else admin();
        count();
    }

    document.addEventListener('click', e => {
        let b = e.target.closest('[data-add],[data-remove],[data-cat],[data-status],#saveprofile');
        if (!b) return;

        if (b.dataset.add) {
            let id = Number(b.dataset.add);
            let qty = Math.max(1, Number($('#qty')?.value || 1));
            let x = cart.find(y => y.id === id);
            if (x) x.qty += qty;
            else cart.push({ id, qty });
            save();
            count();
            toast('Đã thêm ' + qty + ' sản phẩm vào giỏ hàng');
        }

        if (b.dataset.remove) {
            cart = cart.filter(y => y.id !== Number(b.dataset.remove));
            save();
            render();
            toast('Đã xóa sản phẩm khỏi giỏ');
        }

        if (b.dataset.cat) {
            state.category = b.dataset.cat;
            $$('[data-cat]').forEach(x => x.classList.toggle('active', x.dataset.cat === state.category));
            productGrid(page === 'index' ? 12 : undefined);
        }

        if (b.dataset.status) {
            let id = Number(b.dataset.status);
            let o = orders.find(x => x.id === id);
            if (o) {
                o.status = o.status === 'Chờ xác nhận' ? 'Đang xử lý' : o.status === 'Đang xử lý' ? 'Hoàn tất' : 'Chờ xác nhận';
                save();
                render();
                toast('Đã cập nhật trạng thái đơn #' + (o.code || o.id) + ' thành: ' + o.status);
            }
        }

        if (b.id === 'saveprofile') {
            let nameVal = $('#profile')?.value || '';
            let phoneVal = $('#profilephone')?.value || '';
            localStorage.setItem(type + '_name', nameVal);
            localStorage.setItem(type + '_phone', phoneVal);
            toast('Đã lưu thông tin tài khoản thành công!');
        }
    });

    document.addEventListener('change', e => {
        if (e.target.id === 'sort') {
            state.sort = e.target.value;
            productGrid();
        }
        if (e.target.id === 'maxprice') {
            state.max = e.target.value;
            productGrid();
        }
        if (e.target.dataset.qty) {
            let x = cart.find(y => y.id === Number(e.target.dataset.qty));
            if (x) {
                x.qty = Math.max(1, Number(e.target.value) || 1);
                save();
                render();
            }
        }
        if (e.target.dataset.stock) {
            let id = e.target.dataset.stock;
            stock[id] = Math.max(0, Number(e.target.value) || 0);
            save();
            toast('Đã cập nhật số lượng tồn kho sản phẩm #' + id);
        }
    });

    document.addEventListener('submit', e => {
        if (e.target.id === 'searchform') {
            e.preventDefault();
            let q = $('#searchinput').value.trim();
            if (page !== 'cua-hang') {
                location.href = 'cua-hang.html?q=' + encodeURIComponent(q);
            } else {
                state.search = q;
                productGrid();
            }
            return;
        }

        if (e.target.id === 'orderform') {
            e.preventDefault();
            if (!cart.length) {
                toast('Giỏ hàng đang trống! Vui lòng chọn sản phẩm.');
                return;
            }

            let f = e.target;
            let form = new FormData(f);
            let subtotal = cart.reduce((s, y) => s + (item(y.id)?.price || 0) * y.qty, 0);
            let shippingFee = subtotal >= 200000 ? 0 : 15000;
            let total = subtotal + shippingFee;

            let now = new Date();
            let orderCode = 'DH' + now.getFullYear() + String(now.getMonth() + 1).padStart(2, '0') + String(now.getDate()).padStart(2, '0') + String(orders.length + 1).padStart(2, '0');

            let newOrder = {
                id: Date.now(),
                code: orderCode,
                name: form.get('name'),
                phone: form.get('phone'),
                email: form.get('email') || '',
                address: form.get('address'),
                payment: form.get('payment'),
                date: now.toLocaleDateString('vi-VN'),
                status: 'Chờ xác nhận',
                subtotal: subtotal,
                shippingFee: shippingFee,
                total: total,
                note: form.get('note') || '',
                items: [...cart]
            };

            // Trừ tồn kho tạm tính
            cart.forEach(c => {
                if (stock[c.id] !== undefined) {
                    stock[c.id] = Math.max(0, stock[c.id] - c.qty);
                }
            });

            orders.push(newOrder);
            cart = [];
            save();
            count();

            $('#app').innerHTML = `
            <div class="shell">
                <div class="panel" style="max-width:660px;margin:50px auto;text-align:center;padding:35px">
                    <div style="font-size:50px;color:var(--accent);margin-bottom:15px">✓</div>
                    <h1 style="margin-bottom:10px">Đặt hàng thành công!</h1>
                    <p style="font-size:16px;color:var(--ink)">Mã đơn hàng: <b style="color:var(--accent)">${newOrder.code}</b></p>
                    <p class="muted">Cảm ơn bạn đã ủng hộ TapHoa247. Cửa hàng sẽ liên hệ xác nhận đơn qua số điện thoại <b>${escapeHtml(newOrder.phone)}</b> và giao hàng trong thời gian sớm nhất.</p>
                    <div style="margin-top:28px;display:flex;gap:12px;justify-content:center">
                        <a class="btn" href="tai-khoan.html">Xem đơn hàng của tôi</a>
                        <a class="btn secondary" href="cua-hang.html">Tiếp tục mua hàng</a>
                    </div>
                </div>
            </div>`;
            window.scrollTo(0, 0);
        }
    });

    let qp = new URLSearchParams(location.search).get('q');
    if (qp) state.search = qp;
    let sInput = $('#searchinput');
    if (sInput) sInput.value = qp || '';

    render();
})();
