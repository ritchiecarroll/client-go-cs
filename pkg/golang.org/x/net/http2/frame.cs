// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bytes = bytes_package;
using binary = encoding.binary_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using log = log_package;
using slices = slices_package;
using strings = strings_package;
using sync = sync_package;
using httpguts = go.golang.org.x.net.http.httpguts_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using httpsfv = go.golang.org.x.net.@internal.httpsfv_package;
using encoding;
using go.golang.org.x.net.@internal;
using go.golang.org.x.net.http;
using go.golang.org.x.net.http2;
using ꓸꓸꓸSetting = variadic<http2_package.Setting>;

partial class http2_package {

internal static UntypedInt frameHeaderLen => 9;

internal static slice<byte> padZeros = new slice<byte>(255);

partial struct FrameType /*num:uint8*/;

public static FrameType FrameData => 0x0;
public static FrameType FrameHeaders => 0x1;
public static FrameType FramePriority => 0x2;
public static FrameType FrameRSTStream => 0x3;
public static FrameType FrameSettings => 0x4;
public static FrameType FramePushPromise => 0x5;
public static FrameType FramePing => 0x6;
public static FrameType FrameGoAway => 0x7;
public static FrameType FrameWindowUpdate => 0x8;
public static FrameType FrameContinuation => 0x9;
public static FrameType FramePriorityUpdate => 0x10;

[GoLazy] partial class lazyᴛframeNames { internal static array<@string> frameNames = new golib.SparseArray<@string>{
    [FrameData] = "DATA",
    [FrameHeaders] = "HEADERS",
    [FramePriority] = "PRIORITY",
    [FrameRSTStream] = "RST_STREAM",
    [FrameSettings] = "SETTINGS",
    [FramePushPromise] = "PUSH_PROMISE",
    [FramePing] = "PING",
    [FrameGoAway] = "GOAWAY",
    [FrameWindowUpdate] = "WINDOW_UPDATE",
    [FrameContinuation] = "CONTINUATION",
    [FramePriorityUpdate] = "PRIORITY_UPDATE"
}.array(17); }

internal static @string String⁔(/*this*/ FrameType t) {
    if ((nint)t < len(frameNames)) {
        return frameNames[t];
    }
    return fmt.Sprintf("UNKNOWN_FRAME_TYPE_%d"u8, t);
}

partial struct Flags /*num:uint8*/;

internal static bool Has⁔(/*this*/ Flags f, Flags v) {
    return ((Flags)(f & v)) == v;
}

public static Flags FlagDataEndStream => 0x1;
public static Flags FlagDataPadded => 0x8;
public static Flags FlagHeadersEndStream => 0x1;
public static Flags FlagHeadersEndHeaders => 0x4;
public static Flags FlagHeadersPadded => 0x8;
public static Flags FlagHeadersPriority => 0x20;
public static Flags FlagSettingsAck => 0x1;
public static Flags FlagPingAck => 0x1;
public static Flags FlagContinuationEndHeaders => 0x4;
public static Flags FlagPushPromiseEndHeaders => 0x4;
public static Flags FlagPushPromisePadded => 0x8;

[GoLazy] partial class lazyᴛflagName { internal static map<FrameType, map<Flags, @string>> flagName = new map<FrameType, map<Flags, @string>>{
    [FrameData] = new map<Flags, @string>{
        [FlagDataEndStream] = "END_STREAM",
        [FlagDataPadded] = "PADDED"},
    [FrameHeaders] = new map<Flags, @string>{
        [FlagHeadersEndStream] = "END_STREAM",
        [FlagHeadersEndHeaders] = "END_HEADERS",
        [FlagHeadersPadded] = "PADDED",
        [FlagHeadersPriority] = "PRIORITY"},
    [FrameSettings] = new map<Flags, @string>{
        [FlagSettingsAck] = "ACK"},
    [FramePing] = new map<Flags, @string>{
        [FlagPingAck] = "ACK"},
    [FrameContinuation] = new map<Flags, @string>{
        [FlagContinuationEndHeaders] = "END_HEADERS"},
    [FramePushPromise] = new map<Flags, @string>{
        [FlagPushPromiseEndHeaders] = "END_HEADERS",
        [FlagPushPromisePadded] = "PADDED"}
}; }

internal delegate (Frame, error) frameParser(ж<frameCache> fc, FrameHeader fh, Action<@string> countError, slice<byte> payload);

[GoLazy] partial class lazyᴛframeParsers { internal static array<frameParser> frameParsers = new golib.SparseArray<frameParser>{
    [FrameData] = parseDataFrame,
    [FrameHeaders] = parseHeadersFrame,
    [FramePriority] = parsePriorityFrame,
    [FrameRSTStream] = parseRSTStreamFrame,
    [FrameSettings] = parseSettingsFrame,
    [FramePushPromise] = parsePushPromise,
    [FramePing] = parsePingFrame,
    [FrameGoAway] = parseGoAwayFrame,
    [FrameWindowUpdate] = parseWindowUpdateFrame,
    [FrameContinuation] = parseContinuationFrame,
    [FramePriorityUpdate] = parsePriorityUpdateFrame
}.array(17); }

internal static frameParser typeFrameParser(FrameType t) {
    if ((nint)t < len(frameParsers)) {
        var f = frameParsers[t]; if (f != nil) {
            return f;
        }
    }
    return parseUnknownFrame;
}

partial struct FrameHeader {
    internal bool valid;
    public FrameType Type;
    public Flags Flags;
    public uint32 Length;
    public uint32 StreamID;
}

internal static FrameHeader Header⁔(/*this*/ FrameHeader h) { return h; }

internal static @string String⁔(/*this*/ FrameHeader h) {
    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    buf.WriteString("[FrameHeader ");
    h.writeDebug(Ꮡbuf);
    buf.WriteByte((byte)']');
    return Ꮡbuf.String();
}

internal static void writeDebug⁔(/*this*/ FrameHeader h, ж<bytes.Buffer> Ꮡbuf) {
    ref var buf = ref Ꮡbuf.DerefOrNull();

    buf.WriteString(h.Type.String());
    if (h.Flags != 0) {
        buf.WriteString(" flags=");
        nint set = 0;
        for (var i = (uint8)0; i < 8; i++) {
            if ((Flags)(h.Flags & ((Flags)(((uint8)1).Lsh((uint64)(i))))) == 0) {
                continue;
            }
            set++;
            if (set > 1) {
                buf.WriteByte((byte)'|');
            }
            @string name = flagName[h.Type][((Flags)(((uint8)1).Lsh((uint64)(i))))];
            if (name != ""u8) {
                buf.WriteString(name);
            } else {
                fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), "0x%x"u8, ((nint)1).Lsh((uint64)(i)));
            }
        }
    }
    if (h.StreamID != 0) {
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " stream=%d"u8, h.StreamID);
    }
    fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " len=%d"u8, h.Length);
}

internal static void checkValid⁔(/*this*/ ref FrameHeader h) {
    if (!h.valid) {
        throw panic("Frame accessor called on non-owned Frame");
    }
}

internal static void invalidate⁔(/*this*/ ref FrameHeader h) { h.valid = false; }

[GoLazy] partial class lazyᴛfhBytes { internal static readonly ж<sync.Pool> ᏑfhBytes = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func6")] () => {
        ref var buf = ref heap<slice<byte>>(new slice<byte>(frameHeaderLen), out var Ꮡbuf);
        return Ꮡbuf;
    }
)); }
internal static ref sync.Pool fhBytes => ref ((StaticBox<sync.Pool>)ᏑfhBytes).ValueSlot;

internal static FrameHeader invalidHTTP1LookingFrameHeader() {
    var (fh, _) = readFrameHeader(new slice<byte>(frameHeaderLen), new strings_ReaderжReader(strings.NewReader("HTTP/1.1 ")));
    return fh;
}

public static (FrameHeader, error) ReadFrameHeader(io.Reader r) { GoFrame ᒐ = default; try {
    var bufp = ᏑfhBytes.Get()._<ж<slice<byte>>>();
    defer(ᏑfhBytes.Put, bufp.OrTypedNil(), ref ᒐ);
    return readFrameHeader(bufp.ValueSlot, r);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (FrameHeader, error) readFrameHeader(slice<byte> buf, io.Reader r) {
    var (_, err) = io.ReadFull(r, buf[..(int)(frameHeaderLen)]);
    if (err != nil) {
        return (new FrameHeader(), err);
    }
    var evalᴛ1 = buf[5..];
    var evalᴛ2 = binary.BigEndian.Uint32(evalᴛ1);
    return (new FrameHeader(
        Length: ((uint32)buf[0] << 16 | (uint32)buf[1] << 8 | (uint32)buf[2]),
        Type: ((FrameType)buf[3]),
        Flags: ((Flags)buf[4]),
        StreamID: (uint32)(evalᴛ2 & ((uint32)(2147483648L - 1))),
        valid: true
    ), default);
}

partial interface Frame {
    FrameHeader Header();
    void invalidate();
}

partial struct Framer {
    internal io.Reader r;
    internal Frame lastFrame;
    internal error errDetail;
    internal Action<@string> countError;
    internal uint32 lastHeaderStream;
    internal FrameType lastFrameType;
    internal uint32 maxReadSize;
    internal array<byte> headerBuf = new(frameHeaderLen);
    internal Func<uint32, slice<byte>> getReadBuf;
    internal slice<byte> readBuf;
    internal uint32 maxWriteSize;
    internal io.Writer w;
    internal slice<byte> wbuf;
    public bool AllowIllegalWrites;
    public bool AllowIllegalReads;
    public ж<hpack.Decoder> ReadMetaHeaders;
    public uint32 MaxHeaderListSize;
    internal bool logReads, logWrites;
    internal ж<Framer> debugFramer;
    internal ж<bytes.Buffer> debugFramerBuf;
    internal Actionꓸꓸꓸ<@string, any> debugReadLoggerf;
    internal Actionꓸꓸꓸ<@string, any> debugWriteLoggerf;
    internal ж<frameCache> frameCache;
}

internal static uint32 maxHeaderListSize⁔(/*this*/ ref Framer fr) {
    if (fr.MaxHeaderListSize == 0) {
        return (uint32)16 << 20;
    }
    return fr.MaxHeaderListSize;
}

internal static void startWrite⁔(/*this*/ ref Framer f, FrameType ftype, Flags flags, uint32 streamID) {
    f.wbuf = append(f.wbuf[..0],
        (byte)0,
        (byte)0,
        (byte)0,
        (byte)ftype,
        (byte)flags,
        (byte)(streamID >> 24),
        (byte)(streamID >> 16),
        (byte)(streamID >> 8),
        (byte)streamID);
}

internal static partial error endWrite⁔(/*this*/ ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    nint length = len(f.wbuf) - (nint)frameHeaderLen;
    if (length >= (1 << 24)) {
        return ErrFrameTooLarge;
    }
    _ = append(f.wbuf[..0],
        (byte)(length >> 16),
        (byte)(length >> 8),
        (byte)length);
    if (f.logWrites) {
        Ꮡf.logWrite();
    }

    var (n, err) = f.w.Write(f.wbuf);
    if (err == nil && n != len(f.wbuf)) {
        err = io.ErrShortWrite;
    }
    return err;
}

internal static partial void logWrite⁔(/*this*/ ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.debugFramer == nil) {
        f.debugFramerBuf = @new<bytes.Buffer>();
        f.debugFramer = NewFramer(default, new bytes_BufferжReader(f.debugFramerBuf));
        f.debugFramer.logReads = false;
        f.debugFramer.AllowIllegalReads = true;
    }
    f.debugFramerBuf.Write(f.wbuf);
    var (fr, err) = f.debugFramer.ReadFrame();
    if (err != nil) {
        f.debugWriteLoggerf("http2: Framer %p: failed to decode just-written frame", Ꮡf.OrTypedNil());
        return;
    }
    f.debugWriteLoggerf("http2: Framer %p: wrote %v", Ꮡf.OrTypedNil(), summarizeFrame(fr));
}

internal static void writeByte⁔(/*this*/ ref Framer f, byte v) { f.wbuf = append(f.wbuf, v); }
internal static void writeBytes⁔(/*this*/ ref Framer f, slice<byte> v) { f.wbuf = appendꓸꓸꓸ(f.wbuf, v); }
internal static void writeUint16⁔(/*this*/ ref Framer f, uint16 v) { f.wbuf = append(f.wbuf, (byte)(v >> 8), (byte)v); }
internal static void writeUint32⁔(/*this*/ ref Framer f, uint32 v) {
    f.wbuf = append(f.wbuf, (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v);
}

internal static UntypedInt minMaxFrameSize => /* 1 << 14 */ 16384;
internal static UntypedInt maxFrameSize => /* 1<<24 - 1 */ 16777215;

internal static void SetReuseFrames⁔(/*this*/ ref Framer fr) {
    if (fr.frameCache != nil) {
        return;
    }
    fr.frameCache = Ꮡ(new frameCache());
}

partial struct frameCache {
    internal DataFrame dataFrame;
}

internal static ж<DataFrame> getDataFrame⁔(/*this*/ ж<frameCache> Ꮡfc) {
    if (Ꮡfc == nil) {
        return Ꮡ(new DataFrame());
    }
    return Ꮡfc.ᏑdataFrame;
}

public static ж<Framer> NewFramer(io.Writer w, io.Reader r) {
    var fr = Ꮡ(new Framer(
        w: w,
        r: r,
        countError: [GoFunc("NewFramer.func1")] (@string _) => {
        },
        logReads: logFrameReads,
        logWrites: logFrameWrites,
        debugReadLoggerf: log.Printf,
        debugWriteLoggerf: log.Printf
    ));
    var frʗ1 = fr;
    fr.getReadBuf = [GoFunc("NewFramer.func2")] (uint32 size) => {
        if (cap(frʗ1.readBuf) >= (nint)size) {
            return frʗ1.readBuf.slice(0, (nint)(size));
        }
        frʗ1.readBuf = new slice<byte>((nint)(size));
        return frʗ1.readBuf;
    };
    fr.SetMaxReadFrameSize(maxFrameSize);
    return fr;
}

internal static void SetMaxReadFrameSize⁔(/*this*/ ref Framer fr, uint32 v) {
    if (v > maxFrameSize) {
        v = maxFrameSize;
    }
    fr.maxReadSize = v;
}

internal static error ErrorDetail⁔(/*this*/ ref Framer fr) {
    return fr.errDetail;
}

public static error ErrFrameTooLarge = errors.New("http2: frame too large");

internal static bool terminalReadFrameError(error err) {
    var (_, ok) = err._<StreamError>(ᐧ); if (ok) {
        return false;
    }
    return err != nil;
}

internal static (FrameHeader, error) ReadFrameHeader⁔(/*this*/ ref Framer fr) {
    fr.errDetail = default;
    var (fh, err) = readFrameHeader(fr.headerBuf[..], fr.r);
    if (err != nil) {
        return (fh, err);
    }
    if (fh.Length > fr.maxReadSize) {
        if (fh == invalidHTTP1LookingFrameHeader()) {
            return (fh, fmt.Errorf("http2: failed reading the frame payload: %w, note that the frame header looked like an HTTP/1.1 header"u8, ErrFrameTooLarge));
        }
        return (fh, ErrFrameTooLarge);
    }
    var errΔ1 = fr.checkFrameOrder(fh); if (errΔ1 != nil) {
        return (fh, errΔ1);
    }
    return (fh, default);
}

internal static partial (Frame, error) ReadFrameForHeader⁔(/*this*/ ж<Framer> Ꮡfr, FrameHeader fh) {
    ref var fr = ref Ꮡfr.DerefOrNull();

    if (fr.lastFrame != nil) {
        fr.lastFrame.invalidate();
    }
    var payload = fr.getReadBuf(fh.Length);
    var (_, errΔ1) = io.ReadFull(fr.r, payload); if (errΔ1 != nil) {
        if (fh == invalidHTTP1LookingFrameHeader()) {
            return (default, fmt.Errorf("http2: failed reading the frame payload: %w, note that the frame header looked like an HTTP/1.1 header"u8, errΔ1));
        }
        return (default, errΔ1);
    }
    var (f, err) = typeFrameParser(fh.Type)(fr.frameCache, fh, fr.countError, payload);
    if (err != nil) {
        var (ce, ok) = err._<connError>(ᐧ); if (ok) {
            return (default, fr.connError(ce.Code, ce.Reason));
        }
        return (default, err);
    }
    fr.lastFrame = f;
    if (fr.logReads) {
        fr.debugReadLoggerf("http2: Framer %p: read %v", Ꮡfr.OrTypedNil(), summarizeFrame(f));
    }
    if (fh.Type == FrameHeaders && fr.ReadMetaHeaders != nil) {
        return Ꮡfr.readMetaFrame(f._<ж<HeadersFrame>>());
    }
    return (f, default);
}

internal static (Frame, error) ReadFrame⁔(/*this*/ ж<Framer> Ꮡfr) {
    ref var fr = ref Ꮡfr.DerefOrNull();

    var (fh, err) = fr.ReadFrameHeader();
    if (err != nil) {
        return (default, err);
    }
    return Ꮡfr.ReadFrameForHeader(fh);
}

internal static error connError⁔(/*this*/ ref Framer fr, ErrCode code, @string reason) {
    fr.errDetail = errors.New(reason);
    return ((ConnectionError)(uint32)code);
}

internal static error checkFrameOrder⁔(/*this*/ ref Framer fr, FrameHeader fh) {
    var lastType = fr.lastFrameType;
    fr.lastFrameType = fh.Type;
    if (fr.AllowIllegalReads) {
        return default;
    }

    if (fr.lastHeaderStream != 0) {
        if (fh.Type != FrameContinuation) {
            return fr.connError(ErrCodeProtocol,
                fmt.Sprintf("got %s for stream %d; expected CONTINUATION following %s for stream %d"u8,
                    fh.Type, fh.StreamID,
                    lastType, fr.lastHeaderStream));
        }
        if (fh.StreamID != fr.lastHeaderStream) {
            return fr.connError(ErrCodeProtocol,
                fmt.Sprintf("got CONTINUATION for stream %d; expected stream %d"u8,
                    fh.StreamID, fr.lastHeaderStream));
        }
    } else if (fh.Type == FrameContinuation) {
        return fr.connError(ErrCodeProtocol, fmt.Sprintf("unexpected CONTINUATION for stream %d"u8, fh.StreamID));
    }

    switch (fh.Type) {
    case var ᴛ when ᴛ == FrameHeaders || ᴛ == FrameContinuation: {
        if (fh.Flags.Has(FlagHeadersEndHeaders)) {
            fr.lastHeaderStream = 0;
        } else {
            fr.lastHeaderStream = fh.StreamID;
        }
        break;
    }}

    return default;
}

partial struct DataFrame {
    /*embed*/ public FrameHeader FrameHeader;
    internal slice<byte> data;
}

internal static bool StreamEnded⁔(/*this*/ ref DataFrame f) {
    return f.FrameHeader.Flags.Has(FlagDataEndStream);
}

internal static slice<byte> Data⁔(/*this*/ ref DataFrame f) {
    f.FrameHeader.checkValid();
    return f.data;
}

internal static partial (Frame, error) parseDataFrame(ж<frameCache> fc, FrameHeader fh, Action<@string> countError, slice<byte> payload) {
    if (fh.StreamID == 0) {
        countError("frame_data_stream_0");
        return (default, new connError(ErrCodeProtocol, "DATA frame with stream ID 0"));
    }
    var f = fc.getDataFrame();
    f.FrameHeader = fh;

    byte padSize = default;
    if (fh.Flags.Has(FlagDataPadded)) {
        error err = default;
        (payload, padSize, err) = readByte(payload);
        if (err != nil) {
            countError("frame_data_pad_byte_short");
            return (default, err);
        }
    }
    if ((nint)padSize > len(payload)) {
        countError("frame_data_pad_too_big");
        return (default, new connError(ErrCodeProtocol, "pad size larger than data payload"));
    }
    f.data = payload.slice(0, len(payload) - (nint)padSize);
    return (new DataFrameжFrame(f), default);
}

internal static error errStreamID = errors.New("invalid stream ID");
internal static error errDepStreamID = errors.New("invalid dependent stream ID");
internal static error errPadLength = errors.New("pad length too large");
internal static error errPadBytes = errors.New("padding bytes must all be zeros unless AllowIllegalWrites is enabled");

internal static bool validStreamIDOrZero(uint32 streamID) {
    return (uint32)(streamID & ((uint32)1 << 31)) == 0;
}

internal static bool validStreamID(uint32 streamID) {
    return streamID != 0 && (uint32)(streamID & ((uint32)1 << 31)) == 0;
}

internal static error WriteData⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, bool endStream, slice<byte> data) {
    return Ꮡf.WriteDataPadded(streamID, endStream, data, default);
}

internal static error WriteDataPadded⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, bool endStream, slice<byte> data, slice<byte> pad) {
    ref var f = ref Ꮡf.DerefOrNull();

    var err = f.startWriteDataPadded(streamID, endStream, data, pad); if (err != nil) {
        return err;
    }
    return Ꮡf.endWrite();
}

internal static error startWriteDataPadded⁔(/*this*/ ref Framer f, uint32 streamID, bool endStream, slice<byte> data, slice<byte> pad) {
    if (!validStreamID(streamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    if (len(pad) > 0) {
        if (len(pad) > 255) {
            return errPadLength;
        }
        if (!f.AllowIllegalWrites) {
            foreach (var (_, b) in range(pad)) {
                if (b != 0) {
                    return errPadBytes;
                }
            }
        }
    }
    Flags flags = default;
    if (endStream) {
        flags |= (Flags)(FlagDataEndStream);
    }
    if (pad != nil) {
        flags |= (Flags)(FlagDataPadded);
    }
    f.startWrite(FrameData, flags, streamID);
    if (pad != nil) {
        f.wbuf = append(f.wbuf, (byte)len(pad));
    }
    f.wbuf = appendꓸꓸꓸ(f.wbuf, data);
    f.wbuf = appendꓸꓸꓸ(f.wbuf, pad);
    return default;
}

partial struct SettingsFrame {
    /*embed*/ public FrameHeader FrameHeader;
    internal slice<byte> p;
}

internal static partial (Frame, error) parseSettingsFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    if (fh.Flags.Has(FlagSettingsAck) && fh.Length > 0) {
        countError("frame_settings_ack_with_length");
        return (default, ((ConnectionError)(uint32)ErrCodeFrameSize));
    }
    if (fh.StreamID != 0) {
        countError("frame_settings_has_stream");
        return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
    }
    if (len(p) % 6 != 0) {
        countError("frame_settings_mod_6");
        return (default, ((ConnectionError)(uint32)ErrCodeFrameSize));
    }
    var f = Ꮡ(new SettingsFrame(FrameHeader: fh, p: p));
    var (v, ok) = f.Value(SettingInitialWindowSize); if (ok && v > (uint32)((2147483648L) - 1)) {
        countError("frame_settings_window_size_too_big");
        return (default, ((ConnectionError)(uint32)ErrCodeFlowControl));
    }
    return (new SettingsFrameжFrame(f), default);
}

internal static bool IsAck⁔(/*this*/ ref SettingsFrame f) {
    return f.FrameHeader.Flags.Has(FlagSettingsAck);
}

internal static (uint32 v, bool ok) Value⁔(/*this*/ ref SettingsFrame f, SettingID id) {
    f.FrameHeader.checkValid();
    for (nint i = 0; i < f.NumSettings(); i++) {
        var s = f.Setting(i); if (s.ID == id) {
            return (s.Val, true);
        }
    }
    return (0, false);
}

internal static Setting Setting⁔(/*this*/ ref SettingsFrame f, nint i) {
    var buf = f.p;
    return new Setting(
        ID: ((SettingID)binary.BigEndian.Uint16(buf.slice(i * 6, i * 6 + 2))),
        Val: binary.BigEndian.Uint32(buf.slice(i * 6 + 2, i * 6 + 6))
    );
}

internal static nint NumSettings⁔(/*this*/ ref SettingsFrame f) { return len(f.p) / 6; }

internal static bool HasDuplicates⁔(/*this*/ ref SettingsFrame f) {
    nint num = f.NumSettings();
    if (num == 0) {
        return false;
    }
    if (num < 10) {
        for (nint i = 0; i < num; i++) {
            var idi = f.Setting(i).ID;
            for (nint j = i + 1; j < num; j++) {
                var idj = f.Setting(j).ID;
                if (idi == idj) {
                    return true;
                }
            }
        }
        return false;
    }
    var seen = new map<SettingID, bool>{};
    for (nint i = 0; i < num; i++) {
        var id = f.Setting(i).ID;
        if (seen[id]) {
            return true;
        }
        seen[id] = true;
    }
    return false;
}

internal static error ForeachSetting⁔(/*this*/ ref SettingsFrame f, Func<Setting, error> fn) {
    f.FrameHeader.checkValid();
    for (nint i = 0; i < f.NumSettings(); i++) {
        var err = fn(f.Setting(i)); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error WriteSettings⁔(/*this*/ ж<Framer> Ꮡf, params ꓸꓸꓸSetting settingsʗp) {
    var settings = settingsʗp.sslice();
    ref var f = ref Ꮡf.DerefOrNull();

    f.startWrite(FrameSettings, 0, 0);
    foreach (var (_, s) in range(settings)) {
        f.writeUint16((uint16)s.ID);
        f.writeUint32(s.Val);
    }
    return Ꮡf.endWrite();
}

internal static error WriteSettingsAck⁔(/*this*/ ж<Framer> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.startWrite(FrameSettings, FlagSettingsAck, 0);
    return Ꮡf.endWrite();
}

partial struct PingFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public array<byte> Data = new(8);
}

internal static bool IsAck⁔(/*this*/ ref PingFrame f) { return f.Flags.Has(FlagPingAck); }

internal static partial (Frame, error) parsePingFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> payload) {
    if (len(payload) != 8) {
        countError("frame_ping_length");
        return (default, ((ConnectionError)(uint32)ErrCodeFrameSize));
    }
    if (fh.StreamID != 0) {
        countError("frame_ping_has_stream");
        return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
    }
    var f = Ꮡ(new PingFrame(FrameHeader: fh));
    copy(f.Data[..], payload);
    return (new PingFrameжFrame(f), default);
}

internal static error WritePing⁔(/*this*/ ж<Framer> Ꮡf, bool ack, /*[8]*/ array<byte> data) {
    data = data.Clone();
    ref var f = ref Ꮡf.DerefOrNull();

    Flags flags = default;
    if (ack) {
        flags = FlagPingAck;
    }
    f.startWrite(FramePing, flags, 0);
    f.writeBytes(data[..]);
    return Ꮡf.endWrite();
}

partial struct GoAwayFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public uint32 LastStreamID;
    public ErrCode ErrCode;
    internal slice<byte> debugData;
}

internal static slice<byte> DebugData⁔(/*this*/ ref GoAwayFrame f) {
    f.FrameHeader.checkValid();
    return f.debugData;
}

internal static partial (Frame, error) parseGoAwayFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    if (fh.StreamID != 0) {
        countError("frame_goaway_has_stream");
        return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
    }
    if (len(p) < 8) {
        countError("frame_goaway_short");
        return (default, ((ConnectionError)(uint32)ErrCodeFrameSize));
    }
    return (new GoAwayFrameжFrame(Ꮡ(new GoAwayFrame(
        FrameHeader: fh,
        LastStreamID: (uint32)(binary.BigEndian.Uint32(p[..4]) & ((uint32)(2147483648L - 1))),
        ErrCode: ((ErrCode)binary.BigEndian.Uint32(p[4..8])),
        debugData: p[8..]
    ))), default);
}

internal static error WriteGoAway⁔(/*this*/ ж<Framer> Ꮡf, uint32 maxStreamID, ErrCode code, slice<byte> debugData) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.startWrite(FrameGoAway, 0, 0);
    f.writeUint32((uint32)(maxStreamID & ((uint32)(2147483648L - 1))));
    f.writeUint32((uint32)code);
    f.writeBytes(debugData);
    return Ꮡf.endWrite();
}

partial struct UnknownFrame {
    /*embed*/ public FrameHeader FrameHeader;
    internal slice<byte> p;
}

internal static slice<byte> Payload⁔(/*this*/ ref UnknownFrame f) {
    f.FrameHeader.checkValid();
    return f.p;
}

internal static (Frame, error) parseUnknownFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    return (new UnknownFrameжFrame(Ꮡ(new UnknownFrame(fh, p))), default);
}

partial struct WindowUpdateFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public uint32 Increment;
}

internal static partial (Frame, error) parseWindowUpdateFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    if (len(p) != 4) {
        countError("frame_windowupdate_bad_len");
        return (default, ((ConnectionError)(uint32)ErrCodeFrameSize));
    }
    ref var inc = ref heap<uint32>(binary.BigEndian.Uint32(p[..4]) & 0x7fffffff, out var Ꮡinc);
    if (inc == 0) {
        if (fh.StreamID == 0) {
            countError("frame_windowupdate_zero_inc_conn");
            return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
        }
        countError("frame_windowupdate_zero_inc_stream");
        return (default, streamError(fh.StreamID, ErrCodeProtocol));
    }
    return (new WindowUpdateFrameжFrame(Ꮡ(new WindowUpdateFrame(
        FrameHeader: fh,
        Increment: inc
    ))), default);
}

internal static error WriteWindowUpdate⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, uint32 incr) {
    ref var f = ref Ꮡf.DerefOrNull();

    if ((incr < 1 || incr > 2147483647) && !f.AllowIllegalWrites) {
        return errors.New("illegal window increment value");
    }
    f.startWrite(FrameWindowUpdate, 0, streamID);
    f.writeUint32(incr);
    return Ꮡf.endWrite();
}

partial struct HeadersFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public PriorityParam Priority;
    internal slice<byte> headerFragBuf;
}

internal static slice<byte> HeaderBlockFragment⁔(/*this*/ ref HeadersFrame f) {
    f.FrameHeader.checkValid();
    return f.headerFragBuf;
}

internal static bool HeadersEnded⁔(/*this*/ ref HeadersFrame f) {
    return f.FrameHeader.Flags.Has(FlagHeadersEndHeaders);
}

internal static bool StreamEnded⁔(/*this*/ ref HeadersFrame f) {
    return f.FrameHeader.Flags.Has(FlagHeadersEndStream);
}

internal static bool HasPriority⁔(/*this*/ ref HeadersFrame f) {
    return f.FrameHeader.Flags.Has(FlagHeadersPriority);
}

internal static partial (Frame, error err) parseHeadersFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    error err = default;

    var hf = Ꮡ(new HeadersFrame(
        FrameHeader: fh
    ));
    if (fh.StreamID == 0) {
        countError("frame_headers_zero_stream");
        return (default, new connError(ErrCodeProtocol, "HEADERS frame with stream ID 0"));
    }
    uint8 padLength = default;
    if (fh.Flags.Has(FlagHeadersPadded)) {
        (p, padLength, err) = readByte(p); if (err != nil) {
            countError("frame_headers_pad_short");
            return (default, err);
        }
    }
    if (fh.Flags.Has(FlagHeadersPriority)) {
        uint32 v = default;
        (p, v, err) = readUint32(p);
        if (err != nil) {
            countError("frame_headers_prio_short");
            return (default, err);
        }
        hf.Priority.StreamDep = v & 0x7fffffff;
        hf.Priority.Exclusive = (v != hf.Priority.StreamDep);
        (p, hf.Priority.Weight, err) = readByte(p);
        if (err != nil) {
            countError("frame_headers_prio_weight_short");
            return (default, err);
        }
    }
    if (len(p) - (nint)padLength < 0) {
        countError("frame_headers_pad_too_big");
        return (default, streamError(fh.StreamID, ErrCodeProtocol));
    }
    hf.headerFragBuf = p.slice(0, len(p) - (nint)padLength);
    return (new HeadersFrameжFrame(hf), default);
}

partial struct HeadersFrameParam {
    public uint32 StreamID;
    public slice<byte> BlockFragment;
    public bool EndStream;
    public bool EndHeaders;
    public uint8 PadLength;
    public PriorityParam Priority;
}

internal static error WriteHeaders⁔(/*this*/ ж<Framer> Ꮡf, HeadersFrameParam p) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!validStreamID(p.StreamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    Flags flags = default;
    if (p.PadLength != 0) {
        flags |= (Flags)(FlagHeadersPadded);
    }
    if (p.EndStream) {
        flags |= (Flags)(FlagHeadersEndStream);
    }
    if (p.EndHeaders) {
        flags |= (Flags)(FlagHeadersEndHeaders);
    }
    if (!p.Priority.IsZero()) {
        flags |= (Flags)(FlagHeadersPriority);
    }
    f.startWrite(FrameHeaders, flags, p.StreamID);
    if (p.PadLength != 0) {
        f.writeByte(p.PadLength);
    }
    if (!p.Priority.IsZero()) {
        var v = p.Priority.StreamDep;
        if (!validStreamIDOrZero(v) && !f.AllowIllegalWrites) {
            return errDepStreamID;
        }
        if (p.Priority.Exclusive) {
            v |= (uint32)(((uint32)1 << 31));
        }
        f.writeUint32(v);
        f.writeByte(p.Priority.Weight);
    }
    f.wbuf = appendꓸꓸꓸ(f.wbuf, p.BlockFragment);
    f.wbuf = appendꓸꓸꓸ(f.wbuf, padZeros.slice(0, p.PadLength));
    return Ꮡf.endWrite();
}

partial struct PriorityFrame {
    /*embed*/ public FrameHeader FrameHeader;
    /*embed*/ public PriorityParam PriorityParam;
}

internal static PriorityParam defaultRFC9218Priority(bool canUseDefault) {
    if (canUseDefault) {
        return new PriorityParam(
            urgency: 3,
            incremental: 0
        );
    }
    return new PriorityParam(
        urgency: 3,
        incremental: 1
    );
}

partial struct PriorityParam {
    public uint32 StreamDep;
    public bool Exclusive;
    public uint8 Weight;
    internal uint8 urgency;
    internal uint8 incremental;
}

internal static bool IsZero⁔(/*this*/ PriorityParam p) {
    return p == new PriorityParam();
}

internal static partial (Frame, error) parsePriorityFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> payload) {
    if (fh.StreamID == 0) {
        countError("frame_priority_zero_stream");
        return (default, new connError(ErrCodeProtocol, "PRIORITY frame with stream ID 0"));
    }
    if (len(payload) != 5) {
        countError("frame_priority_bad_length");
        return (default, new connError(ErrCodeFrameSize, fmt.Sprintf("PRIORITY frame payload size was %d; want 5"u8, len(payload))));
    }
    var v = binary.BigEndian.Uint32(payload[..4]);
    var streamID = v & 0x7fffffff;
    return (new PriorityFrameжFrame(Ꮡ(new PriorityFrame(
        FrameHeader: fh,
        PriorityParam: new PriorityParam(
            Weight: payload[4],
            StreamDep: streamID,
            Exclusive: streamID != v
        )
    ))), default);
}

internal static error WritePriority⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, PriorityParam p) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!validStreamID(streamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    if (!validStreamIDOrZero(p.StreamDep)) {
        return errDepStreamID;
    }
    f.startWrite(FramePriority, 0, streamID);
    var v = p.StreamDep;
    if (p.Exclusive) {
        v |= (uint32)(((uint32)1 << 31));
    }
    f.writeUint32(v);
    f.writeByte(p.Weight);
    return Ꮡf.endWrite();
}

partial struct PriorityUpdateFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public @string Priority;
    public uint32 PrioritizedStreamID;
}

internal static (PriorityParam p, bool ok) parseRFC9218Priority(@string s, bool canUseDefault) {
    PriorityParam p = default;
    bool ok = default;

    p = defaultRFC9218Priority(canUseDefault);
    ok = httpsfv.ParseDictionary(s, [GoFunc("parseRFC9218Priority.func1")] (@string key, @string val, @string _) => {
        switch (ᐧ) {
        case {} when key == "u"u8: {
            var (u, okΔ3) = httpsfv.ParseInteger(val); if (okΔ3 && u >= 0 && u <= 7) {
                p.urgency = (uint8)u;
            }
            break;
        }
        case {} when key == "i"u8: {
            var (i, okΔ4) = httpsfv.ParseBoolean(val); if (okΔ4) {
                if (i) {
                    p.incremental = 1;
                } else {
                    p.incremental = 0;
                }
            }
            break;
        }}

    });
    if (!ok) {
        (p, bool ᴛ1) = (defaultRFC9218Priority(canUseDefault), ok); return (p, ᴛ1);
    }
    return (p, true);
}

internal static partial (Frame, error) parsePriorityUpdateFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> payload) {
    if (fh.StreamID != 0) {
        countError("frame_priority_update_non_zero_stream");
        return (default, new connError(ErrCodeProtocol, "PRIORITY_UPDATE frame with non-zero stream ID"));
    }
    if (len(payload) < 4) {
        countError("frame_priority_update_bad_length");
        return (default, new connError(ErrCodeFrameSize, fmt.Sprintf("PRIORITY_UPDATE frame payload size was %d; want at least 4"u8, len(payload))));
    }
    var v = binary.BigEndian.Uint32(payload[..4]);
    ref var streamID = ref heap<uint32>(v & 0x7fffffff, out var ᏑstreamID);
    if (streamID == 0) {
        countError("frame_priority_update_prioritizing_zero_stream");
        return (default, new connError(ErrCodeProtocol, "PRIORITY_UPDATE frame with prioritized stream ID of zero"));
    }
    return (new PriorityUpdateFrameжFrame(Ꮡ(new PriorityUpdateFrame(
        FrameHeader: fh,
        PrioritizedStreamID: streamID,
        Priority: ((@string)(payload[4..]))
    ))), default);
}

internal static error WritePriorityUpdate⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, @string priority) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!validStreamID(streamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    f.startWrite(FramePriorityUpdate, 0, 0);
    f.writeUint32(streamID);
    f.writeBytes(slice<byte>(priority));
    return Ꮡf.endWrite();
}

partial struct RSTStreamFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public ErrCode ErrCode;
}

internal static partial (Frame, error) parseRSTStreamFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    if (len(p) != 4) {
        countError("frame_rststream_bad_len");
        return (default, ((ConnectionError)(uint32)ErrCodeFrameSize));
    }
    if (fh.StreamID == 0) {
        countError("frame_rststream_zero_stream");
        return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
    }
    return (new RSTStreamFrameжFrame(Ꮡ(new RSTStreamFrame(fh, (ErrCode)binary.BigEndian.Uint32(p[..4])))), default);
}

internal static error WriteRSTStream⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, ErrCode code) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!validStreamID(streamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    f.startWrite(FrameRSTStream, 0, streamID);
    f.writeUint32((uint32)code);
    return Ꮡf.endWrite();
}

partial struct ContinuationFrame {
    /*embed*/ public FrameHeader FrameHeader;
    internal slice<byte> headerFragBuf;
}

internal static partial (Frame, error) parseContinuationFrame(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    if (fh.StreamID == 0) {
        countError("frame_continuation_zero_stream");
        return (default, new connError(ErrCodeProtocol, "CONTINUATION frame with stream ID 0"));
    }
    return (new ContinuationFrameжFrame(Ꮡ(new ContinuationFrame(fh, p))), default);
}

internal static slice<byte> HeaderBlockFragment⁔(/*this*/ ref ContinuationFrame f) {
    f.FrameHeader.checkValid();
    return f.headerFragBuf;
}

internal static bool HeadersEnded⁔(/*this*/ ref ContinuationFrame f) {
    return f.FrameHeader.Flags.Has(FlagContinuationEndHeaders);
}

internal static error WriteContinuation⁔(/*this*/ ж<Framer> Ꮡf, uint32 streamID, bool endHeaders, slice<byte> headerBlockFragment) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!validStreamID(streamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    Flags flags = default;
    if (endHeaders) {
        flags |= (Flags)(FlagContinuationEndHeaders);
    }
    f.startWrite(FrameContinuation, flags, streamID);
    f.wbuf = appendꓸꓸꓸ(f.wbuf, headerBlockFragment);
    return Ꮡf.endWrite();
}

partial struct PushPromiseFrame {
    /*embed*/ public FrameHeader FrameHeader;
    public uint32 PromiseID;
    internal slice<byte> headerFragBuf;
}

internal static slice<byte> HeaderBlockFragment⁔(/*this*/ ref PushPromiseFrame f) {
    f.FrameHeader.checkValid();
    return f.headerFragBuf;
}

internal static bool HeadersEnded⁔(/*this*/ ref PushPromiseFrame f) {
    return f.FrameHeader.Flags.Has(FlagPushPromiseEndHeaders);
}

internal static partial (Frame, error err) parsePushPromise(ж<frameCache> _, FrameHeader fh, Action<@string> countError, slice<byte> p) {
    error err = default;

    var pp = Ꮡ(new PushPromiseFrame(
        FrameHeader: fh
    ));
    if (pp.StreamID == 0) {
        countError("frame_pushpromise_zero_stream");
        return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
    }
    uint8 padLength = default;
    if (fh.Flags.Has(FlagPushPromisePadded)) {
        (p, padLength, err) = readByte(p); if (err != nil) {
            countError("frame_pushpromise_pad_short");
            return (default, err);
        }
    }

    (p, pp.PromiseID, err) = readUint32(p);
    if (err != nil) {
        countError("frame_pushpromise_promiseid_short");
        return (default, err);
    }
    pp.PromiseID = (uint32)(pp.PromiseID & ((uint32)(2147483648L - 1)));

    if ((nint)padLength > len(p)) {
        countError("frame_pushpromise_pad_too_big");
        return (default, ((ConnectionError)(uint32)ErrCodeProtocol));
    }
    pp.headerFragBuf = p.slice(0, len(p) - (nint)padLength);
    return (new PushPromiseFrameжFrame(pp), default);
}

partial struct PushPromiseParam {
    public uint32 StreamID;
    public uint32 PromiseID;
    public slice<byte> BlockFragment;
    public bool EndHeaders;
    public uint8 PadLength;
}

internal static error WritePushPromise⁔(/*this*/ ж<Framer> Ꮡf, PushPromiseParam p) {
    ref var f = ref Ꮡf.DerefOrNull();

    if (!validStreamID(p.StreamID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    Flags flags = default;
    if (p.PadLength != 0) {
        flags |= (Flags)(FlagPushPromisePadded);
    }
    if (p.EndHeaders) {
        flags |= (Flags)(FlagPushPromiseEndHeaders);
    }
    f.startWrite(FramePushPromise, flags, p.StreamID);
    if (p.PadLength != 0) {
        f.writeByte(p.PadLength);
    }
    if (!validStreamID(p.PromiseID) && !f.AllowIllegalWrites) {
        return errStreamID;
    }
    f.writeUint32(p.PromiseID);
    f.wbuf = appendꓸꓸꓸ(f.wbuf, p.BlockFragment);
    f.wbuf = appendꓸꓸꓸ(f.wbuf, padZeros.slice(0, p.PadLength));
    return Ꮡf.endWrite();
}

internal static error WriteRawFrame⁔(/*this*/ ж<Framer> Ꮡf, FrameType t, Flags flags, uint32 streamID, slice<byte> payload) {
    ref var f = ref Ꮡf.DerefOrNull();

    f.startWrite(t, flags, streamID);
    f.writeBytes(payload);
    return Ꮡf.endWrite();
}

internal static (slice<byte> remain, byte b, error err) readByte(slice<byte> p) {
    if (len(p) == 0) {
        return (default, 0, io.ErrUnexpectedEOF);
    }
    return (p[1..], p[0], default);
}

internal static (slice<byte> remain, uint32 v, error err) readUint32(slice<byte> p) {
    if (len(p) < 4) {
        return (default, 0, io.ErrUnexpectedEOF);
    }
    return (p[4..], binary.BigEndian.Uint32(p[..4]), default);
}

partial interface streamEnder {
    bool StreamEnded();
}

partial interface headersEnder {
    bool HeadersEnded();
}

partial interface headersOrContinuation :
    headersEnder
{
    slice<byte> HeaderBlockFragment();
}

partial struct MetaHeadersFrame {
    /*embed*/ public ж<HeadersFrame> HeadersFrame;
    public slice<hpack.HeaderField> Fields;
    public bool Truncated;
}

internal static @string PseudoValue⁔(/*this*/ ref MetaHeadersFrame mh, @string pseudo) {
    foreach (var (_, hf) in range(mh.Fields)) {
        if (!hf.IsPseudo()) {
            return "";
        }
        if (hf.Name[1..] == pseudo) {
            return hf.Value;
        }
    }
    return "";
}

internal static slice<hpack.HeaderField> RegularFields⁔(/*this*/ ref MetaHeadersFrame mh) {
    foreach (var (i, hf) in range(mh.Fields)) {
        if (!hf.IsPseudo()) {
            return mh.Fields.slice(i);
        }
    }
    return default;
}

internal static slice<hpack.HeaderField> PseudoFields⁔(/*this*/ ref MetaHeadersFrame mh) {
    foreach (var (i, hf) in range(mh.Fields)) {
        if (!hf.IsPseudo()) {
            return mh.Fields.slice(0, i);
        }
    }
    return mh.Fields;
}

internal static (PriorityParam p, bool priorityAwareAfter, bool hasIntermediary) rfc9218Priority⁔(/*this*/ ref MetaHeadersFrame mh, bool priorityAware) {
    PriorityParam p = default;
    bool hasIntermediary = default;

    @string s = default;
    foreach (var (_, field) in range(mh.Fields)) {
        if (field.Name == "priority"u8) {
            s = field.Value;
            priorityAware = true;
        }
        if (slices.Contains(slice<@string>(["via", "forwarded", "x-forwarded-for"]), field.Name)) {
            hasIntermediary = true;
        }
    }
    (p, _) = parseRFC9218Priority(s, priorityAware && !hasIntermediary);
    return (p, priorityAware, hasIntermediary);
}

internal static error checkPseudos⁔(/*this*/ ref MetaHeadersFrame mh) {
    bool isRequest = default, isResponse = default;
    var pf = mh.PseudoFields();
    foreach (var (i, hf) in range(pf)) {
        var exprᴛ1 = hf.Name;
        switch (ᐧ) {
        case {} when exprᴛ1 == ":method"u8 || exprᴛ1 == ":path"u8 || exprᴛ1 == ":scheme"u8 || exprᴛ1 == ":authority"u8 || exprᴛ1 == ":protocol"u8: {
            isRequest = true;
            break;
        }
        case {} when exprᴛ1 == ":status"u8: {
            isResponse = true;
            break;
        }
        default: {
            return ((pseudoHeaderError)hf.Name);
        }}

        foreach (var (_, hf2) in range(pf.slice(0, i))) {
            if (hf.Name == hf2.Name) {
                return ((duplicatePseudoHeaderError)hf.Name);
            }
        }
    }
    if (isRequest && isResponse) {
        return errMixPseudoHeaderTypes;
    }
    return default;
}

internal static nint maxHeaderStringLen⁔(/*this*/ ref Framer fr) {
    nint v = (nint)fr.maxHeaderListSize();
    if (v < 0) {
        return 0;
    }
    return v;
}

internal static (Frame, error) readMetaFrame⁔(/*this*/ ж<Framer> Ꮡfr, ж<HeadersFrame> hf) { GoFrame ᒐ = default; try {
    ref var fr = ref Ꮡfr.DerefOrNull();

    if (fr.AllowIllegalReads) {
        return (default, errors.New("illegal use of AllowIllegalReads with ReadMetaHeaders"));
    }
    var mh = Ꮡ(new MetaHeadersFrame(
        HeadersFrame: hf
    ));
    uint32 remainSize = fr.maxHeaderListSize();
    bool sawRegular = default;

    ref var invalid = ref heap<error>(out var Ꮡinvalid);
    var hdec = fr.ReadMetaHeaders;
    hdec.SetEmitEnabled(true);
    hdec.SetMaxStringLength(fr.maxHeaderStringLen());
    var hdecʗ1 = hdec;
    var mhʗ1 = mh;
    hdec.SetEmitFunc([GoFunc("(*Framer).readMetaFrame.func1")] (hpack.HeaderField hfΔ1) => {
        if (VerboseLogs && Ꮡfr.Value.logReads) {
            Ꮡfr.Value.debugReadLoggerf("http2: decoded hpack field %+v", hfΔ1);
        }
        if (!httpguts.ValidHeaderFieldValue(hfΔ1.Value)) {
            Ꮡinvalid.ValueSlot = ((headerFieldValueError)hfΔ1.Name);
        }
        var isPseudo = strings.HasPrefix(hfΔ1.Name, ":");
        if (isPseudo) {
            if (sawRegular) {
                Ꮡinvalid.ValueSlot = errPseudoAfterRegular;
            }
        } else {
            sawRegular = true;
            if (!validWireHeaderFieldName(hfΔ1.Name)) {
                Ꮡinvalid.ValueSlot = ((headerFieldNameError)hfΔ1.Name);
            }
        }

        if (Ꮡinvalid.ValueSlot != nil) {
            hdecʗ1.SetEmitEnabled(false);
            return;
        }

        var size = hfΔ1.Size();
        if (size > remainSize) {
            hdecʗ1.SetEmitEnabled(false);
            mhʗ1.Truncated = true;
            remainSize = 0;
            return;
        }
        remainSize -= size;

        mhʗ1.Fields = append(mhʗ1.Fields, hfΔ1);
    });
    var hdecʗ2 = hdec;
    defer(hdecʗ2.SetEmitFunc, [GoFunc("(*Framer).readMetaFrame.func2")] (hpack.HeaderField hfΔ2) => {
    }, ref ᒐ);

    headersOrContinuation hc = new HeadersFrameжheadersOrContinuation(hf);
    for (;;) {
        var frag = hc.HeaderBlockFragment();

        if ((int64)len(frag) > (int64)(2 * remainSize)) {
            if (VerboseLogs) {
                log.Printf("http2: header list too large");
            }
            return (new MetaHeadersFrameжFrame(mh), ((ConnectionError)(uint32)ErrCodeProtocol));
        }

        if (invalid != nil) {
            if (VerboseLogs) {
                log.Printf("http2: invalid header: %v", invalid);
            }
            return (new MetaHeadersFrameжFrame(mh), ((ConnectionError)(uint32)ErrCodeProtocol));
        }

        {
            var (_, err) = hdec.Write(frag); if (err != nil) {
                return (new MetaHeadersFrameжFrame(mh), ((ConnectionError)(uint32)ErrCodeCompression));
            }
        }

        if (hc.HeadersEnded()) {
            break;
        }
        {
            var (f, err) = Ꮡfr.ReadFrame(); if (err != nil) {
                return (default, err);
            } else {
                hc = new ContinuationFrameжheadersOrContinuation(f._<ж<ContinuationFrame>>());
            }
        }
    }

    mh.HeadersFrame.headerFragBuf = default;
    mh.HeadersFrame.of(HeadersFrame.ᏑFrameHeader).invalidate();

    {
        var err = hdec.Close(); if (err != nil) {
            return (new MetaHeadersFrameжFrame(mh), ((ConnectionError)(uint32)ErrCodeCompression));
        }
    }
    if (invalid != nil) {
        fr.errDetail = invalid;
        if (VerboseLogs) {
            log.Printf("http2: invalid header: %v", invalid);
        }
        return (default, new StreamError(mh.StreamID, ErrCodeProtocol, invalid));
    }
    {
        var err = mh.checkPseudos(); if (err != nil) {
            fr.errDetail = err;
            if (VerboseLogs) {
                log.Printf("http2: invalid pseudo headers: %v", err);
            }
            return (default, new StreamError(mh.StreamID, ErrCodeProtocol, err));
        }
    }
    return (new MetaHeadersFrameжFrame(mh), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static @string summarizeFrame(Frame f) {
    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    f.Header().writeDebug(Ꮡbuf);
    switch (f.type()) {
    case ж<SettingsFrame> fΔ1: {
        nint n = 0;
        fΔ1.ForeachSetting([GoFunc("summarizeFrame.func1")] (Setting s) => {
            n++;
            if (n == 1) {
                Ꮡbuf.Value.WriteString(", settings:");
            }
            fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " %v=%v,"u8, s.ID, s.Val);
            return default;
        });
        if (n > 0) {
            buf.Truncate(buf.Len() - 1);
        }
        break;
    }
    case ж<DataFrame> fΔ1: {
        var data = fΔ1.Data();
        const nint max = 256;
        if (len(data) > max) {
            data = data[..(int)(max)];
        }
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " data=%q"u8, data);
        if (len(fΔ1.Data()) > max) {
            fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " (%d bytes omitted)"u8, len(fΔ1.Data()) - max);
        }
        break;
    }
    case ж<WindowUpdateFrame> fΔ1: {
        if (fΔ1.StreamID == 0) {
            buf.WriteString(" (conn)");
        }
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " incr=%v"u8, fΔ1.Increment);
        break;
    }
    case ж<PingFrame> fΔ1: {
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " ping=%q"u8, fΔ1.Data[..]);
        break;
    }
    case ж<GoAwayFrame> fΔ1: {
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " LastStreamID=%v ErrCode=%v Debug=%q"u8,
            fΔ1.LastStreamID, fΔ1.ErrCode, fΔ1.debugData);
        break;
    }
    case ж<RSTStreamFrame> fΔ1: {
        fmt.Fprintf(new bytes_BufferжWriter(Ꮡbuf), " ErrCode=%v"u8, fΔ1.ErrCode);
        break;
    }}
    return Ꮡbuf.String();
}

} // end http2_package
