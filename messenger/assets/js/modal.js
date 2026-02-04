// Modal and Draggable Functionality

// Info tooltip
const infoIcon = document.querySelector('.info-icon-container');
const infoTooltip = document.querySelector('.info-tooltip');

if (infoIcon && infoTooltip) {
  infoIcon.addEventListener('mouseenter', () => {
    const rect = infoIcon.getBoundingClientRect();
    const tooltipRect = infoTooltip.getBoundingClientRect();

    infoTooltip.style.left = `${rect.left + rect.width / 2}px`;
    infoTooltip.style.top = `${rect.top - tooltipRect.height - 10}px`;
    infoTooltip.style.transform = 'translateX(-50%)';
    infoTooltip.style.opacity = '1';
    infoTooltip.style.pointerEvents = 'auto';
  });

  infoIcon.addEventListener('mouseleave', () => {
    infoTooltip.style.opacity = '0';
    infoTooltip.style.pointerEvents = 'none';
  });
}

// Modal collapse/expand
const modal = document.getElementById('myDraggableModal');
const collapseBtn = document.getElementById('modalCollapseBtn');
const modalBody = document.querySelector('.modal-body');
const header = document.getElementById('modalHeader');

let isCollapsed = false;

collapseBtn.addEventListener('click', () => {
  isCollapsed = !isCollapsed;

  if (isCollapsed) {
    modalBody.style.display = 'none';
    collapseBtn.innerHTML = `
      <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true">
        <path d="M9 5l7 7-7 7" stroke="#0f172a" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
      </svg>
    `;
    collapseBtn.setAttribute('aria-label', 'Expand panel');
  } else {
    modalBody.style.display = 'block';
    collapseBtn.innerHTML = `
      <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true">
        <path d="M19 9l-7 7-7-7" stroke="#0f172a" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
      </svg>
    `;
    collapseBtn.setAttribute('aria-label', 'Collapse panel');
  }
});

// Draggable
(function makeDraggable(el, handle) {
  let isPointerDown = false;
  let startX = 0, startY = 0;
  let origX = 0, origY = 0;

  const onPointerDown = (e) => {
    if (e.type === 'mousedown' && e.button !== 0) return;
    isPointerDown = true;
    const p = getEventPoint(e);
    startX = p.x; startY = p.y;

    const rect = el.getBoundingClientRect();
    origX = rect.left; origY = rect.top;

    document.addEventListener('mousemove', onPointerMove);
    document.addEventListener('mouseup', onPointerUp);
    document.addEventListener('touchmove', onPointerMove, { passive: false });
    document.addEventListener('touchend', onPointerUp);

    e.preventDefault();
  };

  const onPointerMove = (e) => {
    if (!isPointerDown) return;
    const p = getEventPoint(e);
    const dx = p.x - startX;
    const dy = p.y - startY;

    let newLeft = origX + dx;
    let newTop = origY + dy;

    // Keep on-screen
    const pad = 8;
    const w = el.offsetWidth;
    const h = el.offsetHeight;
    const maxLeft = window.innerWidth - w - pad;
    const maxTop = window.innerHeight - h - pad;
    newLeft = Math.min(Math.max(pad, newLeft), maxLeft);
    newTop = Math.min(Math.max(pad, newTop), maxTop);

    el.style.left = newLeft + 'px';
    el.style.top = newTop + 'px';

    e.preventDefault();
  };

  const onPointerUp = () => {
    isPointerDown = false;
    document.removeEventListener('mousemove', onPointerMove);
    document.removeEventListener('mouseup', onPointerUp);
    document.removeEventListener('touchmove', onPointerMove);
    document.removeEventListener('touchend', onPointerUp);
  };

  function getEventPoint(e) {
    if (e.touches && e.touches[0]) return { x: e.touches[0].clientX, y: e.touches[0].clientY };
    return { x: e.clientX, y: e.clientY };
  }

  handle.addEventListener('mousedown', onPointerDown);
  handle.addEventListener('touchstart', onPointerDown, { passive: false });
})(modal, header);

// Position modal on load
window.addEventListener('DOMContentLoaded', () => {
  modal.style.left = '24px';
  modal.style.top = '80px';
});
