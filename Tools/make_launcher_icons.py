#!/usr/bin/env python3
"""Generate Quest/Android launcher icons from the selected avatar source image.

The source artwork is intentionally not committed as a large binary asset. Pass the
local avatar image path when regenerating icons on the MacBook.
"""
from __future__ import annotations

import argparse
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

try:
    import cv2
except ImportError:  # pragma: no cover - cleanup is optional on machines without OpenCV
    cv2 = None

CROP_BOX = (255, 165, 1195, 1115)
PAD_RATIO = 1.16
DENSITIES = {
    "mipmap-mdpi": 48,
    "mipmap-hdpi": 72,
    "mipmap-xhdpi": 96,
    "mipmap-xxhdpi": 144,
    "mipmap-xxxhdpi": 192,
}


def clean_halftone_background(im: Image.Image) -> Image.Image:
    if cv2 is None:
        return im

    arr = np.array(im)
    original = arr.copy()
    red = (
        (arr[:, :, 0] > 150)
        & (arr[:, :, 1] < 130)
        & (arr[:, :, 2] < 130)
    )
    dark = (
        (arr[:, :, 0] < 100)
        & (arr[:, :, 1] < 100)
        & (arr[:, :, 2] < 100)
    )
    component_count, labels, stats, _ = cv2.connectedComponentsWithStats(
        dark.astype("uint8"), 8
    )
    for label in range(1, component_count):
        area = stats[label, cv2.CC_STAT_AREA]
        if area < 120:
            arr[labels == label] = 255
    arr[red] = original[red]
    return Image.fromarray(arr)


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
    padded = clean_halftone_background(padded)

    # Low-opacity emboss gives the flat line art a lightly raised badge feel.
    embossed = padded.filter(ImageFilter.EMBOSS)
    relief = Image.blend(padded, embossed, 0.18)
    return relief.filter(ImageFilter.GaussianBlur(0.4))


def badge_mask(size: int) -> Image.Image:
    inset = size // 12
    radius = size // 6
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle(
        (inset, inset, size - inset - 1, size - inset - 1),
        radius=radius,
        fill=255,
    )
    return mask


def add_depth(icon: Image.Image, size: int) -> Image.Image:
    base = icon.resize((size, size), Image.Resampling.LANCZOS).convert("RGBA")
    mask = badge_mask(size)

    shadow = Image.new("RGBA", (size, size), (255, 255, 255, 0))
    shadow_layer = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    shadow_layer.putalpha(mask)
    shadow_layer = shadow_layer.filter(ImageFilter.GaussianBlur(max(4, size // 32)))
    shadow.alpha_composite(shadow_layer)

    outline = Image.new("RGBA", (size, size), (255, 255, 255, 0))
    inset = size // 12
    stroke = max(1, size // 96)
    ImageDraw.Draw(outline).rounded_rectangle(
        (inset, inset, size - inset - 1, size - inset - 1),
        radius=size // 6,
        outline=(150, 165, 180, 190),
        width=stroke,
    )

    result = Image.alpha_composite(shadow, base)
    return Image.alpha_composite(result, outline)


def save_round_icon(icon: Image.Image, size: int, path: Path) -> None:
    rgba = add_depth(icon, size)
    circular_mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(circular_mask).ellipse((0, 0, size - 1, size - 1), fill=255)
    rgba.putalpha(circular_mask)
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
        square = add_depth(icon, size)
        white_background = Image.new("RGB", square.size, "white")
        white_background.paste(square, mask=square.getchannel("A"))
        white_background.save(out_dir / "ic_launcher.png", optimize=True)
        save_round_icon(icon, size, out_dir / "ic_launcher_round.png")

    docs = args.project_root / "docs/assets"
    docs.mkdir(parents=True, exist_ok=True)
    add_depth(icon, 512).save(docs / "pinchdrop-icon-512.png", optimize=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
