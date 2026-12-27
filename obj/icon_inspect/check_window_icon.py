"""Start SmartPOS, read the login window icon handles, capture that window only."""
import ctypes
import ctypes.wintypes as w
import os
import subprocess
import time

from PIL import Image

user32 = ctypes.windll.user32
gdi32 = ctypes.windll.gdi32

user32.GetDC.argtypes = [w.HWND]
user32.GetDC.restype = w.HDC
user32.ReleaseDC.argtypes = [w.HWND, w.HDC]
user32.GetIconInfo.argtypes = [w.HICON, ctypes.c_void_p]
user32.GetIconInfo.restype = w.BOOL
user32.DrawIconEx.argtypes = [w.HDC, ctypes.c_int, ctypes.c_int, w.HICON, ctypes.c_int, ctypes.c_int, w.UINT, w.HBRUSH, w.UINT]
user32.SendMessageW.argtypes = [w.HWND, w.UINT, w.WPARAM, w.LPARAM]
user32.SendMessageW.restype = w.LPARAM
user32.PrintWindow.argtypes = [w.HWND, w.HDC, w.UINT]
user32.GetWindowRect.argtypes = [w.HWND, ctypes.POINTER(w.RECT)]
gdi32.GetObjectW.argtypes = [w.HGDIOBJ, ctypes.c_int, ctypes.c_void_p]
gdi32.CreateCompatibleDC.argtypes = [w.HDC]
gdi32.CreateCompatibleDC.restype = w.HDC
gdi32.SelectObject.argtypes = [w.HDC, w.HGDIOBJ]
gdi32.SelectObject.restype = w.HGDIOBJ
gdi32.DeleteDC.argtypes = [w.HDC]
gdi32.DeleteObject.argtypes = [w.HGDIOBJ]
gdi32.CreateDIBSection.argtypes = [w.HDC, ctypes.c_void_p, w.UINT, ctypes.POINTER(ctypes.c_void_p), w.HANDLE, w.DWORD]
gdi32.CreateDIBSection.restype = w.HBITMAP
gdi32.CreateCompatibleBitmap.argtypes = [w.HDC, ctypes.c_int, ctypes.c_int]
gdi32.CreateCompatibleBitmap.restype = w.HBITMAP

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))
EXE = os.path.join(ROOT, "bin", "Debug", "net8.0-windows", "SmartPOSv1.exe")
WM_GETICON = 0x007F
ICON_SMALL = 0
ICON_BIG = 1


class ICONINFO(ctypes.Structure):
    _fields_ = [
        ("fIcon", w.BOOL), ("xHotspot", w.DWORD), ("yHotspot", w.DWORD),
        ("hbmMask", w.HBITMAP), ("hbmColor", w.HBITMAP),
    ]


class BITMAP(ctypes.Structure):
    _fields_ = [
        ("bmType", w.LONG), ("bmWidth", w.LONG), ("bmHeight", w.LONG),
        ("bmWidthBytes", w.LONG), ("bmPlanes", w.WORD), ("bmBitsPixel", w.WORD),
        ("bmBits", ctypes.c_void_p),
    ]


class BITMAPINFOHEADER(ctypes.Structure):
    _fields_ = [
        ("biSize", w.DWORD), ("biWidth", w.LONG), ("biHeight", w.LONG),
        ("biPlanes", w.WORD), ("biBitCount", w.WORD), ("biCompression", w.DWORD),
        ("biSizeImage", w.DWORD), ("biXPelsPerMeter", w.LONG), ("biYPelsPerMeter", w.LONG),
        ("biClrUsed", w.DWORD), ("biClrImportant", w.DWORD),
    ]


class BITMAPINFO(ctypes.Structure):
    _fields_ = [("bmiHeader", BITMAPINFOHEADER), ("bmiColors", w.DWORD * 3)]


def dib_image(hdc_src, width, height):
    hdc = user32.GetDC(0)
    mem = gdi32.CreateCompatibleDC(hdc)
    bmi = BITMAPINFO()
    bmi.bmiHeader.biSize = ctypes.sizeof(BITMAPINFOHEADER)
    bmi.bmiHeader.biWidth = width
    bmi.bmiHeader.biHeight = -height
    bmi.bmiHeader.biPlanes = 1
    bmi.bmiHeader.biBitCount = 32
    bits = ctypes.c_void_p()
    dib = gdi32.CreateDIBSection(mem, ctypes.byref(bmi), 0, ctypes.byref(bits), None, 0)
    old = gdi32.SelectObject(mem, dib)
    return hdc, mem, dib, old, bits


def hicon_png(hicon, path, size):
    info = ICONINFO()
    user32.GetIconInfo(hicon, ctypes.byref(info))
    bmp = BITMAP()
    if info.hbmColor:
        gdi32.GetObjectW(info.hbmColor, ctypes.sizeof(bmp), ctypes.byref(bmp))
        print(os.path.basename(path), "native", bmp.bmWidth, "x", bmp.bmHeight)
    hdc, mem, dib, old, bits = dib_image(None, size, size)
    ctypes.memset(bits, 0, size * size * 4)
    user32.DrawIconEx(mem, 0, 0, hicon, size, size, 0, None, 0x0003)
    buf = (ctypes.c_char * (size * size * 4)).from_address(bits.value)
    Image.frombuffer("RGBA", (size, size), bytes(buf), "raw", "BGRA", 0, 1).save(path)
    gdi32.SelectObject(mem, old)
    gdi32.DeleteObject(dib)
    gdi32.DeleteDC(mem)
    user32.ReleaseDC(0, hdc)
    if info.hbmColor:
        gdi32.DeleteObject(info.hbmColor)
    if info.hbmMask:
        gdi32.DeleteObject(info.hbmMask)


def find_smartpos():
    found = []

    @ctypes.WINFUNCTYPE(w.BOOL, w.HWND, w.LPARAM)
    def cb(hwnd, _lp):
        if not user32.IsWindowVisible(hwnd):
            return True
        n = user32.GetWindowTextLengthW(hwnd)
        if n <= 0:
            return True
        buf = ctypes.create_unicode_buffer(n + 1)
        user32.GetWindowTextW(hwnd, buf, n + 1)
        title = buf.value
        if "SmartPOS" in title:
            found.append((hwnd, title))
        return True

    user32.EnumWindows(cb, 0)
    return found


def print_window(hwnd, path):
    rc = w.RECT()
    user32.GetWindowRect(hwnd, ctypes.byref(rc))
    width, height = rc.right - rc.left, rc.bottom - rc.top
    hdc = user32.GetDC(0)
    mem = gdi32.CreateCompatibleDC(hdc)
    bmp = gdi32.CreateCompatibleBitmap(hdc, width, height)
    old = gdi32.SelectObject(mem, bmp)
    user32.PrintWindow(hwnd, mem, 2)
    bmi = BITMAPINFO()
    bmi.bmiHeader.biSize = ctypes.sizeof(BITMAPINFOHEADER)
    bmi.bmiHeader.biWidth = width
    bmi.bmiHeader.biHeight = -height
    bmi.bmiHeader.biPlanes = 1
    bmi.bmiHeader.biBitCount = 32
    buf = (ctypes.c_char * (width * height * 4))()
    gdi32.GetDIBits.argtypes = [w.HDC, w.HBITMAP, w.UINT, w.UINT, ctypes.c_void_p, ctypes.c_void_p, w.UINT]
    gdi32.GetDIBits(mem, bmp, 0, height, buf, ctypes.byref(bmi), 0)
    Image.frombuffer("RGBA", (width, height), bytes(buf), "raw", "BGRA", 0, 1).save(path)
    gdi32.SelectObject(mem, old)
    gdi32.DeleteObject(bmp)
    gdi32.DeleteDC(mem)
    user32.ReleaseDC(0, hdc)
    print("captured", width, height, path)


def main():
    proc = subprocess.Popen([EXE], cwd=os.path.dirname(EXE))
    hwnd = None
    title = None
    for _ in range(40):
        time.sleep(0.5)
        wins = find_smartpos()
        if wins:
            hwnd, title = wins[0]
            break
    print("pid", proc.pid, "window", title, hwnd)
    if not hwnd:
        proc.kill()
        raise SystemExit("no SmartPOS window")
    time.sleep(1.0)
    small = user32.SendMessageW(hwnd, WM_GETICON, ICON_SMALL, 0)
    big = user32.SendMessageW(hwnd, WM_GETICON, ICON_BIG, 0)
    print("WM_GETICON small", int(small), "big", int(big))
    if small:
        hicon_png(small, os.path.join(HERE, "win_small.png"), 32)
    if big:
        hicon_png(big, os.path.join(HERE, "win_big.png"), 48)
    print_window(hwnd, os.path.join(HERE, "login_window.png"))
    # Leave the process for the caller to close after reading. Write pid.
    with open(os.path.join(HERE, "smartpos.pid"), "w", encoding="utf-8") as f:
        f.write(str(proc.pid))


if __name__ == "__main__":
    main()
