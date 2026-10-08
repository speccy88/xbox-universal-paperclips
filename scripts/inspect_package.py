"""Read-only MSIX/APPX dependency preflight; Python standard library only."""
import argparse
import json
from pathlib import Path
import sys
import xml.etree.ElementTree as ET
import zipfile


def read_package(path):
    with zipfile.ZipFile(path) as package:
        root = ET.fromstring(package.read("AppxManifest.xml"))
        identity = root.find("{*}Identity")
        if identity is None:
            raise ValueError(f"No package identity: {path}")
        return {
            "file": str(path),
            "identity": dict(identity.attrib),
            "signature_present": "AppxSignature.p7x" in package.namelist(),
            "dependencies": [dict(x.attrib) for x in root.findall("{*}Dependencies/{*}PackageDependency")],
        }


def version(value):
    parts = tuple(int(x) for x in value.split("."))
    return parts + (0,) * (4 - len(parts))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package", type=Path)
    parser.add_argument("--dependencies", type=Path)
    args = parser.parse_args()
    try:
        app = read_package(args.package)
        candidates = []
        if args.dependencies:
            if not args.dependencies.is_dir():
                raise ValueError("Dependency directory does not exist")
            for path in sorted(args.dependencies.rglob("*")):
                if path.suffix.lower() in (".appx", ".msix"):
                    candidates.append(read_package(path))
        failures = []
        architecture = app["identity"].get("ProcessorArchitecture", "neutral")
        for required in app["dependencies"]:
            matches = [p for p in candidates if
                       p["identity"].get("Name") == required["Name"] and
                       p["identity"].get("Publisher") == required.get("Publisher") and
                       p["identity"].get("ProcessorArchitecture", "neutral") in (architecture, "neutral") and
                       version(p["identity"]["Version"]) >= version(required.get("MinVersion", "0.0.0.0"))]
            if not matches:
                failures.append(required)
        print(json.dumps({"package": app, "bundled_dependencies": candidates,
                          "unsatisfied_by_bundle": failures,
                          "note": "Target-installed frameworks are not inspected. Signature presence is not signature validation."}, indent=2))
        return 1 if failures else 0
    except (OSError, ValueError, KeyError, zipfile.BadZipFile, ET.ParseError) as error:
        print(str(error), file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
