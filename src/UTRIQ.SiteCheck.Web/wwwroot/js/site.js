(() => {
  'use strict';
  const root = document.documentElement;
  const preferred = (() => { try { return localStorage.getItem('sitecheck-theme'); } catch { return null; } })();
  const dark = preferred ? preferred === 'dark' : window.matchMedia('(prefers-color-scheme: dark)').matches;
  root.dataset.theme = dark ? 'dark' : 'light';
  document.getElementById('themeToggle')?.addEventListener('click', () => {
    root.dataset.theme = root.dataset.theme === 'dark' ? 'light' : 'dark';
    try { localStorage.setItem('sitecheck-theme', root.dataset.theme); } catch { /* no storage permission */ }
  });

  const filters = [...document.querySelectorAll('.filter[data-severity]')];
  const findings = [...document.querySelectorAll('.finding[data-severity]')];
  filters.forEach(button => button.addEventListener('click', () => {
    filters.forEach(f => f.classList.toggle('is-active', f === button));
    let visible = 0;
    findings.forEach(item => {
      const show = button.dataset.severity === 'all' || item.dataset.severity === button.dataset.severity;
      item.classList.toggle('hidden', !show);
      if (show) visible++;
    });
    document.getElementById('noFindings')?.classList.toggle('hidden', visible > 0);
  }));

  const progress = document.getElementById('progressMonitor');
  if (!progress) return;
  const fill = document.getElementById('progressFill');
  const state = document.getElementById('progressState');
  const hint = document.getElementById('progressHint');
  const link = document.getElementById('openResults');
  const progressBar = progress.querySelector('[role="progressbar"]');
  let finished = false;
  function update(status, error) {
    if (status === 'completed') {
      finished = true;
      fill.classList.add('is-completed'); fill.classList.remove('is-running');
      progressBar?.setAttribute('aria-valuenow', '100');
      link?.classList.remove('hidden');
      window.location.assign(progress.dataset.resultsUrl);
    } else if (status === 'failed') {
      finished = true;
      fill.classList.add('is-completed'); fill.classList.remove('is-running');
      if (state) state.textContent = error || 'Scan failed.';
      if (hint) hint.textContent = '';
    } else {
      fill.classList.toggle('is-running', status === 'running');
      progressBar?.setAttribute('aria-valuenow', status === 'running' ? '72' : '22');
    }
  }
  async function poll() {
    if (finished) return;
    try {
      const response = await fetch(progress.dataset.statusUrl, { cache: 'no-store', headers: { Accept: 'application/json' } });
      if (!response.ok) throw new Error('Failed to get status.');
      const data = await response.json();
      update(data.state, data.error);
    } catch {
      if (state) state.textContent = 'Connection interrupted. Retrying…';
    }
    if (!finished) window.setTimeout(poll, 1500);
  }
  update(progress.dataset.state, null);
  if (!finished) poll();
})();
