// Adds a Wrappedarr button to the top bar of jellyfin-web.
(() => {
  const target = new URL('../Wrappedarr', document.currentScript.src).pathname;

  function make(className) {
    const b = document.createElement('button');
    b.type = 'button';
    b.className = 'wrappedarrButton ' + className;
    b.title = 'Wrappedarr';
    b.setAttribute('aria-label', 'Wrappedarr');
    const icon = document.createElement('span');
    icon.className = 'material-icons history';
    icon.setAttribute('aria-hidden', 'true');
    b.append(icon);
    b.onclick = () => location.assign(target);
    return b;
  }

  function sync() {
    // Classic header
    document.querySelectorAll('.headerRight').forEach(bar => {
      const user = bar.querySelector('.headerUserButton');
      if (!user) return;
      let b = bar.querySelector('.wrappedarrButton');
      if (!b) { b = make('headerButton headerButtonRight paper-icon-button-light'); bar.insertBefore(b, user); }
      // The user button is hidden while signed out; follow it.
      const hidden = user.classList.contains('hide');
      if (b.classList.contains('hide') !== hidden) b.classList.toggle('hide', hidden);
    });

    // Jellyfin 12 header: the user menu button only exists while signed in
    document.querySelectorAll('.MuiToolbar-root button[aria-controls="app-user-menu"]').forEach(user => {
      const box = user.parentElement;
      if (box.querySelector('.wrappedarrButton')) return;
      const b = make('');
      b.style.cssText = 'background:none;border:0;color:inherit;cursor:pointer;padding:8px;margin-right:8px;vertical-align:middle';
      box.insertBefore(b, user);
    });
  }

  new MutationObserver(sync).observe(document.documentElement, { childList: true, subtree: true, attributes: true, attributeFilter: ['class'] });
  sync();
})();
