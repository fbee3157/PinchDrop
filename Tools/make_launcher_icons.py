#!/usr/bin/env python3
"""Generate Quest/Android launcher icons from the selected avatar source image.

The source artwork is intentionally not committed as a large binary asset. Pass the
local avatar image path when regenerating icons on the MacBook.
"""
from __future__ import annotations

import argparse
from pathlib import Path

from PIL import Image, ImageDraw

CROP_BOX = (220, 140, 1240, 1135)
PAD_RATIO = 1.16
DENSITIES = {
    "mipmap-mdpi": 48,
    "mipmap-hdpi": 72,
    "mipmap-xhdpi": 96,
    "mipmap-xxhdpi": 144,
    "mipmap-xxxhdpi": 192,
}


def build_source_icon(source: Image.Image) -> Image.Image:
    bust = source.convert("RGB").crop(CROP_BOX)
    padded = Image.new(
        "RGB",
        (int(bust.width * PAD_RATIO), int(bust.height * PAD_RATIO)),
        "white",
    )
    padded.paste(
        bust,
        (
            (padded.width - bust.width) // 2,
            (padded.height - bust.height) // 2,
        ),
    )
    return padded


def save_round_icon(icon: Image.Image, size: int, path: Path) -> None:
    rgba = icon.resize((size, size), Image.Resampling.LANCZOS).convert("RGBA")
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).ellipse((0, 0, size - 1, size - 1), fill=255)
    rgba.putalpha(mask)
    rgba.save(path, optimize=True)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path, help="Local avatar source image")
    parser.add_argument(
        "--project-root",
        type=Path,
        default=Path(__file__).resolve().parents[1],
        help="PinchDrop Quest project root",
    )
    args = parser.parse_args()

    source = Image.open(args.source)
    icon = build_source_icon(source)
    res = args.project_root / "Assets/Plugins/Android/res"

    for density, size in DENSITIES.items():
        out_dir = res / density
        out_dir.mkdir(parents=True, exist_ok=True)
        square = icon.resize((size, size), Image.Resampling.LANCZOS)
        square.save(out_dir / "ic_launcher.png", optimize=True)
        save_round_icon(icon, size, out_dir / "ic_launcher_round.png")

    docs = args.project_root / "docs/assets"
    docs.mkdir(parents=True, exist_ok=True)
    icon.resize((512, 512), Image.Resampling.LANCZOS).save(
        docs / "pinchdrop-icon-512.png", optimize=True
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
