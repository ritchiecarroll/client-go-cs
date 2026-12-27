// Copyright 2009 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using tls = crypto.tls_package;
using json = encoding.json_package;
using errors = errors_package;
using io = io_package;
using net = net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using sync = sync_package;
using time = time_package;
using crypto;
using encoding;
using go.net;

partial class websocket_package {

public static UntypedInt ProtocolVersionHybi13 => 13;
public static UntypedInt ProtocolVersionHybi => /* ProtocolVersionHybi13 */ 13;
public static readonly @string SupportedProtocolVersion = "13"u8;
public static UntypedInt ContinuationFrame => 0;
public static UntypedInt TextFrame => 1;
public static UntypedInt BinaryFrame => 2;
public static UntypedInt CloseFrame => 8;
public static UntypedInt PingFrame => 9;
public static UntypedInt PongFrame => 10;
public static UntypedInt UnknownFrame => 255;
public static UntypedInt DefaultMaxPayloadBytes => /* 32 << 20 */ 33554432;

partial struct ProtocolError {
    public @string ErrorString;
}

internal static @string Error⁔(/*this*/ ref ProtocolError err) { return err.ErrorString; }

public static ж<ProtocolError> ErrBadProtocolVersion = Ꮡ(new ProtocolError("bad protocol version"));
public static ж<ProtocolError> ErrBadScheme = Ꮡ(new ProtocolError("bad scheme"));
public static ж<ProtocolError> ErrBadStatus = Ꮡ(new ProtocolError("bad status"));
public static ж<ProtocolError> ErrBadUpgrade = Ꮡ(new ProtocolError("missing or bad upgrade"));
public static ж<ProtocolError> ErrBadWebSocketOrigin = Ꮡ(new ProtocolError("missing or bad WebSocket-Origin"));
public static ж<ProtocolError> ErrBadWebSocketLocation = Ꮡ(new ProtocolError("missing or bad WebSocket-Location"));
public static ж<ProtocolError> ErrBadWebSocketProtocol = Ꮡ(new ProtocolError("missing or bad WebSocket-Protocol"));
public static ж<ProtocolError> ErrBadWebSocketVersion = Ꮡ(new ProtocolError("missing or bad WebSocket Version"));
public static ж<ProtocolError> ErrChallengeResponse = Ꮡ(new ProtocolError("mismatch challenge/response"));
public static ж<ProtocolError> ErrBadFrame = Ꮡ(new ProtocolError("bad frame"));
public static ж<ProtocolError> ErrBadFrameBoundary = Ꮡ(new ProtocolError("not on frame boundary"));
public static ж<ProtocolError> ErrNotWebSocket = Ꮡ(new ProtocolError("not websocket protocol"));
public static ж<ProtocolError> ErrBadRequestMethod = Ꮡ(new ProtocolError("bad method"));
public static ж<ProtocolError> ErrNotSupported = Ꮡ(new ProtocolError("not supported"));

public static error ErrFrameTooLarge = errors.New("websocket: frame payload size exceeds limit");

partial struct Addr {
    /*embed*/ public ж<go.net.url_package.URL> URL;
}

internal static @string Network⁔(/*this*/ ref Addr addr) { return "websocket"; }

partial struct Config {
    public ж<url.URL> Location;
    public ж<url.URL> Origin;
    public slice<@string> Protocol;
    public nint Version;
    public ж<tls.Config> TlsConfig;
    public http.Header Header;
    public ж<net.Dialer> Dialer;
    internal map<@string, @string> handshakeData;
}

partial interface serverHandshaker {
    (nint code, error err) ReadHandshake(ж<bufio.Reader> buf, ж<http.Request> req);
    error /*err*/ AcceptHandshake(ж<bufio.Writer> buf);
    ж<Conn> /*conn*/ NewServerConn(ж<bufio.ReadWriter> buf, io.ReadWriteCloser rwc, ж<http.Request> request);
}

public partial interface frameReader :
    io.Reader
{
    byte PayloadType();
    io.Reader HeaderReader();
    io.Reader TrailerReader();
    nint Len();
}

partial interface frameReaderFactory {
    (frameReader r, error err) NewFrameReader();
}

public partial interface frameWriter :
    io.WriteCloser
{
}

partial interface frameWriterFactory {
    (frameWriter w, error err) NewFrameWriter(byte payloadType);
}

partial interface frameHandler {
    (frameReader r, error err) HandleFrame(frameReader frame);
    error /*err*/ WriteClose(nint status);
}

partial struct Conn {
    internal ж<Config> config;
    internal ж<http.Request> request;
    internal ж<bufio.ReadWriter> buf;
    internal io.ReadWriteCloser rwc;
    internal sync.Mutex rio;
    /*embed*/ internal frameReaderFactory frameReaderFactory;
    /*embed*/ internal frameReader frameReader;
    internal sync.Mutex wio;
    /*embed*/ internal frameWriterFactory frameWriterFactory;
    /*embed*/ internal frameHandler frameHandler;
    public byte PayloadType;
    internal nint defaultCloseStatus;
    public nint MaxPayloadBytes;
}

// Go method set entry for the promoted 'frameReader.HeaderReader()' - provided ONLY by the embedded
// interface field in *Conn's method set; see the pointer-only satisfaction record.
internal static io.Reader HeaderReader⁔(/*this*/ Conn recvᴛ) => recvᴛ.frameReader.HeaderReader();

// Go method set entry for the promoted 'frameReader.Len()' - provided ONLY by the embedded
// interface field in *Conn's method set; see the pointer-only satisfaction record.
internal static nint Len⁔(/*this*/ Conn recvᴛ) => recvᴛ.frameReader.Len();

// Go method set entry for the promoted 'frameReader.TrailerReader()' - provided ONLY by the embedded
// interface field in *Conn's method set; see the pointer-only satisfaction record.
internal static io.Reader TrailerReader⁔(/*this*/ Conn recvᴛ) => recvᴛ.frameReader.TrailerReader();

internal static (nint n, error err) Read⁔(/*this*/ ж<Conn> Ꮡws, slice<byte> msg) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var ws = ref Ꮡws.DerefOrNull();

    ws.rio.Lock();
    defer(Ꮡws.Ꮡrio.Unlock, ref ᒐ);
again:
    if (ws.frameReader == nil) {
        var (frame, errΔ1) = ws.frameReaderFactory.NewFrameReader();
        if (errΔ1 != nil) {
            (n, err) = (0, errΔ1); goto ᒐdone;
        }
        (ws.frameReader, errΔ1) = ws.frameHandler.HandleFrame(frame);
        if (errΔ1 != nil) {
            (n, err) = (0, errΔ1); goto ᒐdone;
        }
        if (ws.frameReader == nil) {
            goto again;
        }
    }
    (n, err) = ws.frameReader.Read(msg);
    if (AreEqual(err, io.EOF)) {
        var trailer = ws.frameReader.TrailerReader(); if (trailer != nil) {
            io.Copy(io.Discard, trailer);
        }
        ws.frameReader = default;
        goto again;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static (nint n, error err) Write⁔(/*this*/ ж<Conn> Ꮡws, slice<byte> msg) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var ws = ref Ꮡws.DerefOrNull();

    ws.wio.Lock();
    defer(Ꮡws.Ꮡwio.Unlock, ref ᒐ);
    (var w, err) = ws.frameWriterFactory.NewFrameWriter(ws.PayloadType);
    if (err != nil) {
        (n, err) = (0, err); goto ᒐdone;
    }
    (n, err) = w.Write(msg);
    w.Close();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static partial error Close⁔(/*this*/ ref Conn ws) {
    var err = ws.frameHandler.WriteClose(ws.defaultCloseStatus);
    var err1 = ws.rwc.Close();
    if (err != nil) {
        return err;
    }
    return err1;
}

internal static bool IsClientConn⁔(/*this*/ ref Conn ws) { return ws.request == nil; }

internal static bool IsServerConn⁔(/*this*/ ref Conn ws) { return ws.request != nil; }

internal static net.Addr LocalAddr⁔(/*this*/ ref Conn ws) {
    if (ws.IsClientConn()) {
        return new AddrжAddr(Ꮡ(new Addr(ws.config.Origin)));
    }
    return new AddrжAddr(Ꮡ(new Addr(ws.config.Location)));
}

internal static net.Addr RemoteAddr⁔(/*this*/ ref Conn ws) {
    if (ws.IsClientConn()) {
        return new AddrжAddr(Ꮡ(new Addr(ws.config.Location)));
    }
    return new AddrжAddr(Ꮡ(new Addr(ws.config.Origin)));
}

internal static error errSetDeadline = errors.New("websocket: cannot set deadline: not using a net.Conn");

internal static partial error SetDeadline⁔(/*this*/ ref Conn ws, time.Time t) {
    var (conn, ok) = ws.rwc._<net.Conn>(ᐧ); if (ok) {
        return conn.SetDeadline(t);
    }
    return errSetDeadline;
}

internal static partial error SetReadDeadline⁔(/*this*/ ref Conn ws, time.Time t) {
    var (conn, ok) = ws.rwc._<net.Conn>(ᐧ); if (ok) {
        return conn.SetReadDeadline(t);
    }
    return errSetDeadline;
}

internal static partial error SetWriteDeadline⁔(/*this*/ ref Conn ws, time.Time t) {
    var (conn, ok) = ws.rwc._<net.Conn>(ᐧ); if (ok) {
        return conn.SetWriteDeadline(t);
    }
    return errSetDeadline;
}

internal static ж<Config> Config⁔(/*this*/ ref Conn ws) { return ws.config; }

internal static ж<http.Request> Request⁔(/*this*/ ref Conn ws) { return ws.request; }

partial struct Codec {
    public Func<any, (slice<byte> data, byte payloadType, error err)> Marshal;
    public Func<slice<byte>, byte, any, error> Unmarshal;
}

internal static error /*err*/ Send⁔(/*this*/ Codec cd, ж<Conn> Ꮡws, any v) { error err = default; GoFrame ᒐ = default; try {
    ref var ws = ref Ꮡws.DerefOrNull();

    (var data, var payloadType, err) = cd.Marshal(v);
    if (err != nil) {
        goto ᒐdone;
    }
    ws.wio.Lock();
    defer(Ꮡws.Ꮡwio.Unlock, ref ᒐ);
    (var w, err) = ws.frameWriterFactory.NewFrameWriter(payloadType);
    if (err != nil) {
        goto ᒐdone;
    }
    (_, err) = w.Write(data);
    w.Close();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static error /*err*/ Receive⁔(/*this*/ Codec cd, ж<Conn> Ꮡws, any v) { error err = default; GoFrame ᒐ = default; try {
    ref var ws = ref Ꮡws.DerefOrNull();

    ws.rio.Lock();
    defer(Ꮡws.Ꮡrio.Unlock, ref ᒐ);
    if (ws.frameReader != nil) {
        (_, err) = io.Copy(io.Discard, ws.frameReader);
        if (err != nil) {
            goto ᒐdone;
        }
        ws.frameReader = default;
    }
again:
    (var frame, err) = ws.frameReaderFactory.NewFrameReader();
    if (err != nil) {
        goto ᒐdone;
    }
    (frame, err) = ws.frameHandler.HandleFrame(frame);
    if (err != nil) {
        goto ᒐdone;
    }
    if (frame == nil) {
        goto again;
    }
    nint maxPayloadBytes = ws.MaxPayloadBytes;
    if (maxPayloadBytes == 0) {
        maxPayloadBytes = DefaultMaxPayloadBytes;
    }
    var (hf, ok) = frame._<ж<hybiFrameReader>>(ᐧ); if (ok && hf.header.Length > (int64)maxPayloadBytes) {
        ws.frameReader = frame;
        err = ErrFrameTooLarge; goto ᒐdone;
    }
    var payloadType = frame.PayloadType();
    (var data, err) = io.ReadAll(frame);
    if (err != nil) {
        goto ᒐdone;
    }
    err = cd.Unmarshal(data, payloadType, v);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static (slice<byte> msg, byte payloadType, error err) marshal(any v) {
    switch (v.type()) {
    case @string data: {
        return (slice<byte>(data), TextFrame, default);
    }
    case slice<byte> data: {
        return (data, BinaryFrame, default);
    }}
    return (default, UnknownFrame, new ProtocolErrorжerror(ErrNotSupported));
}

internal static error /*err*/ unmarshal(slice<byte> msg, byte payloadType, any v) {
    switch (v.type()) {
    case ж<@string> data: {
        data.Value = (@string)msg;
        return default;
    }
    case ж<slice<byte>> data: {
        data.ValueSlot = msg;
        return default;
    }}
    return new ProtocolErrorжerror(ErrNotSupported);
}

public static readonly ж<Codec> ᏑMessage = new StaticBox<Codec>(new Codec(marshal, unmarshal));
public static ref Codec Message => ref ((StaticBox<Codec>)ᏑMessage).ValueSlot;

internal static (slice<byte> msg, byte payloadType, error err) jsonMarshal(any v) {
    slice<byte> msg = default;
    error err = default;

    (msg, err) = json.Marshal(v);
    return (msg, TextFrame, err);
}

internal static error /*err*/ jsonUnmarshal(slice<byte> msg, byte payloadType, any v) {
    return json.Unmarshal(msg, v);
}

public static readonly ж<Codec> ᏑJSON = new StaticBox<Codec>(new Codec(jsonMarshal, jsonUnmarshal));
public static ref Codec JSON => ref ((StaticBox<Codec>)ᏑJSON).ValueSlot;

} // end websocket_package
