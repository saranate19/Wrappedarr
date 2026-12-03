// Adds a Wrappedarr button to the top left of jellyfin-web, before the libraries.
(() => {
  const target = new URL('../Wrappedarr', document.currentScript.src).pathname;

  function make(tag, className, label) {
    const b = document.createElement(tag);
    if (tag === 'a') b.href = target;
    else { b.type = 'button'; b.onclick = () => location.assign(target); }
    b.className = 'wrappedarrButton ' + className;
    b.title = 'Wrappedarr';
    b.setAttribute('aria-label', 'Wrappedarr');
    const icon = document.createElement('span');
    icon.className = 'material-icons history';
    icon.setAttribute('aria-hidden', 'true');
    if (label) {
      const wrap = document.createElement('span');
      wrap.className = 'MuiButton-icon MuiButton-startIcon';
      wrap.append(icon);
      b.append(wrap, 'Wrappedarr');
    } else {
      b.append(icon);
    }
    return b;
  }

  // Jellyfin 12 header. The user menu button only exists while signed in.
  function syncModern(toolbar) {
    let b = toolbar.querySelector('.wrappedarrButton');
    const user = toolbar.querySelector('button[aria-controls="app-user-menu"]');
    if (!user) { b?.remove(); return; }

    // Wide screens show the server button followed by the library links.
    const server = toolbar.querySelector('a.MuiButton-root[href="#/"]');
    const mode = server ? 'text' : 'icon';
    if (b && b.dataset.mode !== mode) { b.remove(); b = null; }
    if (!b) {
      b = make(server ? 'a' : 'button', '', Boolean(server));
      b.dataset.mode = mode;
      if (server) {
        server.after(b);
      } else {
        // Narrow screens: keep it on the left, ahead of the right-hand button group.
        b.style.cssText = 'background:none;border:0;color:inherit;cursor:pointer;padding:8px';
        toolbar.insertBefore(b, user.parentElement.previousElementSibling);
      }
    }
    if (!server) return;

    // Borrow the look of a library link that is not highlighted, so themes apply to it too.
    const model = [...server.parentElement.querySelectorAll(':scope > .MuiButton-root:not(.wrappedarrButton)')]
      .find(n => n !== server && !n.classList.contains('MuiButton-colorPrimary'));
    const className = 'wrappedarrButton ' + (model ? model.className : server.className);
    if (b.className !== className) b.className = className;
    const modelIcon = model?.querySelector('.MuiButton-startIcon');
    const icon = b.querySelector('.MuiButton-startIcon');
    if (modelIcon && icon.className !== modelIcon.className) icon.className = modelIcon.className;
  }

  // Classic header
  function syncClassic(header) {
    const left = header.querySelector('.headerLeft');
    const user = header.querySelector('.headerUserButton');
    if (!left || !user) return;
    let b = left.querySelector('.wrappedarrButton');
    if (!b) {
      b = make('button', 'headerButton headerButtonLeft paper-icon-button-light', false);
      left.insertBefore(b, left.querySelector('.pageTitle'));
    }
    // The user button is hidden while signed out; follow it.
    const hidden = user.classList.contains('hide');
    if (b.classList.contains('hide') !== hidden) b.classList.toggle('hide', hidden);
  }

  function sync() {
    document.querySelectorAll('.MuiToolbar-root').forEach(syncModern);
    document.querySelectorAll('.headerTop').forEach(syncClassic);
  }

  new MutationObserver(sync).observe(document.documentElement, { childList: true, subtree: true, attributes: true, attributeFilter: ['class'] });
  sync();
})();
