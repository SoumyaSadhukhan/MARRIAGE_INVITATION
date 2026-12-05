(() => {
  const configEl = document.getElementById('invitation-config');
  if (!configEl) return;

  const cfg = JSON.parse(configEl.textContent || '{}');
  const reducedMotionQuery = window.matchMedia('(prefers-reduced-motion: reduce)');
  const supportsScrollTimelines =
    typeof CSS !== 'undefined' &&
    CSS.supports('(animation-timeline: view()) and (animation-range: entry)');

  // ---------------------------------------------------------------------------
  // 1. Ambient Falling Petals
  // ---------------------------------------------------------------------------
  const petalStage = document.getElementById('petal-stage');
  const petalsToggleBtn = document.getElementById('petals-toggle');
  let petalsPaused = !cfg.enablePetalsByDefault;

  function populatePetals() {
    if (!petalStage) return;
    const count = Number(cfg.petalCount || 22);
    const colors = ['#FDE68A', '#F9DF96', '#FDA4AF', '#FFF5E1'];
    const frag = document.createDocumentFragment();
    for (let i = 0; i < count; i += 1) {
      const el = document.createElement('span');
      el.className = 'petal';
      const size = 10 + (i % 5) * 2.5;
      const x = ((i * 37) % 98) + 1;
      const dur = 8.5 + (i % 6) * 1.4;
      const delay = -(i * 0.75);
      const drift = (i % 2 === 0 ? 1 : -1) * (24 + (i % 4) * 14);
      el.style.setProperty('--x', `${x}%`);
      el.style.setProperty('--size', `${size}px`);
      el.style.setProperty('--dur', `${dur}s`);
      el.style.setProperty('--delay', `${delay}s`);
      el.style.setProperty('--drift', `${drift}px`);
      el.style.setProperty('--petal-color', colors[i % colors.length]);
      frag.appendChild(el);
    }
    petalStage.appendChild(frag);
  }

  function syncPetalsUi() {
    if (!petalStage || !petalsToggleBtn) return;
    petalStage.classList.toggle('is-paused', petalsPaused);
    const textSpan = petalsToggleBtn.querySelector('.dock-pill-text');
    const nextLabel = petalsPaused
      ? cfg.petalsControl?.resumeLabel || 'Resume'
      : cfg.petalsControl?.pauseLabel || 'Pause';
    if (textSpan) textSpan.textContent = nextLabel;
    petalsToggleBtn.setAttribute('aria-label', nextLabel);
  }

  populatePetals();
  syncPetalsUi();

  petalsToggleBtn?.addEventListener('click', () => {
    petalsPaused = !petalsPaused;
    syncPetalsUi();
  });

  // ---------------------------------------------------------------------------
  // 2. Music Controller (custom AudioUrl or gentle Web Audio festive chimes)
  // ---------------------------------------------------------------------------
  const musicBtn = document.getElementById('music-toggle');
  let isMusicPlaying = false;
  let audioEl = null;
  let audioCtx = null;
  let melodyTimer = null;

  function syncMusicUi() {
    if (!musicBtn) return;
    musicBtn.classList.toggle('is-playing', isMusicPlaying);
    const labelEl = musicBtn.querySelector('.dock-pill-text');
    const nextLabel = isMusicPlaying
      ? cfg.music?.pauseLabel || 'Pause music'
      : cfg.music?.playLabel || 'Play music';
    if (labelEl) labelEl.textContent = nextLabel;
    musicBtn.setAttribute('aria-label', nextLabel);
  }

  function playSynthNote(ctx, freq, when, duration, gainPeak) {
    const osc = ctx.createOscillator();
    const oscHarm = ctx.createOscillator();
    const gain = ctx.createGain();
    osc.type = 'sine';
    oscHarm.type = 'triangle';
    osc.frequency.setValueAtTime(freq, when);
    oscHarm.frequency.setValueAtTime(freq * 2, when);

    gain.gain.setValueAtTime(0.0001, when);
    gain.gain.exponentialRampToValueAtTime(gainPeak, when + 0.08);
    gain.gain.exponentialRampToValueAtTime(0.0001, when + duration);

    osc.connect(gain);
    oscHarm.connect(gain);
    gain.connect(ctx.destination);
    osc.start(when);
    oscHarm.start(when);
    osc.stop(when + duration + 0.02);
    oscHarm.stop(when + duration + 0.02);
  }

  function startSynthesizedMelody() {
    const AudioContextClass = window.AudioContext || window.webkitAudioContext;
    if (!AudioContextClass) return false;
    if (!audioCtx) audioCtx = new AudioContextClass();
    if (audioCtx.state === 'suspended') {
      audioCtx.resume().catch(() => {});
    }

    // Raga Yaman-inspired joyful wedding motif (Sa Re Ga Ma# Pa Dha Ni Sa')
    const scaleNotes = [293.66, 329.63, 369.99, 415.3, 440.0, 493.88, 554.37, 587.33];
    const phrase = [0, 2, 4, 5, 4, 2, 3, 2, 1, 2, 4, 7, 5, 4, 2, 0];
    const stepMs = Math.round((60000 / Number(cfg.music?.tempoBpm || 80)) * 0.75);
    const vol = Math.min(0.14, Math.max(0.03, Number(cfg.music?.volume || 0.35) * 0.2));
    let idx = 0;

    const scheduleStep = () => {
      if (!isMusicPlaying || !audioCtx) return;
      const freq = scaleNotes[phrase[idx % phrase.length]];
      playSynthNote(audioCtx, freq, audioCtx.currentTime, stepMs / 1000 * 1.4, vol);
      idx += 1;
    };

    scheduleStep();
    melodyTimer = window.setInterval(scheduleStep, stepMs);
    return true;
  }

  function startMusic() {
    if (!cfg.music?.enabled || isMusicPlaying) return;
    if (cfg.music.audioUrl) {
      if (!audioEl) {
        audioEl = new Audio(cfg.music.audioUrl);
        audioEl.loop = true;
        audioEl.volume = Number(cfg.music.volume || 0.36);
      }
      audioEl.play()
        .then(() => {
          isMusicPlaying = true;
          syncMusicUi();
        })
        .catch(() => {
          if (cfg.music.playSynthesizedFallback && startSynthesizedMelody()) {
            isMusicPlaying = true;
            syncMusicUi();
          }
        });
      return;
    }

    if (cfg.music.playSynthesizedFallback && startSynthesizedMelody()) {
      isMusicPlaying = true;
      syncMusicUi();
    }
  }

  function stopMusic() {
    isMusicPlaying = false;
    if (audioEl) audioEl.pause();
    if (melodyTimer) {
      window.clearInterval(melodyTimer);
      melodyTimer = null;
    }
    syncMusicUi();
  }

  musicBtn?.addEventListener('click', () => {
    if (isMusicPlaying) stopMusic();
    else startMusic();
  });

  // ---------------------------------------------------------------------------
  // 3. Theater Velvet Curtains + Ornate Palace Gates Entrance
  // ---------------------------------------------------------------------------
  const curtainStage = document.getElementById('curtain-stage');
  const openCurtainBtn = document.getElementById('open-curtain-btn');
  const skipCurtainBtn = document.getElementById('skip-curtain-btn');
  const heroHeading = document.getElementById('hero-heading');
  const inertRegions = [
    document.querySelector('.top-dock'),
    document.getElementById('main-content'),
    document.querySelector('.invitation-footer'),
  ].filter(Boolean);

  function setBackgroundInert(isInert) {
    inertRegions.forEach((node) => {
      if (isInert) node.setAttribute('inert', '');
      else node.removeAttribute('inert');
    });
  }

  if (curtainStage && !curtainStage.hidden) {
    setBackgroundInert(true);
  }

  function finishCurtainExit() {
    if (!curtainStage) return;
    setBackgroundInert(false);
    curtainStage.classList.add('is-fading-out');
    const animations = curtainStage.getAnimations();
    const removeOverlay = () => {
      curtainStage.hidden = true;
      heroHeading?.focus({ preventScroll: false });
    };
    if (animations.length === 0 || reducedMotionQuery.matches) {
      removeOverlay();
    } else {
      window.setTimeout(removeOverlay, 650);
    }
  }

  function openCurtainSequence(immediate = false) {
    if (!curtainStage || curtainStage.dataset.opened === 'true') return;
    curtainStage.dataset.opened = 'true';

    if (cfg.music?.autoStartOnCurtainOpen) {
      startMusic();
    }

    if (immediate || reducedMotionQuery.matches) {
      curtainStage.classList.add('is-opening', 'is-gates-open');
      finishCurtainExit();
      return;
    }

    curtainStage.classList.add('is-opening');
    window.setTimeout(() => {
      curtainStage.classList.add('is-gates-open');
    }, 320);

    window.setTimeout(() => {
      finishCurtainExit();
    }, 1550);
  }

  openCurtainBtn?.addEventListener('click', () => openCurtainSequence(false));
  skipCurtainBtn?.addEventListener('click', () => openCurtainSequence(true));

  // ---------------------------------------------------------------------------
  // 4. Scroll Reveal Fallback (when scroll-driven animations unsupported)
  // ---------------------------------------------------------------------------
  const revealNodes = document.querySelectorAll('.reveal-on-scroll');
  if (!supportsScrollTimelines && !reducedMotionQuery.matches && revealNodes.length > 0) {
    const revealObs = new IntersectionObserver(
      (entries, obs) => {
        for (const entry of entries) {
          if (entry.isIntersecting) {
            entry.target.classList.remove('is-fallback-hidden');
            entry.target.classList.add('is-fallback-visible');
            obs.unobserve(entry.target);
          }
        }
      },
      { threshold: 0.14 }
    );
    revealNodes.forEach((node) => {
      node.classList.add('is-fallback-hidden');
      revealObs.observe(node);
    });
  }

  // Active Section Indicator Dots
  const dotLinks = document.querySelectorAll('.section-dot');
  const observedSections = document.querySelectorAll('.stage-section[data-section]');
  if (dotLinks.length > 0 && observedSections.length > 0) {
    const navObs = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (!entry.isIntersecting) continue;
          const id = entry.target.getAttribute('data-section');
          dotLinks.forEach((link) => {
            link.classList.toggle('is-active', link.getAttribute('data-nav-target') === id);
          });
        }
      },
      { threshold: 0.45 }
    );
    observedSections.forEach((sec) => navObs.observe(sec));
  }

  // ---------------------------------------------------------------------------
  // 5. Interactive Shubhodrishti Paan-Leaf Reveal
  // ---------------------------------------------------------------------------
  const shubhoStage = document.getElementById('shubhodrishti-stage');
  const paanToggleBtn = document.getElementById('paan-toggle-btn');
  const paanToggleLabel = document.getElementById('paan-toggle-label');
  const shubhoStatus = document.getElementById('shubho-live-status');
  let shubhoRevealed = false;

  paanToggleBtn?.addEventListener('click', () => {
    shubhoRevealed = !shubhoRevealed;
    shubhoStage?.classList.toggle('is-revealed', shubhoRevealed);
    paanToggleBtn.setAttribute('aria-expanded', String(shubhoRevealed));
    if (paanToggleLabel) {
      paanToggleLabel.textContent = shubhoRevealed
        ? cfg.shubhodrishti?.hidePrompt || ''
        : cfg.shubhodrishti?.revealPrompt || '';
    }
    if (shubhoStatus) {
      shubhoStatus.textContent = shubhoRevealed ? (cfg.shubhodrishti?.revealedMessage || '') : '';
    }
  });

  // ---------------------------------------------------------------------------
  // 6. Scroll Date Unroll + Live Countdown
  // ---------------------------------------------------------------------------
  const scrollToggleBtn = document.getElementById('scroll-toggle-btn');
  const scrollBody = document.getElementById('scroll-parchment-body');
  const scrollPromptText = document.getElementById('scroll-prompt-text');
  let isScrollUnrolled = true;

  scrollToggleBtn?.addEventListener('click', () => {
    isScrollUnrolled = !isScrollUnrolled;
    scrollBody?.classList.toggle('is-unrolled', isScrollUnrolled);
    scrollToggleBtn.setAttribute('aria-expanded', String(isScrollUnrolled));
    if (scrollPromptText) {
      scrollPromptText.textContent = isScrollUnrolled
        ? cfg.weddingDateScroll?.openedPrompt || ''
        : cfg.weddingDateScroll?.tapPrompt || '';
    }
  });

  const cdDays = document.getElementById('cd-days');
  const cdHours = document.getElementById('cd-hours');
  const cdMinutes = document.getElementById('cd-minutes');
  const cdSeconds = document.getElementById('cd-seconds');
  const cdEnded = document.getElementById('countdown-complete-note');

  function formatDigits(num) {
    const padded = String(Math.max(0, num)).padStart(2, '0');
    if (String(cfg.htmlLang || '').toLowerCase().startsWith('bn')) {
      const bengaliDigits = ['০', '১', '২', '৩', '৪', '৫', '৬', '৭', '৮', '৯'];
      return padded.replace(/\d/g, (d) => bengaliDigits[Number(d)]);
    }
    return padded;
  }

  function updateCountdown() {
    const targetMs = Date.parse(cfg.weddingDateScroll?.isoTarget || '');
    if (Number.isNaN(targetMs)) return;

    const diff = targetMs - Date.now();
    if (diff <= 0) {
      if (cdDays) cdDays.textContent = formatDigits(0);
      if (cdHours) cdHours.textContent = formatDigits(0);
      if (cdMinutes) cdMinutes.textContent = formatDigits(0);
      if (cdSeconds) cdSeconds.textContent = formatDigits(0);
      if (cdEnded) cdEnded.hidden = false;
      return;
    }

    const totalSec = Math.floor(diff / 1000);
    const days = Math.floor(totalSec / 86400);
    const hours = Math.floor((totalSec % 86400) / 3600);
    const mins = Math.floor((totalSec % 3600) / 60);
    const secs = totalSec % 60;

    if (cdDays) cdDays.textContent = formatDigits(days);
    if (cdHours) cdHours.textContent = formatDigits(hours);
    if (cdMinutes) cdMinutes.textContent = formatDigits(mins);
    if (cdSeconds) cdSeconds.textContent = formatDigits(secs);
  }

  updateCountdown();
  window.setInterval(updateCountdown, 1000);

  // ---------------------------------------------------------------------------
  // 7. Events Carousel Navigation & Dots
  // ---------------------------------------------------------------------------
  const eventsTrack = document.getElementById('events-track');
  const eventDots = document.querySelectorAll('#events-dots .carousel-dot');
  const eventsPrev = document.getElementById('events-prev-btn');
  const eventsNext = document.getElementById('events-next-btn');

  if (eventsTrack) {
    const cards = Array.from(eventsTrack.children);
    let activeEventIndex = 0;

    const syncEventDots = (activeIdx) => {
      eventDots.forEach((dot, idx) => {
        const active = idx === activeIdx;
        dot.classList.toggle('is-active', active);
        dot.setAttribute('aria-current', active ? 'true' : 'false');
      });
    };

    const scrollToEvent = (index) => {
      const clamped = (index + cards.length) % cards.length;
      const targetCard = cards[clamped];
      if (!targetCard) return;
      activeEventIndex = clamped;
      const targetLeft = targetCard.offsetLeft - (eventsTrack.clientWidth - targetCard.offsetWidth) / 2;
      eventsTrack.scrollTo({
        left: Math.max(0, targetLeft),
        behavior: reducedMotionQuery.matches ? 'auto' : 'smooth',
      });
      syncEventDots(clamped);
    };

    eventsPrev?.addEventListener('click', () => scrollToEvent(activeEventIndex - 1));
    eventsNext?.addEventListener('click', () => scrollToEvent(activeEventIndex + 1));
    eventDots.forEach((dot, idx) => {
      dot.addEventListener('click', () => scrollToEvent(idx));
    });

    eventsTrack.addEventListener('scroll', () => {
      const center = eventsTrack.scrollLeft + eventsTrack.clientWidth / 2;
      let bestIdx = 0;
      let bestDist = Infinity;
      cards.forEach((card, idx) => {
        const cardCenter = card.offsetLeft + card.offsetWidth / 2;
        const dist = Math.abs(cardCenter - center);
        if (dist < bestDist) {
          bestDist = dist;
          bestIdx = idx;
        }
      });
      if (bestIdx !== activeEventIndex) {
        activeEventIndex = bestIdx;
        syncEventDots(bestIdx);
      }
    }, { passive: true });
  }

  // ---------------------------------------------------------------------------
  // 8. Our Story 3D Stacked Coverflow Arch Carousel (Swipe, Click, Keyboard)
  // ---------------------------------------------------------------------------
  const storyStage = document.getElementById('story-stage');
  const storyTrack = document.getElementById('story-track');
  const storyDots = document.querySelectorAll('#story-dots .carousel-dot');
  const storyPrev = document.getElementById('story-prev-btn');
  const storyNext = document.getElementById('story-next-btn');
  const storyLiveStatus = document.getElementById('story-live-status');

  if (storyTrack) {
    const slides = Array.from(storyTrack.children);
    const total = slides.length;
    let activeStory = slides.findIndex((s) => s.classList.contains('is-active'));
    if (activeStory < 0) activeStory = 0;

    const applyCoverflowClasses = (announce = false) => {
      if (total === 0) return;
      const prevIdx = (activeStory - 1 + total) % total;
      const nextIdx = (activeStory + 1) % total;

      slides.forEach((slide, idx) => {
        slide.classList.remove('is-active', 'is-prev', 'is-next', 'is-hidden', 'is-dragging');
        slide.style.removeProperty('--drag-x');
        if (idx === activeStory) {
          slide.classList.add('is-active');
        } else if (total > 1 && idx === prevIdx) {
          slide.classList.add('is-prev');
        } else if (total > 2 && idx === nextIdx) {
          slide.classList.add('is-next');
        } else {
          slide.classList.add('is-hidden');
        }
      });

      storyDots.forEach((dot, idx) => {
        const active = idx === activeStory;
        dot.classList.toggle('is-active', active);
        dot.setAttribute('aria-current', active ? 'true' : 'false');
      });

      if (announce && storyLiveStatus) {
        const caption = slides[activeStory]?.querySelector('.story-caption')?.textContent || '';
        storyLiveStatus.textContent = `${activeStory + 1} / ${total}: ${caption}`;
      }
    };

    const setStorySlide = (index, announce = true) => {
      if (total === 0) return;
      activeStory = (index + total) % total;
      applyCoverflowClasses(announce);
    };

    applyCoverflowClasses(false);

    storyPrev?.addEventListener('click', () => setStorySlide(activeStory - 1));
    storyNext?.addEventListener('click', () => setStorySlide(activeStory + 1));
    storyDots.forEach((dot, idx) => {
      dot.addEventListener('click', () => setStorySlide(idx));
    });

    slides.forEach((slide, idx) => {
      slide.addEventListener('click', () => {
        if (slide.classList.contains('is-prev') || slide.classList.contains('is-next')) {
          setStorySlide(idx);
        }
      });
    });

    storyTrack.addEventListener('keydown', (event) => {
      if (event.key === 'ArrowLeft') {
        event.preventDefault();
        setStorySlide(activeStory - 1);
      } else if (event.key === 'ArrowRight') {
        event.preventDefault();
        setStorySlide(activeStory + 1);
      }
    });

    // Fluid pointer swipe physics along X axis (preserving vertical pan-y scrolling)
    if (storyStage && total > 1) {
      let dragStartX = null;
      let dragDeltaX = 0;

      storyStage.addEventListener('pointerdown', (e) => {
        if (e.button !== 0 && e.pointerType === 'mouse') return;
        dragStartX = e.clientX;
        dragDeltaX = 0;
        slides.forEach((s) => s.classList.add('is-dragging'));
      });

      storyStage.addEventListener('pointermove', (e) => {
        if (dragStartX === null) return;
        dragDeltaX = Math.max(-130, Math.min(130, e.clientX - dragStartX));
        if (!reducedMotionQuery.matches) {
          slides.forEach((s) => s.style.setProperty('--drag-x', `${dragDeltaX}px`));
        }
      });

      const endSwipe = () => {
        if (dragStartX === null) return;
        const threshold = 42;
        const delta = dragDeltaX;
        dragStartX = null;
        dragDeltaX = 0;
        if (delta <= -threshold) {
          setStorySlide(activeStory + 1);
        } else if (delta >= threshold) {
          setStorySlide(activeStory - 1);
        } else {
          applyCoverflowClasses(false);
        }
      };

      storyStage.addEventListener('pointerup', endSwipe);
      storyStage.addEventListener('pointercancel', endSwipe);
    }
  }

  // ---------------------------------------------------------------------------
  // 9. Copy Venue Address Action
  // ---------------------------------------------------------------------------
  const copyAddrBtn = document.getElementById('copy-address-btn');
  const copyFeedback = document.getElementById('copy-address-feedback');

  copyAddrBtn?.addEventListener('click', async () => {
    const address = cfg.venueMap?.address || '';
    if (!address) return;
    try {
      await navigator.clipboard.writeText(address);
      if (copyFeedback) copyFeedback.textContent = cfg.venueMap?.copiedMessage || '';
    } catch {
      if (copyFeedback) copyFeedback.textContent = address;
    }
  });

  // ---------------------------------------------------------------------------
  // 10. Top-Layer Native <dialog> Modal + Fallback + Form Validation & Submit
  //     Follows dialog, light-dismiss-a-dialog, animate-to-from-top-layer, forms
  // ---------------------------------------------------------------------------
  const rsvpDialog = document.getElementById('rsvp-dialog');
  const rsvpOpenBtns = document.querySelectorAll('[data-open-rsvp]');
  const rsvpCloseBtn = document.getElementById('rsvp-close-btn');
  const rsvpForm = document.getElementById('rsvp-form');
  const rsvpNameInput = document.getElementById('rsvp-name');
  const rsvpNameError = document.getElementById('rsvp-name-error');
  const rsvpSubmitBtn = document.getElementById('rsvp-submit-btn');
  const rsvpStatusBanner = document.getElementById('rsvp-status-banner');
  const wishesList = document.getElementById('wishes-list');

  let supportsDisplayTransition;
  function canTransitionDisplay() {
    if (supportsDisplayTransition !== undefined) return supportsDisplayTransition;
    if (!window.CSS?.supports?.('transition-behavior', 'allow-discrete') || !document.body) {
      return false;
    }
    const probe = document.createElement('div');
    probe.style.cssText = 'transition: display 1s allow-discrete !important; display: block;';
    document.body.appendChild(probe);
    getComputedStyle(probe).display;
    probe.style.display = 'none';
    supportsDisplayTransition = getComputedStyle(probe).display === 'block';
    probe.remove();
    return supportsDisplayTransition;
  }

  function supportsTopLayerExit() {
    return window.CSS?.supports?.('overlay', 'auto') && canTransitionDisplay();
  }

  async function closeTopLayerDialog(dialog) {
    if (!dialog || !dialog.open) return;
    if (!supportsTopLayerExit() && !reducedMotionQuery.matches) {
      dialog.setAttribute('data-closing', '');
      const animations = dialog.getAnimations({ subtree: true });
      if (animations.length > 0) {
        await Promise.race([
          Promise.allSettled(animations.map((a) => a.finished)),
          new Promise((r) => window.setTimeout(r, 450)),
        ]);
      }
      if (!dialog.hasAttribute('data-closing')) return;
      dialog.removeAttribute('data-closing');
    }
    dialog.close();
  }

  if (rsvpDialog) {
    // Fallback when Invoker Commands (command="show-modal") aren't supported
    if (!('commandForElement' in HTMLButtonElement.prototype)) {
      rsvpOpenBtns.forEach((btn) => {
        btn.addEventListener('click', () => {
          if (!rsvpDialog.open) rsvpDialog.showModal();
        });
      });
    }

    rsvpCloseBtn?.addEventListener('click', () => closeTopLayerDialog(rsvpDialog));
    rsvpDialog.addEventListener('close', () => {
      rsvpDialog.returnValue = '';
    });

    // Animate Esc / backdrop dismiss cleanly via exit helper
    rsvpDialog.addEventListener('cancel', (event) => {
      event.preventDefault();
      closeTopLayerDialog(rsvpDialog);
    });

    // Pointer-rect backdrop light dismiss fallback when closedby is unsupported
    if (!('closedBy' in HTMLDialogElement.prototype)) {
      const outside = (e) => {
        const r = rsvpDialog.getBoundingClientRect();
        return e.clientX < r.left || e.clientX > r.right || e.clientY < r.top || e.clientY > r.bottom;
      };
      let pressedOutside = false;
      rsvpDialog.addEventListener('pointerdown', (e) => {
        pressedOutside = outside(e);
      });
      rsvpDialog.addEventListener('pointerup', (e) => {
        if (pressedOutside && outside(e)) closeTopLayerDialog(rsvpDialog);
      });
    }
  }

  // Blur + Input + Submit validation (avoid premature errors while typing)
  let nameTouched = false;
  function validateNameField() {
    if (!rsvpNameInput || !rsvpNameError) return true;
    const valid = rsvpNameInput.value.trim().length >= 2;
    if (!valid) {
      const msg = cfg.rsvp?.validationErrorText || 'Please enter your name.';
      rsvpNameInput.setAttribute('aria-invalid', 'true');
      rsvpNameError.textContent = msg;
      return false;
    }
    rsvpNameInput.removeAttribute('aria-invalid');
    rsvpNameError.textContent = '';
    return true;
  }

  rsvpNameInput?.addEventListener('blur', () => {
    nameTouched = true;
    validateNameField();
  });

  rsvpNameInput?.addEventListener('input', () => {
    if (nameTouched) validateNameField();
  });

  rsvpForm?.addEventListener('submit', async (event) => {
    event.preventDefault();
    nameTouched = true;
    if (!validateNameField()) {
      rsvpNameInput?.focus();
      return;
    }

    const formData = new FormData(rsvpForm);
    const payload = {
      guestName: String(formData.get('GuestName') || '').trim(),
      contact: String(formData.get('Contact') || '').trim(),
      attending: formData.get('Attending') !== 'false',
      guestCount: Number(formData.get('GuestCount') || 1),
      selectedEvents: formData.getAll('SelectedEvents').map(String),
      blessingMessage: String(formData.get('BlessingMessage') || '').trim(),
    };

    if (rsvpSubmitBtn) {
      rsvpSubmitBtn.disabled = true;
      rsvpSubmitBtn.textContent = cfg.rsvp?.submittingLabel || 'Saving...';
    }

    try {
      const resp = await fetch('/api/rsvp', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
      });
      const result = await resp.json();
      if (!resp.ok) {
        if (rsvpStatusBanner) {
          rsvpStatusBanner.textContent = result.error || cfg.rsvp?.validationErrorText || '';
          rsvpStatusBanner.hidden = false;
        }
        return;
      }

      if (rsvpStatusBanner) {
        rsvpStatusBanner.textContent = `${result.title} ${result.message}`;
        rsvpStatusBanner.hidden = false;
      }

      if (wishesList && result.record?.blessingMessage) {
        const li = document.createElement('li');
        li.className = 'wish-card';
        const pMsg = document.createElement('p');
        pMsg.className = 'wish-message';
        pMsg.textContent = `“${result.record.blessingMessage}”`;
        const pAuth = document.createElement('p');
        pAuth.className = 'wish-author';
        pAuth.textContent = `— ${result.record.guestName}`;
        li.appendChild(pMsg);
        li.appendChild(pAuth);
        wishesList.prepend(li);
      }

      rsvpForm.reset();
      nameTouched = false;
    } catch {
      if (rsvpStatusBanner) {
        rsvpStatusBanner.textContent = cfg.rsvp?.validationErrorText || '';
        rsvpStatusBanner.hidden = false;
      }
    } finally {
      if (rsvpSubmitBtn) {
        rsvpSubmitBtn.disabled = false;
        rsvpSubmitBtn.textContent = cfg.rsvp?.submitLabel || 'Submit';
      }
    }
  });
})();
