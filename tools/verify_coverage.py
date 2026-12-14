"""Check the real Coverlet counters for the Returns library."""
from pathlib import Path
from sys import argv
from xml.etree import ElementTree

report, = Path(argv[1]).rglob("coverage.cobertura.xml")
root = ElementTree.parse(report).getroot()
if not root.findall("./packages/package[@name='Returns']"):
    raise SystemExit("Returns library is missing")
for key in ["lines", "branches"]:
    seen = int(root.attrib[f"{key}-covered"])
    count = int(root.attrib[f"{key}-valid"])
    print(f"{key}: {seen}/{count}")
    if not count or seen != count:
        raise SystemExit(f"Coverage below 100%: {key}")
