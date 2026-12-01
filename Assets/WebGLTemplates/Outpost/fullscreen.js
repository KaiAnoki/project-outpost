// Own the browser promise: Unity's SetFullscreen wrapper does not return it.
globalThis.OutpostFullscreen = {
  bind({canvas, button, status, document}) {
    let pending = false;
    button.onclick = async () => {
      if (pending) return;
      pending = true;
      button.disabled = true;
      status.textContent = '';
      try {
        if (!canvas.requestFullscreen || document.fullscreenEnabled === false)
          throw new Error('Fullscreen unavailable');
        await canvas.requestFullscreen();
        canvas.focus();
      } catch {
        status.textContent = 'Fullscreen is unavailable. You can keep playing in this window, or try again after checking browser permissions.';
        canvas.focus();
      } finally {
        pending = false;
        button.disabled = false;
      }
    };
  }
};
