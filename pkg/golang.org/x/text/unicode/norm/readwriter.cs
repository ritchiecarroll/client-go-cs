// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.text.unicode;

using io = io_package;

partial class norm_package {

partial struct normWriter {
    internal reorderBuffer rb;
    internal io.Writer w;
    internal slice<byte> buf;
}

internal static (nint n, error err) Write⁔(/*this*/ ж<normWriter> Ꮡw, slice<byte> data) {
    nint n = default;
    error err = default;
    ref var w = ref Ꮡw.DerefOrNull();

    const nint chunk = 4000;

    while (len(data) > 0) {
        nint m = len(data);
        if (m > chunk) {
            m = chunk;
        }
        w.rb.src = inputBytes(data.slice(0, m));
        w.rb.nsrc = m;
        w.buf = doAppend(Ꮡw.Ꮡrb, w.buf, 0);
        data = data.slice(m);
        n += m;

        nint i = lastBoundary(ref builtin.nonnil(ref w).rb.f, w.buf);
        if (i == -1) {
            i = 0;
        }
        if (i > 0) {
            (_, err) = w.w.Write(w.buf.slice(0, i)); if (err != nil) {
                break;
            }
            nint bn = copy(w.buf, w.buf.slice(i));
            w.buf = w.buf.slice(0, bn);
        }
    }
    return (n, err);
}

internal static partial error Close⁔(/*this*/ ref normWriter w) {
    if (len(w.buf) > 0) {
        var (_, err) = w.w.Write(w.buf);
        if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static io.WriteCloser Writer⁔(/*this*/ Form f, io.Writer w) {
    var wr = Ꮡ(new normWriter(rb: new reorderBuffer(), w: w));
    wr.Ꮡrb.init(f, default);
    return new normWriterжWriteCloser(wr);
}

partial struct normReader {
    internal reorderBuffer rb;
    internal io.Reader r;
    internal slice<byte> inbuf;
    internal slice<byte> outbuf;
    internal nint bufStart;
    internal nint lastBoundary;
    internal error err;
}

internal static (nint, error) Read⁔(/*this*/ ж<normReader> Ꮡr, slice<byte> p) {
    ref var r = ref Ꮡr.DerefOrNull();

    for (;;) {
        if (r.lastBoundary - r.bufStart > 0) {
            nint nΔ1 = copy(p, r.outbuf.slice(r.bufStart, r.lastBoundary));
            r.bufStart += nΔ1;
            if (r.lastBoundary - r.bufStart > 0) {
                return (nΔ1, default);
            }
            return (nΔ1, r.err);
        }
        if (r.err != nil) {
            return (0, r.err);
        }
        nint outn = copy(r.outbuf, r.outbuf.slice(r.lastBoundary));
        r.outbuf = r.outbuf.slice(0, outn);
        r.bufStart = 0;

        var (n, err) = r.r.Read(r.inbuf);
        r.rb.src = inputBytes(r.inbuf.slice(0, n));
        (r.rb.nsrc, r.err) = (n, err);
        if (n > 0) {
            r.outbuf = doAppend(Ꮡr.Ꮡrb, r.outbuf, 0);
        }
        if (AreEqual(err, io.EOF)) {
            r.lastBoundary = len(r.outbuf);
        } else {
            r.lastBoundary = lastBoundary(ref builtin.nonnil(ref r).rb.f, r.outbuf);
            if (r.lastBoundary == -1) {
                r.lastBoundary = 0;
            }
        }
    }
}

internal static io.Reader Reader⁔(/*this*/ Form f, io.Reader r) {
    const nint chunk = 4000;
    var buf = new slice<byte>(chunk);
    var rr = Ꮡ(new normReader(rb: new reorderBuffer(), r: r, inbuf: buf));
    rr.Ꮡrb.init(f, buf);
    return new normReaderжReader(rr);
}

} // end norm_package
