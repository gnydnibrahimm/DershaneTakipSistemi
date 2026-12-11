// AkademiTakip — Dershane Takip Sistemi SPA Uygulaması
const App = (() => {
  const state = {
    user: null,
    page: 'dashboard',
    cache: { siniflar: [], veliler: [], ogretmenler: [], ogrenciler: [], dersler: [], program: [] }
  };

  // ---------------- YARDIMCILAR ----------------
  const esc = (s) => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  const fmtMoney = (n) => new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(Number(n || 0)) + ' ₺';
  const fmtDate = (d) => d ? String(d).slice(0, 10).split('-').reverse().join('.') : '-';
  const todayIso = () => new Date().toISOString().slice(0, 10);

  function toast(msg, type = 'success') {
    const el = document.createElement('div');
    el.className = `toast toast-${type}`;
    el.textContent = msg;
    document.getElementById('toast-container').appendChild(el);
    setTimeout(() => el.remove(), 3800);
  }

  function openModal(title, html, onReady) {
    document.getElementById('modal-title').textContent = title;
    const body = document.getElementById('modal-body');
    body.innerHTML = html;
    document.getElementById('modal-backdrop').classList.remove('hidden');
    if (onReady) onReady(body);
  }

  function closeModal() {
    document.getElementById('modal-backdrop').classList.add('hidden');
    document.getElementById('modal-body').innerHTML = '';
  }

  const isAdmin = () => state.user?.rol === 'Yonetici';
  const isTeacherOrAdmin = () => state.user?.rol === 'Yonetici' || state.user?.rol === 'Ogretmen';

  function statusBadge(durum) {
    const map = {
      Geldi: ['badge-green', 'Geldi'],
      Gelmedi: ['badge-red', 'Gelmedi'],
      GecKaldi: ['badge-amber', 'Geç Kaldı'],
      Izinli: ['badge-blue', 'İzinli'],
      Odendi: ['badge-green', 'Ödendi'],
      Bekliyor: ['badge-gray', 'Bekliyor'],
      KismiOdendi: ['badge-amber', 'Kısmi Ödendi'],
      Gecikti: ['badge-red', 'Gecikti']
    };
    const [cls, txt] = map[durum] || ['badge-gray', durum];
    return `<span class="badge ${cls}">${esc(txt)}</span>`;
  }

  // ---------------- MENÜ & NAVİGASYON ----------------
  const ICONS = {
    dash: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="3" y="3" width="7" height="9"/><rect x="14" y="3" width="7" height="5"/><rect x="14" y="12" width="7" height="9"/><rect x="3" y="16" width="7" height="5"/></svg>',
    users: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>',
    school: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M22 10v6M2 10l10-5 10 5-10 5z"/><path d="M6 12v5c3 3 9 3 12 0v-5"/></svg>',
    cal: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/></svg>',
    check: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="9 11 12 14 22 4"/><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"/></svg>',
    chart: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6" y1="20" x2="6" y2="14"/></svg>',
    wallet: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="2" y="5" width="20" height="14" rx="2"/><line x1="2" y1="10" x2="22" y2="10"/></svg>',
    code: '<svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="16 18 22 12 16 6"/><polyline points="8 6 2 12 8 18"/></svg>'
  };

  function getMenuGroups() {
    const r = state.user?.rol;
    if (r === 'Ogrenci') {
      return [
        { label: 'Öğrenci Portalı', items: [
          { id: 'dashboard', label: 'Genel Bakış', icon: ICONS.dash },
          { id: 'program', label: 'Ders Programım', icon: ICONS.cal },
          { id: 'yoklama', label: 'Devamsızlıklarım', icon: ICONS.check },
          { id: 'sinavlar', label: 'Deneme Sonuçlarım', icon: ICONS.chart },
          { id: 'odemeler', label: 'Taksit & Ödemelerim', icon: ICONS.wallet }
        ]},
        { label: 'Ders Sunumu', items: [
          { id: 'oop', label: 'OOP & Veritabanı Mimarisi', icon: ICONS.code }
        ]}
      ];
    }
    const groups = [
      { label: 'Genel', items: [{ id: 'dashboard', label: 'Genel Bakış', icon: ICONS.dash }] },
      { label: 'Akademik Yönetim', items: [
        { id: 'ogrenciler', label: 'Öğrenciler & Veliler', icon: ICONS.users },
        { id: 'akademik', label: 'Öğretmenler & Sınıflar', icon: ICONS.school },
        { id: 'program', label: 'Haftalık Ders Programı', icon: ICONS.cal }
      ]},
      { label: 'Takip & Analiz', items: [
        { id: 'yoklama', label: 'Yoklama Takibi', icon: ICONS.check },
        { id: 'sinavlar', label: 'Deneme Sınavları', icon: ICONS.chart },
        ...(isAdmin() ? [{ id: 'odemeler', label: 'Ödeme & Taksitler', icon: ICONS.wallet }] : [])
      ]},
      { label: 'Sunum Modu', items: [
        { id: 'oop', label: 'OOP & Veritabanı Mimarisi', icon: ICONS.code }
      ]}
    ];
    return groups;
  }

  function renderSidebar() {
    const nav = document.getElementById('sidebar-nav');
    nav.innerHTML = getMenuGroups().map(g => `
      <div class="nav-group">
        <div class="nav-group-label">${esc(g.label)}</div>
        ${g.items.map(it => `
          <button class="nav-item ${state.page === it.id ? 'active' : ''}" data-page="${it.id}">
            ${it.icon}
            <span>${esc(it.label)}</span>
          </button>
        `).join('')}
      </div>
    `).join('');

    nav.querySelectorAll('.nav-item').forEach(btn => {
      btn.addEventListener('click', () => {
        document.getElementById('sidebar').classList.remove('open');
        navigate(btn.dataset.page);
      });
    });

    const initials = (state.user.adSoyad || 'KU').split(' ').map(w => w[0]).slice(0, 2).join('').toUpperCase();
    document.getElementById('user-avatar').textContent = initials;
    document.getElementById('user-name').textContent = state.user.adSoyad;
    const roleMap = { Yonetici: 'Yönetici', Ogretmen: 'Öğretmen', Ogrenci: 'Öğrenci' };
    document.getElementById('user-role-badge').textContent = roleMap[state.user.rol] || state.user.rol;
  }

  function setHeader(title, subtitle, actionsHtml = '') {
    document.getElementById('page-title').textContent = title;
    document.getElementById('page-subtitle').textContent = subtitle;
    document.getElementById('topbar-actions').innerHTML = actionsHtml;
  }

  async function navigate(page) {
    state.page = page;
    renderSidebar();
    const content = document.getElementById('page-content');
    content.innerHTML = '<div class="card"><div class="empty-state">Veriler yükleniyor...</div></div>';
    try {
      if (page === 'dashboard') await renderDashboard();
      else if (page === 'ogrenciler') await renderOgrencilerPage();
      else if (page === 'akademik') await renderAkademikPage();
      else if (page === 'program') await renderProgramPage();
      else if (page === 'yoklama') await renderYoklamaPage();
      else if (page === 'sinavlar') await renderSinavlarPage();
      else if (page === 'odemeler') await renderOdemelerPage();
      else if (page === 'oop') await renderOopPage();
    } catch (err) {
      content.innerHTML = `<div class="card"><div class="card-body"><div class="inline-error">${esc(err.message)}</div></div></div>`;
    }
  }

  // ---------------- 1. GENEL BAKIŞ ----------------
  async function renderDashboard() {
    const data = await Api.get('/api/dashboard');
    const content = document.getElementById('page-content');

    if (data.rol === 'Ogrenci') {
      setHeader('Öğrenci Genel Bakışı', `${data.ogrenci?.tamAd || ''} — ${data.ogrenci?.sinifAdi || 'Sınıf atanmadı'} (${data.ogrenci?.alan || ''})`);
      const k = data.kartlar;
      content.innerHTML = `
        <div class="stats-grid">
          <div class="stat-card"><div class="stat-label">Ders Katılım Oranı</div><div class="stat-value mono">%${k.katilimOrani}</div><div class="stat-meta">Devamsızlık: ${k.devamsizlikSayisi} ders</div></div>
          <div class="stat-card"><div class="stat-label">Son Deneme Neti</div><div class="stat-value mono">${Number(k.sonSinavNeti).toFixed(2)}</div><div class="stat-meta">Toplam ${k.toplamSinav} deneme</div></div>
          <div class="stat-card"><div class="stat-label">Kalan Taksit Borcu</div><div class="stat-value mono">${fmtMoney(k.kalanBorc)}</div><div class="stat-meta">Ödeme planı özeti</div></div>
          <div class="stat-card"><div class="stat-label">Öğrenci Numarası</div><div class="stat-value mono">${esc(data.ogrenci?.ogrenciNo || '-')}</div><div class="stat-meta">Veli: ${esc(data.ogrenci?.veliAdSoyad || '-')}</div></div>
        </div>
        <div class="grid-2">
          <div class="card">
            <div class="card-header"><div><h3 class="card-title">Deneme Net Gelişimim</h3><p class="card-sub">TYT &amp; AYT net trendi</p></div></div>
            <div class="card-body">${Charts.renderNetTrendChart(data.sinavTrendi, 'sinavAdi', 'net')}</div>
          </div>
          <div class="card">
            <div class="card-header"><div><h3 class="card-title">Yaklaşan Ödemelerim</h3><p class="card-sub">Ödenmemiş taksitler</p></div></div>
            <div class="table-wrap">
              ${data.yaklasanOdemeler.length ? `
                <table><thead><tr><th>Taksit</th><th>Son Tarih</th><th>Kalan</th><th>Durum</th></tr></thead>
                <tbody>${data.yaklasanOdemeler.map(o => `
                  <tr><td>${o.taksitNo}/${o.toplamTaksit} — ${esc(o.aciklama)}</td><td class="mono">${fmtDate(o.sonOdemeTarihi)}</td><td class="mono">${fmtMoney(o.kalanTutar)}</td><td>${statusBadge(o.durumMetni)}</td></tr>
                `).join('')}</tbody></table>
              ` : '<div class="empty-state">Bekleyen taksit borcunuz bulunmuyor.</div>'}
            </div>
          </div>
        </div>
      `;
      return;
    }

    setHeader('Genel Bakış', 'Kurumun anlık akademik, yoklama, sınav ve tahsilat göstergeleri', `
      ${isAdmin() ? '<button class="btn btn-primary btn-sm" id="dash-add-ogr">+ Yeni Öğrenci</button>' : ''}
      <button class="btn btn-secondary btn-sm" id="dash-go-oop">OOP Sunum Ekranı</button>
    `);

    const k = data.kartlar;
    content.innerHTML = `
      <div class="stats-grid">
        <div class="stat-card">
          <div class="stat-label">Aktif Öğrenci</div>
          <div class="stat-value mono">${k.aktifOgrenci}</div>
          <div class="stat-meta">${k.sinifSayisi} aktif şube • ${k.ogretmenSayisi} öğretmen</div>
        </div>
        <div class="stat-card">
          <div class="stat-label">Genel Devam Oranı</div>
          <div class="stat-value mono">%${k.devamOrani}</div>
          <div class="stat-meta">Tüm kayıtlı ders yoklamaları</div>
        </div>
        <div class="stat-card">
          <div class="stat-label">Toplam Tahsilat</div>
          <div class="stat-value mono">${fmtMoney(k.toplamTahsilat)}</div>
          <div class="stat-meta">Tahsilat oranı: %${k.tahsilatOrani}</div>
        </div>
        <div class="stat-card">
          <div class="stat-label">Kalan Alacak</div>
          <div class="stat-value mono">${fmtMoney(k.kalanBorc)}</div>
          <div class="stat-meta">${k.gecikmisTaksitSayisi > 0 ? `<span style="color:var(--red);font-weight:600">${k.gecikmisTaksitSayisi} gecikmiş taksit</span>` : 'Gecikmiş taksit yok'}</div>
        </div>
      </div>

      <div class="grid-2">
        <div class="card">
          <div class="card-header"><div><h3 class="card-title">Deneme Sınavı Ortalama Net Trendi</h3><p class="card-sub">TYT ve AYT denemelerine göre kurum net ortalaması</p></div></div>
          <div class="card-body">${Charts.renderNetTrendChart(data.sinavGruplari, 'sinavAdi', 'ortalamaNet')}</div>
        </div>
        <div class="card">
          <div class="card-header"><div><h3 class="card-title">Yoklama Dağılımı</h3><p class="card-sub">Kayıtlı yoklama durumlarının oranları</p></div></div>
          <div class="card-body">${Charts.renderAttendanceBar(data.yoklamaDagilimi)}</div>
        </div>
      </div>

      <div class="grid-2">
        <div class="card">
          <div class="card-header"><div><h3 class="card-title">Son Deneme Sınavı Sonuçları</h3><p class="card-sub">Polimorfik TYT / AYT hesaplamaları</p></div></div>
          <div class="table-wrap">
            <table>
              <thead><tr><th>Öğrenci</th><th>Sınav</th><th>Tür</th><th class="text-right">Net</th><th class="text-right">Puan</th></tr></thead>
              <tbody>
                ${data.sonSinavlar.map(s => `
                  <tr>
                    <td><strong>${esc(s.ogrenciAdi)}</strong><div class="muted" style="font-size:11.5px">${esc(s.sinifAdi)}</div></td>
                    <td>${esc(s.sinavAdi)}<div class="muted mono" style="font-size:11px">${esc(s.tarih)}</div></td>
                    <td><span class="badge ${s.sinavTuru === 'TYT' ? 'badge-teal' : 'badge-blue'}">${esc(s.sinavTuru)}</span></td>
                    <td class="text-right mono"><strong>${Number(s.net).toFixed(2)}</strong></td>
                    <td class="text-right mono">${Number(s.puan).toFixed(2)}</td>
                  </tr>
                `).join('') || '<tr><td colspan="5" class="empty-state">Kayıt yok</td></tr>'}
              </tbody>
            </table>
          </div>
        </div>

        <div class="card">
          <div class="card-header"><div><h3 class="card-title">Gecikmiş / Kısmi Ödemeler</h3><p class="card-sub">Takip gerektiren öğrenci taksitleri</p></div></div>
          <div class="table-wrap">
            <table>
              <thead><tr><th>Öğrenci</th><th>Taksit</th><th>Son Tarih</th><th class="text-right">Kalan</th><th>Durum</th></tr></thead>
              <tbody>
                ${data.gecikmisOdemeler.map(o => `
                  <tr>
                    <td><strong>${esc(o.ogrenciAdi)}</strong><div class="muted mono" style="font-size:11px">${esc(o.ogrenciNo)}</div></td>
                    <td class="mono">${o.taksitNo}/${o.toplamTaksit}</td>
                    <td class="mono">${esc(o.sonOdemeTarihi)}</td>
                    <td class="text-right mono"><strong>${fmtMoney(o.kalanTutar)}</strong></td>
                    <td>${statusBadge(o.durum)}</td>
                  </tr>
                `).join('') || '<tr><td colspan="5" class="empty-state">Gecikmiş ödeme bulunmuyor.</td></tr>'}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    `;

    document.getElementById('dash-add-ogr')?.addEventListener('click', () => navigate('ogrenciler').then(() => openOgrenciModal()));
    document.getElementById('dash-go-oop')?.addEventListener('click', () => navigate('oop'));
  }

  // ---------------- 2. ÖĞRENCİLER & VELİLER ----------------
  async function renderOgrencilerPage(activeTab = 'ogrenciler') {
    const [ogrenciler, veliler, siniflar] = await Promise.all([
      Api.get('/api/ogrenciler'),
      Api.get('/api/veliler'),
      Api.get('/api/siniflar')
    ]);
    state.cache = { ...state.cache, ogrenciler, veliler, siniflar };

    setHeader('Öğrenciler & Veliler', 'Kayıt, şube/alan ataması, veli eşleştirmesi ve detaylı öğrenci dosyası', `
      ${isAdmin() ? `
        <button class="btn btn-secondary btn-sm" id="btn-new-veli">+ Yeni Veli</button>
        <button class="btn btn-primary btn-sm" id="btn-new-ogr">+ Yeni Öğrenci</button>
      ` : ''}
    `);

    const content = document.getElementById('page-content');
    content.innerHTML = `
      <div class="toolbar">
        <div class="tabs">
          <button class="tab-btn ${activeTab === 'ogrenciler' ? 'active' : ''}" data-tab="ogrenciler">Öğrenciler (${ogrenciler.length})</button>
          <button class="tab-btn ${activeTab === 'veliler' ? 'active' : ''}" data-tab="veliler">Veliler (${veliler.length})</button>
        </div>
        ${activeTab === 'ogrenciler' ? `
          <div class="filter-row">
            <input type="text" id="ogr-search" placeholder="Ad, soyad veya no ara..." style="width:220px;" />
            <select id="ogr-sinif-filter" style="width:170px;">
              <option value="">Tüm Sınıflar</option>
              ${siniflar.map(s => `<option value="${s.id}">${esc(s.sinifAdi)}</option>`).join('')}
            </select>
          </div>
        ` : ''}
      </div>
      <div id="ogr-tab-container" class="card"></div>
    `;

    content.querySelectorAll('.tab-btn').forEach(b => b.addEventListener('click', () => renderOgrencilerPage(b.dataset.tab)));
    document.getElementById('btn-new-ogr')?.addEventListener('click', () => openOgrenciModal());
    document.getElementById('btn-new-veli')?.addEventListener('click', () => openVeliModal());

    const container = document.getElementById('ogr-tab-container');

    if (activeTab === 'veliler') {
      container.innerHTML = `
        <div class="table-wrap">
          <table>
            <thead><tr><th>Veli Ad Soyad</th><th>Yakınlık</th><th>Telefon</th><th>E-posta</th><th>Meslek &amp; Adres</th>${isAdmin() ? '<th class="text-right">İşlem</th>' : ''}</tr></thead>
            <tbody>
              ${veliler.map(v => `
                <tr>
                  <td><strong>${esc(v.tamAd)}</strong><div class="muted mono" style="font-size:11px">TC: ${esc(v.tcKimlikNo || '-')}</div></td>
                  <td><span class="badge badge-gray">${esc(v.yakinlikDerecesi)}</span></td>
                  <td class="mono">${esc(v.telefon)}</td>
                  <td>${esc(v.email || '-')}</td>
                  <td>${esc(v.meslek || '-')}<div class="muted" style="font-size:11.5px">${esc(v.adres || '')}</div></td>
                  ${isAdmin() ? `
                    <td class="text-right"><div class="row-actions">
                      <button class="btn btn-ghost btn-sm" data-edit-veli="${v.id}">Düzenle</button>
                      <button class="btn btn-danger btn-sm" data-del-veli="${v.id}">Sil</button>
                    </div></td>
                  ` : ''}
                </tr>
              `).join('') || '<tr><td colspan="6" class="empty-state">Kayıtlı veli yok.</td></tr>'}
            </tbody>
          </table>
        </div>
      `;
      container.querySelectorAll('[data-edit-veli]').forEach(b => b.addEventListener('click', () => {
        const v = veliler.find(x => x.id === Number(b.dataset.editVeli));
        if (v) openVeliModal(v);
      }));
      container.querySelectorAll('[data-del-veli]').forEach(b => b.addEventListener('click', async () => {
        if (!confirm('Bu veliyi silmek istediğinize emin misiniz?')) return;
        await Api.del(`/api/veliler/${b.dataset.delVeli}`);
        toast('Veli kaydı silindi.');
        renderOgrencilerPage('veliler');
      }));
      return;
    }

    function drawOgrenciTable() {
      const q = (document.getElementById('ogr-search')?.value || '').toLowerCase();
      const sid = document.getElementById('ogr-sinif-filter')?.value || '';
      const filtered = ogrenciler.filter(o =>
        (!q || o.tamAd.toLowerCase().includes(q) || o.ogrenciNo.toLowerCase().includes(q)) &&
        (!sid || String(o.sinifId || '') === sid)
      );

      container.innerHTML = `
        <div class="table-wrap">
          <table>
            <thead><tr><th>No</th><th>Öğrenci</th><th>Sınıf / Alan</th><th>Veli &amp; İletişim</th><th>Durum</th><th class="text-right">İşlemler</th></tr></thead>
            <tbody>
              ${filtered.map(o => `
                <tr>
                  <td class="mono"><strong>${esc(o.ogrenciNo)}</strong></td>
                  <td><strong>${esc(o.tamAd)}</strong><div class="muted mono" style="font-size:11px">${esc(o.telefon || o.email || '-')}</div></td>
                  <td><span class="badge badge-teal">${esc(o.sinifAdi || 'Atanmadı')}</span> <span class="badge badge-blue">${esc(o.alan)}</span></td>
                  <td>${esc(o.veliAdSoyad || '-')}<div class="muted mono" style="font-size:11px">${esc(o.veliTelefon || '')}</div></td>
                  <td><span class="badge ${o.aktifMi ? 'badge-green' : 'badge-gray'}">${o.aktifMi ? 'Aktif' : 'Pasif'}</span></td>
                  <td class="text-right"><div class="row-actions">
                    <button class="btn btn-secondary btn-sm" data-detail-ogr="${o.id}">Dosya</button>
                    ${isAdmin() ? `
                      <button class="btn btn-ghost btn-sm" data-edit-ogr="${o.id}">Düzenle</button>
                      <button class="btn btn-danger btn-sm" data-del-ogr="${o.id}">Sil</button>
                    ` : ''}
                  </div></td>
                </tr>
              `).join('') || '<tr><td colspan="6" class="empty-state">Eşleşen öğrenci bulunamadı.</td></tr>'}
            </tbody>
          </table>
        </div>
      `;

      container.querySelectorAll('[data-detail-ogr]').forEach(b => b.addEventListener('click', () => openOgrenciDetay(Number(b.dataset.detailOgr))));
      container.querySelectorAll('[data-edit-ogr]').forEach(b => b.addEventListener('click', () => {
        const o = ogrenciler.find(x => x.id === Number(b.dataset.editOgr));
        if (o) openOgrenciModal(o);
      }));
      container.querySelectorAll('[data-del-ogr]').forEach(b => b.addEventListener('click', async () => {
        if (!confirm('Öğrenciyi ve bağlı takip kayıtlarını silmek istediğinize emin misiniz?')) return;
        await Api.del(`/api/ogrenciler/${b.dataset.delOgr}`);
        toast('Öğrenci silindi.');
        renderOgrencilerPage('ogrenciler');
      }));
    }

    drawOgrenciTable();
    document.getElementById('ogr-search')?.addEventListener('input', drawOgrenciTable);
    document.getElementById('ogr-sinif-filter')?.addEventListener('change', drawOgrenciTable);
  }

  function openOgrenciModal(ogr = null) {
    const siniflar = state.cache.siniflar || [];
    const veliler = state.cache.veliler || [];
    openModal(ogr ? 'Öğrenci Bilgilerini Düzenle' : 'Yeni Öğrenci Kaydı', `
      <form id="ogr-form" class="form-stack">
        <div class="form-grid-2">
          <div class="field"><label>Öğrenci No *</label><input name="ogrenciNo" required value="${esc(ogr?.ogrenciNo || '2026-' + Math.floor(200 + Math.random() * 799))}" /></div>
          <div class="field"><label>Alan *</label>
            <select name="alan">${['SAY', 'EA', 'SOZ', 'DIL', 'TYT'].map(a => `<option value="${a}" ${ogr?.alan === a ? 'selected' : ''}>${a}</option>`).join('')}</select>
          </div>
          <div class="field"><label>Ad *</label><input name="ad" required value="${esc(ogr?.ad || '')}" /></div>
          <div class="field"><label>Soyad *</label><input name="soyad" required value="${esc(ogr?.soyad || '')}" /></div>
          <div class="field"><label>TC Kimlik No (11 Hane)</label><input name="tcKimlikNo" maxlength="11" placeholder="Opsiyonel, 11 rakam" value="${esc(ogr?.tcKimlikNo || '')}" /></div>
          <div class="field"><label>Telefon</label><input name="telefon" placeholder="05xx xxx xx xx" value="${esc(ogr?.telefon || '')}" /></div>
          <div class="field"><label>E-posta</label><input name="email" type="email" value="${esc(ogr?.email || '')}" /></div>
          <div class="field"><label>Kayıt Tarihi</label><input name="kayitTarihi" type="date" value="${ogr ? String(ogr.kayitTarihi).slice(0, 10) : todayIso()}" /></div>
          <div class="field"><label>Sınıf</label>
            <select name="sinifId"><option value="">Seçiniz...</option>${siniflar.map(s => `<option value="${s.id}" ${ogr?.sinifId === s.id ? 'selected' : ''}>${esc(s.sinifAdi)} (${s.mevcutOgrenciSayisi}/${s.kontenjan})</option>`).join('')}</select>
          </div>
          <div class="field"><label>Veli</label>
            <select name="veliId"><option value="">Seçiniz...</option>${veliler.map(v => `<option value="${v.id}" ${ogr?.veliId === v.id ? 'selected' : ''}>${esc(v.tamAd)} (${esc(v.yakinlikDerecesi)})</option>`).join('')}</select>
          </div>
        </div>
        <label style="display:flex;align-items:center;gap:8px;font-size:13px;">
          <input type="checkbox" name="aktifMi" ${ogr?.aktifMi !== false ? 'checked' : ''} style="width:auto;" /> Aktif öğrenci kaydı
        </label>
        <div id="modal-err" class="inline-error hidden"></div>
        <div class="modal-footer">
          <button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button>
          <button type="submit" class="btn btn-primary">${ogr ? 'Güncelle' : 'Kaydet'}</button>
        </div>
      </form>
    `, (body) => {
      body.querySelector('#ogr-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const payload = {
          ogrenciNo: fd.get('ogrenciNo'),
          ad: fd.get('ad'),
          soyad: fd.get('soyad'),
          tcKimlikNo: fd.get('tcKimlikNo'),
          telefon: fd.get('telefon'),
          email: fd.get('email'),
          alan: fd.get('alan'),
          sinifId: fd.get('sinifId') ? Number(fd.get('sinifId')) : null,
          veliId: fd.get('veliId') ? Number(fd.get('veliId')) : null,
          kayitTarihi: fd.get('kayitTarihi') || todayIso(),
          aktifMi: fd.get('aktifMi') === 'on'
        };
        try {
          if (ogr) await Api.put(`/api/ogrenciler/${ogr.id}`, payload);
          else await Api.post('/api/ogrenciler', payload);
          closeModal();
          toast(ogr ? 'Öğrenci güncellendi.' : 'Yeni öğrenci eklendi.');
          renderOgrencilerPage('ogrenciler');
        } catch (err) {
          const errEl = body.querySelector('#modal-err');
          errEl.textContent = err.message;
          errEl.classList.remove('hidden');
        }
      });
    });
  }

  function openVeliModal(v = null) {
    openModal(v ? 'Veli Düzenle' : 'Yeni Veli Ekle', `
      <form id="veli-form" class="form-stack">
        <div class="form-grid-2">
          <div class="field"><label>Ad *</label><input name="ad" required value="${esc(v?.ad || '')}" /></div>
          <div class="field"><label>Soyad *</label><input name="soyad" required value="${esc(v?.soyad || '')}" /></div>
          <div class="field"><label>Yakınlık *</label><select name="yakinlikDerecesi">${['Anne', 'Baba', 'Abi/Abla', 'Vasi'].map(y => `<option ${v?.yakinlikDerecesi === y ? 'selected' : ''}>${y}</option>`).join('')}</select></div>
          <div class="field"><label>Telefon *</label><input name="telefon" required value="${esc(v?.telefon || '')}" /></div>
          <div class="field"><label>TC Kimlik No</label><input name="tcKimlikNo" maxlength="11" value="${esc(v?.tcKimlikNo || '')}" /></div>
          <div class="field"><label>E-posta</label><input name="email" type="email" value="${esc(v?.email || '')}" /></div>
          <div class="field"><label>Meslek</label><input name="meslek" value="${esc(v?.meslek || '')}" /></div>
          <div class="field"><label>Adres</label><input name="adres" value="${esc(v?.adres || '')}" /></div>
        </div>
        <div id="modal-err" class="inline-error hidden"></div>
        <div class="modal-footer">
          <button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button>
          <button type="submit" class="btn btn-primary">${v ? 'Güncelle' : 'Kaydet'}</button>
        </div>
      </form>
    `, (body) => {
      body.querySelector('#veli-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const payload = Object.fromEntries(fd.entries());
        try {
          if (v) await Api.put(`/api/veliler/${v.id}`, payload);
          else await Api.post('/api/veliler', payload);
          closeModal();
          toast(v ? 'Veli güncellendi.' : 'Veli eklendi.');
          renderOgrencilerPage('veliler');
        } catch (err) {
          const errEl = body.querySelector('#modal-err');
          errEl.textContent = err.message;
          errEl.classList.remove('hidden');
        }
      });
    });
  }

  async function openOgrenciDetay(id) {
    const d = await Api.get(`/api/ogrenciler/${id}/detay`);
    const o = d.ogrenci;
    const kalan = d.odemeler.reduce((a, b) => a + Number(b.kalanTutar || 0), 0);
    const devamsiz = d.yoklamalar.filter(y => y.durumMetni === 'Gelmedi').length;

    openModal(`Öğrenci Dosyası — ${o.tamAd}`, `
      <div class="form-stack">
        <div class="preview-banner">
          <div>
            <div style="font-size:12px;color:var(--ink-secondary)">Kisi.GetOzetBilgi() (Polimorfizm Çıktısı)</div>
            <div class="mono" style="font-size:12.5px;margin-top:3px">${esc(d.ozetBilgi)}</div>
          </div>
        </div>
        <div class="form-grid-2">
          <div class="oop-pillar"><h3>İletişim &amp; Veli</h3><p>${esc(d.iletisimKarti)}<br/>Veli Tel: ${esc(o.veliTelefon || '-')}</p></div>
          <div class="oop-pillar"><h3>Akademik &amp; Mali Özet</h3><p>Devamsızlık: ${devamsiz} ders<br/>Sınav Sayısı: ${d.sinavlar.length}<br/>Kalan Borç: ${fmtMoney(kalan)}</p></div>
        </div>
        <div>
          <h4 style="margin:6px 0 8px">Deneme Sınavı Geçmişi</h4>
          ${d.sinavlar.length ? `
            <table><thead><tr><th>Sınav</th><th>Tür</th><th class="text-right">Net</th><th class="text-right">Puan</th></tr></thead>
            <tbody>${d.sinavlar.map(s => `<tr><td>${esc(s.sinavAdi)}</td><td><span class="badge badge-teal">${esc(s.sinavTuru)}</span></td><td class="text-right mono">${Number(s.net).toFixed(2)}</td><td class="text-right mono">${Number(s.puan).toFixed(2)}</td></tr>`).join('')}</tbody></table>
          ` : '<div class="muted">Henüz deneme kaydı yok.</div>'}
        </div>
      </div>
    `);
  }

  // ---------------- 3. ÖĞRETMENLER, SINIFLAR & DERSLER ----------------
  async function renderAkademikPage(activeTab = 'ogretmenler') {
    const [ogretmenler, siniflar, dersler] = await Promise.all([
      Api.get('/api/ogretmenler'),
      Api.get('/api/siniflar'),
      Api.get('/api/dersler')
    ]);
    state.cache = { ...state.cache, ogretmenler, siniflar, dersler };

    setHeader('Öğretmenler, Sınıflar & Dersler', 'Eğitim kadrosu, şube kontenjanları ve müfredat yönetimi', isAdmin() ? `
      <button class="btn btn-secondary btn-sm" id="btn-new-ders">+ Ders</button>
      <button class="btn btn-secondary btn-sm" id="btn-new-sinif">+ Sınıf</button>
      <button class="btn btn-primary btn-sm" id="btn-new-ogrt">+ Öğretmen</button>
    ` : '');

    const content = document.getElementById('page-content');
    content.innerHTML = `
      <div class="tabs">
        <button class="tab-btn ${activeTab === 'ogretmenler' ? 'active' : ''}" data-tab="ogretmenler">Öğretmenler (${ogretmenler.length})</button>
        <button class="tab-btn ${activeTab === 'siniflar' ? 'active' : ''}" data-tab="siniflar">Sınıflar (${siniflar.length})</button>
        <button class="tab-btn ${activeTab === 'dersler' ? 'active' : ''}" data-tab="dersler">Dersler (${dersler.length})</button>
      </div>
      <div id="akad-container" class="card"></div>
    `;

    content.querySelectorAll('.tab-btn').forEach(b => b.addEventListener('click', () => renderAkademikPage(b.dataset.tab)));
    document.getElementById('btn-new-ogrt')?.addEventListener('click', () => openOgretmenModal());
    document.getElementById('btn-new-sinif')?.addEventListener('click', () => openSinifModal());
    document.getElementById('btn-new-ders')?.addEventListener('click', () => openDersModal());

    const box = document.getElementById('akad-container');

    if (activeTab === 'siniflar') {
      box.innerHTML = `
        <div class="card-body">
          <div class="grid-3">
            ${siniflar.map(s => {
              const pct = Math.min(100, Math.round((s.mevcutOgrenciSayisi / s.kontenjan) * 100));
              return `
                <div class="stat-card">
                  <div style="display:flex;justify-content:space-between;align-items:center;">
                    <strong>${esc(s.sinifAdi)}</strong>
                    <span class="badge badge-blue">${esc(s.alan)}</span>
                  </div>
                  <div class="muted" style="font-size:12px;margin-top:4px">${esc(s.seviye)} • Danışman: ${esc(s.danismanOgretmenAdi || 'Atanmadı')}</div>
                  <div style="margin:14px 0 6px;display:flex;justify-content:space-between;font-size:12px;">
                    <span>Doluluk</span><strong class="mono">${s.mevcutOgrenciSayisi} / ${s.kontenjan}</strong>
                  </div>
                  <div class="progress-track"><div class="progress-fill" style="width:${pct}%"></div></div>
                  ${isAdmin() ? `
                    <div class="row-actions" style="margin-top:12px;">
                      <button class="btn btn-ghost btn-sm" data-edit-sinif="${s.id}">Düzenle</button>
                      <button class="btn btn-danger btn-sm" data-del-sinif="${s.id}">Sil</button>
                    </div>
                  ` : ''}
                </div>
              `;
            }).join('')}
          </div>
        </div>
      `;
      box.querySelectorAll('[data-edit-sinif]').forEach(b => b.addEventListener('click', () => openSinifModal(siniflar.find(x => x.id === Number(b.dataset.editSinif)))));
      box.querySelectorAll('[data-del-sinif]').forEach(b => b.addEventListener('click', async () => {
        if (!confirm('Sınıfı silmek istediğinize emin misiniz?')) return;
        await Api.del(`/api/siniflar/${b.dataset.delSinif}`);
        toast('Sınıf silindi.');
        renderAkademikPage('siniflar');
      }));
      return;
    }

    if (activeTab === 'dersler') {
      box.innerHTML = `
        <div class="table-wrap">
          <table>
            <thead><tr><th>Ders Adı</th><th>Alan</th><th>Haftalık Saat</th>${isAdmin() ? '<th class="text-right">İşlem</th>' : ''}</tr></thead>
            <tbody>
              ${dersler.map(d => `
                <tr>
                  <td><strong>${esc(d.dersAdi)}</strong></td>
                  <td><span class="badge badge-teal">${esc(d.alan)}</span></td>
                  <td class="mono">${d.haftalikSaat} saat</td>
                  ${isAdmin() ? `<td class="text-right"><button class="btn btn-danger btn-sm" data-del-ders="${d.id}">Sil</button></td>` : ''}
                </tr>
              `).join('')}
            </tbody>
          </table>
        </div>
      `;
      box.querySelectorAll('[data-del-ders]').forEach(b => b.addEventListener('click', async () => {
        if (!confirm('Dersi silmek istediğinize emin misiniz?')) return;
        await Api.del(`/api/dersler/${b.dataset.delDers}`);
        toast('Ders silindi.');
        renderAkademikPage('dersler');
      }));
      return;
    }

    box.innerHTML = `
      <div class="table-wrap">
        <table>
          <thead><tr><th>Öğretmen</th><th>Branş</th><th>İletişim</th><th>Başlangıç</th>${isAdmin() ? '<th class="text-right">Maaş</th><th class="text-right">İşlem</th>' : ''}</tr></thead>
          <tbody>
            ${ogretmenler.map(o => `
              <tr>
                <td><strong>${esc(o.tamAd)}</strong><div class="muted mono" style="font-size:11px">TC: ${esc(o.tcKimlikNo || '-')}</div></td>
                <td><span class="badge badge-teal">${esc(o.brans)}</span></td>
                <td class="mono">${esc(o.telefon)}<div class="muted" style="font-size:11px;font-family:var(--font-sans)">${esc(o.email || '')}</div></td>
                <td class="mono">${fmtDate(o.iseBaslamaTarihi)}</td>
                ${isAdmin() ? `
                  <td class="text-right mono">${fmtMoney(o.maas)}</td>
                  <td class="text-right"><div class="row-actions">
                    <button class="btn btn-ghost btn-sm" data-edit-ogrt="${o.id}">Düzenle</button>
                    <button class="btn btn-danger btn-sm" data-del-ogrt="${o.id}">Sil</button>
                  </div></td>
                ` : ''}
              </tr>
            `).join('')}
          </tbody>
        </table>
      </div>
    `;
    box.querySelectorAll('[data-edit-ogrt]').forEach(b => b.addEventListener('click', () => openOgretmenModal(ogretmenler.find(x => x.id === Number(b.dataset.editOgrt)))));
    box.querySelectorAll('[data-del-ogrt]').forEach(b => b.addEventListener('click', async () => {
      if (!confirm('Öğretmeni silmek istediğinize emin misiniz?')) return;
      await Api.del(`/api/ogretmenler/${b.dataset.delOgrt}`);
      toast('Öğretmen silindi.');
      renderAkademikPage('ogretmenler');
    }));
  }

  function openOgretmenModal(o = null) {
    openModal(o ? 'Öğretmen Düzenle' : 'Yeni Öğretmen', `
      <form id="ogrt-form" class="form-stack">
        <div class="form-grid-2">
          <div class="field"><label>Ad *</label><input name="ad" required value="${esc(o?.ad || '')}" /></div>
          <div class="field"><label>Soyad *</label><input name="soyad" required value="${esc(o?.soyad || '')}" /></div>
          <div class="field"><label>Branş *</label><input name="brans" required placeholder="Matematik, Fizik..." value="${esc(o?.brans || '')}" /></div>
          <div class="field"><label>Telefon *</label><input name="telefon" required value="${esc(o?.telefon || '')}" /></div>
          <div class="field"><label>E-posta</label><input name="email" type="email" value="${esc(o?.email || '')}" /></div>
          <div class="field"><label>TC Kimlik No</label><input name="tcKimlikNo" maxlength="11" value="${esc(o?.tcKimlikNo || '')}" /></div>
          <div class="field"><label>Aylık Maaş (₺)</label><input name="maas" type="number" step="100" min="0" value="${o?.maas || 42000}" /></div>
          <div class="field"><label>İşe Başlama</label><input name="iseBaslamaTarihi" type="date" value="${o ? String(o.iseBaslamaTarihi).slice(0, 10) : todayIso()}" /></div>
        </div>
        <div id="modal-err" class="inline-error hidden"></div>
        <div class="modal-footer">
          <button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button>
          <button type="submit" class="btn btn-primary">Kaydet</button>
        </div>
      </form>
    `, (body) => {
      body.querySelector('#ogrt-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const payload = { ...Object.fromEntries(fd.entries()), maas: Number(fd.get('maas')) };
        try {
          if (o) await Api.put(`/api/ogretmenler/${o.id}`, payload);
          else await Api.post('/api/ogretmenler', payload);
          closeModal(); toast('Öğretmen kaydedildi.'); renderAkademikPage('ogretmenler');
        } catch (err) {
          const el = body.querySelector('#modal-err'); el.textContent = err.message; el.classList.remove('hidden');
        }
      });
    });
  }

  function openSinifModal(s = null) {
    const ogrt = state.cache.ogretmenler || [];
    openModal(s ? 'Sınıf Düzenle' : 'Yeni Sınıf', `
      <form id="sinif-form" class="form-stack">
        <div class="form-grid-2">
          <div class="field"><label>Sınıf Adı *</label><input name="sinifAdi" required placeholder="12-SAY-B" value="${esc(s?.sinifAdi || '')}" /></div>
          <div class="field"><label>Seviye *</label><select name="seviye">${['11. Sınıf', '12. Sınıf', 'Mezun', '8. Sınıf (LGS)'].map(v => `<option ${s?.seviye === v ? 'selected' : ''}>${v}</option>`).join('')}</select></div>
          <div class="field"><label>Alan *</label><select name="alan">${['SAY', 'EA', 'SOZ', 'DIL', 'TYT'].map(v => `<option ${s?.alan === v ? 'selected' : ''}>${v}</option>`).join('')}</select></div>
          <div class="field"><label>Kontenjan (1-100) *</label><input name="kontenjan" type="number" min="1" max="100" value="${s?.kontenjan || 20}" /></div>
        </div>
        <div class="field"><label>Danışman Öğretmen</label>
          <select name="danismanOgretmenId"><option value="">Seçiniz...</option>${ogrt.map(o => `<option value="${o.id}" ${s?.danismanOgretmenId === o.id ? 'selected' : ''}>${esc(o.tamAd)} (${esc(o.brans)})</option>`).join('')}</select>
        </div>
        <div id="modal-err" class="inline-error hidden"></div>
        <div class="modal-footer">
          <button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button>
          <button type="submit" class="btn btn-primary">Kaydet</button>
        </div>
      </form>
    `, (body) => {
      body.querySelector('#sinif-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        const payload = {
          sinifAdi: fd.get('sinifAdi'), seviye: fd.get('seviye'), alan: fd.get('alan'),
          kontenjan: Number(fd.get('kontenjan')),
          danismanOgretmenId: fd.get('danismanOgretmenId') ? Number(fd.get('danismanOgretmenId')) : null
        };
        try {
          if (s) await Api.put(`/api/siniflar/${s.id}`, payload);
          else await Api.post('/api/siniflar', payload);
          closeModal(); toast('Sınıf kaydedildi.'); renderAkademikPage('siniflar');
        } catch (err) {
          const el = body.querySelector('#modal-err'); el.textContent = err.message; el.classList.remove('hidden');
        }
      });
    });
  }

  function openDersModal() {
    openModal('Yeni Ders Tanımla', `
      <form id="ders-form" class="form-stack">
        <div class="field"><label>Ders Adı *</label><input name="dersAdi" required placeholder="Biyoloji" /></div>
        <div class="form-grid-2">
          <div class="field"><label>Alan</label><select name="alan"><option>ORTAK</option><option>SAY</option><option>EA</option><option>SOZ</option></select></div>
          <div class="field"><label>Haftalık Saat</label><input name="haftalikSaat" type="number" min="1" max="20" value="3" /></div>
        </div>
        <div id="modal-err" class="inline-error hidden"></div>
        <div class="modal-footer"><button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button><button type="submit" class="btn btn-primary">Kaydet</button></div>
      </form>
    `, (body) => {
      body.querySelector('#ders-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        try {
          await Api.post('/api/dersler', { dersAdi: fd.get('dersAdi'), alan: fd.get('alan'), haftalikSaat: Number(fd.get('haftalikSaat')) });
          closeModal(); toast('Ders eklendi.'); renderAkademikPage('dersler');
        } catch (err) {
          const el = body.querySelector('#modal-err'); el.textContent = err.message; el.classList.remove('hidden');
        }
      });
    });
  }

  // ---------------- 4. HAFTALIK DERS PROGRAMI ----------------
  async function renderProgramPage(seciliSinifId = '') {
    const [program, siniflar, dersler, ogretmenler] = await Promise.all([
      Api.get(seciliSinifId ? `/api/ders-programi?sinifId=${seciliSinifId}` : '/api/ders-programi'),
      Api.get('/api/siniflar'),
      Api.get('/api/dersler'),
      Api.get('/api/ogretmenler')
    ]);
    state.cache = { ...state.cache, program, siniflar, dersler, ogretmenler };

    setHeader('Haftalık Ders Programı', 'Sınıf, öğretmen ve derslik bazlı haftalık program çizelgesi', isAdmin() ? `
      <button class="btn btn-primary btn-sm" id="btn-new-slot">+ Ders Saati Ekle</button>
    ` : '');

    const gunler = ['Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'];
    const content = document.getElementById('page-content');
    content.innerHTML = `
      ${isTeacherOrAdmin() ? `
        <div class="toolbar">
          <div class="filter-row">
            <label style="font-size:13px;font-weight:600;color:var(--ink-secondary)">Sınıf Filtresi:</label>
            <select id="prog-sinif-sel" style="width:200px;">
              <option value="">Tüm Sınıflar</option>
              ${siniflar.map(s => `<option value="${s.id}" ${String(seciliSinifId) === String(s.id) ? 'selected' : ''}>${esc(s.sinifAdi)}</option>`).join('')}
            </select>
          </div>
          <span class="muted" style="font-size:12.5px">Toplam ${program.length} ders oturumu</span>
        </div>
      ` : ''}
      <div class="timetable-grid">
        ${gunler.map(g => {
          const gunSlotlari = program.filter(p => p.gun === g);
          return `
            <div class="day-col">
              <div class="day-col-title">${g}</div>
              ${gunSlotlari.map(p => `
                <div class="lesson-slot">
                  <div style="display:flex;justify-content:space-between;align-items:center;">
                    <span class="lesson-slot-time">${esc(p.baslangicSaati)} - ${esc(p.bitisSaati)}</span>
                    ${isAdmin() ? `<button class="icon-btn" style="width:22px;height:22px;font-size:11px;" data-del-slot="${p.id}" title="Sil">✕</button>` : ''}
                  </div>
                  <div class="lesson-slot-title">${esc(p.dersAdi)}</div>
                  <div class="lesson-slot-meta">${esc(p.ogretmenAdi)}</div>
                  <div class="lesson-slot-meta"><span class="badge badge-gray" style="font-size:10.5px">${esc(p.sinifAdi)}</span> • ${esc(p.derslik)}</div>
                </div>
              `).join('') || '<div class="muted" style="font-size:12px;padding:8px 0;">Ders yok</div>'}
            </div>
          `;
        }).join('')}
      </div>
    `;

    document.getElementById('prog-sinif-sel')?.addEventListener('change', (e) => renderProgramPage(e.target.value));
    document.getElementById('btn-new-slot')?.addEventListener('click', () => {
      openModal('Ders Programına Oturum Ekle', `
        <form id="slot-form" class="form-stack">
          <div class="form-grid-2">
            <div class="field"><label>Sınıf *</label><select name="sinifId" required>${siniflar.map(s => `<option value="${s.id}">${esc(s.sinifAdi)}</option>`).join('')}</select></div>
            <div class="field"><label>Ders *</label><select name="dersId" required>${dersler.map(d => `<option value="${d.id}">${esc(d.dersAdi)}</option>`).join('')}</select></div>
            <div class="field"><label>Öğretmen *</label><select name="ogretmenId" required>${ogretmenler.map(o => `<option value="${o.id}">${esc(o.tamAd)} (${esc(o.brans)})</option>`).join('')}</select></div>
            <div class="field"><label>Gün *</label><select name="gun">${gunler.map(g => `<option>${g}</option>`).join('')}</select></div>
            <div class="field"><label>Başlangıç *</label><input name="baslangicSaati" type="time" value="09:00" required /></div>
            <div class="field"><label>Bitiş *</label><input name="bitisSaati" type="time" value="10:30" required /></div>
          </div>
          <div class="field"><label>Derslik *</label><input name="derslik" value="D-101" required /></div>
          <div class="modal-footer"><button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button><button type="submit" class="btn btn-primary">Ekle</button></div>
        </form>
      `, (body) => {
        body.querySelector('#slot-form').addEventListener('submit', async (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          await Api.post('/api/ders-programi', {
            sinifId: Number(fd.get('sinifId')), dersId: Number(fd.get('dersId')), ogretmenId: Number(fd.get('ogretmenId')),
            gun: fd.get('gun'), baslangicSaati: fd.get('baslangicSaati'), bitisSaati: fd.get('bitisSaati'), derslik: fd.get('derslik')
          });
          closeModal(); toast('Ders oturumu eklendi.'); renderProgramPage(seciliSinifId);
        });
      });
    });

    content.querySelectorAll('[data-del-slot]').forEach(b => b.addEventListener('click', async () => {
      if (!confirm('Bu ders saatini programdan kaldırmak istiyor musunuz?')) return;
      await Api.del(`/api/ders-programi/${b.dataset.delSlot}`);
      toast('Program kaydı silindi.');
      renderProgramPage(seciliSinifId);
    }));
  }

  // ---------------- 5. YOKLAMA TAKİBİ ----------------
  async function renderYoklamaPage() {
    const [gecmis, program] = await Promise.all([
      Api.get('/api/yoklama'),
      Api.get('/api/ders-programi')
    ]);

    setHeader('Yoklama & Devamsızlık Takibi', isTeacherOrAdmin() ? 'Ders seçerek sınıf yoklaması alın ve devamsızlık kayıtlarını inceleyin' : 'Katılım ve devamsızlık geçmişiniz');
    const content = document.getElementById('page-content');

    content.innerHTML = `
      ${isTeacherOrAdmin() ? `
        <div class="card">
          <div class="card-header">
            <div><h3 class="card-title">Hızlı Sınıf Yoklaması Al</h3><p class="card-sub">Ders oturumu ve tarih seçip tek tıkla kaydedin</p></div>
          </div>
          <div class="card-body form-stack">
            <div class="filter-row">
              <select id="yok-prog-sel" style="min-width:300px;flex:1;">
                ${program.map(p => `<option value="${p.id}">${esc(p.sinifAdi)} — ${esc(p.dersAdi)} (${esc(p.gun)} ${esc(p.baslangicSaati)})</option>`).join('')}
              </select>
              <input id="yok-date" type="date" value="${todayIso()}" style="width:170px;" />
              <button id="yok-load-btn" class="btn btn-secondary">Listeyi Getir</button>
            </div>
            <div id="yok-roster"></div>
          </div>
        </div>
      ` : ''}

      <div class="card">
        <div class="card-header"><div><h3 class="card-title">Yoklama Geçmişi</h3><p class="card-sub">Son ${gecmis.length} yoklama kaydı</p></div></div>
        <div class="table-wrap">
          <table>
            <thead><tr><th>Tarih</th><th>Öğrenci</th><th>Sınıf &amp; Ders</th><th>Durum</th><th>Açıklama</th>${isTeacherOrAdmin() ? '<th class="text-right">İşlem</th>' : ''}</tr></thead>
            <tbody>
              ${gecmis.map(y => `
                <tr>
                  <td class="mono">${fmtDate(y.tarih)}</td>
                  <td><strong>${esc(y.ogrenciAdi)}</strong> <span class="muted mono" style="font-size:11px">${esc(y.ogrenciNo)}</span></td>
                  <td><span class="badge badge-gray">${esc(y.sinifAdi)}</span> ${esc(y.dersAdi)}</td>
                  <td>${statusBadge(y.durumMetni)}</td>
                  <td class="muted">${esc(y.aciklama || '-')}</td>
                  ${isTeacherOrAdmin() ? `<td class="text-right"><button class="btn btn-danger btn-sm" data-del-yok="${y.id}">Sil</button></td>` : ''}
                </tr>
              `).join('') || '<tr><td colspan="6" class="empty-state">Yoklama kaydı bulunmuyor.</td></tr>'}
            </tbody>
          </table>
        </div>
      </div>
    `;

    content.querySelectorAll('[data-del-yok]').forEach(b => b.addEventListener('click', async () => {
      await Api.del(`/api/yoklama/${b.dataset.delYok}`);
      toast('Yoklama kaydı silindi.');
      renderYoklamaPage();
    }));

    if (isTeacherOrAdmin() && program.length) {
      async function loadRoster() {
        const pid = document.getElementById('yok-prog-sel').value;
        const tarih = document.getElementById('yok-date').value;
        const res = await Api.get(`/api/yoklama/liste?dersProgramiId=${pid}&tarih=${tarih}`);
        const roster = document.getElementById('yok-roster');
        if (!res.satirlar.length) {
          roster.innerHTML = '<div class="empty-state">Bu sınıfta kayıtlı aktif öğrenci yok.</div>';
          return;
        }
        const localRows = res.satirlar.map(r => ({ ...r }));
        const statuses = ['Geldi', 'Gelmedi', 'GecKaldi', 'Izinli'];
        const labels = { Geldi: 'Geldi', Gelmedi: 'Gelmedi', GecKaldi: 'Geç Kaldı', Izinli: 'İzinli' };

        function paintRoster() {
          roster.innerHTML = `
            <div class="table-wrap">
              <table>
                <thead><tr><th>No</th><th>Öğrenci</th><th>Yoklama Durumu</th><th>Not / Açıklama</th></tr></thead>
                <tbody>
                  ${localRows.map((r, i) => `
                    <tr>
                      <td class="mono">${esc(r.ogrenciNo)}</td>
                      <td><strong>${esc(r.ogrenciAdi)}</strong></td>
                      <td>
                        <div class="status-pills">
                          ${statuses.map(st => `<button type="button" class="pill-opt ${r.durum === st ? 'sel-' + st : ''}" data-idx="${i}" data-st="${st}">${labels[st]}</button>`).join('')}
                        </div>
                      </td>
                      <td><input type="text" data-note="${i}" value="${esc(r.aciklama)}" placeholder="İsteğe bağlı not..." /></td>
                    </tr>
                  `).join('')}
                </tbody>
              </table>
            </div>
            <div style="display:flex;justify-content:flex-end;margin-top:12px;">
              <button id="yok-save-btn" class="btn btn-primary">Yoklamayı Kaydet (${localRows.length} Öğrenci)</button>
            </div>
          `;
          roster.querySelectorAll('.pill-opt').forEach(btn => btn.addEventListener('click', () => {
            localRows[Number(btn.dataset.idx)].durum = btn.dataset.st;
            paintRoster();
          }));
          roster.querySelectorAll('[data-note]').forEach(inp => inp.addEventListener('input', () => {
            localRows[Number(inp.dataset.note)].aciklama = inp.value;
          }));
          roster.querySelector('#yok-save-btn').addEventListener('click', async () => {
            const resp = await Api.post('/api/yoklama/toplu', {
              dersProgramiId: Number(pid),
              tarih,
              kayitlar: localRows.map(r => ({ ogrenciId: r.ogrenciId, durum: r.durum, aciklama: r.aciklama }))
            });
            toast(resp.mesaj);
            renderYoklamaPage();
          });
        }
        paintRoster();
      }

      document.getElementById('yok-load-btn').addEventListener('click', loadRoster);
      await loadRoster();
    }
  }

  // ---------------- 6. DENEME SINAVLARI (TYT / AYT POLİMORFİZM) ----------------
  async function renderSinavlarPage(turFiltre = '') {
    const reqs = [Api.get('/api/sinavlar')];
    if (isTeacherOrAdmin()) reqs.push(Api.get('/api/ogrenciler'));
    const [sinavlar, ogrenciler = []] = await Promise.all(reqs);
    state.cache.ogrenciler = ogrenciler;

    setHeader('Deneme Sınavları (TYT / AYT)', 'TytSinavSonucu ve AytSinavSonucu sınıflarıyla çok biçimli (polymorphic) net ve puan hesabı', isTeacherOrAdmin() ? `
      <button class="btn btn-primary btn-sm" id="btn-new-sinav">+ Deneme Sonucu Gir</button>
    ` : '');

    const filtered = turFiltre ? sinavlar.filter(s => s.sinavTuru === turFiltre) : sinavlar;
    const content = document.getElementById('page-content');
    content.innerHTML = `
      <div class="toolbar">
        <div class="tabs">
          <button class="tab-btn ${turFiltre === '' ? 'active' : ''}" data-tur="">Tümü (${sinavlar.length})</button>
          <button class="tab-btn ${turFiltre === 'TYT' ? 'active' : ''}" data-tur="TYT">TYT (${sinavlar.filter(s => s.sinavTuru === 'TYT').length})</button>
          <button class="tab-btn ${turFiltre === 'AYT' ? 'active' : ''}" data-tur="AYT">AYT (${sinavlar.filter(s => s.sinavTuru === 'AYT').length})</button>
        </div>
      </div>

      <div class="card">
        <div class="table-wrap">
          <table>
            <thead><tr><th>Sınav &amp; Tarih</th><th>Öğrenci</th><th>Tür / C# Sınıfı</th><th>Bölüm Netleri</th><th class="text-right">Toplam Net</th><th class="text-right">Puan</th>${isTeacherOrAdmin() ? '<th class="text-right">İşlem</th>' : ''}</tr></thead>
            <tbody>
              ${filtered.map(s => {
                const bolumler = Object.entries(s.bolumler || {}).map(([k, v]) => `${k.split(' ')[0]}: <b>${Number(v.net).toFixed(1)}</b>`).join(' · ');
                return `
                  <tr>
                    <td><strong>${esc(s.sinavAdi)}</strong><div class="muted mono" style="font-size:11px">${fmtDate(s.sinavTarihi)}</div></td>
                    <td><strong>${esc(s.ogrenciAdi)}</strong><div class="muted" style="font-size:11.5px">${esc(s.sinifAdi)}</div></td>
                    <td><span class="badge ${s.sinavTuru === 'TYT' ? 'badge-teal' : 'badge-blue'}">${esc(s.sinavTuru)}</span><div class="muted mono" style="font-size:10.5px;margin-top:2px">${esc(s.sinifTuru)}</div></td>
                    <td style="font-size:12px;color:var(--ink-secondary)">${bolumler}</td>
                    <td class="text-right mono"><strong>${Number(s.toplamNet).toFixed(2)}</strong></td>
                    <td class="text-right mono"><strong style="color:var(--accent-ink)">${Number(s.hesaplananPuan).toFixed(2)}</strong></td>
                    ${isTeacherOrAdmin() ? `<td class="text-right"><button class="btn btn-danger btn-sm" data-del-sinav="${s.id}">Sil</button></td>` : ''}
                  </tr>
                `;
              }).join('') || '<tr><td colspan="7" class="empty-state">Deneme sonucu bulunamadı.</td></tr>'}
            </tbody>
          </table>
        </div>
      </div>
    `;

    content.querySelectorAll('[data-tur]').forEach(b => b.addEventListener('click', () => renderSinavlarPage(b.dataset.tur)));
    content.querySelectorAll('[data-del-sinav]').forEach(b => b.addEventListener('click', async () => {
      if (!confirm('Sınav kaydını silmek istiyor musunuz?')) return;
      await Api.del(`/api/sinavlar/${b.dataset.delSinav}`);
      toast('Sınav sonucu silindi.');
      renderSinavlarPage(turFiltre);
    }));
    document.getElementById('btn-new-sinav')?.addEventListener('click', () => openSinavModal(ogrenciler));
  }

  function openSinavModal(ogrenciler) {
    openModal('TYT / AYT Deneme Sonucu Ekle', `
      <form id="sinav-form" class="form-stack">
        <div class="form-grid-2">
          <div class="field"><label>Öğrenci *</label><select name="ogrenciId" required>${ogrenciler.map(o => `<option value="${o.id}">${esc(o.tamAd)} (${esc(o.sinifAdi || o.alan)})</option>`).join('')}</select></div>
          <div class="field"><label>Sınav Türü (Polimorfik Sınıf) *</label>
            <select name="sinavTuru" id="sinav-tur-sel"><option value="TYT">TYT (TytSinavSonucu)</option><option value="AYT">AYT (AytSinavSonucu)</option></select>
          </div>
          <div class="field"><label>Deneme Adı *</label><input name="sinavAdi" required value="Kurum Geneli Deneme-4" /></div>
          <div class="field"><label>Tarih *</label><input name="sinavTarihi" type="date" value="${todayIso()}" required /></div>
        </div>
        <div id="bolum-fields" class="form-stack"></div>
        <div class="preview-banner">
          <div><div style="font-size:12px;color:var(--ink-secondary)">Anlık Hesaplama (4 yanlış 1 doğru götürür)</div><span id="sinav-formula" style="font-size:11.5px;color:var(--ink-muted)">TYT Katsayıları</span></div>
          <div><strong id="sinav-live-net">0.00 Net</strong> &nbsp;|&nbsp; <strong id="sinav-live-puan">100.00 Puan</strong></div>
        </div>
        <div id="modal-err" class="inline-error hidden"></div>
        <div class="modal-footer"><button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button><button type="submit" class="btn btn-primary">Sonucu Kaydet</button></div>
      </form>
    `, (body) => {
      const turSel = body.querySelector('#sinav-tur-sel');
      const bolumBox = body.querySelector('#bolum-fields');

      function renderBolumler() {
        const isTyt = turSel.value === 'TYT';
        const defs = isTyt
          ? [['Türkçe (Max 40)', 40, 32, 4], ['Sosyal (Max 20)', 20, 15, 2], ['Matematik (Max 40)', 40, 30, 3], ['Fen (Max 20)', 20, 16, 2]]
          : [['AYT Matematik (Max 40)', 40, 30, 4], ['AYT Fen (Max 40)', 40, 28, 5], ['Edebiyat-Sos1 (Max 40)', 40, 0, 0], ['Sosyal-2 (Max 40)', 40, 0, 0]];

        bolumBox.innerHTML = defs.map((d, i) => `
          <div class="form-grid-4" style="align-items:end;">
            <div class="field" style="grid-column:span 2"><label>${d[0]}</label><div class="muted" style="font-size:11.5px">Doğru + Yanlış ≤ ${d[1]} (Kapsülleme kuralı)</div></div>
            <div class="field"><label>Doğru</label><input type="number" min="0" max="${d[1]}" name="b${i + 1}d" value="${d[2]}" /></div>
            <div class="field"><label>Yanlış</label><input type="number" min="0" max="${d[1]}" name="b${i + 1}y" value="${d[3]}" /></div>
          </div>
        `).join('');

        bolumBox.querySelectorAll('input').forEach(inp => inp.addEventListener('input', updatePreview));
        updatePreview();
      }

      function updatePreview() {
        const form = body.querySelector('#sinav-form');
        const fd = new FormData(form);
        const n = (d, y) => Number(fd.get(d) || 0) - Number(fd.get(y) || 0) / 4;
        const n1 = n('b1d', 'b1y'), n2 = n('b2d', 'b2y'), n3 = n('b3d', 'b3y'), n4 = n('b4d', 'b4y');
        const total = n1 + n2 + n3 + n4;
        const isTyt = turSel.value === 'TYT';
        const puan = isTyt
          ? Math.min(500, Math.max(100, 100 + n1 * 3.3 + n2 * 3.4 + n3 * 3.3 + n4 * 3.4))
          : Math.min(500, Math.max(100, 100 + n1 * 3.2 + n2 * 3.1 + n3 * 3.0 + n4 * 2.95));
        body.querySelector('#sinav-formula').textContent = isTyt ? 'TytSinavSonucu.PuanHesapla()' : 'AytSinavSonucu.PuanHesapla()';
        body.querySelector('#sinav-live-net').textContent = `${total.toFixed(2)} Net`;
        body.querySelector('#sinav-live-puan').textContent = `${puan.toFixed(2)} Puan`;
      }

      turSel.addEventListener('change', renderBolumler);
      renderBolumler();

      body.querySelector('#sinav-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const fd = new FormData(e.target);
        try {
          const res = await Api.post('/api/sinavlar', {
            ogrenciId: Number(fd.get('ogrenciId')),
            sinavAdi: fd.get('sinavAdi'),
            sinavTuru: fd.get('sinavTuru'),
            sinavTarihi: fd.get('sinavTarihi'),
            bolum1Dogru: Number(fd.get('b1d')), bolum1Yanlis: Number(fd.get('b1y')),
            bolum2Dogru: Number(fd.get('b2d')), bolum2Yanlis: Number(fd.get('b2y')),
            bolum3Dogru: Number(fd.get('b3d')), bolum3Yanlis: Number(fd.get('b3y')),
            bolum4Dogru: Number(fd.get('b4d')), bolum4Yanlis: Number(fd.get('b4y'))
          });
          closeModal(); toast(res.mesaj); renderSinavlarPage();
        } catch (err) {
          const el = body.querySelector('#modal-err'); el.textContent = err.message; el.classList.remove('hidden');
        }
      });
    });
  }

  // ---------------- 7. ÖDEMELER & TAKSİTLER ----------------
  async function renderOdemelerPage() {
    const reqs = [Api.get('/api/odemeler')];
    if (isAdmin()) reqs.push(Api.get('/api/ogrenciler'));
    const [res, ogrenciler = []] = await Promise.all(reqs);
    const { ozet, kayitlar } = res;

    setHeader('Ödeme & Taksit Takibi', 'IOdemeHesaplayici ile taksit planı oluşturma ve kapsüllenmiş Odeme.OdemeAl() tahsilat akışı', isAdmin() ? `
      <button class="btn btn-primary btn-sm" id="btn-new-plan">+ Taksit Planı Oluştur</button>
    ` : '');

    const content = document.getElementById('page-content');
    content.innerHTML = `
      <div class="stats-grid">
        <div class="stat-card"><div class="stat-label">Toplam Sözleşme Tutarı</div><div class="stat-value mono">${fmtMoney(ozet.toplamTutar)}</div></div>
        <div class="stat-card"><div class="stat-label">Tahsil Edilen</div><div class="stat-value mono" style="color:var(--green)">${fmtMoney(ozet.toplamTahsilat)}</div></div>
        <div class="stat-card"><div class="stat-label">Kalan Borç</div><div class="stat-value mono" style="color:var(--amber)">${fmtMoney(ozet.kalanBorc)}</div></div>
        <div class="stat-card"><div class="stat-label">Gecikmiş Taksit</div><div class="stat-value mono" style="color:${ozet.gecikmisSayisi ? 'var(--red)' : 'var(--ink-primary)'}">${ozet.gecikmisSayisi}</div></div>
      </div>

      <div class="card">
        <div class="table-wrap">
          <table>
            <thead><tr><th>Öğrenci</th><th>Açıklama &amp; Taksit</th><th>Son Ödeme</th><th class="text-right">Tutar</th><th class="text-right">Ödenen</th><th class="text-right">Kalan</th><th>Durum</th>${isAdmin() ? '<th class="text-right">İşlem</th>' : ''}</tr></thead>
            <tbody>
              ${kayitlar.map(o => `
                <tr>
                  <td><strong>${esc(o.ogrenciAdi)}</strong><div class="muted mono" style="font-size:11px">${esc(o.ogrenciNo)}</div></td>
                  <td>${esc(o.aciklama)} <span class="badge badge-gray mono">${o.taksitNo}/${o.toplamTaksit}</span></td>
                  <td class="mono">${fmtDate(o.sonOdemeTarihi)}</td>
                  <td class="text-right mono">${fmtMoney(o.toplamTutar)}</td>
                  <td class="text-right mono">${fmtMoney(o.odenenTutar)}</td>
                  <td class="text-right mono"><strong>${fmtMoney(o.kalanTutar)}</strong></td>
                  <td>${statusBadge(o.durumMetni)}</td>
                  ${isAdmin() ? `
                    <td class="text-right"><div class="row-actions">
                      ${o.kalanTutar > 0 ? `<button class="btn btn-primary btn-sm" data-pay-id="${o.id}" data-kalan="${o.kalanTutar}" data-ogr="${esc(o.ogrenciAdi)}">Ödeme Al</button>` : ''}
                      <button class="btn btn-danger btn-sm" data-del-od="${o.id}">Sil</button>
                    </div></td>
                  ` : ''}
                </tr>
              `).join('') || '<tr><td colspan="8" class="empty-state">Ödeme kaydı bulunmuyor.</td></tr>'}
            </tbody>
          </table>
        </div>
      </div>
    `;

    document.getElementById('btn-new-plan')?.addEventListener('click', () => {
      openModal('Yeni Taksit Planı Oluştur (Method Overloading)', `
        <form id="plan-form" class="form-stack">
          <div class="form-grid-2">
            <div class="field"><label>Öğrenci *</label><select name="ogrenciId" required>${ogrenciler.map(o => `<option value="${o.id}">${esc(o.tamAd)} (${esc(o.ogrenciNo)})</option>`).join('')}</select></div>
            <div class="field"><label>Paket / Açıklama *</label><input name="aciklama" required value="2026-2027 YKS Eğitim Paketi" /></div>
            <div class="field"><label>Toplam Tutar (₺) *</label><input name="toplamTutar" type="number" min="100" step="100" value="36000" required /></div>
            <div class="field"><label>Taksit Sayısı (1-24) *</label><input name="taksitSayisi" type="number" min="1" max="24" value="4" required /></div>
            <div class="field"><label>Peşinat (₺ - Opsiyonel)</label><input name="pesinat" type="number" min="0" step="100" value="6000" /></div>
            <div class="field"><label>İndirim Oranı (% - Opsiyonel)</label><input name="indirimOrani" type="number" min="0" max="80" step="1" value="10" /></div>
          </div>
          <div class="field"><label>İlk Taksit Tarihi *</label><input name="baslangicTarihi" type="date" value="${todayIso()}" required /></div>
          <div id="modal-err" class="inline-error hidden"></div>
          <div class="modal-footer"><button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button><button type="submit" class="btn btn-primary">Planı Oluştur</button></div>
        </form>
      `, (body) => {
        body.querySelector('#plan-form').addEventListener('submit', async (e) => {
          e.preventDefault();
          const fd = new FormData(e.target);
          try {
            const r = await Api.post('/api/odemeler/taksit-plani', {
              ogrenciId: Number(fd.get('ogrenciId')), aciklama: fd.get('aciklama'),
              toplamTutar: Number(fd.get('toplamTutar')), taksitSayisi: Number(fd.get('taksitSayisi')),
              baslangicTarihi: fd.get('baslangicTarihi'), pesinat: Number(fd.get('pesinat') || 0),
              indirimOrani: Number(fd.get('indirimOrani') || 0)
            });
            closeModal(); toast(r.mesaj); renderOdemelerPage();
          } catch (err) {
            const el = body.querySelector('#modal-err'); el.textContent = err.message; el.classList.remove('hidden');
          }
        });
      });
    });

    content.querySelectorAll('[data-pay-id]').forEach(btn => btn.addEventListener('click', () => {
      const kalan = Number(btn.dataset.kalan);
      openModal(`Tahsilat Al — ${btn.dataset.ogr}`, `
        <form id="pay-form" class="form-stack">
          <div class="preview-banner"><span>Kalan Taksit Tutarı</span><strong>${fmtMoney(kalan)}</strong></div>
          <div class="field"><label>Tahsil Edilecek Tutar (₺) *</label><input name="tutar" type="number" step="0.01" min="1" value="${kalan}" required /></div>
          <p class="muted" style="font-size:12px;margin:0">Not: Kalan tutardan yüksek değer girerseniz <code>Odeme.OdemeAl()</code> kapsülleme kuralı bunu engeller.</p>
          <div id="modal-err" class="inline-error hidden"></div>
          <div class="modal-footer"><button type="button" class="btn btn-ghost" onclick="App.closeModal()">İptal</button><button type="submit" class="btn btn-primary">Tahsilatı Onayla</button></div>
        </form>
      `, (body) => {
        body.querySelector('#pay-form').addEventListener('submit', async (e) => {
          e.preventDefault();
          const tutar = Number(new FormData(e.target).get('tutar'));
          try {
            const r = await Api.post(`/api/odemeler/${btn.dataset.payId}/tahsilat`, { tutar });
            closeModal(); toast(r.mesaj); renderOdemelerPage();
          } catch (err) {
            const el = body.querySelector('#modal-err'); el.textContent = err.message; el.classList.remove('hidden');
          }
        });
      });
    }));

    content.querySelectorAll('[data-del-od]').forEach(b => b.addEventListener('click', async () => {
      if (!confirm('Bu ödeme kaydını silmek istiyor musunuz?')) return;
      await Api.del(`/api/odemeler/${b.dataset.delOd}`);
      toast('Ödeme kaydı silindi.');
      renderOdemelerPage();
    }));
  }

  // ---------------- 8. OOP & VERİTABANI MİMARİSİ (CANLI SUNUM EKRANI) ----------------
  async function renderOopPage() {
    const d = await Api.get('/api/oop-demo');
    setHeader('OOP & İlişkisel MySQL Sunum Ekranı', '4 temel Nesne Tabanlı Programlama ilkesinin ve MySQL Foreign Key yapısının canlı çalışma çıktısı');

    const content = document.getElementById('page-content');
    content.innerHTML = `
      <div class="card">
        <div class="card-header"><div><h3 class="card-title">Projede Uygulanan 4 Temel OOP İlkesi</h3><p class="card-sub">Gerçek domain sınıfları ve arayüzler üzerinden canlı mimari özeti</p></div></div>
        <div class="card-body">
          <div class="oop-pillar-grid">
            ${d.ilkeler.map(i => `<div class="oop-pillar"><h3>${esc(i.ad)}</h3><p>${esc(i.ornekler)}</p></div>`).join('')}
          </div>
        </div>
      </div>

      <div class="card">
        <div class="card-header"><div><h3 class="card-title">1. Canlı Çok Biçimlilik (Polymorphism): List&lt;Kisi&gt;</h3><p class="card-sub">Yonetici, Ogretmen, Ogrenci ve Veli nesneleri tek Kisi koleksiyonundan kendi override metotlarını çalıştırır</p></div></div>
        <div class="table-wrap">
          <table>
            <thead><tr><th>Somut C# Sınıfı</th><th>Taban Sınıf</th><th>RolAdi</th><th>GetOzetBilgi() Çıktısı</th><th>YetkiAciklamasiGetir()</th></tr></thead>
            <tbody>
              ${d.kisiPolimorfizmListesi.map(k => `
                <tr>
                  <td class="mono"><strong>${esc(k.sinifAdi)}</strong></td>
                  <td class="mono muted">${esc(k.tabanSinif)}</td>
                  <td><span class="badge badge-teal">${esc(k.rolAdi)}</span></td>
                  <td style="font-size:12.5px">${esc(k.ozetBilgi)}</td>
                  <td style="font-size:12px;color:var(--ink-secondary)">${esc(k.yetkiAciklamasi)}</td>
                </tr>
              `).join('')}
            </tbody>
          </table>
        </div>
      </div>

      <div class="grid-2">
        <div class="card">
          <div class="card-header"><div><h3 class="card-title">2. Canlı Çok Biçimlilik: SinavSonucu</h3><p class="card-sub">TytSinavSonucu ve AytSinavSonucu kendi NetHesapla() ve PuanHesapla() formülünü uygular</p></div></div>
          <div class="table-wrap">
            <table>
              <thead><tr><th>Sınıf</th><th>Sınav</th><th class="text-right">Net</th><th class="text-right">Puan</th></tr></thead>
              <tbody>
                ${d.sinavPolimorfizmListesi.map(s => `
                  <tr>
                    <td class="mono"><strong>${esc(s.sinifAdi)}</strong></td>
                    <td>${esc(s.sinavAdi)}<div class="muted" style="font-size:11px">${esc(s.ogrenciAdi)}</div></td>
                    <td class="text-right mono">${Number(s.net).toFixed(2)}</td>
                    <td class="text-right mono"><strong>${Number(s.puan).toFixed(2)}</strong></td>
                  </tr>
                `).join('')}
              </tbody>
            </table>
          </div>
        </div>

        <div class="card">
          <div class="card-header"><div><h3 class="card-title">3. Canlı Kapsülleme (Encapsulation) Testleri</h3><p class="card-sub">Geçersiz verilerin setter ve iş kuralları tarafından engellenmesi</p></div></div>
          <div class="card-body">
            <div class="encap-list">
              ${d.kapsullemeTestleri.map(t => `
                <div class="encap-item">
                  <div>
                    <div style="font-weight:600;font-size:13px">${esc(t.kural)}</div>
                    <div class="mono muted" style="font-size:11.5px;margin:2px 0">Deneme: ${esc(t.giris)}</div>
                    <div style="font-size:12px;color:var(--red)">→ ${esc(t.mesaj)}</div>
                  </div>
                  <span class="badge ${t.engellendi ? 'badge-green' : 'badge-red'}">${t.engellendi ? 'Korundu ✓' : 'Geçti'}</span>
                </div>
              `).join('')}
            </div>
          </div>
        </div>
      </div>

      <div class="grid-2">
        <div class="card">
          <div class="card-header"><div><h3 class="card-title">4. Canlı MySQL Tabloları (${esc(d.veritabani.veritabaniAdi)})</h3><p class="card-sub">Veritabanı motoru: ${esc(d.veritabani.motor)}</p></div></div>
          <div class="table-wrap">
            <table>
              <thead><tr><th>Tablo Adı</th><th class="text-right">Kayıt Sayısı</th></tr></thead>
              <tbody>
                ${d.veritabani.tablolar.map(t => `<tr><td class="mono"><strong>${esc(t.tabloAdi)}</strong></td><td class="text-right mono">${t.kayitSayisi}</td></tr>`).join('')}
              </tbody>
            </table>
          </div>
        </div>

        <div class="card">
          <div class="card-header"><div><h3 class="card-title">MySQL Foreign Key İlişkileri (${d.veritabani.foreignKeys.length})</h3><p class="card-sub">information_schema üzerinden canlı ilişkisel kısıtlar</p></div></div>
          <div class="table-wrap">
            <table>
              <thead><tr><th>Tablo.Sütun</th><th>→</th><th>Hedef Tablo</th></tr></thead>
              <tbody>
                ${d.veritabani.foreignKeys.map(fk => `
                  <tr>
                    <td class="mono"><strong>${esc(fk.tablo)}</strong>.${esc(fk.sutun)}</td>
                    <td class="muted">→</td>
                    <td class="mono"><span class="badge badge-blue">${esc(fk.hedefTablo)}.${esc(fk.hedefSutun)}</span></td>
                  </tr>
                `).join('')}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    `;
  }

  // ---------------- OTURUM YÖNETİMİ ----------------
  function showLogin() {
    state.user = null;
    document.getElementById('app-shell').classList.add('hidden');
    document.getElementById('login-screen').classList.remove('hidden');
  }

  function showApp(user) {
    state.user = user;
    document.getElementById('login-screen').classList.add('hidden');
    document.getElementById('app-shell').classList.remove('hidden');
    navigate('dashboard');
  }

  async function doLogin(kullaniciAdi, sifre) {
    const errEl = document.getElementById('login-error');
    errEl.classList.add('hidden');
    try {
      const user = await Api.post('/api/auth/login', { kullaniciAdi, sifre });
      if (user.token) Api.setToken(user.token);
      toast(`Hoş geldiniz, ${user.adSoyad}`);
      showApp(user);
    } catch (err) {
      errEl.textContent = err.message;
      errEl.classList.remove('hidden');
    }
  }

  async function init() {
    document.getElementById('login-form').addEventListener('submit', (e) => {
      e.preventDefault();
      doLogin(document.getElementById('login-username').value, document.getElementById('login-password').value);
    });

    document.querySelectorAll('.demo-role-btn').forEach(btn => {
      btn.addEventListener('click', () => {
        document.getElementById('login-username').value = btn.dataset.user;
        document.getElementById('login-password').value = btn.dataset.pass;
        doLogin(btn.dataset.user, btn.dataset.pass);
      });
    });

    const togglePwdBtn = document.getElementById('toggle-password-btn');
    const pwdInput = document.getElementById('login-password');
    if (togglePwdBtn && pwdInput) {
      togglePwdBtn.addEventListener('click', () => {
        const isPwd = pwdInput.type === 'password';
        pwdInput.type = isPwd ? 'text' : 'password';
        togglePwdBtn.innerHTML = isPwd
          ? '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M17.94 17.94A10.94 10.94 0 0 1 12 19c-6.5 0-10-7-10-7a21.8 21.8 0 0 1 5.06-5.94"/><path d="M9.9 4.24A10.9 10.9 0 0 1 12 5c6.5 0 10 7 10 7a21.8 21.8 0 0 1-3.17 4.49"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg>'
          : '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7z"/><circle cx="12" cy="12" r="3"/></svg>';
      });
    }

    const star = document.getElementById('login-cursor-star');
    const loginScreen = document.getElementById('login-screen');
    const navyPanel = loginScreen ? loginScreen.querySelector('.login-brand-panel') : null;
    if (star && loginScreen && navyPanel) {
      let mx = -100, my = -100, sx = -100, sy = -100, active = false, rafId = null;
      const updateStarColor = (x, y) => {
        const r = navyPanel.getBoundingClientRect();
        const overNavy = x >= r.left && x <= r.right && y >= r.top && y <= r.bottom;
        star.classList.toggle('on-navy', overNavy);
      };
      const tick = () => {
        if (!active || loginScreen.classList.contains('hidden')) {
          star.classList.remove('visible');
          rafId = null;
          return;
        }
        sx += (mx - sx) * 0.24;
        sy += (my - sy) * 0.24;
        star.style.transform = `translate3d(${(sx - 11).toFixed(1)}px, ${(sy - 11).toFixed(1)}px, 0)`;
        updateStarColor(sx, sy);
        rafId = requestAnimationFrame(tick);
      };
      document.addEventListener('mousemove', (e) => {
        if (loginScreen.classList.contains('hidden')) {
          star.classList.remove('visible');
          active = false;
          return;
        }
        mx = e.clientX;
        my = e.clientY;
        if (!active) {
          sx = mx;
          sy = my;
          active = true;
          star.classList.add('visible');
          updateStarColor(sx, sy);
          if (!rafId) rafId = requestAnimationFrame(tick);
        }
      });
      document.addEventListener('mouseleave', () => {
        active = false;
        star.classList.remove('visible');
      });
    }

    document.getElementById('logout-btn').addEventListener('click', async () => {
      await Api.post('/api/auth/logout', {}).catch(() => {});
      Api.setToken('');
      toast('Oturum kapatıldı.');
      showLogin();
    });

    document.getElementById('modal-close').addEventListener('click', closeModal);
    document.getElementById('modal-backdrop').addEventListener('click', (e) => {
      if (e.target.id === 'modal-backdrop') closeModal();
    });
    document.getElementById('menu-toggle').addEventListener('click', () => {
      document.getElementById('sidebar').classList.toggle('open');
    });

    window.addEventListener('auth:unauthorized', () => showLogin());

    if (!Api.getToken()) {
      showLogin();
      return;
    }

    try {
      const me = await Api.get('/api/auth/me');
      if (me && me.authenticated) showApp(me);
      else showLogin();
    } catch {
      showLogin();
    }
  }

  document.addEventListener('DOMContentLoaded', init);
  return { closeModal, navigate };
})();
