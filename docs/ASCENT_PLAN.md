# Industrial Ascent implementation ledger

Baseline: `7a22917a86bc06176b4a1a5edc43dd497c40718f`, clean `main`, 2026-10-07. Work branch: `codex/industrial-ascent`. Package identity and publisher remain unchanged. Existing `save.json` belongs exclusively to legacy mode; campaign uses a separate versioned slot. No migration or overwrite on starting a campaign.

Fresh baseline execution: `scripts/Test.ps1` — 34 passed; `scripts/Build.ps1` — Debug x64 build and MSIX generation succeeded. Historical evidence remains in VALIDATION.md and is not counted as new execution. Release framework version mismatch remains unresolved.

## Connected implementation order

1. A: native D3D11 instanced geometry in a UWP SwapChainPanel; camera, resizing, lifecycle, render diagnostics; retain C#/XAML and legacy access.
2. B: separate campaign save; empty plot, renewable personal scrap recovery, batch work, orders, workbench, recruitment, shelter/workshop and local transport.
3. C/D: data-driven recipes/assets, electricity, stock supply and metallurgy, labor pools, finite local stores and shipments, construction, city support and maintenance.
4. E/F: distinct controls/drive technologies and robotics, capability gates, deterministic command permissions and takeover; preserved checkpoint and permanent real options/exit.
5. G: seeded headless policies, migration/conservation tests, PC UI inspection, packaging, Xbox acceptance and measured pacing.

Each step must be connected to the same campaign, buildable and saved. Commit coherent increments. Do not claim an 8–12 hour campaign, Xbox graphics support, or acceptance based on a PC build or accelerated test. Record incomplete work and blockers explicitly.

## Graphics decision

Use a small C ABI native UWP DLL (D3D11/DXGI) hosted by the existing C# application, with ISwapChainPanelNative interop. Compile shaders offline; no paid service or runtime compiler. Batch shared procedural geometry through instance buffers. Query feature level and app memory budget at runtime. Keep bounded objects and a quality cap. The first renderer is deliberately small; shadows/material fidelity and console performance require measured follow-up.

References inspected: Microsoft DirectX and XAML interop (Windows.UI.Xaml), ISwapChainPanelNative, and archived Xbox UWP system-resource allocation. Published Xbox One limits are background context, not measurements of this user's Series X.
