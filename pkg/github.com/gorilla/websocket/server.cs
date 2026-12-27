// Copyright 2013 The Gorilla WebSocket Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.github.com.gorilla;

using bufio = bufio_package;
using net = net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using strings = strings_package;
using time = time_package;
using go.net;
using io = io_package;

partial class websocket_package {

partial struct HandshakeError {
    internal @string message;
}

internal static @string Error⁔(/*this*/ HandshakeError e) { return e.message; }

partial struct Upgrader {
    public time.Duration HandshakeTimeout;
    public nint ReadBufferSize, WriteBufferSize;
    public BufferPool WriteBufferPool;
    public slice<@string> Subprotocols;
    public Action<http.ResponseWriter, ж<http.Request>, nint, error> Error;
    public Func<ж<http.Request>, bool> CheckOrigin;
    public bool EnableCompression;
}

internal static partial (ж<Conn>, error) returnError⁔(/*this*/ ref Upgrader u, http.ResponseWriter w, ж<http.Request> r, nint status, @string reason) {
    var err = new HandshakeError(reason);
    if (u.Error != nil) {
        u.Error(w, r, status, err);
    } else {
        w.Header().Set("Sec-Websocket-Version", "13");
        http.Error(w, http.StatusText(status), status);
    }
    return (default, err);
}

internal static bool checkSameOrigin(ж<http.Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    var origin = r.Header["Origin"];
    if (len(origin) == 0) {
        return true;
    }
    var (u, err) = url.Parse(origin[0]);
    if (err != nil) {
        return false;
    }
    return equalASCIIFold(u.Host, r.Host);
}

internal static @string selectSubprotocol⁔(/*this*/ ref Upgrader u, ж<http.Request> r, http.Header responseHeader) {
    if (u.Subprotocols != nil) {
        var clientProtocols = Subprotocols(r);
        foreach (var (_, clientProtocol) in range(clientProtocols)) {
            foreach (var (_, serverProtocol) in range(u.Subprotocols)) {
                if (clientProtocol == serverProtocol) {
                    return clientProtocol;
                }
            }
        }
    } else if (responseHeader != nil) {
        return responseHeader.Get("Sec-Websocket-Protocol");
    }
    return "";
}

internal static (ж<Conn>, error) Upgrade⁔(/*this*/ ж<Upgrader> Ꮡu, http.ResponseWriter w, ж<http.Request> Ꮡr, http.Header responseHeader) { GoFrame ᒐ = default; try {
    ref var u = ref Ꮡu.DerefOrNull();
    ref var r = ref Ꮡr.DerefOrNull();

    @string badHandshake = "websocket: the client is not using the websocket protocol: ";

    if (!tokenListContainsValue(r.Header, "Connection", "upgrade")) {
        return u.returnError(w, Ꮡr, http.StatusBadRequest, badHandshake + "'upgrade' token not found in 'Connection' header");
    }

    if (!tokenListContainsValue(r.Header, "Upgrade", "websocket")) {
        w.Header().Set("Upgrade", "websocket");
        return u.returnError(w, Ꮡr, http.StatusUpgradeRequired, badHandshake + "'websocket' token not found in 'Upgrade' header");
    }

    if (r.Method != http.MethodGet) {
        return u.returnError(w, Ꮡr, http.StatusMethodNotAllowed, badHandshake + "request method is not GET");
    }

    if (!tokenListContainsValue(r.Header, "Sec-Websocket-Version", "13")) {
        return u.returnError(w, Ꮡr, http.StatusBadRequest, "websocket: unsupported version: 13 not found in 'Sec-Websocket-Version' header");
    }

    var (_, ok) = responseHeader["Sec-Websocket-Extensions", ꟷ]; if (ok) {
        return u.returnError(w, Ꮡr, http.StatusInternalServerError, "websocket: application specific 'Sec-WebSocket-Extensions' headers are unsupported");
    }

    var checkOrigin = u.CheckOrigin;
    if (checkOrigin == nil) {
        checkOrigin = checkSameOrigin;
    }
    if (!checkOrigin(Ꮡr)) {
        return u.returnError(w, Ꮡr, http.StatusForbidden, "websocket: request origin not allowed by Upgrader.CheckOrigin");
    }

    @string challengeKey = r.Header.Get("Sec-Websocket-Key");
    if (!isValidChallengeKey(challengeKey)) {
        return u.returnError(w, Ꮡr, http.StatusBadRequest, "websocket: not a websocket handshake: 'Sec-WebSocket-Key' header must be Base64 encoded value of 16-byte in length");
    }

    @string subprotocol = u.selectSubprotocol(Ꮡr, responseHeader);

    bool compress = default;
    if (u.EnableCompression) {
        foreach (var (_, ext) in range(parseExtensions(r.Header))) {
            if (ext[""] != "permessage-deflate") {
                continue;
            }
            compress = true;
            break;
        }
    }

    ref var netConn = ref heap<net.Conn>(out var ᏑnetConn);
    (netConn, var brw, var err) = http.NewResponseController(w).Hijack();
    if (err != nil) {
        return u.returnError(w, Ꮡr, http.StatusInternalServerError,
            "websocket: hijack: "u8 + err.Error());
    }

    defer([GoFunc("(*Upgrader).Upgrade.func1")] () => {
        if (ᏑnetConn.ValueSlot != nil) {
            _ = ᏑnetConn.ValueSlot.Close();
        }
    }, ref ᒐ);

    ж<bufio.Reader> br = default;
    if (u.ReadBufferSize == 0 && brw.Reader.Size() > 256) {
        br = brw.Reader;
    } else if (brw.Reader.Buffered() > 0) {
        netConn = new brNetConnжConn(Ꮡ(new brNetConn(br: brw.Reader, Conn: netConn)));
    }

    var buf = brw.Writer.AvailableBuffer();

    slice<byte> writeBuf = default;
    if (u.WriteBufferPool == nil && u.WriteBufferSize == 0 && len(buf) >= (nint)(maxFrameHeaderSize + 256)) {
        writeBuf = buf;
    }

    var c = newConn(netConn, true, u.ReadBufferSize, u.WriteBufferSize, u.WriteBufferPool, br, writeBuf);
    c.subprotocol = subprotocol;

    if (compress) {
        c.newCompressionWriter = compressNoContextTakeover;
        c.newDecompressionReader = decompressNoContextTakeover;
    }

    var p = buf;
    if (len(c.writeBuf) > len(p)) {
        p = c.writeBuf;
    }
    p = p[..0];

    p = append(p, ((@string)"HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: ").ꓸꓸꓸ);
    p = append(p, computeAcceptKey(challengeKey).ꓸꓸꓸ);
    p = append(p, ((@string)"\r\n").ꓸꓸꓸ);
    if (c.subprotocol != ""u8) {
        p = append(p, ((@string)"Sec-WebSocket-Protocol: ").ꓸꓸꓸ);
        p = append(p, c.subprotocol.ꓸꓸꓸ);
        p = append(p, ((@string)"\r\n").ꓸꓸꓸ);
    }
    if (compress) {
        p = append(p, ((@string)"Sec-WebSocket-Extensions: permessage-deflate; server_no_context_takeover; client_no_context_takeover\r\n").ꓸꓸꓸ);
    }
    foreach (var (k, vs) in responseHeader) {
        if (k == "Sec-Websocket-Protocol"u8) {
            continue;
        }
        foreach (var (_, v) in range(vs)) {
            p = append(p, k.ꓸꓸꓸ);
            p = append(p, ((@string)": ").ꓸꓸꓸ);
            for (nint i = 0; i < len(v); i++) {
                var b = v[i];
                if (b <= 31) {
                    b = (byte)' ';
                }
                p = append(p, b);
            }
            p = append(p, ((@string)"\r\n").ꓸꓸꓸ);
        }
    }
    p = append(p, ((@string)"\r\n").ꓸꓸꓸ);

    if (u.HandshakeTimeout > 0) {
        var evalᴛ1 = time.Now();
        var evalᴛ2 = evalᴛ1.Add(u.HandshakeTimeout);
        var errΔ1 = netConn.SetWriteDeadline(evalᴛ2); if (errΔ1 != nil) {
            return (default, errΔ1);
        }
    } else {
        var errΔ2 = netConn.SetDeadline(new time.Time()); if (errΔ2 != nil) {
            return (default, errΔ2);
        }
    }

    (_, err) = netConn.Write(p); if (err != nil) {
        return (default, err);
    }
    if (u.HandshakeTimeout > 0) {
        var errΔ3 = netConn.SetWriteDeadline(new time.Time()); if (errΔ3 != nil) {
            return (default, errΔ3);
        }
    }

    netConn = default;

    return (c, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (ж<Conn>, error) Upgrade(http.ResponseWriter w, ж<http.Request> r, http.Header responseHeader, nint readBufSize, nint writeBufSize) {
    ref var u = ref heap<Upgrader>(new Upgrader(ReadBufferSize: readBufSize, WriteBufferSize: writeBufSize), out var Ꮡu);
    u.Error = [GoFunc("Upgrade.func1")] (http.ResponseWriter wΔ1, ж<http.Request> rΔ1, nint status, error reason) => {
    };
    u.CheckOrigin = [GoFunc("Upgrade.func2")] (ж<http.Request> rΔ2) => true;
    return Ꮡu.Upgrade(w, r, responseHeader);
}

public static slice<@string> Subprotocols(ж<http.Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    @string h = strings.TrimSpace(r.Header.Get("Sec-Websocket-Protocol"));
    if (h == ""u8) {
        return default;
    }
    var protocols = strings.Split(h, ",");
    foreach (var i in range(len(protocols))) {
        protocols[i] = strings.TrimSpace(protocols[i]);
    }
    return protocols;
}

public static bool IsWebSocketUpgrade(ж<http.Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    return tokenListContainsValue(r.Header, "Connection", "upgrade") && tokenListContainsValue(r.Header, "Upgrade", "websocket");
}

partial struct brNetConn {
    internal ж<bufio.Reader> br;
    /*embed*/ public net_package.Conn Conn;
}

// Go method set entry for the promoted 'Conn.Close()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static error Close⁔(/*this*/ brNetConn recvᴛ) => recvᴛ.Conn.Close();

// Go method set entry for the promoted 'Conn.LocalAddr()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static net.Addr LocalAddr⁔(/*this*/ brNetConn recvᴛ) => recvᴛ.Conn.LocalAddr();

// Go method set entry for the promoted 'Conn.RemoteAddr()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static net.Addr RemoteAddr⁔(/*this*/ brNetConn recvᴛ) => recvᴛ.Conn.RemoteAddr();

// Go method set entry for the promoted 'Conn.SetDeadline()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static error SetDeadline⁔(/*this*/ brNetConn recvᴛ, time.Time t) => recvᴛ.Conn.SetDeadline(t);

// Go method set entry for the promoted 'Conn.SetReadDeadline()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static error SetReadDeadline⁔(/*this*/ brNetConn recvᴛ, time.Time t) => recvᴛ.Conn.SetReadDeadline(t);

// Go method set entry for the promoted 'Conn.SetWriteDeadline()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static error SetWriteDeadline⁔(/*this*/ brNetConn recvᴛ, time.Time t) => recvᴛ.Conn.SetWriteDeadline(t);

// Go method set entry for the promoted 'Conn.Write()' - provided ONLY by the embedded
// interface field in *brNetConn's method set; see the pointer-only satisfaction record.
internal static (nint, error) Write⁔(/*this*/ brNetConn recvᴛ, slice<byte> b) => recvᴛ.Conn.Write(b);

internal static partial (nint n, error err) Read⁔(/*this*/ ref brNetConn b, slice<byte> p) {
    nint n = default;
    error err = default;

    if (b.br != nil) {
        nint nΔ1 = b.br.Buffered(); if (len(p) > nΔ1) {
            p = p.slice(0, nΔ1);
        }
        (n, err) = b.br.Read(p);
        if (b.br.Buffered() == 0) {
            b.br = default;
        }
        return (n, err);
    }
    return b.Conn.Read(p);
}

internal static net.Conn NetConn⁔(/*this*/ ref brNetConn b) {
    return b.Conn;
}

} // end websocket_package
