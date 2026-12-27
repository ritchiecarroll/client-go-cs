// Copyright 2010 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.sigs.k8s.io.json.@internal.golang.encoding;

using bytes = bytes_package;

partial class json_package {

public static void HTMLEscape(ж<bytes.Buffer> Ꮡdst, slice<byte> src) {
    ref var dst = ref Ꮡdst.DerefOrNull();

    dst.Grow(len(src));
    dst.Write(appendHTMLEscape(dst.AvailableBuffer(), src));
}

internal static slice<byte> appendHTMLEscape(slice<byte> dst, slice<byte> src) {
    nint start = 0;
    foreach (var (i, c) in range(src)) {
        if (c == '<' || c == '>' || c == '&') {
            dst = appendꓸꓸꓸ(dst, src.slice(start, i));
            dst = append(dst, (byte)'\\', (byte)'u', (byte)'0', (byte)'0', hex[(c >> 4)], hex[(byte)(c & 0xF)]);
            start = i + 1;
        }
        if (c == 0xE2 && i + 2 < len(src) && src[i + 1] == 0x80 && (byte)(src[i + 2] & ~1) == 0xA8) {
            dst = appendꓸꓸꓸ(dst, src.slice(start, i));
            dst = append(dst, (byte)'\\', (byte)'u', (byte)'2', (byte)'0', (byte)'2', hex[(byte)(src[i + 2] & 0xF)]);
            start = i + len("\u2029");
        }
    }
    return appendꓸꓸꓸ(dst, src.slice(start));
}

public static error Compact(ж<bytes.Buffer> Ꮡdst, slice<byte> src) {
    ref var dst = ref Ꮡdst.DerefOrNull();

    dst.Grow(len(src));
    var b = dst.AvailableBuffer();
    (b, var err) = appendCompact(b, src, false);
    dst.Write(b);
    return err;
}

internal static (slice<byte>, error) appendCompact(slice<byte> dst, slice<byte> src, bool escape) { GoFrame ᒐ = default; try {
    nint origLen = len(dst);
    var scan = newScanner();
    defer(freeScanner, scan, ref ᒐ);
    nint start = 0;
    foreach (var (i, c) in range(src)) {
        if (escape && (c == '<' || c == '>' || c == '&')) {
            if (start < i) {
                dst = appendꓸꓸꓸ(dst, src.slice(start, i));
            }
            dst = append(dst, (byte)'\\', (byte)'u', (byte)'0', (byte)'0', hex[(c >> 4)], hex[(byte)(c & 0xF)]);
            start = i + 1;
        }
        if (escape && c == 0xE2 && i + 2 < len(src) && src[i + 1] == 0x80 && (byte)(src[i + 2] & ~1) == 0xA8) {
            if (start < i) {
                dst = appendꓸꓸꓸ(dst, src.slice(start, i));
            }
            dst = append(dst, (byte)'\\', (byte)'u', (byte)'2', (byte)'0', (byte)'2', hex[(byte)(src[i + 2] & 0xF)]);
            start = i + 3;
        }
        nint v = scan.step(scan, c);
        if (v >= scanSkipSpace) {
            if (v == scanError) {
                break;
            }
            if (start < i) {
                dst = appendꓸꓸꓸ(dst, src.slice(start, i));
            }
            start = i + 1;
        }
    }
    if (scan.eof() == scanError) {
        return (dst.slice(0, origLen), scan.err);
    }
    if (start < len(src)) {
        dst = appendꓸꓸꓸ(dst, src.slice(start));
    }
    return (dst, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static slice<byte> appendNewline(slice<byte> dst, @string prefix, @string indent, nint depth) {
    dst = append(dst, (byte)'\n');
    dst = append(dst, prefix.ꓸꓸꓸ);
    for (nint i = 0; i < depth; i++) {
        dst = append(dst, indent.ꓸꓸꓸ);
    }
    return dst;
}

internal static UntypedInt indentGrowthFactor => 2;

public static error Indent(ж<bytes.Buffer> Ꮡdst, slice<byte> src, @string prefix, @string indent) {
    ref var dst = ref Ꮡdst.DerefOrNull();

    dst.Grow((nint)indentGrowthFactor * len(src));
    var b = dst.AvailableBuffer();
    (b, var err) = appendIndent(b, src, prefix, indent);
    dst.Write(b);
    return err;
}

internal static (slice<byte>, error) appendIndent(slice<byte> dst, slice<byte> src, @string prefix, @string indent) { GoFrame ᒐ = default; try {
    nint origLen = len(dst);
    var scan = newScanner();
    defer(freeScanner, scan, ref ᒐ);
    var needIndent = false;
    nint depth = 0;
    foreach (var (_, c) in range(src)) {
        scan.bytes++;
        nint v = scan.step(scan, c);
        if (v == scanSkipSpace) {
            continue;
        }
        if (v == scanError) {
            break;
        }
        if (needIndent && v != scanEndObject && v != scanEndArray) {
            needIndent = false;
            depth++;
            dst = appendNewline(dst, prefix, indent, depth);
        }

        if (v == scanContinue) {
            dst = append(dst, c);
            continue;
        }

        switch (c) {
        case (byte)'{' or (byte)'[': {
            needIndent = true;
            dst = append(dst, c);
            break;
        }
        case (byte)',': {
            dst = append(dst, c);
            dst = appendNewline(dst, prefix, indent, depth);
            break;
        }
        case (byte)':': {
            dst = append(dst, c, (byte)' ');
            break;
        }
        case (byte)'}' or (byte)']': {
            if (needIndent) {
                needIndent = false;
            } else {
                depth--;
                dst = appendNewline(dst, prefix, indent, depth);
            }
            dst = append(dst, c);
            break;
        }
        default: {
            dst = append(dst, c);
            break;
        }}

    }
    if (scan.eof() == scanError) {
        return (dst.slice(0, origLen), scan.err);
    }
    return (dst, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end json_package
