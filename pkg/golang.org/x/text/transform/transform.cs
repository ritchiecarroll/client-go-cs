// Copyright 2013 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text;

using bytes = bytes_package;
using errors = errors_package;
using io = io_package;
using utf8 = unicode.utf8_package;
using unicode;
using ꓸꓸꓸTransformer = variadic<transform_package.Transformer>;

partial class transform_package {

public static error ErrShortDst = errors.New("transform: short destination buffer");
public static error ErrShortSrc = errors.New("transform: short source buffer");
public static error ErrEndOfSpan = errors.New("transform: input and output are not identical");
internal static error errInconsistentByteCount = errors.New("transform: inconsistent byte count returned");
internal static error errShortInternal = errors.New("transform: short internal buffer");

partial interface Transformer {
    (nint nDst, nint nSrc, error err) Transform(slice<byte> dst, slice<byte> src, bool atEOF);
    void Reset();
}

partial interface SpanningTransformer :
    Transformer
{
    (nint n, error err) Span(slice<byte> src, bool atEOF);
}

partial struct NopResetter {
}

internal static void Reset⁔(/*this*/ NopResetter _) { }

partial struct Reader {
    internal io.Reader r;
    internal Transformer t;
    internal error err;
    internal slice<byte> dst;
    internal nint dst0, dst1;
    internal slice<byte> src;
    internal nint src0, src1;
    internal bool transformComplete;
}

internal static UntypedInt defaultBufSize => 4096;

public static partial ж<Reader> NewReader(io.Reader r, Transformer t) {
    t.Reset();
    return Ꮡ(new Reader(
        r: r,
        t: t,
        dst: new slice<byte>(defaultBufSize),
        src: new slice<byte>(defaultBufSize)
    ));
}

internal static (nint, error) Read⁔(/*this*/ ref Reader r, slice<byte> p) {
    nint n = 0;
    var err = ((error)default);
    for (;;) {
        if (r.dst0 != r.dst1) {
            n = copy(p, r.dst.slice(r.dst0, r.dst1));
            r.dst0 += n;
            if (r.dst0 == r.dst1 && r.transformComplete) {
                return (n, r.err);
            }
            return (n, default);
        } else if (r.transformComplete) {
            return (0, r.err);
        }

        if (r.src0 != r.src1 || r.err != nil) {
            r.dst0 = 0;
            (r.dst1, n, err) = r.t.Transform(r.dst, r.src.slice(r.src0, r.src1), AreEqual(r.err, io.EOF));
            r.src0 += n;

            switch (ᐧ) {
            case {} when err == nil: {
                if (r.src0 != r.src1) {
                    r.err = errInconsistentByteCount;
                }
                r.transformComplete = r.err != nil;
                continue;
                break;
            }
            case {} when AreEqual(err, ErrShortDst) && (r.dst1 != 0 || n != 0): {
                continue;
                break;
            }
            case {} when AreEqual(err, ErrShortSrc) && r.src1 - r.src0 != len(r.src) && r.err == nil: {
                break;
            }
            default: {
                r.transformComplete = true;
                if (r.err == nil || AreEqual(r.err, io.EOF)) {
                    r.err = err;
                }
                continue;
                break;
            }}

        }

        if (r.src0 != 0) {
            (r.src0, r.src1) = (0, copy(r.src, r.src.slice(r.src0, r.src1)));
        }
        (n, r.err) = r.r.Read(r.src.slice(r.src1));
        r.src1 += n;
    }
}

partial struct Writer {
    internal io.Writer w;
    internal Transformer t;
    internal slice<byte> dst;
    internal slice<byte> src;
    internal nint n;
}

public static partial ж<Writer> NewWriter(io.Writer w, Transformer t) {
    t.Reset();
    return Ꮡ(new Writer(
        w: w,
        t: t,
        dst: new slice<byte>(defaultBufSize),
        src: new slice<byte>(defaultBufSize)
    ));
}

internal static (nint n, error err) Write⁔(/*this*/ ref Writer w, slice<byte> data) {
    nint n = default;

    var src = data;
    if (w.n > 0) {
        n = copy(w.src.slice(w.n), data);
        w.n += n;
        src = w.src.slice(0, w.n);
    }
    for (;;) {
        var (nDst, nSrc, errΔ1) = w.t.Transform(w.dst, src, false);
        var (_, werr) = w.w.Write(w.dst.slice(0, nDst)); if (werr != nil) {
            return (n, werr);
        }
        src = src.slice(nSrc);
        if (w.n == 0) {
            n += nSrc;
        } else if (len(src) <= n) {
            w.n = 0;
            n -= len(src);
            src = data.slice(n);
            if (n < len(data) && (errΔ1 == nil || AreEqual(errΔ1, ErrShortSrc))) {
                continue;
            }
        }
        switch (errΔ1) {
        case var ᴛ when AreEqual(ᴛ, ErrShortDst): {
            if (nDst > 0 || nSrc > 0) {
                continue;
            }
            break;
        }
        case var ᴛ when AreEqual(ᴛ, ErrShortSrc): {
            if (len(src) < len(w.src)) {
                nint m = copy(w.src, src);
                if (w.n == 0) {
                    n += m;
                }
                w.n = m;
                errΔ1 = default;
            } else if (nDst > 0 || nSrc > 0) {
                continue;
            }
            break;
        }
        case var ᴛ when AreEqual(ᴛ, default): {
            if (w.n > 0) {
                errΔ1 = errInconsistentByteCount;
            }
            break;
        }}

        return (n, errΔ1);
    }
}

internal static error Close⁔(/*this*/ ref Writer w) {
    var src = w.src.slice(0, w.n);
    for (;;) {
        var (nDst, nSrc, err) = w.t.Transform(w.dst, src, true);
        var (_, werr) = w.w.Write(w.dst.slice(0, nDst)); if (werr != nil) {
            return werr;
        }
        if (!AreEqual(err, ErrShortDst)) {
            return err;
        }
        src = src.slice(nSrc);
    }
}

partial struct nop {
    /*embed*/ public NopResetter NopResetter;
}

internal static (nint nDst, nint nSrc, error err) Transform⁔(/*this*/ nop _, slice<byte> dst, slice<byte> src, bool atEOF) {
    error err = default;

    nint n = copy(dst, src);
    if (n < len(src)) {
        err = ErrShortDst;
    }
    return (n, n, err);
}

internal static (nint n, error err) Span⁔(/*this*/ nop _, slice<byte> src, bool atEOF) {
    return (len(src), default);
}

partial struct discard {
    /*embed*/ public NopResetter NopResetter;
}

internal static (nint nDst, nint nSrc, error err) Transform⁔(/*this*/ discard _, slice<byte> dst, slice<byte> src, bool atEOF) {
    return (0, len(src), default);
}

public static Transformer Discard = new discard();
public static SpanningTransformer Nop = new nop();

partial struct chain {
    internal slice<link> link;
    internal error err;
    internal nint errStart;
}

internal static void fatalError⁔(/*this*/ ref chain c, nint errIndex, error err) {
    nint i = errIndex + 1; if (i > c.errStart) {
        c.errStart = i;
        c.err = err;
    }
}

partial struct link {
    internal Transformer t;
    internal slice<byte> b;
    internal nint p;
    internal nint n;
}

internal static slice<byte> src⁔(/*this*/ ref link l) {
    return l.b.slice(l.p, l.n);
}

internal static slice<byte> dst⁔(/*this*/ ref link l) {
    return l.b.slice(l.n);
}

public static Transformer Chain(params ꓸꓸꓸTransformer tʗp) {
    var t = tʗp.sslice();

    if (len(t) == 0) {
        return new nop();
    }
    var c = Ꮡ(new chain(link: new slice<link>(len(t) + 1)));
    foreach (var (i, tt) in range(t)) {
        c.link[i].t = tt;
    }
    var b = GoReflect.WithElemDims(new slice<array<byte>>(len(t) - 1, () => new(4096)), 4096);
    foreach (var i in range(len(b))) {
        c.link[i + 1].b = b[i][..];
    }
    return new chainжTransformer(c);
}

internal static void Reset⁔(/*this*/ ref chain c) {
    foreach (var (i, l) in range(c.link)) {
        if (l.t != nil) {
            l.t.Reset();
        }
        (c.link[i].p, c.link[i].n) = (0, 0);
    }
}

internal static (nint nDst, nint nSrc, error err) Transform⁔(/*this*/ ref chain c, slice<byte> dst, slice<byte> src, bool atEOF) {
    error err = default;

    var srcL = Ꮡ(c.link, 0);
    var dstL = Ꮡ(c.link, len(c.link) - 1);
    (srcL.b, srcL.p, srcL.n) = (src, 0, len(src));
    (dstL.b, dstL.n) = (dst, 0);
    bool lastFull = default, needProgress = default;

    for ((nint low, nint i, nint high) = (c.errStart, c.errStart, len(c.link) - 2); low <= i && i <= high; ) {
        var (@in, @out) = (Ꮡ(c.link, i), Ꮡ(c.link, i + 1));
        var evalᴛ1 = @out.dst();
        var evalᴛ2 = @in.src();
        var (nDstΔ1, nSrcΔ1, err0) = @in.t.Transform(evalᴛ1, evalᴛ2, atEOF && low == i);
        @out.n += nDstΔ1;
        @in.p += nSrcΔ1;
        if (i > 0 && @in.p == @in.n) {
            (@in.p, @in.n) = (0, 0);
        }
        (needProgress, lastFull) = (lastFull, false);
        var matchᴛ1 = false;
        if (AreEqual(err0, ErrShortDst)) { matchᴛ1 = true;
            if (i == high) {
                return (dstL.n, srcL.p, ErrShortDst);
            }
            if (@out.n != 0) {
                i++;
                lastFull = true;
                continue;
            }
            c.fatalError(i, errShortInternal);
        }
        else if (AreEqual(err0, ErrShortSrc)) { matchᴛ1 = true;
            do {
                if (i == 0) {
                    err = ErrShortSrc;
                    break;
                }
                if (needProgress && nSrcΔ1 == 0 || @in.n - @in.p == len(@in.b)) {
                    c.fatalError(i, errShortInternal);
                    break;
                }
                var evalᴛ3 = @in.src();
                (@in.p, @in.n) = (0, copy(@in.b, evalᴛ3));
                fallthrough = true;
            } while (false);
        }
        if (fallthrough || !matchᴛ1 && AreEqual(err0, default)) {
            if (i > low) {
                i--;
                continue;
            }
        }
        else if (!matchᴛ1) { /* default: */
            c.fatalError(i, err0);
        }

        i++;
        low = i;
    }

    if (c.errStart > 0) {
        for (nint i = 1; i < c.errStart; i++) {
            (c.link[i].p, c.link[i].n) = (0, 0);
        }
        (err, c.errStart, c.err) = (c.err, 0, default);
    }
    return (dstL.n, srcL.p, err);
}

public static Transformer RemoveFunc(Func<rune, bool> f) {
    return new removeFᴠTransformer((f is {} fnᴛ1 ? new removeF(fnᴛ1) : null));
}

internal delegate bool removeF(rune r);

internal static void Reset⁔(/*this*/ removeF _) { }

internal static (nint nDst, nint nSrc, error err) Transform⁔(/*this*/ removeF t, slice<byte> dst, slice<byte> src, bool atEOF) {
    nint nDst = default;
    nint nSrc = default;
    error err = default;

    for ((var r, nint sz) = ((rune)0, 0); len(src) > 0; src = src.slice(sz)) {
        r = (rune)src[0]; if (r < utf8.RuneSelf) {
            sz = 1;
        } else {
            (r, sz) = utf8.DecodeRune(src);

            if (sz == 1) {
                if (!atEOF && !utf8.FullRune(src)) {
                    err = ErrShortSrc;
                    break;
                }
                if (!t(r)) {
                    if (nDst + 3 > len(dst)) {
                        err = ErrShortDst;
                        break;
                    }
                    nDst += copy(dst.slice(nDst), "\uFFFD"u8);
                }
                nSrc++;
                continue;
            }
        }

        if (!t(r)) {
            if (nDst + sz > len(dst)) {
                err = ErrShortDst;
                break;
            }
            nDst += copy(dst.slice(nDst), src.slice(0, sz));
        }
        nSrc += sz;
    }
    return (nDst, nSrc, err);
}

internal static slice<byte> grow(slice<byte> b, nint n) {
    nint m = len(b);
    if (m <= 32) {
        m = 64;
    } else if (m <= 256) {
        m *= 2;
    } else {
        m += (m >> 1);
    }
    var buf = new slice<byte>(m);
    copy(buf, b.slice(0, n));
    return buf;
}

internal static UntypedInt initialBufSize => 128;

public static (@string result, nint n, error err) String(Transformer t, @string s) {
    error err = default;

    t.Reset();
    if (s == ""u8) {
        var (_, _, errΔ1) = t.Transform(default, default, true); if (errΔ1 == nil) {
            return ("", 0, default);
        }
    }

    var buf = new byte[]{}.array(256);
    var dst = buf.slice(0, initialBufSize, initialBufSize);
    var src = buf[(int)(initialBufSize)..(int)(2 * initialBufSize)];

    nint nDst = 0;
    nint nSrc = 0;
    nint pDst = 0;
    nint pSrc = 0;

    nint pPrefix = 0;
    for (;;) {
        nint nΔ1 = copy(src, s.slice(pSrc));
        (nDst, nSrc, err) = t.Transform(dst, src.slice(0, nΔ1), pSrc + nΔ1 == len(s));
        pDst += nDst;
        pSrc += nSrc;

        if (!bytes.Equal(dst.slice(0, nDst), src.slice(0, nSrc))) {
            break;
        }
        pPrefix = pSrc;
        if (AreEqual(err, ErrShortDst)) {
            break;
        } else if (AreEqual(err, ErrShortSrc)) {
            if (nSrc == 0) {
                break;
            }
        } else if (err != nil || pPrefix == len(s)) {
            return ((@string)(s.slice(0, pPrefix)), pPrefix, err);
        }
    }

    if (pPrefix != 0) {
        var newDst = dst;
        if (pDst > len(newDst)) {
            newDst = new slice<byte>(len(s) + nDst - nSrc);
        }
        copy(newDst.slice(pPrefix, pDst), dst.slice(0, nDst));
        copy(newDst.slice(0, pPrefix), s.slice(0, pPrefix));
        dst = newDst;
    }

    if ((err == nil && pSrc == len(s)) || (err != nil && !AreEqual(err, ErrShortDst) && !AreEqual(err, ErrShortSrc))) {
        return ((@string)(dst.slice(0, pDst)), pSrc, err);
    }

    for (;;) {
        nint nΔ2 = copy(src, s.slice(pSrc));
        var atEOF = pSrc + nΔ2 == len(s);
        var (nDstΔ1, nSrcΔ1, errΔ2) = t.Transform(dst.slice(pDst), src.slice(0, nΔ2), atEOF);
        pDst += nDstΔ1;
        pSrc += nSrcΔ1;

        if (AreEqual(errΔ2, ErrShortDst)) {
            if (nDstΔ1 == 0) {
                dst = grow(dst, pDst);
            }
        } else if (AreEqual(errΔ2, ErrShortSrc)) {
            if (atEOF) {
                return ((@string)(dst.slice(0, pDst)), pSrc, errΔ2);
            }
            if (nSrcΔ1 == 0) {
                src = grow(src, 0);
            }
        } else if (errΔ2 != nil || pSrc == len(s)) {
            return ((@string)(dst.slice(0, pDst)), pSrc, errΔ2);
        }
    }
}

public static (slice<byte> result, nint n, error err) Bytes(Transformer t, slice<byte> b) {
    return doAppend(t, 0, new slice<byte>(len(b)), b);
}

public static (slice<byte> result, nint n, error err) Append(Transformer t, slice<byte> dst, slice<byte> src) {
    if (len(dst) == cap(dst)) {
        nint nΔ1 = len(src) + len(dst);
        var b = new slice<byte>(nΔ1);
        dst = b.slice(0, copy(b, dst));
    }
    return doAppend(t, len(dst), dst.slice(0, cap(dst)), src);
}

internal static (slice<byte> result, nint n, error err) doAppend(Transformer t, nint pDst, slice<byte> dst, slice<byte> src) {
    t.Reset();
    nint pSrc = 0;
    for (;;) {
        var (nDst, nSrc, errΔ1) = t.Transform(dst.slice(pDst), src.slice(pSrc), true);
        pDst += nDst;
        pSrc += nSrc;
        if (!AreEqual(errΔ1, ErrShortDst)) {
            return (dst.slice(0, pDst), pSrc, errΔ1);
        }

        if (nDst == 0) {
            dst = grow(dst, pDst);
        }
    }
}

} // end transform_package
