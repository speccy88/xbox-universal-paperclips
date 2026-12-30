#!/bin/sh
# Node render plus FFmpeg loudness correction / MP3 encoding.
set -eu
cd "$(dirname "$0")/.."
work=$(mktemp -d "${TMPDIR:-/tmp}/paperclip-audio.XXXXXX")
trap 'rm -rf "$work"' EXIT HUP INT TERM
node audio/render.mjs "$work"
for src in "$work"/*.wav; do
  n=$(basename "$src" .wav)
  ffmpeg -hide_banner -nostats -i "$src" -af loudnorm=I=-18:TP=-1.5:LRA=11:print_format=json -f null - 2>"$work/$n.log"
  # Use constant mastering gain to preserve the exact loop timeline and dynamics.
  gain=$(python3 - "$work/$n.log" <<'PY'
import sys,json,re
s=open(sys.argv[1]).read();d=json.loads(re.search(r'\{\s*"input_i"[\s\S]*?\}',s).group())
print(min(-18-float(d['input_i']),-1.5-float(d['input_tp'])))
PY
)
  ffmpeg -hide_banner -loglevel error -y -i "$src" -af "volume=${gain}dB" -c:a libmp3lame -b:a 160k -ar 44100 -map_metadata -1 "dist/$n.mp3"
  printf '%s gain %s dB\n' "$n" "$gain"
done
