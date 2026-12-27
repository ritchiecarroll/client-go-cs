// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bytes = bytes_package;
using fmt = fmt_package;
using log = log_package;
using Δhttp = go.net.http_package;
using url = go.net.url_package;
using httpguts = go.golang.org.x.net.http.httpguts_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using httpcommon = go.golang.org.x.net.@internal.httpcommon_package;
using go.golang.org.x.net.@internal;
using go.golang.org.x.net.http;
using go.golang.org.x.net.http2;
using go.net;

partial class http2_package {

partial interface writeFramer {
    error writeFrame(writeContext _);
    bool staysWithinBuffer(nint size);
}

partial interface writeContext {
    ж<Framer> Framer();
    error Flush();
    error CloseConn();
    (ж<hpack.Encoder>, ж<bytes.Buffer>) HeaderEncoder();
}

internal static bool writeEndsStream(writeFramer w) {
    switch (w.type()) {
    case ж<writeData> v: {
        return v.endStream;
    }
    case ж<writeResHeaders> v: {
        return v.endStream;
    }
    case null: {
        throw panic("writeEndsStream called on nil writeFramer");
        break;
    }}
    return false;
}

partial struct flushFrameWriter {
}

internal static partial error writeFrame⁔(/*this*/ flushFrameWriter _, writeContext ctx) {
    return ctx.Flush();
}

internal static bool staysWithinBuffer⁔(/*this*/ flushFrameWriter _, nint max) { return false; }

partial struct writeSettings /*[]Setting*/;

internal static bool staysWithinBuffer⁔(/*this*/ writeSettings s, nint max) {
    const nint settingSize = 6;
    return (nint)frameHeaderLen + settingSize * len(s) <= max;
}

internal static partial error writeFrame⁔(/*this*/ writeSettings s, writeContext ctx) {
    return ctx.Framer().WriteSettings(((slice<Setting>)s).ꓸꓸꓸ);
}

partial struct writeGoAway {
    internal uint32 maxStreamID;
    internal ErrCode code;
}

internal static partial error writeFrame⁔(/*this*/ ref writeGoAway p, writeContext ctx) {
    var err = ctx.Framer().WriteGoAway(p.maxStreamID, p.code, default);
    ctx.Flush();
    return err;
}

internal static bool staysWithinBuffer⁔(/*this*/ ref writeGoAway _, nint max) { return false; }

partial struct writeData {
    internal uint32 streamID;
    internal slice<byte> p;
    internal bool endStream;
}

internal static @string String⁔(/*this*/ ref writeData w) {
    return fmt.Sprintf("writeData(stream=%d, p=%d, endStream=%v)"u8, w.streamID, len(w.p), w.endStream);
}

internal static partial error writeFrame⁔(/*this*/ ref writeData w, writeContext ctx) {
    return ctx.Framer().WriteData(w.streamID, w.endStream, w.p);
}

internal static bool staysWithinBuffer⁔(/*this*/ ref writeData w, nint max) {
    return (nint)frameHeaderLen + len(w.p) <= max;
}

partial struct handlerPanicRST {
    public uint32 StreamID;
}

internal static partial error writeFrame⁔(/*this*/ handlerPanicRST hp, writeContext ctx) {
    return ctx.Framer().WriteRSTStream(hp.StreamID, ErrCodeInternal);
}

internal static bool staysWithinBuffer⁔(/*this*/ handlerPanicRST hp, nint max) { return (nint)(frameHeaderLen + 4) <= max; }

internal static partial error writeFrame⁔(/*this*/ StreamError se, writeContext ctx) {
    return ctx.Framer().WriteRSTStream(se.StreamID, se.Code);
}

internal static bool staysWithinBuffer⁔(/*this*/ StreamError se, nint max) { return (nint)(frameHeaderLen + 4) <= max; }

partial struct writePing {
    internal array<byte> data = new(8);
}

internal static partial error writeFrame⁔(/*this*/ writePing w, writeContext ctx) {
    w = w.ΔClone();

    return ctx.Framer().WritePing(false, w.data);
}

internal static bool staysWithinBuffer⁔(/*this*/ writePing w, nint max) {
    w = w.ΔClone();

    return (nint)((nint)frameHeaderLen + len(w.data)) <= max;
}

partial struct writePingAck {
    internal ж<PingFrame> pf;
}

internal static partial error writeFrame⁔(/*this*/ writePingAck w, writeContext ctx) {
    return ctx.Framer().WritePing(true, w.pf.Data);
}

internal static bool staysWithinBuffer⁔(/*this*/ writePingAck w, nint max) { return (nint)((nint)frameHeaderLen + /* len(w.pf.Data) */ 8) <= max; }

partial struct writeSettingsAck {
}

internal static partial error writeFrame⁔(/*this*/ writeSettingsAck _, writeContext ctx) {
    return ctx.Framer().WriteSettingsAck();
}

internal static bool staysWithinBuffer⁔(/*this*/ writeSettingsAck _, nint max) { return frameHeaderLen <= max; }

internal static error splitHeaderBlock(writeContext ctx, slice<byte> headerBlock, Func<writeContext, slice<byte>, bool, bool, error> fn) {
    const nint maxFrameSize = 16384;

    var first = true;
    while (len(headerBlock) > 0) {
        var frag = headerBlock;
        if (len(frag) > maxFrameSize) {
            frag = frag[..(int)(maxFrameSize)];
        }
        headerBlock = headerBlock.slice(len(frag));
        var err = fn(ctx, frag, first, len(headerBlock) == 0); if (err != nil) {
            return err;
        }
        first = false;
    }
    return default;
}

partial struct writeResHeaders {
    internal uint32 streamID;
    internal nint httpResCode;
    internal Δhttp.Header h;
    internal slice<@string> trailers;
    internal bool endStream;
    internal @string date;
    internal @string contentType;
    internal @string contentLength;
}

internal static void encKV(ж<hpack.Encoder> enc, @string k, @string v) {
    if (VerboseLogs) {
        log.Printf("http2: server encoding header %q = %q", k, v);
    }
    enc.WriteField(new hpack.HeaderField(Name: k, Value: v));
}

internal static bool staysWithinBuffer⁔(/*this*/ ref writeResHeaders w, nint max) {
    return false;
}

internal static partial error writeFrame⁔(/*this*/ ж<writeResHeaders> Ꮡw, writeContext ctx) {
    ref var w = ref Ꮡw.DerefOrNull();

    var (enc, buf) = ctx.HeaderEncoder();
    buf.Reset();

    if (w.httpResCode != 0) {
        encKV(enc, ":status", httpCodeString(w.httpResCode));
    }

    encodeHeaders(enc, w.h, w.trailers);

    if (w.contentType != ""u8) {
        encKV(enc, "content-type", w.contentType);
    }
    if (w.contentLength != ""u8) {
        encKV(enc, "content-length", w.contentLength);
    }
    if (w.date != ""u8) {
        encKV(enc, "date", w.date);
    }

    var headerBlock = buf.Bytes();
    if (len(headerBlock) == 0 && w.trailers == nil) {
        throw panic("unexpected empty hpack");
    }

    return splitHeaderBlock(ctx, headerBlock, Ꮡw.writeHeaderBlock);
}

internal static partial error writeHeaderBlock⁔(/*this*/ ref writeResHeaders w, writeContext ctx, slice<byte> frag, bool firstFrag, bool lastFrag) {
    if (firstFrag) {
        return ctx.Framer().WriteHeaders(new HeadersFrameParam(
            StreamID: w.streamID,
            BlockFragment: frag,
            EndStream: w.endStream,
            EndHeaders: lastFrag
        ));
    } else {
        return ctx.Framer().WriteContinuation(w.streamID, lastFrag, frag);
    }
}

partial struct writePushPromise {
    internal uint32 streamID;
    internal @string method;
    internal ж<url.URL> url;
    internal Δhttp.Header h;
    internal Func<(uint32, error)> allocatePromisedID;
    internal uint32 promisedID;
}

internal static bool staysWithinBuffer⁔(/*this*/ ref writePushPromise w, nint max) {
    return false;
}

internal static partial error writeFrame⁔(/*this*/ ж<writePushPromise> Ꮡw, writeContext ctx) {
    ref var w = ref Ꮡw.DerefOrNull();

    var (enc, buf) = ctx.HeaderEncoder();
    buf.Reset();

    encKV(enc, ":method", w.method);
    encKV(enc, ":scheme", w.url.Scheme);
    encKV(enc, ":authority", w.url.Host);
    encKV(enc, ":path", w.url.RequestURI());
    encodeHeaders(enc, w.h, default);

    var headerBlock = buf.Bytes();
    if (len(headerBlock) == 0) {
        throw panic("unexpected empty hpack");
    }

    return splitHeaderBlock(ctx, headerBlock, Ꮡw.writeHeaderBlock);
}

internal static partial error writeHeaderBlock⁔(/*this*/ ref writePushPromise w, writeContext ctx, slice<byte> frag, bool firstFrag, bool lastFrag) {
    if (firstFrag) {
        return ctx.Framer().WritePushPromise(new PushPromiseParam(
            StreamID: w.streamID,
            PromiseID: w.promisedID,
            BlockFragment: frag,
            EndHeaders: lastFrag
        ));
    } else {
        return ctx.Framer().WriteContinuation(w.streamID, lastFrag, frag);
    }
}

partial struct write100ContinueHeadersFrame {
    internal uint32 streamID;
}

internal static partial error writeFrame⁔(/*this*/ write100ContinueHeadersFrame w, writeContext ctx) {
    var (enc, buf) = ctx.HeaderEncoder();
    buf.Reset();
    encKV(enc, ":status", "100");
    return ctx.Framer().WriteHeaders(new HeadersFrameParam(
        StreamID: w.streamID,
        BlockFragment: buf.Bytes(),
        EndStream: false,
        EndHeaders: true
    ));
}

internal static bool staysWithinBuffer⁔(/*this*/ write100ContinueHeadersFrame w, nint max) {
    return 9 + 2 * (len(":status") + len("100")) <= max;
}

partial struct writeWindowUpdate {
    internal uint32 streamID;
    internal uint32 n;
}

internal static bool staysWithinBuffer⁔(/*this*/ writeWindowUpdate wu, nint max) { return (nint)(frameHeaderLen + 4) <= max; }

internal static partial error writeFrame⁔(/*this*/ writeWindowUpdate wu, writeContext ctx) {
    return ctx.Framer().WriteWindowUpdate(wu.streamID, wu.n);
}

internal static void encodeHeaders(ж<hpack.Encoder> enc, Δhttp.Header h, slice<@string> keys) { GoFrame ᒐ = default; try {
    if (keys == nil) {
        var sorter = ᏑsorterPool.Get()._<ж<sorter>>();
        defer(ᏑsorterPool.Put, sorter.OrTypedNil(), ref ᒐ);
        keys = sorter.Keys(h);
    }
    foreach (var (_, k) in range(keys)) {
        var vv = h[k];
        var (kΔ1, ascii) = httpcommon.LowerHeader(k);
        if (!ascii) {
            continue;
        }
        if (!validWireHeaderFieldName(kΔ1)) {
            continue;
        }
        var isTE = kΔ1 == "transfer-encoding"u8;
        foreach (var (_, v) in range(vv)) {
            if (!httpguts.ValidHeaderFieldValue(v)) {
                continue;
            }
            if (isTE && v != "trailers"u8) {
                continue;
            }
            encKV(enc, kΔ1, v);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end http2_package
