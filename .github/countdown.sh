#!/usr/bin/env bash
# Prints the README countdown SVG. Optional argument: a YYYY-MM-DD date to preview.
set -euo pipefail

# Turkey is UTC+3 all year. POSIX TZ signs are inverted.
today=${1:-$(TZ=UTC-3 date +%F)}
days=$(( ($(date -ud 2026-12-31 +%s) - $(date -ud "$today" +%s)) / 86400 ))

if   (( days > 1 ));  then label="DAYS LEFT"
elif (( days == 1 )); then label="DAY LEFT"
elif (( days == 0 )); then label="FINAL DAY"
else days=0; label="TIME IS UP"
fi
number=$(printf '%02d' "$days")

cat <<SVG
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 480 150" role="img" aria-labelledby="t">
  <title id="t">$number $label. Deadline: 31 December 2026, 23:59.</title>
  <style>
    text{font-family:"Courier New",Courier,monospace;font-weight:700}
    .n{animation:pulse 2s infinite}
    @keyframes pulse{50%{opacity:.6}}
    @media (prefers-reduced-motion:reduce){.n{animation:none}}
  </style>
  <path d="M4 4h472v142H4z" fill="#120806" stroke="#4a3a30" stroke-width="8"/>
  <text class="n" x="28" y="106" font-size="96" fill="#ff4a1c">$number</text>
  <text x="168" y="54" font-size="17" textLength="280" fill="#8fbf8a">CONTAINMENT DEADLINE</text>
  <text x="168" y="92" font-size="34" fill="#e6dcc0">$label</text>
  <text x="168" y="122" font-size="17" fill="#b5ad95">31 DEC 2026, 23:59 (UTC+3)</text>
</svg>
SVG
