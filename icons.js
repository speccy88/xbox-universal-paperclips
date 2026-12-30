// Small, single-color instrument symbols. The equipment sprites use a 4×4 atlas.
const shapes={
 chart:'<path d="M3 3v18h18M7 15l4-5 3 3 7-8"/><path d="M7 19v-1m5 1v-4m5 4v-6"/>',
 roadmap:'<rect x="3" y="3" width="6" height="6" rx="1"/><rect x="15" y="15" width="6" height="6" rx="1"/><path d="M9 6h7q5 0 5 3t-5 3H8q-5 0-5 3t5 3h7"/>',
 info:'<circle cx="12" cy="12" r="9"/><path d="M12 11v6m0-10v.5"/>',

 clip:'<path d="M20 10 10 20a5 5 0 0 1-7-7L14 2a3.6 3.6 0 0 1 5 5L8 18a1.9 1.9 0 0 1-2.7-2.7l9.8-9.8" transform="translate(1 1) scale(.98)"/>',
 shop:'<path d="M2 21V10l7-4v5l7-4v4h5v10zM17 11V3h3l1 8M6 16h1m4 0h1m4 0h1"/>',
 tools:'<path d="m4 3 4 2 1 3 10 10a1.8 1.8 0 0 1-3 3L6 10l-3-1-1-4zM13 9l2-2V4l3-2 4 4-2 3h-3l-2 2M9 14l-6 6 2 2 6-6"/>',
 ops:'<path d="M2 16h20v3H2zM4 16v-3a8 8 0 0 1 5-7m6 0a8 8 0 0 1 5 7v3M9 11V4h6v7"/>',
 contracts:'<path d="M9 5H4v16h16V5h-5M9 3h6v4H9zm-1 9h8m-8 4h5"/>',
 audio:'<path d="M3 9h4l5-4v14l-5-4H3zm13-1a6 6 0 0 1 0 8m3-11a10 10 0 0 1 0 14"/>',
 mute:'<path d="M3 9h4l5-4v14l-5-4H3zm13 1 5 5m0-5-5 5"/>',
 gear:'<path d="M10 2h4l.6 2.4 2.1.9L19 4l2 3-1 2.4.6 1.1L23 11v3l-2.7.6-.7 1.9.9 2L18 21l-2.2-1-1.3.5L14 23h-4l-.5-2.5L8 20l-2.5 1L3 18.5l1-2-.8-2L1 14v-3l2.5-.7L4 9 3 6.5 5.5 4l2.3 1.3 1.7-.9z" transform="translate(1 1) scale(.9)"/><circle cx="12" cy="12" r="3.5"/>',
 pause:'<path stroke="none" fill="currentColor" d="M5 4h5v16H5zm9 0h5v16h-5z"/>',
 play:'<path stroke="none" fill="currentColor" d="M6 4v16l14-8z"/>',
 production:'<path d="M3 21V12h4v9zm7 0V7h4v14zm7 0V3h4v18z"/>',
 market:'<path d="M2 18l8-8 4 4 7-9m-6 0h6v6"/>',
 wire:'<ellipse cx="12" cy="5" rx="8" ry="3"/><path d="M5 7v11a7 3 0 0 0 14 0V7M5 10a7 3 0 0 0 14 0M5 14a7 3 0 0 0 14 0"/>',
 money:'<path d="M2 5h20v14H2zM5 12h.5m13 0h.5"/><circle cx="12" cy="12" r="3"/>',
 stock:'<path d="m2 7 10-5 10 5v10l-10 5-10-5zm0 0 10 5 10-5M12 12v10M7 5l10 5"/>',
 rate:'<path d="M3 18a10 10 0 1 1 18 0zM12 15l5-6"/><circle cx="12" cy="15" r="1"/>',
 upgrade:'<path d="m4 18 8-7 8 7m-16-7 8-7 8 7" stroke-width="3"/>',
 flag:'<path d="M4 22V4m0 1c6-6 10 5 16 0v10c-6 5-10-6-16 0"/>',
 target:'<circle cx="12" cy="12" r="8"/><circle cx="12" cy="12" r="3"/><path d="M12 1v3m0 16v3M1 12h3m16 0h3"/>',
 log:'<path d="m3 6 6 6-6 6m9-1h9"/>',
 lock:'<path d="M5 10h14v11H5zm3 0V7a4 4 0 1 1 8 0v3m-4 4v3"/>',
 time:'<circle cx="12" cy="12" r="9"/><path d="M12 6v6l4 2"/>',
 plus:'<path d="M5 12h14M12 5v14"/>',minus:'<path d="M5 12h14"/>',
 close:'<path d="M5 5l14 14M5 19 19 5"/>',
 check:'<path d="m3 12 6 6L21 6"/>',
 save:'<path d="M3 3h14l4 4v14H3zM7 3v7h9V3M7 21v-7h10v7"/>',
 list:'<path d="M4 6h1m4 0h11M4 12h1m4 0h11M4 18h1m4 0h11"/>',
 fast:'<path stroke="none" fill="currentColor" d="M2 5v14l10-7zm10 0v14l10-7z"/>',
 stop:'<path d="M5 5h14v14H5z"/>'
}
export const icon=n=>'<svg class="ico i-'+n+'" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="square" stroke-linejoin="round" aria-hidden="true">'+shapes[n]+'</svg>'
export const sprite=n=>'<span class="sprite" style="background-position:'+((n%4)*100/3)+'% '+(Math.floor(n/4)*100/3)+'%" aria-hidden="true"></span>'
