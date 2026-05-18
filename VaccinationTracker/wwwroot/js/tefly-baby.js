/**
 * Tefly — Baby mascot eye-tracking for password fields
 */
(function () {
  'use strict';

  function initBabyEyeTracking(root) {
    var mascot = root.querySelector('[data-baby-mascot]');
    if (!mascot) return;

    var leftEye = mascot.querySelector('[data-eye="left"]');
    var rightEye = mascot.querySelector('[data-eye="right"]');
    if (!leftEye || !rightEye) return;

    var inputs = root.querySelectorAll('input[type="password"], input[type="email"], input[type="text"]');
    var maxOffset = 5;

    function moveEyes(clientX, clientY) {
      var rect = mascot.getBoundingClientRect();
      var cx = rect.left + rect.width / 2;
      var cy = rect.top + rect.height * 0.38;
      var dx = clientX - cx;
      var dy = clientY - cy;
      var angle = Math.atan2(dy, dx);
      var dist = Math.min(maxOffset, Math.hypot(dx, dy) / 18);
      var ox = Math.cos(angle) * dist;
      var oy = Math.sin(angle) * dist;
      leftEye.style.transform = 'translate(' + ox + 'px,' + oy + 'px)';
      rightEye.style.transform = 'translate(' + ox + 'px,' + oy + 'px)';
    }

    function resetEyes() {
      leftEye.style.transform = 'translate(0,0)';
      rightEye.style.transform = 'translate(0,0)';
    }

    inputs.forEach(function (input) {
      input.addEventListener('focus', function () {
        var r = input.getBoundingClientRect();
        moveEyes(r.left + r.width / 2, r.top + r.height / 2);
      });
      input.addEventListener('blur', resetEyes);
      input.addEventListener('input', function () {
        if (document.activeElement === input) {
          var r = input.getBoundingClientRect();
          moveEyes(r.left + r.width / 2, r.top + r.height / 2);
        }
      });
    });

    document.addEventListener('mousemove', function (e) {
      var focused = root.querySelector('input:focus');
      if (focused) moveEyes(e.clientX, e.clientY);
    });
  }

  function initPasswordStrength(root) {
    var password = root.querySelector('[data-password-strength]');
    var bar = root.querySelector('[data-strength-bar]');
    var label = root.querySelector('[data-strength-label]');
    if (!password || !bar) return;

    password.addEventListener('input', function () {
      var v = password.value;
      var score = 0;
      if (v.length >= 8) score++;
      if (/[A-Z]/.test(v)) score++;
      if (/[0-9]/.test(v)) score++;
      if (/[^A-Za-z0-9]/.test(v)) score++;
      var pct = (score / 4) * 100;
      bar.style.width = pct + '%';
      var colors = ['#f87171', '#fb923c', '#fbbf24', '#4ade80'];
      var labels = ['Weak', 'Fair', 'Good', 'Strong'];
      var idx = Math.max(0, score - 1);
      bar.style.backgroundColor = colors[idx] || colors[0];
      if (label) label.textContent = v.length ? (labels[idx] || 'Weak') : '';
    });
  }

  document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('[data-auth-page]').forEach(function (page) {
      initBabyEyeTracking(page);
      initPasswordStrength(page);
    });
  });

  window.TeflyBaby = { initBabyEyeTracking, initPasswordStrength };
})();
