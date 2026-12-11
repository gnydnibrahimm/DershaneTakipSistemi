// API İstemci Katmanı (HMAC-SHA256 Bearer Token uyumlu)
const Api = {
  tokenKey: 'akademitakip_token',

  getToken() {
    try { return sessionStorage.getItem(this.tokenKey) || ''; }
    catch { return ''; }
  },

  setToken(token) {
    try {
      if (token) sessionStorage.setItem(this.tokenKey, token);
      else sessionStorage.removeItem(this.tokenKey);
    } catch { /* ignore */ }
  },

  async request(url, options = {}) {
    const token = this.getToken();
    const headers = {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(options.headers || {})
    };

    const res = await fetch(url, { ...options, headers });

    if (res.status === 401) {
      if (!url.includes('/api/auth/login')) {
        this.setToken('');
        window.dispatchEvent(new CustomEvent('auth:unauthorized'));
      }
      const data = await res.json().catch(() => ({}));
      throw new Error(data.hata || 'Oturum süresi doldu veya geçersiz kimlik bilgileri.');
    }

    if (res.status === 403) {
      throw new Error('Bu işlem için yetkiniz bulunmuyor.');
    }

    const text = await res.text();
    const data = text ? JSON.parse(text) : {};
    if (!res.ok) {
      throw new Error(data.hata || data.title || 'İşlem sırasında bir hata oluştu.');
    }
    return data;
  },

  get: (url) => Api.request(url),
  post: (url, body) => Api.request(url, { method: 'POST', body: JSON.stringify(body) }),
  put: (url, body) => Api.request(url, { method: 'PUT', body: JSON.stringify(body) }),
  del: (url) => Api.request(url, { method: 'DELETE' })
};
