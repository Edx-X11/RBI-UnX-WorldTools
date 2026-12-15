// The hero window: rain running down the glass (a small canvas, paused when off screen or for reduced motion)
// and the desk clock in 7-segment Rose LEDs, using the same segment codes as RBI UnX Room's clock.
(function () {
  var SEG = { "0": 63, "1": 6, "2": 91, "3": 79, "4": 102, "5": 109, "6": 125, "7": 7, "8": 127, "9": 111, " ": 0 };
  // Segment bars a..g as rectangles in a 10 x 18 digit cell.
  var BARS = [[2, 0, 6, 2], [8, 2, 2, 6], [8, 10, 2, 6], [2, 16, 6, 2], [0, 10, 2, 6], [0, 2, 2, 6], [2, 8, 6, 2]];
  var clock = document.querySelector(".clock svg");
  function drawClock() {
    if (!clock) return;
    var d = new Date(), h = d.getHours(), m = d.getMinutes();
    var text = (h < 10 ? "0" : "") + h + (m < 10 ? "0" : "") + m;
    var out = "";
    for (var i = 0; i < 4; i++) {
      var code = SEG[text[i]] || 0, x0 = i * 14 + (i > 1 ? 6 : 0);
      for (var b = 0; b < 7; b++) {
        var r = BARS[b], on = (code >> b) & 1;
        out += '<rect x="' + (x0 + r[0]) + '" y="' + r[1] + '" width="' + r[2] + '" height="' + r[3] + '" rx="1" fill="' + (on ? "#e7a3ad" : "rgba(231,163,173,.1)") + '"/>';
      }
    }
    var colon = d.getSeconds() % 2 === 0 ? "#e7a3ad" : "rgba(231,163,173,.15)";
    out += '<rect x="28.5" y="5" width="2" height="2" rx="1" fill="' + colon + '"/><rect x="28.5" y="11" width="2" height="2" rx="1" fill="' + colon + '"/>';
    clock.innerHTML = out;
    clock.setAttribute("aria-label", "The time is " + text.slice(0, 2) + ":" + text.slice(2));
  }
  drawClock();
  setInterval(drawClock, 1000);

  var canvas = document.querySelector(".window canvas");
  if (!canvas || matchMedia("(prefers-reduced-motion: reduce)").matches) return;
  var ctx = canvas.getContext("2d"), drops = [], w = 0, h = 0, visible = true, dpr = Math.min(window.devicePixelRatio || 1, 2);
  function size() {
    var r = canvas.getBoundingClientRect();
    w = r.width; h = r.height;
    canvas.width = w * dpr; canvas.height = h * dpr;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  }
  function drop(fresh) {
    return { x: Math.random() * w, y: fresh ? -10 : Math.random() * h, r: 1 + Math.random() * 2.6, v: 0, hold: Math.random() * 120, trail: [] };
  }
  size();
  for (var i = 0; i < 70; i++) drops.push(drop(false));
  new IntersectionObserver(function (e) { visible = e[0].isIntersecting; }).observe(canvas);
  addEventListener("resize", size);
  function frame() {
    requestAnimationFrame(frame);
    if (!visible) return;
    ctx.clearRect(0, 0, w, h);
    for (var i = 0; i < drops.length; i++) {
      var d = drops[i];
      if (d.hold > 0) d.hold--; else { d.v = Math.min(d.v + 0.04 * d.r, 2.2 * d.r); d.x += Math.sin(d.y * 0.05) * 0.2; }
      d.y += d.v;
      if (d.v > 0.5 && Math.random() < 0.3) d.trail.push([d.x, d.y, d.r * 0.4]);
      if (d.trail.length > 18) d.trail.shift();
      for (var t = 0; t < d.trail.length; t++) {
        var p = d.trail[t];
        ctx.fillStyle = "rgba(200,235,240," + (0.05 + t * 0.008) + ")";
        ctx.beginPath(); ctx.arc(p[0], p[1], p[2], 0, 6.283); ctx.fill();
      }
      var g = ctx.createRadialGradient(d.x - d.r * 0.3, d.y - d.r * 0.4, 0, d.x, d.y, d.r * 1.6);
      g.addColorStop(0, "rgba(255,240,245,.55)"); g.addColorStop(0.6, "rgba(160,220,225,.18)"); g.addColorStop(1, "rgba(160,220,225,0)");
      ctx.fillStyle = g;
      ctx.beginPath(); ctx.ellipse(d.x, d.y, d.r * 1.5, d.r * 1.8, 0, 0, 6.283); ctx.fill();
      if (d.y > h + 10) drops[i] = drop(true);
    }
  }
  frame();
})();
