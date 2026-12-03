// Adds a Wrappedarr entry to jellyfin-web's library bar and side menu.
// Like the Watch Order plugin, it copies one of Jellyfin's own links and relabels it,
// so it picks up the app's styling and any custom theme.
(() => {
  const LABEL = 'Wrappedarr';
  const ICON = 'auto_awesome';
  const ATTR = 'data-wrappedarr';
  const target = new URL('../Wrappedarr', document.currentScript.src).pathname;
  const FAVOURITES = 'a[href="#/home?tab=1"]';

  function iconNode() {
    const i = document.createElement('span');
    i.className = 'material-icons ' + ICON;
    i.setAttribute('aria-hidden', 'true');
    i.style.fontSize = 'inherit';
    return i;
  }

  function relabel(link, iconHost, labelHost) {
    iconHost.replaceChildren(iconNode());
    labelHost.textContent = LABEL;
    link.href = target;
    link.title = LABEL;
    link.removeAttribute('id');
    link.removeAttribute('aria-current');
    link.removeAttribute('role');
    link.classList.remove('Mui-selected', 'Mui-focusVisible', 'navMenuOption-selected', 'MuiButton-colorPrimary');
    link.style.color = '';
  }

  // Library bar (Jellyfin 12, wide screens): straight after Favourites, before the libraries.
  function ensureBar() {
    const favourites = document.querySelector('.MuiAppBar-root .MuiToolbar-root ' + FAVOURITES);
    const bar = favourites?.parentElement;
    if (!bar) return;
    let entry = bar.querySelector(`[${ATTR}="bar"]`);
    if (!entry) {
      // Copy an unselected link from Favourites onwards; the server name button before it is styled differently.
      const links = [...bar.children];
      const template = links.slice(links.indexOf(favourites)).find(a => a.matches('a.MuiButton-root.MuiButton-colorInherit')) || favourites;
      entry = template.cloneNode(true);
      const icon = entry.querySelector('.MuiButton-startIcon');
      if (!icon) return;
      [...entry.childNodes].filter(n => n !== icon && !n.classList?.contains('MuiTouchRipple-root')).forEach(n => n.remove());
      const label = document.createTextNode('');
      icon.after(label);
      relabel(entry, icon, { set textContent(v) { label.textContent = v; } });
      entry.classList.remove('MuiButton-colorPrimary');
      entry.classList.add('MuiButton-colorInherit');
      entry.setAttribute(ATTR, 'bar');
    }
    if (favourites.nextElementSibling !== entry) favourites.after(entry);
  }

  // Side menu (narrow screens and the classic layout): an item under Favourites.
  function ensureMenu() {
    const modernFav = document.querySelector('.MuiDrawer-root ' + FAVOURITES);
    const legacyFav = !modernFav && document.querySelector('.mainDrawer a.navMenuOption[href*="home"][href*="tab=1"]');
    const fav = modernFav || legacyFav;
    const item = modernFav ? fav.closest('li') : fav;
    if (!item?.parentElement) return;
    let entry = item.parentElement.querySelector(`[${ATTR}="menu"]`);
    if (!entry) {
      entry = item.cloneNode(true);
      const link = modernFav ? entry.querySelector('a') : entry;
      const icon = modernFav ? entry.querySelector('.MuiListItemIcon-root') : entry.querySelector('.navMenuOptionIcon');
      const text = modernFav ? entry.querySelector('.MuiListItemText-primary, .MuiTypography-root') : entry.querySelector('.navMenuOptionText');
      if (!link || !icon || !text) return;
      relabel(link, icon, text);
      entry.setAttribute(ATTR, 'menu');
    }
    if (item.nextElementSibling !== entry) item.after(entry);
  }

  let scheduled = false;
  function schedule() {
    if (scheduled) return;
    scheduled = true;
    requestAnimationFrame(() => {
      scheduled = false;
      try { ensureBar(); ensureMenu(); } catch (e) { console.warn('[Wrappedarr]', e); }
    });
  }

  new MutationObserver(schedule).observe(document.documentElement, { childList: true, subtree: true });
  schedule();
})();
