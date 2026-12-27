// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using fmt = fmt_package;
using utf8 = go.unicode.utf8_package;
using go.unicode;

partial class norm_package {

public static UntypedInt MaxSegmentSize => /* maxByteBufferSize */ 128;

partial struct Iter {
    internal reorderBuffer rb;
    internal array<byte> buf = new(maxByteBufferSize);
    internal Properties info;
    internal iterFunc next;
    internal iterFunc asciiF;
    internal nint p;
    internal slice<byte> multiSeg;
}

internal delegate slice<byte> iterFunc(ж<Iter> _);

internal static partial void Init⁔(/*this*/ ref Iter i, Form f, slice<byte> src) {
    i.p = 0;
    if (len(src) == 0) {
        i.setDone();
        i.rb.nsrc = 0;
        return;
    }
    i.multiSeg = default;
    i.rb.init(f, src);
    i.next = i.rb.f.nextMain;
    i.asciiF = nextASCIIBytes;
    i.info = i.rb.f.info(i.rb.src, i.p);
    i.rb.ss.first(i.info);
}

internal static partial void InitString⁔(/*this*/ ref Iter i, Form f, @string src) {
    i.p = 0;
    if (len(src) == 0) {
        i.setDone();
        i.rb.nsrc = 0;
        return;
    }
    i.multiSeg = default;
    i.rb.initString(f, src);
    i.next = i.rb.f.nextMain;
    i.asciiF = nextASCIIString;
    i.info = i.rb.f.info(i.rb.src, i.p);
    i.rb.ss.first(i.info);
}

internal static (int64, error) Seek⁔(/*this*/ ref Iter i, int64 offset, nint whence) {
    int64 abs = default;
    switch (whence) {
    case 0: {
        abs = offset;
        break;
    }
    case 1: {
        abs = (int64)i.p + offset;
        break;
    }
    case 2: {
        abs = (int64)i.rb.nsrc + offset;
        break;
    }
    default: {
        return (0, fmt.Errorf("norm: invalid whence"u8));
    }}

    if (abs < 0) {
        return (0, fmt.Errorf("norm: negative position"u8));
    }
    if ((nint)abs >= i.rb.nsrc) {
        i.setDone();
        return ((int64)i.p, default);
    }
    i.p = (nint)abs;
    i.multiSeg = default;
    i.next = i.rb.f.nextMain;
    i.info = i.rb.f.info(i.rb.src, i.p);
    i.rb.ss.first(i.info);
    return (abs, default);
}

internal static slice<byte> returnSlice⁔(/*this*/ ref Iter i, nint a, nint b) {
    if (i.rb.src.bytes == nil) {
        return i.buf.slice(0, copy(i.buf[..], i.rb.src.str.slice(a, b)));
    }
    return i.rb.src.bytes.slice(a, b);
}

internal static nint Pos⁔(/*this*/ ref Iter i) {
    return i.p;
}

internal static void setDone⁔(/*this*/ ref Iter i) {
    i.next = nextDone;
    i.p = i.rb.nsrc;
}

internal static bool Done⁔(/*this*/ ref Iter i) {
    return i.p >= i.rb.nsrc;
}

internal static partial slice<byte> Next⁔(/*this*/ ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    return i.next(Ꮡi);
}

internal static partial slice<byte> nextASCIIBytes(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint p = i.p + 1;
    if (p >= i.rb.nsrc) {
        nint p0 = i.p;
        i.setDone();
        return i.rb.src.bytes.slice(p0, p);
    }
    if (i.rb.src.bytes[p] < utf8.RuneSelf) {
        nint p0 = i.p;
        i.p = p;
        return i.rb.src.bytes.slice(p0, p);
    }
    i.info = i.rb.f.info(i.rb.src, i.p);
    i.next = i.rb.f.nextMain;
    return i.next(Ꮡi);
}

internal static partial slice<byte> nextASCIIString(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint p = i.p + 1;
    if (p >= i.rb.nsrc) {
        i.buf[0] = i.rb.src.str[i.p];
        i.setDone();
        return i.buf[..1];
    }
    if (i.rb.src.str[p] < utf8.RuneSelf) {
        i.buf[0] = i.rb.src.str[i.p];
        i.p = p;
        return i.buf[..1];
    }
    i.info = i.rb.f.info(i.rb.src, i.p);
    i.next = i.rb.f.nextMain;
    return i.next(Ꮡi);
}

internal static partial slice<byte> nextHangul(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint p = i.p;
    nint next = p + (nint)hangulUTF8Size;
    if (next >= i.rb.nsrc) {
        i.setDone();
    } else if (i.rb.src.hangul(next) == 0) {
        i.rb.ss.next(i.info);
        i.info = i.rb.f.info(i.rb.src, i.p);
        i.next = i.rb.f.nextMain;
        return i.next(Ꮡi);
    }
    i.p = next;
    var evalᴛ1 = i.buf[..];
    var evalᴛ2 = i.rb.src.hangul(p);
    var evalᴛ3 = decomposeHangul(evalᴛ1, evalᴛ2);
    return i.buf.slice(0, evalᴛ3);
}

internal static slice<byte> nextDone(ж<Iter> i) {
    return default;
}

internal static slice<byte> nextMulti(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint j = 0;
    var d = i.multiSeg;
    for (j = 1; j < len(d) && !utf8.RuneStart(d[j]); j++) {
    }
    while (j < len(d)) {
        var info = i.rb.f.info(new input(bytes: d), j);
        if (info.BoundaryBefore()) {
            i.multiSeg = d.slice(j);
            return d.slice(0, j);
        }
        j += (nint)info.size;
    }
    i.next = i.rb.f.nextMain;
    return i.next(Ꮡi);
}

internal static slice<byte> nextMultiNorm(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint j = 0;
    var d = i.multiSeg;
    while (j < len(d)) {
        var info = i.rb.f.info(new input(bytes: d), j);
        if (info.BoundaryBefore()) {
            i.rb.compose();
            var evalᴛ1 = i.buf[..];
            var evalᴛ2 = i.rb.flushCopy(evalᴛ1);
            var seg = i.buf.slice(0, evalᴛ2);
            Ꮡi.Ꮡrb.insertUnsafe(new input(bytes: d), j, info);
            i.multiSeg = d.slice(j + (nint)info.size);
            return seg;
        }
        Ꮡi.Ꮡrb.insertUnsafe(new input(bytes: d), j, info);
        j += (nint)info.size;
    }
    i.multiSeg = default;
    i.next = nextComposed;
    return doNormComposed(Ꮡi);
}

internal static slice<byte> /*next*/ nextDecomposed(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint outp = 0;
    nint inCopyStart = i.p;
    nint outCopyStart = 0;
    for (;;) {
        nint sz = (nint)i.info.size; if (sz <= 1) {
            i.rb.ss = 0;
            nint p = i.p;
            i.p++;
            if (i.p >= i.rb.nsrc) {
                i.setDone();
                return i.returnSlice(p, i.p);
            } else if (i.rb.src._byte(i.p) < utf8.RuneSelf) {
                i.next = i.asciiF;
                return i.returnSlice(p, i.p);
            }
            outp++;
        } else if (i.info.Decomposition() is var d && d != nil) {
            nint p = outp + len(d);
            if (outp > 0) {
                i.rb.src.copySlice(i.buf.slice(outCopyStart), inCopyStart, i.p);
                if (p > /* len(i.buf) */ 128) {
                    return i.buf.slice(0, outp);
                }
            } else if (i.info.multiSegment()) {
                if (i.multiSeg == nil) {
                    i.multiSeg = d;
                    i.next = nextMulti;
                    return nextMulti(Ꮡi);
                }
                d = i.multiSeg;
                i.multiSeg = default;
                p = len(d);
            }
            var prevCCΔ1 = i.info.tccc;
            i.p += sz; if (i.p >= i.rb.nsrc) {
                i.setDone();
                i.info = new Properties();
            } else {
                i.info = i.rb.f.info(i.rb.src, i.p);
            }
            var exprᴛ1 = i.rb.ss.next(i.info);
            var matchᴛ1 = false;
            if (exprᴛ1 == ssOverflow) {
                i.next = nextCGJDecompose;
                fallthrough = true;
            }
            if (fallthrough || !matchᴛ1 && exprᴛ1 == ssStarter) { matchᴛ1 = true;
                if (outp > 0) {
                    copy(i.buf.slice(outp), d);
                    return i.buf.slice(0, p);
                }
                return d;
            }

            copy(i.buf.slice(outp), d);
            outp = p;
            (inCopyStart, outCopyStart) = (i.p, outp);
            if (i.info.ccc < prevCCΔ1) {
                goto doNorm;
            }
            continue;
        } else if (i.rb.src.hangul(i.p) is var r && r != 0) {
            outp = decomposeHangul(i.buf[..], r);
            i.p += hangulUTF8Size;
            (inCopyStart, outCopyStart) = (i.p, outp);
            if (i.p >= i.rb.nsrc) {
                i.setDone();
                break;
            } else if (i.rb.src.hangul(i.p) != 0) {
                i.next = nextHangul;
                return i.buf.slice(0, outp);
            }
        } else {
            nint p = outp + sz;
            if (p > /* len(i.buf) */ 128) {
                break;
            }
            outp = p;
            i.p += sz;
        }
        if (i.p >= i.rb.nsrc) {
            i.setDone();
            break;
        }
        var prevCC = i.info.tccc;
        i.info = i.rb.f.info(i.rb.src, i.p);
        ssState v = i.rb.ss.next(i.info); if (v == ssStarter) {
            break;
        } else if (v == ssOverflow) {
            i.next = nextCGJDecompose;
            break;
        }
        if (i.info.ccc < prevCC) {
            goto doNorm;
        }
    }
    if (outCopyStart == 0) {
        return i.returnSlice(inCopyStart, i.p);
    } else if (inCopyStart < i.p) {
        i.rb.src.copySlice(i.buf.slice(outCopyStart), inCopyStart, i.p);
    }
    return i.buf.slice(0, outp);
doNorm:
    i.rb.src.copySlice(i.buf.slice(outCopyStart), inCopyStart, i.p);
    Ꮡi.Ꮡrb.insertDecomposed(i.buf.slice(0, outp));
    return doNormDecomposed(Ꮡi);
}

internal static slice<byte> doNormDecomposed(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    for (;;) {
        Ꮡi.Ꮡrb.insertUnsafe(i.rb.src, i.p, i.info);
        i.p += (nint)i.info.size; if (i.p >= i.rb.nsrc) {
            i.setDone();
            break;
        }
        i.info = i.rb.f.info(i.rb.src, i.p);
        if (i.info.ccc == 0) {
            break;
        }
        ssState s = i.rb.ss.next(i.info); if (s == ssOverflow) {
            i.next = nextCGJDecompose;
            break;
        }
    }
    var evalᴛ1 = i.buf[..];
    var evalᴛ2 = i.rb.flushCopy(evalᴛ1);
    return i.buf.slice(0, evalᴛ2);
}

internal static slice<byte> nextCGJDecompose(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    i.rb.ss = 0;
    i.rb.insertCGJ();
    i.next = nextDecomposed;
    i.rb.ss.first(i.info);
    var buf = doNormDecomposed(Ꮡi);
    return buf;
}

internal static slice<byte> nextComposed(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    nint outp = 0;
    nint startp = i.p;
    uint8 prevCC = default;
    for (;;) {
        if (!i.info.isYesC()) {
            goto doNorm;
        }
        prevCC = i.info.tccc;
        nint p = outp + (nint)i.info.size;
        if (p > /* len(i.buf) */ 128) {
            break;
        }
        outp = p;
        i.p += (nint)i.info.size;
        if (i.p >= i.rb.nsrc) {
            i.setDone();
            break;
        } else if (i.rb.src._byte(i.p) < utf8.RuneSelf) {
            i.rb.ss = 0;
            i.next = i.asciiF;
            break;
        }
        i.info = i.rb.f.info(i.rb.src, i.p);
        ssState v = i.rb.ss.next(i.info); if (v == ssStarter) {
            break;
        } else if (v == ssOverflow) {
            i.next = nextCGJCompose;
            break;
        }
        if (i.info.ccc < prevCC) {
            goto doNorm;
        }
    }
    return i.returnSlice(startp, i.p);
doNorm:
    i.p = startp;
    i.info = i.rb.f.info(i.rb.src, i.p);
    i.rb.ss.first(i.info);
    if (i.info.multiSegment()) {
        var d = i.info.Decomposition();
        var info = i.rb.f.info(new input(bytes: d), 0);
        Ꮡi.Ꮡrb.insertUnsafe(new input(bytes: d), 0, info);
        i.multiSeg = d.slice((nint)info.size);
        i.next = nextMultiNorm;
        return nextMultiNorm(Ꮡi);
    }
    i.rb.ss.first(i.info);
    Ꮡi.Ꮡrb.insertUnsafe(i.rb.src, i.p, i.info);
    return doNormComposed(Ꮡi);
}

internal static slice<byte> doNormComposed(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    for (;;) {
        i.p += (nint)i.info.size; if (i.p >= i.rb.nsrc) {
            i.setDone();
            break;
        }
        i.info = i.rb.f.info(i.rb.src, i.p);
        ssState s = i.rb.ss.next(i.info); if (s == ssStarter) {
            break;
        } else if (s == ssOverflow) {
            i.next = nextCGJCompose;
            break;
        }
        Ꮡi.Ꮡrb.insertUnsafe(i.rb.src, i.p, i.info);
    }
    i.rb.compose();
    var evalᴛ1 = i.buf[..];
    var evalᴛ2 = i.rb.flushCopy(evalᴛ1);
    var seg = i.buf.slice(0, evalᴛ2);
    return seg;
}

internal static slice<byte> nextCGJCompose(ж<Iter> Ꮡi) {
    ref var i = ref Ꮡi.DerefOrNull();

    i.rb.ss = 0;
    i.rb.insertCGJ();
    i.next = nextComposed;
    i.rb.ss.first(i.info);
    Ꮡi.Ꮡrb.insertUnsafe(i.rb.src, i.p, i.info);
    return doNormComposed(Ꮡi);
}

} // end norm_package
