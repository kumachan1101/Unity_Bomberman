from PIL import Image
import numpy as np
import colorsys

# 画像の読み込み
base_image_path = 'JunkochanTexture.png'
img = Image.open(base_image_path)
pixels = np.array(img)

# RGBからHSVへの変換
def rgb_to_hsv(r, g, b):
    return colorsys.rgb_to_hsv(r / 255., g / 255., b / 255.)

# HSVからRGBへの変換
def hsv_to_rgb(h, s, v):
    return tuple(int(i * 255) for i in colorsys.hsv_to_rgb(h, s, v))

# 色相をシフトする関数
def shift_hue(pixel, hue_shift):
    r, g, b = pixel[:3]
    h, s, v = rgb_to_hsv(r, g, b)
    h = hue_shift
    return hsv_to_rgb(h, s, v)

# 色相をシフトして新しい画像を保存する関数
def save_shifted_image(hue_shift, output_path):
    shifted_pixels = np.copy(pixels)
    for y in range(shifted_pixels.shape[0]):
        for x in range(shifted_pixels.shape[1]):
            shifted_pixels[y, x] = shift_hue(shifted_pixels[y, x], hue_shift)
    new_img = Image.fromarray(np.uint8(shifted_pixels))
    new_img.save(output_path)

# 色相のシフト値
hue_shifts = {
    'JunkochanTexture1.png': 0.0,   # 赤
    'JunkochanTexture2.png': 0.6667, # 青
    'JunkochanTexture3.png': 0.3333, # 緑
    'JunkochanTexture4.png': 0.1667  # 黄
}

# 色相をシフトして画像を保存
for output_path, hue_shift in hue_shifts.items():
    save_shifted_image(hue_shift, output_path)
