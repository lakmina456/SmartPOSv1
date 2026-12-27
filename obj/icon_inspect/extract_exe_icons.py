"""Extract Windows shell icons from SmartPOSv1.exe for visual QA."""
import ctypes
import ctypes.wintypes as w
import os

from PIL import Image

user32 = ctypes.windll.user32
shell32 = ctypes.windll.shell32
gdi32 = ctypes.windll.gdi32

user32.GetIconInfo.argtypes = [w.HICON, ctypes.c_void_p]
user32.GetIconInfo.restype = w.BOOL
user32.DrawIconEx.argtypes = [w.HDC, ctypes.c_int, ctypes.c_int, w.HICON, ctypes.c_int, ctypes.c_int, w.UINT, w.HBRUSH, w.UINT]
user32.DrawIconEx.restype = w.BOOL
user32.PrivateExtractIconsW.argtypes = [
    w.LPCWSTR, ctypes.c_int, ctypes.c_int, ctypes.c_int,
    ctypes.POINTER(w.HICON), ctypes.POINTER(w.UINT), w.UINT, w.UINT,
]
user32.PrivateExtractIconsW.restype = w.UINT
user32.DestroyIcon.argtypes = [w.HICON]
user32.GetDC.argtypes = [w.HWND]
user32.GetDC.restype = w.HDC
user32.ReleaseDC.argtypes = [w.HWND, w.HDC]
gdi32.GetObjectW.argtypes = [w.HGDIOBJ, ctypes.c_int, ctypes.c_void_p]
gdi32.GetObjectW.restype = ctypes.c_int
gdi32.DeleteObject.argtypes = [w.HGDIOBJ]
gdi32.CreateCompatibleDC.argtypes = [w.HDC]
gdi32.CreateCompatibleDC.restype = w.HDC
gdi32.SelectObject.argtypes = [w.HDC, w.HGDIOBJ]
gdi32.SelectObject.restype = w.HGDIOBJ
gdi32.DeleteDC.argtypes = [w.HDC]
gdi32.CreateDIBSection.argtypes = [w.HDC, ctypes.c_void_p, w.UINT, ctypes.POINTER(ctypes.c_void_p), w.HANDLE, w.DWORD]
gdi32.CreateDIBSection.restype = w.HBITMAP

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))
EXE = os.path.join(ROOT, "bin", "Debug", "net8.0-windows", "SmartPOSv1.exe")


class ICONINFO(ctypes.Structure):
    _fields_ = [
        ("fIcon", w.BOOL),
        ("xHotspot", w.DWORD),
        ("yHotspot", w.DWORD),
        ("hbmMask", w.HBITMAP),
        ("hbmColor", w.HBITMAP),
    ]


class BITMAP(ctypes.Structure):
    _fields_ = [
        ("bmType", w.LONG),
        ("bmWidth", w.LONG),
        ("bmHeight", w.LONG),
        ("bmWidthBytes", w.LONG),
        ("bmPlanes", w.WORD),
        ("bmBitsPixel", w.WORD),
        ("bmBits", ctypes.c_void_p),
    ]


class BITMAPINFOHEADER(ctypes.Structure):
    _fields_ = [
        ("biSize", w.DWORD),
        ("biWidth", w.LONG),
        ("biHeight", w.LONG),
        ("biPlanes", w.WORD),
        ("biBitCount", w.WORD),
        ("biCompression", w.DWORD),
        ("biSizeImage", w.DWORD),
        ("biXPelsPerMeter", w.LONG),
        ("biYPelsPerMeter", w.LONG),
        ("biClrUsed", w.DWORD),
        ("biClrImportant", w.DWORD),
    ]


class BITMAPINFO(ctypes.Structure):
    _fields_ = [("bmiHeader", BITMAPINFOHEADER), ("bmiColors", w.DWORD * 3)]


def hicon_to_png(hicon, path, size):
    info = ICONINFO()
    if not user32.GetIconInfo(hicon, ctypes.byref(info)):
        print("GetIconInfo fail", path)
        return
    bmp = BITMAP()
    if info.hbmColor:
        gdi32.GetObjectW(info.hbmColor, ctypes.sizeof(bmp), ctypes.byref(bmp))
        print(os.path.basename(path), "color", bmp.bmWidth, bmp.bmHeight, bmp.bmBitsPixel)
    hdc = user32.GetDC(0)
    mem = gdi32.CreateCompatibleDC(hdc)
    bmi = BITMAPINFO()
    bmi.bmiHeader.biSize = ctypes.sizeof(BITMAPINFOHEADER)
    bmi.bmiHeader.biWidth = size
    bmi.bmiHeader.biHeight = -size
    bmi.bmiHeader.biPlanes = 1
    bmi.bmiHeader.biBitCount = 32
    bits = ctypes.c_void_p()
    dib = gdi32.CreateDIBSection(mem, ctypes.byref(bmi), 0, ctypes.byref(bits), None, 0)
    old = gdi32.SelectObject(mem, dib)
    ctypes.memset(bits, 0, size * size * 4)
    user32.DrawIconEx(mem, 0, 0, hicon, size, size, 0, None, 0x0003)
    buf = (ctypes.c_char * (size * size * 4)).from_address(bits.value)
    im = Image.frombuffer("RGBA", (size, size), bytes(buf), "raw", "BGRA", 0, 1)
    im.save(path)
    gdi32.SelectObject(mem, old)
    gdi32.DeleteObject(dib)
    gdi32.DeleteDC(mem)
    user32.ReleaseDC(0, hdc)
    if info.hbmColor:
        gdi32.DeleteObject(info.hbmColor)
    if info.hbmMask:
        gdi32.DeleteObject(info.hbmMask)


def main():
    os.makedirs(HERE, exist_ok=True)
    print("exe", EXE, os.path.exists(EXE))
    large = w.HICON()
    small = w.HICON()
    n = shell32.ExtractIconExW(EXE, 0, ctypes.byref(large), ctypes.byref(small), 1)
    print("ExtractIconEx", n, int(large.value or 0), int(small.value or 0))
    if large.value:
        hicon_to_png(large, os.path.join(HERE, "exe_large.png"), 32)
        user32.DestroyIcon(large)
    if small.value:
        hicon_to_png(small, os.path.join(HERE, "exe_small.png"), 16)
        user32.DestroyIcon(small)
    for sz in (16, 20, 24, 32, 40, 48, 256):
        h = w.HICON()
        ids = w.UINT()
        got = user32.PrivateExtractIconsW(EXE, 0, sz, sz, ctypes.byref(h), ctypes.byref(ids), 1, 0)
        print("PrivateExtract", sz, got, int(h.value or 0))
        if h.value:
            hicon_to_png(h, os.path.join(HERE, f"exe_{sz}.png"), sz)
            user32.DestroyIcon(h)


if __name__ == "__main__":
    main()
