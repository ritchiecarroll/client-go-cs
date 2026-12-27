/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.streaming.pkg.httpstream;

using base64 = encoding.base64_package;
using fmt = fmt_package;
using io = io_package;
using http = net.http_package;
using strings = strings_package;
using time = time_package;
using websocket = golang.org.x.net.websocket_package;
using klog = go.k8s.io.klog.v2.klog_package;
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using runtime = go.k8s.io.streaming.pkg.runtime_package;
using context = context_package;
using encoding;
using github.com.go_logr;
using go.k8s.io.klog.v2;
using go.k8s.io.streaming.pkg;
using golang.org.x.net;
using logr = github.com.go_logr.logr_package;
using net;

partial class wsstream_package {

public static readonly @string WebSocketProtocolHeader = "Sec-Websocket-Protocol"u8;

public static readonly @string ChannelWebSocketProtocol = "channel.k8s.io"u8;

public static readonly @string Base64ChannelWebSocketProtocol = "base64.channel.k8s.io"u8;

internal static UntypedInt streamCloseSignal => 255;

partial struct codecType /*num:nint*/;

internal static codecType rawCodec => /* iota */ 0;
internal static codecType base64Codec => 1;

partial struct ChannelType /*num:nint*/;

public static ChannelType IgnoreChannel => /* iota */ 0;
public static ChannelType ReadChannel => 1;
public static ChannelType WriteChannel => 2;
public static ChannelType ReadWriteChannel => 3;

public static bool IsWebSocketRequest(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (!strings.EqualFold(req.Header.Get("Upgrade"), "websocket")) {
        return false;
    }
    return httpstream.IsUpgradeRequest(Ꮡreq);
}

public static bool IsWebSocketRequestWithStreamCloseProtocol(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (!IsWebSocketRequest(Ꮡreq)) {
        return false;
    }
    @string requestedProtocols = strings.TrimSpace(req.Header.Get(WebSocketProtocolHeader));
    foreach (var (_, requestedProtocol) in range(strings.Split(requestedProtocols, ","))) {
        if (protocolSupportsStreamClose(strings.TrimSpace(requestedProtocol))) {
            return true;
        }
    }

    return false;
}

public static bool IsWebSocketRequestWithTunnelingProtocol(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (!IsWebSocketRequest(Ꮡreq)) {
        return false;
    }
    @string requestedProtocols = strings.TrimSpace(req.Header.Get(WebSocketProtocolHeader));
    foreach (var (_, requestedProtocol) in range(strings.Split(requestedProtocols, ","))) {
        if (protocolSupportsWebsocketTunneling(strings.TrimSpace(requestedProtocol))) {
            return true;
        }
    }

    return false;
}

public static void IgnoreReceives(ж<websocket.Conn> ws, time.Duration timeout) {
    IgnoreReceivesWithLogger(klog.Background(), ws, timeout);
}

public static void IgnoreReceivesWithLogger(logr.Logger logger, ж<websocket.Conn> ws, time.Duration timeout) { GoFrame ᒐ = default; try {
    defer(runtime.HandleCrashWithLogger, logger, ref ᒐ);
    ref var data = ref heap<slice<byte>>(out var Ꮡdata);
    for (;;) {
        resetTimeout(ws, timeout);
        var err = websocket.Message.Receive(ws, Ꮡdata); if (err != nil) {
            return;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static error handshake(ref websocket.Config config, ref http.Request req, slice<@string> allowed) {
    var protocols = config.Protocol;
    if (len(protocols) == 0) {
        protocols = [""];
    }

    foreach (var (_, protocol) in range(protocols)) {
        foreach (var (_, allow) in range(allowed)) {
            if (allow == protocol) {
                config.Protocol = [protocol];
                return default;
            }
        }
    }

    return fmt.Errorf("requested protocol(s) are not supported: %v; supports %v"u8, config.Protocol, allowed);
}

partial struct ChannelProtocolConfig {
    public bool Binary;
    public slice<ChannelType> Channels;
}

public static map<@string, ChannelProtocolConfig> NewDefaultChannelProtocols(slice<ChannelType> channels) {
    return new map<@string, ChannelProtocolConfig>{
        [""] = new(Binary: true, Channels: channels),
        [ChannelWebSocketProtocol] = new(Binary: true, Channels: channels),
        [Base64ChannelWebSocketProtocol] = new(Binary: false, Channels: channels)
    };
}

partial struct Conn {
    internal map<@string, ChannelProtocolConfig> protocols;
    internal @string selectedProtocol;
    internal slice<ж<websocketChannel>> channels;
    internal codecType codec;
    internal channel<EmptyStruct> ready;
    internal ж<websocket.Conn> ws;
    internal time.Duration timeout;
}

public static ж<Conn> NewConn(map<@string, ChannelProtocolConfig> protocols) {
    return Ꮡ(new Conn(
        ready: new channel<EmptyStruct>(0),
        protocols: protocols
    ));
}

internal static void SetIdleTimeout⁔(/*this*/ ref Conn conn, time.Duration duration) {
    conn.timeout = duration;
}

internal static partial void SetWriteDeadline⁔(/*this*/ ref Conn conn, time.Duration duration) {
    var evalᴛ1 = time.Now();
    var evalᴛ2 = evalᴛ1.Add(duration);
    conn.ws.SetWriteDeadline(evalᴛ2);
}

internal static partial (@string, slice<io.ReadWriteCloser>, error) Open⁔(/*this*/ ж<Conn> Ꮡconn, http.ResponseWriter w, ж<http.Request> Ꮡreq) {
    ref var conn = ref Ꮡconn.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var serveHTTPComplete = new channel<EmptyStruct>(0);
    var panicChan = new channel<any>(1);
    var panicChanʗ1 = panicChan;
    var serveHTTPCompleteʗ1 = serveHTTPComplete;
    goǃ([GoFunc("(*Conn).Open.func1")] () => { GoFrame ᒐ = default; try {
        var panicChanʗ2 = panicChanʗ1;
        var serveHTTPCompleteʗ2 = serveHTTPCompleteʗ1;
        defer([GoFunc("(*Conn).Open.func1.1")] () => {
            var p = recover(); if (p != nil) {
                panicChanʗ2.ᐸꟷ(p);
            } else {
                close(serveHTTPCompleteʗ2);
            }
        }, ref ᒐ);
        new websocket.Server(Handshake: Ꮡconn.handshake, Handler: new websocket.Handler(Ꮡconn.handle)).ServeHTTP(w, Ꮡreq);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    var selᴛ1 = conn.ready;
    var serveHTTPCompleteᴛ1 = serveHTTPComplete;
    var panicChanᴛ1 = panicChan;
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(serveHTTPCompleteᴛ1, ꓸꓸꓸ), ᐸꟷ(panicChanᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        klog.FromContext(req.Context()).V(8).Info("websocket server initialized--serving");
        break;
    }
    case 1 when serveHTTPCompleteᴛ1.ꟷᐳ(out _): {
        conn.closeNonThreadSafe();
        return ("", default, fmt.Errorf("websocket server finished before becoming ready"u8));
    }
    case 2 when panicChanᴛ1.ꟷᐳ(out var p): {
        throw panic(p);
        break;
    }}

    var rwc = new slice<io.ReadWriteCloser>(len(conn.channels));
    foreach (var i in range(len(conn.channels))) {
        rwc[i] = new websocketChannelжReadWriteCloser(conn.channels[i]);
    }
    return (conn.selectedProtocol, rwc, default);
}

internal static void initialize⁔(/*this*/ ж<Conn> Ꮡconn, ж<websocket.Conn> Ꮡws) {
    ref var conn = ref Ꮡconn.DerefOrNull();
    ref var ws = ref Ꮡws.DerefOrNull();

    var negotiated = ws.Config().Protocol;
    conn.selectedProtocol = negotiated[0];
    var p = conn.protocols[conn.selectedProtocol];
    if (p.Binary) {
        conn.codec = rawCodec;
    } else {
        conn.codec = base64Codec;
    }
    conn.ws = Ꮡws;
    conn.channels = new slice<ж<websocketChannel>>(len(p.Channels));
    foreach (var (i, t) in range(p.Channels)) {
        switch (t) {
        case var ᴛ when ᴛ == ReadChannel: {
            var evalᴛ1 = newWebsocketChannel(Ꮡconn, (byte)i, true, false);
            conn.channels[i] = evalᴛ1;
            break;
        }
        case var ᴛ when ᴛ == WriteChannel: {
            var evalᴛ2 = newWebsocketChannel(Ꮡconn, (byte)i, false, true);
            conn.channels[i] = evalᴛ2;
            break;
        }
        case var ᴛ when ᴛ == ReadWriteChannel: {
            var evalᴛ3 = newWebsocketChannel(Ꮡconn, (byte)i, true, true);
            conn.channels[i] = evalᴛ3;
            break;
        }
        case var ᴛ when ᴛ == IgnoreChannel: {
            var evalᴛ4 = newWebsocketChannel(Ꮡconn, (byte)i, false, false);
            conn.channels[i] = evalᴛ4;
            break;
        }}

    }

    close(conn.ready);
}

internal static error handshake⁔(/*this*/ ref Conn conn, ж<websocket.Config> config, ж<http.Request> req) {
    var supportedProtocols = new slice<@string>(0, len(conn.protocols));
    foreach (var (p, _) in conn.protocols) {
        supportedProtocols = append(supportedProtocols, p);
    }
    return handshake(ref (config).DerefOrNull(), ref (req).DerefOrNull(), supportedProtocols);
}

internal static void resetTimeout⁔(/*this*/ ref Conn conn) {
    if (conn.timeout > 0) {
        var evalᴛ1 = time.Now();
        var evalᴛ2 = evalᴛ1.Add(conn.timeout);
        conn.ws.SetDeadline(evalᴛ2);
    }
}

internal static error closeNonThreadSafe⁔(/*this*/ ref Conn conn) {
    foreach (var (_, s) in range(conn.channels)) {
        s.Close();
    }
    error err = default;
    if (conn.ws != nil) {
        err = conn.ws.Close();
    }
    return err;
}

internal static error Close⁔(/*this*/ ref Conn conn) {
    ᐸꟷ(conn.ready);
    return conn.closeNonThreadSafe();
}

internal static bool protocolSupportsStreamClose(@string protocol) {
    return protocol == "v5.channel.k8s.io"u8;
}

internal static bool protocolSupportsWebsocketTunneling(@string protocol) {
    return strings.HasPrefix(protocol, "SPDY/3.1+") && strings.HasSuffix(protocol, ".k8s.io");
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object channelˢ = (@string)"channel"u8;

internal static void handle⁔(/*this*/ ж<Conn> Ꮡconn, ж<websocket.Conn> Ꮡws) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var conn = ref Ꮡconn.DerefOrNull();
    ref var ws = ref Ꮡws.DerefOrNull();

    Ꮡconn.initialize(Ꮡws);
    /* defer conn.Close() */ ᒐd1 = true;
    var supportsStreamClose = protocolSupportsStreamClose(conn.selectedProtocol);
    var logger = klog.Background();
    var req = ws.Request(); if (req != nil) {
        logger = klog.FromContext(req.Context());
    }

    for (;;) {
        conn.resetTimeout();
        ref var data = ref heap<slice<byte>>(out var Ꮡdata);
        {
            var err = websocket.Message.Receive(Ꮡws, Ꮡdata); if (err != nil) {
                if (!AreEqual(err, io.EOF)) {
                    logger.Error(err, "Error on socket receive");
                }
                break;
            }
        }
        if (len(data) == 0) {
            continue;
        }
        if (supportsStreamClose && data[0] == streamCloseSignal) {
            if (len(data) != 2) {
                logger.Error(default, "Single channel byte should follow stream close signal", "receivedLength", len(data) - 1);
                break;
            } else {
                var channelΔ1 = data[1];
                if ((nint)channelΔ1 >= len(conn.channels)) {
                    logger.Error(default, "Close is targeted for a channel that is not valid, possible protocol error", "channel", channelΔ1);
                    break;
                }
                logger.V(4).Info("Received half-close signal from client, close stream", channelˢ, channelΔ1);
                conn.channels[channelΔ1].Close();
            }
            continue;
        }
        var Δchannel = data[0];
        if (conn.codec == base64Codec) {
            Δchannel = (byte)(Δchannel - '0');
        }
        data = data[1..];
        if ((nint)Δchannel >= len(conn.channels)) {
            logger.V(6).Info("Frame is targeted for a reader that is not valid, possible protocol error", channelˢ, Δchannel);
            continue;
        }
        {
            var (_, err) = conn.channels[Δchannel].DataFromSocket(data); if (err != nil) {
                logger.Error(err, "Unable to write frame", "sendLength", len(data), "channel", Δchannel, "err", err);
                continue;
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡconn.DerefOrNull().Close(); ᒐ.Run(); } }

internal static (nint, error) write⁔(/*this*/ ref Conn conn, byte num, slice<byte> data) {
    conn.resetTimeout();
    switch (conn.codec) {
    case var ᴛ when ᴛ == rawCodec: {
        var frame = new slice<byte>(len(data) + 1);
        frame[0] = num;
        copy(frame[1..], data);
        {
            var err = websocket.Message.Send(conn.ws, frame); if (err != nil) {
                return (0, err);
            }
        }
        break;
    }
    case var ᴛ when ᴛ == base64Codec: {
        @string frame = ((@string)((byte)('0' + num))) + base64.StdEncoding.EncodeToString(data);
        {
            var err = websocket.Message.Send(conn.ws, frame); if (err != nil) {
                return (0, err);
            }
        }
        break;
    }}

    return (len(data), default);
}

partial struct websocketChannel {
    internal ж<Conn> conn;
    internal byte num;
    internal io.Reader r;
    internal io.WriteCloser w;
    internal bool read, write;
}

internal static ж<websocketChannel> newWebsocketChannel(ж<Conn> conn, byte num, bool read, bool write) {
    var (r, w) = io.Pipe();
    return Ꮡ(new websocketChannel(conn, num, new io.PipeReaderжReader(r), new io.PipeWriterжWriteCloser(w), read, write));
}

internal static (nint, error) Write⁔(/*this*/ ref websocketChannel p, slice<byte> data) {
    if (!p.write) {
        return (len(data), default);
    }
    return p.conn.write(p.num, data);
}

internal static (nint, error) DataFromSocket⁔(/*this*/ ref websocketChannel p, slice<byte> data) {
    if (!p.read) {
        return (len(data), default);
    }

    switch (p.conn.codec) {
    case var ᴛ when ᴛ == rawCodec: {
        return p.w.Write(data);
    }
    case var ᴛ when ᴛ == base64Codec: {
        var dst = new slice<byte>(len(data));
        var (n, err) = base64.StdEncoding.Decode(dst, data);
        if (err != nil) {
            return (0, err);
        }
        return p.w.Write(dst.slice(0, n));
    }}

    return (0, default);
}

internal static partial (nint, error) Read⁔(/*this*/ ref websocketChannel p, slice<byte> data) {
    if (!p.read) {
        return (0, io.EOF);
    }
    return p.r.Read(data);
}

internal static partial error Close⁔(/*this*/ ref websocketChannel p) {
    return p.w.Close();
}

} // end wsstream_package
