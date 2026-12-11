// Hafif, bağımlılıksız SVG Grafik Bileşenleri
const Charts = {
  renderNetTrendChart(items, labelKey = 'sinavAdi', valueKey = 'ortalamaNet') {
    if (!items || !items.length) {
      return '<div class="empty-state">Grafik için yeterli sınav verisi bulunmuyor.</div>';
    }

    const w = 520, h = 210, padL = 42, padR = 20, padT = 20, padB = 42;
    const maxVal = Math.max(...items.map(i => Number(i[valueKey] || 0)), 40);
    const yMax = Math.ceil(maxVal / 20) * 20;
    const innerW = w - padL - padR;
    const innerH = h - padT - padB;

    const points = items.map((item, idx) => {
      const x = items.length === 1 ? padL + innerW / 2 : padL + (idx / (items.length - 1)) * innerW;
      const val = Number(item[valueKey] || 0);
      const y = padT + innerH - (val / yMax) * innerH;
      return { x, y, val, label: item[labelKey], tur: item.sinavTuru || '' };
    });

    const linePath = points.map((p, i) => `${i === 0 ? 'M' : 'L'} ${p.x.toFixed(1)} ${p.y.toFixed(1)}`).join(' ');
    const areaPath = points.length > 1
      ? `${linePath} L ${points[points.length - 1].x.toFixed(1)} ${(padT + innerH).toFixed(1)} L ${points[0].x.toFixed(1)} ${(padT + innerH).toFixed(1)} Z`
      : '';

    const gridLines = [0, 0.25, 0.5, 0.75, 1].map(ratio => {
      const y = padT + innerH - ratio * innerH;
      const val = Math.round(ratio * yMax);
      return `
        <line x1="${padL}" y1="${y}" x2="${w - padR}" y2="${y}" stroke="#e2e8f0" stroke-dasharray="3 3" />
        <text x="${padL - 8}" y="${y + 4}" text-anchor="end" font-size="10.5" fill="#64748b" font-family="JetBrains Mono, monospace">${val}</text>
      `;
    }).join('');

    const dots = points.map(p => {
      const shortLabel = p.label.length > 15 ? p.label.slice(0, 14) + '…' : p.label;
      return `
        <circle cx="${p.x}" cy="${p.y}" r="5" fill="#0f766e" stroke="#ffffff" stroke-width="2" />
        <text x="${p.x}" y="${p.y - 10}" text-anchor="middle" font-size="11" font-weight="600" fill="#0f1e33" font-family="JetBrains Mono, monospace">${p.val.toFixed(1)}</text>
        <text x="${p.x}" y="${h - 14}" text-anchor="middle" font-size="10.5" fill="#475569">${shortLabel}</text>
      `;
    }).join('');

    return `
      <svg viewBox="0 0 ${w} ${h}" width="100%" height="210" role="img" aria-label="Deneme sınavı net trendi">
        <defs>
          <linearGradient id="netGrad" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stop-color="#0f766e" stop-opacity="0.22"/>
            <stop offset="100%" stop-color="#0f766e" stop-opacity="0.01"/>
          </linearGradient>
        </defs>
        ${gridLines}
        ${areaPath ? `<path d="${areaPath}" fill="url(#netGrad)" />` : ''}
        ${points.length > 1 ? `<path d="${linePath}" fill="none" stroke="#0f766e" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" />` : ''}
        ${dots}
      </svg>
    `;
  },

  renderAttendanceBar(dist) {
    const total = (dist.geldi || 0) + (dist.gelmedi || 0) + (dist.gecKaldi || 0) + (dist.izinli || 0);
    if (!total) return '<div class="empty-state">Henüz yoklama kaydı yok.</div>';

    const segs = [
      { label: 'Geldi', val: dist.geldi || 0, color: '#047857' },
      { label: 'Geç Kaldı', val: dist.gecKaldi || 0, color: '#d97706' },
      { label: 'İzinli', val: dist.izinli || 0, color: '#2563eb' },
      { label: 'Gelmedi', val: dist.gelmedi || 0, color: '#dc2626' }
    ];

    const bars = segs.map(s => {
      const pct = (s.val / total) * 100;
      return pct > 0 ? `<div style="width:${pct.toFixed(1)}%;background:${s.color};height:100%" title="${s.label}: ${s.val}"></div>` : '';
    }).join('');

    const legend = segs.map(s => `
      <div style="display:flex;align-items:center;justify-content:space-between;padding:6px 0;border-bottom:1px solid #eef2f6;">
        <span style="display:inline-flex;align-items:center;gap:8px;font-size:13px;">
          <span style="width:10px;height:10px;border-radius:3px;background:${s.color};display:inline-block;"></span>
          ${s.label}
        </span>
        <span class="mono" style="font-weight:600;">${s.val} (${((s.val / total) * 100).toFixed(0)}%)</span>
      </div>
    `).join('');

    return `
      <div style="display:flex;height:14px;border-radius:999px;overflow:hidden;background:#e2e8f0;margin-bottom:14px;">${bars}</div>
      <div>${legend}</div>
    `;
  }
};
