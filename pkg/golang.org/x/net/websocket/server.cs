// Copyright 2009 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using fmt = fmt_package;
using io = io_package;
using http = go.net.http_package;
using go.net;
using net = net_package;
using url = go.net.url_package;

partial class websocket_package {

internal static partial (ж<Conn> conn, error err) newServerConn(io.ReadWriteCloser rwc, ж<bufio.ReadWriter> Ꮡbuf, ж<http.Request> req, ж<Config> config, Func<ж<Config>, ж<http.Request>, error> handshake) {
    ж<Conn> conn = default;
    error err = default;
    ref var buf = ref Ꮡbuf.DerefOrNull();

    serverHandshaker hs = new hybiServerHandshakerжserverHandshaker(Ꮡ(new hybiServerHandshaker(Config: config)));
    (var code, err) = hs.ReadHandshake(buf.Reader, req);
    if (AreEqual(err, ErrBadWebSocketVersion)) {
        fmt.Fprintf(new bufio_ReadWriterжWriter(Ꮡbuf), "HTTP/1.1 %03d %s\r\n"u8, code, http.StatusText(code));
        fmt.Fprintf(new bufio_ReadWriterжWriter(Ꮡbuf), "Sec-WebSocket-Version: %s\r\n"u8, SupportedProtocolVersion);
        buf.Writer.WriteString("\r\n");
        var evalᴛ1 = err.Error();
        buf.Writer.WriteString(evalᴛ1);
        buf.Writer.Flush();
        return (conn, err);
    }
    if (err != nil) {
        fmt.Fprintf(new bufio_ReadWriterжWriter(Ꮡbuf), "HTTP/1.1 %03d %s\r\n"u8, code, http.StatusText(code));
        buf.Writer.WriteString("\r\n");
        var evalᴛ2 = err.Error();
        buf.Writer.WriteString(evalᴛ2);
        buf.Writer.Flush();
        return (conn, err);
    }
    if (handshake != nil) {
        err = handshake(config, req);
        if (err != nil) {
            code = http.StatusForbidden;
            fmt.Fprintf(new bufio_ReadWriterжWriter(Ꮡbuf), "HTTP/1.1 %03d %s\r\n"u8, code, http.StatusText(code));
            buf.Writer.WriteString("\r\n");
            buf.Writer.Flush();
            return (conn, err);
        }
    }
    err = hs.AcceptHandshake(buf.Writer);
    if (err != nil) {
        code = http.StatusBadRequest;
        fmt.Fprintf(new bufio_ReadWriterжWriter(Ꮡbuf), "HTTP/1.1 %03d %s\r\n"u8, code, http.StatusText(code));
        buf.Writer.WriteString("\r\n");
        buf.Writer.Flush();
        return (conn, err);
    }
    conn = hs.NewServerConn(Ꮡbuf, rwc, req);
    return (conn, err);
}

partial struct Server {
    /*embed*/ public Config Config;
    public Func<ж<Config>, ж<http.Request>, error> Handshake;
    /*embed*/ public Handler Handler;
}

internal static void ServeHTTP⁔(/*this*/ Server s, http.ResponseWriter w, ж<http.Request> req) {
    s.serveWebSocket(w, req);
}

internal static void serveWebSocket⁔(/*this*/ Server sʗp, http.ResponseWriter w, ж<http.Request> req) { GoFrame ᒐ = default; try {
    ref var s = ref heap(sʗp, out var Ꮡs);

    var (rwc, buf, err) = w._<http.Hijacker>().Hijack();
    if (err != nil) {
        throw panic("Hijack failed: " + err.Error());
    }
    deferᶠ(rwc.Close, ref ᒐ);
    (var conn, err) = newServerConn(net_ConnᴠReadWriteCloser.ᐧFrom(rwc), buf, req, Ꮡs.ᏑConfig, s.Handshake);
    if (err != nil) {
        return;
    }
    if (conn == nil) {
        throw panic("unexpected nil conn");
    }
    s.Handler(conn);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public delegate void Handler(ж<Conn> _);

internal static error /*err*/ checkOrigin(ж<Config> Ꮡconfig, ж<http.Request> req) {
    error err = default;
    ref var config = ref Ꮡconfig.DerefOrNull();

    (config.Origin, err) = Origin(Ꮡconfig, req);
    if (err == nil && config.Origin == nil) {
        return fmt.Errorf("null origin"u8);
    }
    return err;
}

internal static void ServeHTTP⁔(/*this*/ Handler h, http.ResponseWriter w, ж<http.Request> req) {
    var s = new Server(Handler: h, Handshake: checkOrigin);
    s.serveWebSocket(w, req);
}

} // end websocket_package
