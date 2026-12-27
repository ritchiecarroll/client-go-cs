// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using bytes = bytes_package;
using rand = crypto.rand_package;
using sha1 = crypto.sha1_package;
using base64 = encoding.base64_package;
using binary = encoding.binary_package;
using fmt = fmt_package;
using io = io_package;
using http = go.net.http_package;
using url = go.net.url_package;
using strings = strings_package;
using crypto;
using encoding;
using go.net;
using hash = hash_package;

partial class websocket_package {

internal static readonly @string websocketGUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"u8;
internal static UntypedInt closeStatusNormal => 1000;
internal static UntypedInt closeStatusGoingAway => 1001;
internal static UntypedInt closeStatusProtocolError => 1002;
internal static UntypedInt closeStatusUnsupportedData => 1003;
internal static UntypedInt closeStatusFrameTooLarge => 1004;
internal static UntypedInt closeStatusNoStatusRcvd => 1005;
internal static UntypedInt closeStatusAbnormalClosure => 1006;
internal static UntypedInt closeStatusBadMessageData => 1007;
internal static UntypedInt closeStatusPolicyViolation => 1008;
internal static UntypedInt closeStatusTooBigData => 1009;
internal static UntypedInt closeStatusExtensionMismatch => 1010;
internal static UntypedInt maxControlFramePayloadLength => 125;

public static ж<ProtocolError> ErrBadMaskingKey = Ꮡ(new ProtocolError("bad masking key"));
public static ж<ProtocolError> ErrBadPongMessage = Ꮡ(new ProtocolError("bad pong message"));
public static ж<ProtocolError> ErrBadClosingStatus = Ꮡ(new ProtocolError("bad closing status"));
public static ж<ProtocolError> ErrUnsupportedExtensions = Ꮡ(new ProtocolError("unsupported extensions"));
public static ж<ProtocolError> ErrNotImplemented = Ꮡ(new ProtocolError("not implemented"));
[GoLazy] partial class lazyᴛhandshakeHeader { internal static map<@string, bool> handshakeHeader = new map<@string, bool>{
    ["Host"] = true,
    ["Upgrade"] = true,
    ["Connection"] = true,
    ["Sec-Websocket-Key"] = true,
    ["Sec-Websocket-Origin"] = true,
    ["Sec-Websocket-Version"] = true,
    ["Sec-Websocket-Protocol"] = true,
    ["Sec-Websocket-Accept"] = true
}; }

partial struct hybiFrameHeader {
    public bool Fin;
    public array<bool> Rsv = new(3);
    public byte OpCode;
    public int64 Length;
    public slice<byte> MaskingKey;
    internal ж<bytes.Buffer> data;
}

partial struct hybiFrameReader {
    internal io.Reader reader;
    internal hybiFrameHeader header;
    internal int64 pos;
    internal nint length;
}

internal static (nint n, error err) Read⁔(/*this*/ ref hybiFrameReader frame, slice<byte> msg) {
    nint n = default;
    error err = default;

    (n, err) = frame.reader.Read(msg);
    if (frame.header.MaskingKey != nil) {
        for (nint i = 0; i < n; i++) {
            msg[i] = (byte)(msg[i] ^ frame.header.MaskingKey[(nint)(frame.pos % 4)]);
            frame.pos++;
        }
    }
    return (n, err);
}

internal static byte PayloadType⁔(/*this*/ ref hybiFrameReader frame) { return frame.header.OpCode; }

internal static io.Reader HeaderReader⁔(/*this*/ ref hybiFrameReader frame) {
    if (frame.header.data == nil) {
        return default;
    }
    if (frame.header.data.Len() == 0) {
        return default;
    }
    return new bytes_BufferжReader(frame.header.data);
}

internal static io.Reader TrailerReader⁔(/*this*/ ref hybiFrameReader frame) { return default; }

internal static nint /*n*/ Len⁔(/*this*/ ref hybiFrameReader frame) { return frame.length; }

partial struct hybiFrameReaderFactory {
    /*embed*/ public ж<bufio_package.Reader> Reader;
}

internal static (frameReader frame, error err) NewFrameReader⁔(/*this*/ hybiFrameReaderFactory buf) {
    frameReader frame = default;
    error err = default;

    var hybiFrame = @new<hybiFrameReader>();
    frame = new hybiFrameReaderжframeReader(hybiFrame);
    slice<byte> header = default;
    byte b = default;
    (b, err) = buf.Reader.ReadByte();
    if (err != nil) {
        return (frame, err);
    }
    header = append(header, b);
    hybiFrame.header.Fin = ((byte)((header[0] >> 7) & 1)) != 0;
    for (nint i = 0; i < 3; i++) {
        nuint j = (nuint)(6 - i);
        hybiFrame.header.Rsv[i] = ((byte)((header[0].Rsh(j)) & 1)) != 0;
    }
    hybiFrame.header.OpCode = (byte)(header[0] & 0x0f);

    (b, err) = buf.Reader.ReadByte();
    if (err != nil) {
        return (frame, err);
    }
    header = append(header, b);
    var mask = ((byte)(b & 0x80)) != 0;
    b &= (byte)(0x7f);
    nint lengthFields = 0;
    switch (ᐧ) {
    case {} when b is <= 125: {
        hybiFrame.header.Length = (int64)b;
        break;
    }
    case {} when b is 126: {
        lengthFields = 2;
        break;
    }
    case {} when b is 127: {
        lengthFields = 8;
        break;
    }}

    for (nint i = 0; i < lengthFields; i++) {
        (b, err) = buf.Reader.ReadByte();
        if (err != nil) {
            return (frame, err);
        }
        if (lengthFields == 8 && i == 0) {
            b &= (byte)(0x7f);
        }
        header = append(header, b);
        hybiFrame.header.Length = hybiFrame.header.Length * 256 + (int64)b;
    }
    if (mask) {
        for (nint i = 0; i < 4; i++) {
            (b, err) = buf.Reader.ReadByte();
            if (err != nil) {
                return (frame, err);
            }
            header = append(header, b);
            hybiFrame.header.MaskingKey = append(hybiFrame.header.MaskingKey, b);
        }
    }
    hybiFrame.reader = io.LimitReader(new bufio_ReaderжReader(buf.Reader), hybiFrame.header.Length);
    hybiFrame.header.data = bytes.NewBuffer(header);
    hybiFrame.length = len(header) + (nint)hybiFrame.header.Length;
    return (frame, err);
}

partial struct hybiFrameWriter {
    internal ж<bufio.Writer> writer;
    internal ж<hybiFrameHeader> header;
}

internal static (nint n, error err) Write⁔(/*this*/ ref hybiFrameWriter frame, slice<byte> msg) {
    error err = default;

    slice<byte> header = default;
    byte b = default;
    if (frame.header.Fin) {
        b |= (byte)(0x80);
    }
    for (nint i = 0; i < 3; i++) {
        if (frame.header.Rsv[i]) {
            nuint j = (nuint)(6 - i);
            b |= (byte)(((byte)1).Lsh(j));
        }
    }
    b |= (byte)(frame.header.OpCode);
    header = append(header, b);
    if (frame.header.MaskingKey != nil) {
        b = 0x80;
    } else {
        b = 0;
    }
    nint lengthFields = 0;
    nint length = len(msg);
    switch (ᐧ) {
    case {} when length is <= 125: {
        b |= (byte)((byte)length);
        break;
    }
    case {} when length is < 65536: {
        b |= (byte)(126);
        lengthFields = 2;
        break;
    }
    default: {
        b |= (byte)(127);
        lengthFields = 8;
        break;
    }}

    header = append(header, b);
    for (nint i = 0; i < lengthFields; i++) {
        nuint j = (nuint)((lengthFields - i - 1) * 8);
        b = (byte)((length.Rsh(j)) & 0xff);
        header = append(header, b);
    }
    if (frame.header.MaskingKey != nil) {
        if (len(frame.header.MaskingKey) != 4) {
            return (0, new ProtocolErrorжerror(ErrBadMaskingKey));
        }
        header = appendꓸꓸꓸ(header, frame.header.MaskingKey);
        frame.writer.Write(header);
        var data = new slice<byte>(length);
        foreach (var i in range(len(data))) {
            data[i] = (byte)(msg[i] ^ frame.header.MaskingKey[i % 4]);
        }
        frame.writer.Write(data);
        err = frame.writer.Flush();
        return (length, err);
    }
    frame.writer.Write(header);
    frame.writer.Write(msg);
    err = frame.writer.Flush();
    return (length, err);
}

internal static error Close⁔(/*this*/ ref hybiFrameWriter frame) { return default; }

partial struct hybiFrameWriterFactory {
    /*embed*/ public ж<bufio_package.Writer> Writer;
    internal bool needMaskingKey;
}

internal static (frameWriter frame, error err) NewFrameWriter⁔(/*this*/ hybiFrameWriterFactory buf, byte payloadType) {
    error err = default;

    var frameHeader = Ꮡ(new hybiFrameHeader(Fin: true, OpCode: payloadType));
    if (buf.needMaskingKey) {
        (frameHeader.MaskingKey, err) = generateMaskingKey();
        if (err != nil) {
            return (default, err);
        }
    }
    return (new hybiFrameWriterжframeWriter(Ꮡ(new hybiFrameWriter(writer: buf.Writer, header: frameHeader))), default);
}

partial struct hybiFrameHandler {
    internal ж<Conn> conn;
    internal byte payloadType;
}

internal static (frameReader, error) HandleFrame⁔(/*this*/ ж<hybiFrameHandler> Ꮡhandler, frameReader frame) {
    ref var handler = ref Ꮡhandler.DerefOrNull();

    if (handler.conn.IsServerConn()) {
        if (frame._<frameReader, ж<hybiFrameReader>>().header.MaskingKey == nil) {
            Ꮡhandler.WriteClose(closeStatusProtocolError);
            return (default, io.EOF);
        }
    } else {
        if (frame._<frameReader, ж<hybiFrameReader>>().header.MaskingKey != nil) {
            Ꮡhandler.WriteClose(closeStatusProtocolError);
            return (default, io.EOF);
        }
    }
    var header = frame.HeaderReader(); if (header != nil) {
        io.Copy(io.Discard, header);
    }
    switch (frame.PayloadType()) {
    case var ᴛ when ᴛ == ContinuationFrame: {
        frame._<frameReader, ж<hybiFrameReader>>().header.OpCode = handler.payloadType;
        break;
    }
    case var ᴛ when ᴛ == TextFrame || ᴛ == BinaryFrame: {
        handler.payloadType = frame.PayloadType();
        break;
    }
    case var ᴛ when ᴛ == CloseFrame: {
        return (default, io.EOF);
    }
    case var ᴛ when ᴛ == PingFrame || ᴛ == PongFrame: {
        var b = new slice<byte>(maxControlFramePayloadLength);
        var (n, err) = io.ReadFull(frame, b);
        if (err != nil && !AreEqual(err, io.EOF) && !AreEqual(err, io.ErrUnexpectedEOF)) {
            return (default, err);
        }
        io.Copy(io.Discard, frame);
        if (frame.PayloadType() == PingFrame) {
            var (_, errΔ1) = Ꮡhandler.WritePong(b.slice(0, n)); if (errΔ1 != nil) {
                return (default, errΔ1);
            }
        }
        return (default, default);
    }}

    return (frame, default);
}

internal static error /*err*/ WriteClose⁔(/*this*/ ж<hybiFrameHandler> Ꮡhandler, nint status) { error err = default; GoFrame ᒐ = default; try {
    ref var handler = ref Ꮡhandler.DerefOrNull();

    handler.conn.Ꮡwio.Lock();
    defer(Ꮡhandler.Value.conn.Ꮡwio.Unlock, ref ᒐ);
    (var w, err) = handler.conn.frameWriterFactory.NewFrameWriter(CloseFrame);
    if (err != nil) {
        goto ᒐdone;
    }
    var msg = new slice<byte>(2);
    binary.BigEndian.PutUint16(msg, (uint16)status);
    (_, err) = w.Write(msg);
    w.Close();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static (nint n, error err) WritePong⁔(/*this*/ ж<hybiFrameHandler> Ꮡhandler, slice<byte> msg) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var handler = ref Ꮡhandler.DerefOrNull();

    handler.conn.Ꮡwio.Lock();
    defer(Ꮡhandler.Value.conn.Ꮡwio.Unlock, ref ᒐ);
    (var w, err) = handler.conn.frameWriterFactory.NewFrameWriter(PongFrame);
    if (err != nil) {
        (n, err) = (0, err); goto ᒐdone;
    }
    (n, err) = w.Write(msg);
    w.Close();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static ж<Conn> newHybiConn(ж<Config> config, ж<bufio.ReadWriter> Ꮡbuf, io.ReadWriteCloser rwc, ж<http.Request> request) {
    ref var buf = ref Ꮡbuf.DerefOrNull();

    if (Ꮡbuf == nil) {
        var br = bufio.NewReader(rwc);
        var bw = bufio.NewWriter(rwc);
        Ꮡbuf = bufio.NewReadWriter(br, bw); buf = ref Ꮡbuf.DerefOrNull();
    }
    var ws = Ꮡ(new Conn(config: config, request: request, buf: Ꮡbuf, rwc: rwc,
        frameReaderFactory: new hybiFrameReaderFactory(buf.Reader),
        frameWriterFactory: new hybiFrameWriterFactory(
            buf.Writer, request == nil),
        PayloadType: TextFrame,
        defaultCloseStatus: closeStatusNormal));
    ws.frameHandler = new hybiFrameHandlerжframeHandler(Ꮡ(new hybiFrameHandler(conn: ws)));
    return ws;
}

internal static (slice<byte> maskingKey, error err) generateMaskingKey() {
    slice<byte> maskingKey = default;
    error err = default;

    maskingKey = new slice<byte>(4);
    (_, err) = io.ReadFull(rand.Reader, maskingKey); if (err != nil) {
        return (maskingKey, err);
    }
    return (maskingKey, err);
}

internal static slice<byte> /*nonce*/ generateNonce() {
    slice<byte> nonce = default;

    var key = new slice<byte>(16);
    var (_, err) = io.ReadFull(rand.Reader, key); if (err != nil) {
        throw panic(err);
    }
    nonce = new slice<byte>(24);
    base64.StdEncoding.Encode(nonce, key);
    return nonce;
}

internal static @string removeZone(@string host) {
    if (!strings.HasPrefix(host, "[")) {
        return host;
    }
    nint i = strings.LastIndex(host, "]");
    if (i < 0) {
        return host;
    }
    nint j = strings.LastIndex(host.slice(0, i), "%");
    if (j < 0) {
        return host;
    }
    return host.slice(0, j) + host.slice(i);
}

internal static partial (slice<byte> expected, error err) getNonceAccept(slice<byte> nonce) {
    slice<byte> expected = default;
    error err = default;

    var h = sha1.New();
    (_, err) = h.Write(nonce); if (err != nil) {
        return (expected, err);
    }
    (_, err) = h.Write(slice<byte>(websocketGUID)); if (err != nil) {
        return (expected, err);
    }
    expected = new slice<byte>(28);
    var evalᴛ1 = h.Sum(default);
    base64.StdEncoding.Encode(expected, evalᴛ1);
    return (expected, err);
}

internal static error /*err*/ hybiClientHandshake(ref Config config, ж<bufio.Reader> br, ж<bufio.Writer> Ꮡbw) { error err = default; GoFrame ᒐ = default; try {
    ref var bw = ref Ꮡbw.DerefOrNull();

    bw.WriteString("GET "u8 + config.Location.RequestURI() + " HTTP/1.1\r\n"u8);

    bw.WriteString("Host: "u8 + removeZone(config.Location.Host) + "\r\n"u8);
    bw.WriteString("Upgrade: websocket\r\n");
    bw.WriteString("Connection: Upgrade\r\n");
    var nonce = generateNonce();
    if (config.handshakeData != nil) {
        nonce = slice<byte>(config.handshakeData["key"]);
    }
    bw.WriteString("Sec-WebSocket-Key: "u8 + ((sstring)nonce) + "\r\n"u8);
    bw.WriteString("Origin: "u8 + strings.ToLower(config.Origin.String()) + "\r\n"u8);

    if (config.Version != ProtocolVersionHybi13) {
        err = new ProtocolErrorжerror(ErrBadProtocolVersion); goto ᒐdone;
    }

    bw.WriteString("Sec-WebSocket-Version: "u8 + fmt.Sprintf("%d"u8, config.Version) + "\r\n"u8);
    if (len(config.Protocol) > 0) {
        bw.WriteString("Sec-WebSocket-Protocol: "u8 + strings.Join(config.Protocol, ", ") + "\r\n"u8);
    }
    err = config.Header.WriteSubset(new bufio_WriterжWriter(Ꮡbw), handshakeHeader);
    if (err != nil) {
        goto ᒐdone;
    }

    bw.WriteString("\r\n");
    err = bw.Flush(); if (err != nil) {
        goto ᒐdone;
    }

    (var resp, err) = http.ReadResponse(br, Ꮡ(new http.Request(Method: "GET")));
    if (err != nil) {
        goto ᒐdone;
    }
    deferᶠ(resp.Body.Close, ref ᒐ);
    if (resp.StatusCode != 101) {
        err = new ProtocolErrorжerror(ErrBadStatus); goto ᒐdone;
    }
    if (strings.ToLower(resp.Header.Get("Upgrade")) != "websocket"u8 || strings.ToLower(resp.Header.Get("Connection")) != "upgrade"u8) {
        err = new ProtocolErrorжerror(ErrBadUpgrade); goto ᒐdone;
    }
    (var expectedAccept, err) = getNonceAccept(nonce);
    if (err != nil) {
        goto ᒐdone;
    }
    if (resp.Header.Get("Sec-WebSocket-Accept") != ((@string)expectedAccept)) {
        err = new ProtocolErrorжerror(ErrChallengeResponse); goto ᒐdone;
    }
    if (resp.Header.Get("Sec-WebSocket-Extensions") != ""u8) {
        err = new ProtocolErrorжerror(ErrUnsupportedExtensions); goto ᒐdone;
    }
    @string offeredProtocol = resp.Header.Get("Sec-WebSocket-Protocol");
    if (offeredProtocol != ""u8) {
        var protocolMatched = false;
        for (nint i = 0; i < len(config.Protocol); i++) {
            if (config.Protocol[i] == offeredProtocol) {
                protocolMatched = true;
                break;
            }
        }
        if (!protocolMatched) {
            err = new ProtocolErrorжerror(ErrBadWebSocketProtocol); goto ᒐdone;
        }
        config.Protocol = [offeredProtocol];
    }

    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static ж<Conn> newHybiClientConn(ж<Config> config, ж<bufio.ReadWriter> buf, io.ReadWriteCloser rwc) {
    return newHybiConn(config, buf, rwc, nil);
}

partial struct hybiServerHandshaker {
    /*embed*/ public ж<Config> Config;
    internal slice<byte> accept;
}

internal static (nint code, error err) ReadHandshake⁔(/*this*/ ref hybiServerHandshaker c, ж<bufio.Reader> buf, ж<http.Request> Ꮡreq) {
    error err = default;
    ref var req = ref Ꮡreq.DerefOrNull();

    c.Version = ProtocolVersionHybi13;
    if (req.Method != "GET"u8) {
        return (http.StatusMethodNotAllowed, new ProtocolErrorжerror(ErrBadRequestMethod));
    }

    if (strings.ToLower(req.Header.Get("Upgrade")) != "websocket"u8 || !strings.Contains(strings.ToLower(req.Header.Get("Connection")), "upgrade")) {
        return (http.StatusBadRequest, new ProtocolErrorжerror(ErrNotWebSocket));
    }

    @string key = req.Header.Get("Sec-Websocket-Key");
    if (key == ""u8) {
        return (http.StatusBadRequest, new ProtocolErrorжerror(ErrChallengeResponse));
    }
    @string version = req.Header.Get("Sec-Websocket-Version");
    switch (ᐧ) {
    case {} when version == "13"u8: {
        c.Version = ProtocolVersionHybi13;
        break;
    }
    default: {
        return (http.StatusBadRequest, new ProtocolErrorжerror(ErrBadWebSocketVersion));
    }}

    @string scheme = default;
    if (req.TLS != nil) {
        scheme = "wss";
    } else {
        scheme = "ws";
    }
    var evalᴛ1 = req.URL.RequestURI();
    (c.Location, err) = url.ParseRequestURI(scheme + "://"u8 + req.Host + evalᴛ1);
    if (err != nil) {
        return (http.StatusBadRequest, err);
    }
    @string protocol = strings.TrimSpace(req.Header.Get("Sec-Websocket-Protocol"));
    if (protocol != ""u8) {
        var protocols = strings.Split(protocol, ",");
        for (nint i = 0; i < len(protocols); i++) {
            var evalᴛ2 = strings.TrimSpace(protocols[i]);
            c.Protocol = append(c.Protocol, evalᴛ2);
        }
    }
    (c.accept, err) = getNonceAccept(slice<byte>(key));
    if (err != nil) {
        return (http.StatusInternalServerError, err);
    }
    return (http.StatusSwitchingProtocols, default);
}

public static (ж<url.URL>, error) Origin(ж<Config> Ꮡconfig, ж<http.Request> Ꮡreq) {
    ref var config = ref Ꮡconfig.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    @string origin = default;
    switch (config.Version) {
    case var ᴛ when ᴛ == ProtocolVersionHybi13: {
        origin = req.Header.Get("Origin");
        break;
    }}

    if (origin == ""u8) {
        return (default, default);
    }
    return url.ParseRequestURI(origin);
}

internal static error /*err*/ AcceptHandshake⁔(/*this*/ ref hybiServerHandshaker c, ж<bufio.Writer> Ꮡbuf) {
    ref var buf = ref Ꮡbuf.DerefOrNull();

    if (len(c.Protocol) > 0) {
        if (len(c.Protocol) != 1) {
            return new ProtocolErrorжerror(ErrBadWebSocketProtocol);
        }
    }
    buf.WriteString("HTTP/1.1 101 Switching Protocols\r\n");
    buf.WriteString("Upgrade: websocket\r\n");
    buf.WriteString("Connection: Upgrade\r\n");
    buf.WriteString("Sec-WebSocket-Accept: "u8 + ((sstring)c.accept) + "\r\n"u8);
    if (len(c.Protocol) > 0) {
        buf.WriteString("Sec-WebSocket-Protocol: " + c.Protocol[0] + "\r\n");
    }
    if (c.Header != nil) {
        var errΔ1 = c.Header.WriteSubset(new bufio_WriterжWriter(Ꮡbuf), handshakeHeader);
        if (errΔ1 != nil) {
            return errΔ1;
        }
    }
    buf.WriteString("\r\n");
    return buf.Flush();
}

internal static ж<Conn> NewServerConn⁔(/*this*/ ref hybiServerHandshaker c, ж<bufio.ReadWriter> buf, io.ReadWriteCloser rwc, ж<http.Request> request) {
    return newHybiServerConn(c.Config, buf, rwc, request);
}

internal static ж<Conn> newHybiServerConn(ж<Config> config, ж<bufio.ReadWriter> buf, io.ReadWriteCloser rwc, ж<http.Request> request) {
    return newHybiConn(config, buf, rwc, request);
}

} // end websocket_package
