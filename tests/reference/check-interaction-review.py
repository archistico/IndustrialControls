"""Static check of the consolidated M12G review plan and gate wiring; not a runtime test."""
import csv
import re
from pathlib import Path

root = Path(__file__).resolve().parents[2]
with (root / "docs/M12G_INTERACTION_REVIEW.tsv").open(encoding="utf-8", newline="") as f:
    reader = csv.DictReader(f, delimiter="\t")
    assert reader.fieldnames == ["id", "scope", "procedure", "expected"]
    rows = list(reader)
assert [r["id"] for r in rows] == [f"G{g}-{i:02}" for g in range(1, 4) for i in range(1, 7)]
assert all(all(isinstance(v, str) and v.strip() for v in r.values()) for r in rows)
gate = (root / "scripts/internal/validate-evidence.ps1").read_text(encoding="utf-8-sig")
assert "$checks.Count -lt 17" in gate
for name, count in {"M12G1ADiagramInputTests":34, "M12G2AOperatorIncrementTests":38, "M12G2COperatorLifecycleTests":8, "M12G3AAccessibilityTests":13, "M12H1LiveProbeTests":23, "HorizontalSelectorTests":8, "CompactPushButtonTests":8}.items():
    assert re.search(rf"^\s*{name} = {count}\s*$", gate, re.M), name
    assert list((root / "tests/IndustrialControls.Avalonia.Tests").rglob(name + ".cs")), name
assert "$expected.Count -ne 92" in gate and ".Sum -ne 1981" in gate and "$summary.total -lt 2885" in gate
assert gate.count("Initialize-InteractionReview -Destination $output") == 1
assert gate.index("Initialize-InteractionReview -Destination $output") < gate.index("Complete-Evidence -Message $message")
assert "status = 'OPEN'" in gate and "source_manifest_sha256 = $SourceHash" in gate
print("M12G review plan: 18 scenario groups; 93 prepared G cases; gate wiring checked (static only).")
