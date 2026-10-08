# Executed validation commands

Run from the repository on Windows, 2026-10-08; dotnet resolved to C:/Program Files/dotnet/dotnet.exe. Paths in output logs name this workspace and are not claims about another host.

- scripts/Test.ps1 (baseline and final; see their separate logs)
- scripts/Build.ps1 -Configuration Debug
- scripts/Build.ps1 -Configuration Release -ValidationScenes
- dotnet run --project Ascent.Tests -c Release -- --first-hour artifacts/playtest-first-hour
- dotnet run --project Ascent.Tests -c Release -- --playtest-policies artifacts/playtest-policies
- dotnet run --project Ascent.Tests -c Release -- --campaign artifacts/playtest-campaign
- scripts/Install-Local.ps1 -Configuration Release (actual fresh extracted registration)
- scripts/Validate-PC.ps1 (failed freshness gate because current background app suspended; no current PC acceptance)
- scripts/inspect_package.py <2.3.4 Release msix> --dependencies <its x64 dependency folder>
- signtool sign /fd SHA256 /sha1 <existing public certificate thumbprint> <Release and Debug msix>
- signtool verify /pa <Release msix> (expected development-root trust failure; no trust setting changed)
- scripts/xbox_portal.py --host <user console> install --package <signed 2.3.4 Release> --dependencies <x64 folder>
- scripts/Validate-XboxSuite.py --host <user console> (all allowlisted final UI/storage scenes)
- scripts/Validate-XboxSuite.py --host <user console> --performance (small/medium/low/late and lifecycle; results in JSON)
- python -m py_compile scripts/Validate-XboxSuite.py scripts/Measure-Xbox.py scripts/Validate-Xbox.py scripts/Package-Handoff.py scripts/xbox_portal.py
- git diff --check

The exact package hashes are in package-hashes.json. The suite stores fresh scene/version/configuration/session telemetry, captures and personal-save protection booleans. Its in-app input methods do not inject physical controller events. Packaged fixtures are allowed to represent prepared stages, including the ending; campaign-completion evidence comes from the separate headless logs.

Intermediate test failures were investigated and rerun, not counted as passing: the policy's alternating lathe order, duplicate commuter assignment, upstream inventory selling, regional-kit resale and report starting at the bottom. A warehouse-dispatch unit scenario initially ran while all lanes were occupied; it now isolates autonomous procurement by disabling ordinary automatic shipping, while full policies still exercise normal logistics. No capacity limit was removed.
