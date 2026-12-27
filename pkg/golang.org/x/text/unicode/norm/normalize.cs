// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using utf8 = go.unicode.utf8_package;
using transform = go.golang.org.x.text.transform_package;
using go.golang.org.x.text;
using go.unicode;
using ꓸꓸꓸbyte = variadic<byte>;

partial class norm_package {

partial struct Form /*num:nint*/;

public static Form NFC => /* iota */ 0;
public static Form NFD => 1;
public static Form NFKC => 2;
public static Form NFKD => 3;

internal static slice<byte> Bytes⁔(/*this*/ Form f, slice<byte> b) {
    var src = inputBytes(b);
    var ft = formTable[f];
    var (n, ok) = ft.quickSpan(src, 0, len(b), true);
    if (ok) {
        return b;
    }
    var @out = new slice<byte>(n, len(b));
    copy(@out, b.slice(0, n));
    ref var rb = ref heap<reorderBuffer>(new reorderBuffer(f: ft.Value, src: src, nsrc: len(b), @out: @out, flushF: appendFlush), out var Ꮡrb);
    return doAppendInner(Ꮡrb, n);
}

internal static @string String⁔(/*this*/ Form f, @string s) {
    var src = inputString(s);
    var ft = formTable[f];
    var (n, ok) = ft.quickSpan(src, 0, len(s), true);
    if (ok) {
        return s;
    }
    var @out = new slice<byte>(n, len(s));
    copy(@out, s.slice(0, n));
    ref var rb = ref heap<reorderBuffer>(new reorderBuffer(f: ft.Value, src: src, nsrc: len(s), @out: @out, flushF: appendFlush), out var Ꮡrb);
    return (@string)doAppendInner(Ꮡrb, n);
}

internal static bool IsNormal⁔(/*this*/ Form f, slice<byte> b) {
    var src = inputBytes(b);
    var ft = formTable[f];
    var (bp, ok) = ft.quickSpan(src, 0, len(b), true);
    if (ok) {
        return true;
    }
    ref var rb = ref heap<reorderBuffer>(new reorderBuffer(f: ft.Value, src: src, nsrc: len(b)), out var Ꮡrb);
    rb.setFlusher(default, cmpNormalBytes);
    while (bp < len(b)) {
        rb.@out = b.slice(bp);
        bp = decomposeSegment(Ꮡrb, bp, true); if (bp < 0) {
            return false;
        }
        (bp, _) = rb.f.quickSpan(rb.src, bp, len(b), true);
    }
    return true;
}

internal static bool cmpNormalBytes(ж<reorderBuffer> Ꮡrb) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    var b = rb.@out;
    for (nint i = 0; i < rb.nrune; i++) {
        var info = rb.rune[i];
        if ((nint)info.size > len(b)) {
            return false;
        }
        var p = info.pos;
        var pe = (uint8)(p + info.size);
        for (; p < pe; p++) {
            if (b[0] != rb.@byte[p]) {
                return false;
            }
            b = b[1..];
        }
    }
    return true;
}

internal static bool IsNormalString⁔(/*this*/ Form f, @string s) {
    var src = inputString(s);
    var ft = formTable[f];
    var (bp, ok) = ft.quickSpan(src, 0, len(s), true);
    if (ok) {
        return true;
    }
    ref var rb = ref heap<reorderBuffer>(new reorderBuffer(f: ft.Value, src: src, nsrc: len(s)), out var Ꮡrb);
    rb.setFlusher(default, [GoFunc("Form.IsNormalString.func1")] (ж<reorderBuffer> rbΔ1) => {
        for (nint i = 0; i < rbΔ1.nrune; i++) {
            var info = rbΔ1.rune[i];
            if (bp + (nint)info.size > len(s)) {
                return false;
            }
            var p = info.pos;
            var pe = (uint8)(p + info.size);
            for (; p < pe; p++) {
                if (s[bp] != rbΔ1.@byte[p]) {
                    return false;
                }
                bp++;
            }
        }
        return true;
    });
    while (bp < len(s)) {
        bp = decomposeSegment(Ꮡrb, bp, true); if (bp < 0) {
            return false;
        }
        (bp, _) = rb.f.quickSpan(rb.src, bp, len(s), true);
    }
    return true;
}

internal static bool patchTail(ж<reorderBuffer> Ꮡrb) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    var (info, p) = lastRuneStart(ref builtin.nonnil(ref rb).f, rb.@out);
    if (p == -1 || info.isInvalid()) {
        return true;
    }
    nint end = p + (nint)info.size;
    nint extra = len(rb.@out) - end;
    if (extra > 0) {
        var x = new slice<byte>(0);
        x = appendꓸꓸꓸ(x, rb.@out.slice(len(rb.@out) - extra));
        rb.@out = rb.@out.slice(0, end);
        decomposeToLastBoundary(Ꮡrb);
        Ꮡrb.doFlush();
        rb.@out = appendꓸꓸꓸ(rb.@out, x);
        return false;
    }
    var buf = rb.@out.slice(p);
    rb.@out = rb.@out.slice(0, p);
    decomposeToLastBoundary(Ꮡrb);
    ssState s = rb.ss.next(info); if (s == ssStarter) {
        Ꮡrb.doFlush();
        rb.ss.first(info);
    } else if (s == ssOverflow) {
        Ꮡrb.doFlush();
        rb.insertCGJ();
        rb.ss = 0;
    }
    Ꮡrb.insertUnsafe(inputBytes(buf), 0, info);
    return true;
}

internal static nint appendQuick(ж<reorderBuffer> Ꮡrb, nint i) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    if (rb.nsrc == i) {
        return i;
    }
    var (end, _) = rb.f.quickSpan(rb.src, i, rb.nsrc, true);
    rb.@out = rb.src.appendSlice(rb.@out, i, end);
    return end;
}

internal static slice<byte> Append⁔(/*this*/ Form f, slice<byte> @out, params ꓸꓸꓸbyte srcʗp) {
    var src = srcʗp.slice();

    return f.doAppend(@out, inputBytes(src), len(src));
}

internal static slice<byte> doAppend⁔(/*this*/ Form f, slice<byte> @out, input src, nint n) {
    if (n == 0) {
        return @out;
    }
    var ft = formTable[f];
    if (len(@out) == 0) {
        var (p, _) = ft.quickSpan(src, 0, n, true);
        @out = src.appendSlice(@out, 0, p);
        if (p == n) {
            return @out;
        }
        ref var rbΔ1 = ref heap<reorderBuffer>(new reorderBuffer(f: ft.Value, src: src, nsrc: n, @out: @out, flushF: appendFlush), out var ᏑrbΔ1);
        return doAppendInner(ᏑrbΔ1, p);
    }
    ref var rb = ref heap<reorderBuffer>(new reorderBuffer(f: ft.Value, src: src, nsrc: n), out var Ꮡrb);
    return doAppend(Ꮡrb, @out, 0);
}

internal static partial slice<byte> doAppend(ж<reorderBuffer> Ꮡrb, slice<byte> @out, nint p) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    rb.setFlusher(@out, appendFlush);
    var src = rb.src;
    nint n = rb.nsrc;
    var doMerge = len(@out) > 0;
    nint q = src.skipContinuationBytes(p); if (q > p) {
        rb.@out = src.appendSlice(rb.@out, p, q);
        p = q;
        doMerge = patchTail(Ꮡrb);
    }
    var fd = Ꮡrb.Ꮡf;
    if (doMerge) {
        var info = new Properties(flags: 0x80, size: 1);
        if (p < n) {
            info = fd.info(src, p);
            if (!info.BoundaryBefore() || info.nLeadingNonStarters() > 0) {
                if (p == 0) {
                    decomposeToLastBoundary(Ꮡrb);
                }
                p = decomposeSegment(Ꮡrb, p, true);
            }
        }
        if (info.isInvalid()) {
            Ꮡrb.doFlush();
            return src.appendSlice(rb.@out, p, n);
        }
        if (rb.nrune > 0) {
            return doAppendInner(Ꮡrb, p);
        }
    }
    p = appendQuick(Ꮡrb, p);
    return doAppendInner(Ꮡrb, p);
}

internal static slice<byte> doAppendInner(ж<reorderBuffer> Ꮡrb, nint p) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    for (nint n = rb.nsrc; p < n; ) {
        p = decomposeSegment(Ꮡrb, p, true);
        p = appendQuick(Ꮡrb, p);
    }
    return rb.@out;
}

internal static slice<byte> AppendString⁔(/*this*/ Form f, slice<byte> @out, @string src) {
    return f.doAppend(@out, inputString(src), len(src));
}

internal static nint QuickSpan⁔(/*this*/ Form f, slice<byte> b) {
    var evalᴛ1 = inputBytes(b);
    var (n, _) = formTable[f].quickSpan(evalᴛ1, 0, len(b), true);
    return n;
}

internal static (nint n, error err) Span⁔(/*this*/ Form f, slice<byte> b, bool atEOF) {
    nint n = default;
    error err = default;

    var evalᴛ1 = inputBytes(b);
    (n, var ok) = formTable[f].quickSpan(evalᴛ1, 0, len(b), atEOF);
    if (n < len(b)) {
        if (!ok) {
            err = transform.ErrEndOfSpan;
        } else {
            err = transform.ErrShortSrc;
        }
    }
    return (n, err);
}

internal static (nint n, error err) SpanString⁔(/*this*/ Form f, @string s, bool atEOF) {
    nint n = default;
    error err = default;

    var evalᴛ1 = inputString(s);
    (n, var ok) = formTable[f].quickSpan(evalᴛ1, 0, len(s), atEOF);
    if (n < len(s)) {
        if (!ok) {
            err = transform.ErrEndOfSpan;
        } else {
            err = transform.ErrShortSrc;
        }
    }
    return (n, err);
}

internal static (nint n, bool ok) quickSpan⁔(/*this*/ ref formInfo f, input src, nint i, nint end, bool atEOF) {
    nint n = default;

    uint8 lastCC = default;
    var ss = (streamSafe)0;
    nint lastSegStart = i;
    for (n = end; i < n; ) {
        nint j = src.skipASCII(i, n); if (i != j) {
            i = j;
            lastSegStart = i - 1;
            lastCC = 0;
            ss = 0;
            continue;
        }
        var info = f.info(src, i);
        if (info.isInvalid()) {
            if (atEOF) {
                return (n, true);
            }
            return (lastSegStart, true);
        }
        switch (ss.next(info)) {
        case var ᴛ when ᴛ == ssStarter: {
            lastSegStart = i;
            break;
        }
        case var ᴛ when ᴛ == ssOverflow: {
            return (lastSegStart, false);
        }
        case var ᴛ when ᴛ == ssSuccess: {
            if (lastCC > info.ccc) {
                return (lastSegStart, false);
            }
            break;
        }}

        if (f.composing) {
            if (!info.isYesC()) {
                break;
            }
        } else {
            if (!info.isYesD()) {
                break;
            }
        }
        lastCC = info.ccc;
        i += (nint)info.size;
    }
    if (i == n) {
        if (!atEOF) {
            n = lastSegStart;
        }
        return (n, true);
    }
    return (lastSegStart, false);
}

internal static nint QuickSpanString⁔(/*this*/ Form f, @string s) {
    var evalᴛ1 = inputString(s);
    var (n, _) = formTable[f].quickSpan(evalᴛ1, 0, len(s), true);
    return n;
}

internal static nint FirstBoundary⁔(/*this*/ Form f, slice<byte> b) {
    return f.firstBoundary(inputBytes(b), len(b));
}

internal static nint firstBoundary⁔(/*this*/ Form f, input src, nint nsrc) {
    nint i = src.skipContinuationBytes(0);
    if (i >= nsrc) {
        return -1;
    }
    var fd = formTable[f];
    var ss = (streamSafe)0;
    for (;;) {
        var info = fd.info(src, i);
        if (info.isInvalid()) {
            return -1;
        }
        ssState s = ss.next(info); if (s != ssSuccess) {
            return i;
        }
        i += (nint)info.size;
        if (i >= nsrc) {
            if (!info.BoundaryAfter() && !ss.isMax()) {
                return -1;
            }
            return nsrc;
        }
    }
}

internal static nint FirstBoundaryInString⁔(/*this*/ Form f, @string s) {
    return f.firstBoundary(inputString(s), len(s));
}

internal static nint NextBoundary⁔(/*this*/ Form f, slice<byte> b, bool atEOF) {
    return f.nextBoundary(inputBytes(b), len(b), atEOF);
}

internal static nint NextBoundaryInString⁔(/*this*/ Form f, @string s, bool atEOF) {
    return f.nextBoundary(inputString(s), len(s), atEOF);
}

internal static nint nextBoundary⁔(/*this*/ Form f, input src, nint nsrc, bool atEOF) {
    if (nsrc == 0) {
        if (atEOF) {
            return 0;
        }
        return -1;
    }
    var fd = formTable[f];
    var info = fd.info(src, 0);
    if (info.isInvalid()) {
        if (atEOF) {
            return 1;
        }
        return -1;
    }
    var ss = (streamSafe)0;
    ss.first(info);

    for (nint i = (nint)info.size; i < nsrc; i += (nint)info.size) {
        info = fd.info(src, i);
        if (info.isInvalid()) {
            if (atEOF) {
                return i;
            }
            return -1;
        }
        ssState s = ss.next(info); if (s != ssSuccess) {
            return i;
        }
    }
    if (!atEOF && !info.BoundaryAfter() && !ss.isMax()) {
        return -1;
    }
    return nsrc;
}

internal static nint LastBoundary⁔(/*this*/ Form f, slice<byte> b) {
    return lastBoundary(ref (formTable[f]).DerefOrNull(), b);
}

internal static nint lastBoundary(ref formInfo fd, slice<byte> b) {
    nint i = len(b);
    var (info, p) = lastRuneStart(ref fd, b);
    if (p == -1) {
        return -1;
    }
    if (info.isInvalid()) {
        if (p == 0) {
            return -1;
        }
        i = p;
        (info, p) = lastRuneStart(ref fd, b.slice(0, i));
        if (p == -1) {
            return i;
        }
    }
    if (p + (nint)info.size != i) {
        return i;
    }
    if (info.BoundaryAfter()) {
        return i;
    }
    var ss = (streamSafe)0;
    ssState v = ss.backwards(info);
    for (i = p; i >= 0 && v != ssStarter; i = p) {
        (info, p) = lastRuneStart(ref fd, b.slice(0, i));
        v = ss.backwards(info); if (v == ssOverflow) {
            break;
        }
        if (p + (nint)info.size != i) {
            if (p == -1) {
                return -1;
            }
            return i;
        }
    }
    return i;
}

internal static nint decomposeSegment(ж<reorderBuffer> Ꮡrb, nint sp, bool atEOF) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    var info = rb.f.info(rb.src, sp);
    if (info.isInvalid()) {
        return 0;
    }
    {
        ssState s = rb.ss.next(info); if (s == ssStarter) {
            if (rb.nrune > 0) {
                goto end;
            }
        } else if (s == ssOverflow) {
            rb.insertCGJ();
            goto end;
        }
    }
    {
        insertErr err = Ꮡrb.insertFlush(rb.src, sp, info); if (err != iSuccess) {
            return (nint)err;
        }
    }
    for (;;) {
        sp += (nint)info.size;
        if (sp >= rb.nsrc) {
            if (!atEOF && !info.BoundaryAfter()) {
                return (nint)iShortSrc;
            }
            break;
        }
        info = rb.f.info(rb.src, sp);
        if (info.isInvalid()) {
            if (!atEOF) {
                return (nint)iShortSrc;
            }
            break;
        }
        ssState s = rb.ss.next(info); if (s == ssStarter) {
            break;
        } else if (s == ssOverflow) {
            rb.insertCGJ();
            break;
        }
        insertErr err = Ꮡrb.insertFlush(rb.src, sp, info); if (err != iSuccess) {
            return (nint)err;
        }
    }
end:
    if (!Ꮡrb.doFlush()) {
        return (nint)iShortDst;
    }
    return sp;
}

internal static (Properties, nint) lastRuneStart(ref formInfo fd, slice<byte> buf) {
    nint p = len(buf) - 1;
    for (; p >= 0 && !utf8.RuneStart(buf[p]); p--) {
    }
    if (p < 0) {
        return (new Properties(), -1);
    }
    return (fd.info(inputBytes(buf), p), p);
}

internal static void decomposeToLastBoundary(ж<reorderBuffer> Ꮡrb) {
    ref var rb = ref Ꮡrb.DerefOrNull();

    var fd = Ꮡrb.Ꮡf;
    var (info, i) = lastRuneStart(ref (fd).DerefOrNull(), rb.@out);
    if ((nint)info.size != len(rb.@out) - i) {
        return;
    }
    if (info.BoundaryAfter()) {
        return;
    }
    array<Properties> add = new(31); /* maxNonStarters + 1 */
    nint padd = 0;
    var ss = (streamSafe)0;
    nint p = len(rb.@out);
    for (;;) {
        add[padd] = info;
        ssState v = ss.backwards(info);
        if (v == ssOverflow) {
            break;
        }
        padd++;
        p -= (nint)info.size;
        if (v == ssStarter || p < 0) {
            break;
        }
        (info, i) = lastRuneStart(ref (fd).DerefOrNull(), rb.@out.slice(0, p));
        if ((nint)info.size != p - i) {
            break;
        }
    }
    rb.ss = ss;
    array<byte> buf = new(128); /* maxBufferSize * utf8.UTFMax */
    var cp = buf.slice(0, copy(buf[..], rb.@out.slice(p)));
    rb.@out = rb.@out.slice(0, p);
    for (padd--; padd >= 0; padd--) {
        info = add[padd];
        Ꮡrb.insertUnsafe(inputBytes(cp), 0, info);
        cp = cp.slice(info.size);
    }
}

} // end norm_package
