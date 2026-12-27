/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using http = global::go.net.http_package;
using sync = sync_package;
using time = time_package;
using gwebsocket = github.com.gorilla.websocket_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using remotecommand = global::go.k8s.io.apimachinery.pkg.util.remotecommand_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using websocket = global::go.k8s.io.client_go.transport.websocket_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using System.Runtime.CompilerServices;
using github.com.go_logr;
using github.com.gorilla;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.transport;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using global::go.net;
using logr = github.com.go_logr.logr_package;
using rest = global::go.k8s.io.client_go.rest_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class remotecommand_package {

internal static time.Duration writeDeadline => /* 60 * time.Second */ 60000000000;

internal static Executor _ᴛ7ʗ = new wsStreamExecutorжExecutor(Ꮡ(new wsStreamExecutor()));
internal static streamCreator _ᴛ8ʗ = new wsStreamCreatorжstreamCreator(Ꮡ(new wsStreamCreator()));
internal static httpstream.Stream _ᴛ9ʗ = new streamжStream(Ꮡ(new stream()));
[GoLazy] partial class lazyᴛstreamType2streamID { internal static map<@string, byte> streamType2streamID = new map<@string, byte>{
    [v1.StreamTypeStdin] = remotecommand.StreamStdIn,
    [v1.StreamTypeStdout] = remotecommand.StreamStdOut,
    [v1.StreamTypeStderr] = remotecommand.StreamStdErr,
    [v1.StreamTypeError] = remotecommand.StreamErr,
    [v1.StreamTypeResize] = remotecommand.StreamResize
}; }

internal static time.Duration pingPeriod => /* 5 * time.Second */ 5000000000;
internal static time.Duration pingReadDeadline => /* (pingPeriod * 12) + (1 * time.Second) */ 61000000000;

partial struct wsStreamExecutor {
    internal http.RoundTripper transport;
    internal websocket.ConnectionHolder upgrader;
    internal @string method;
    internal @string url;
    internal slice<@string> protocols;
    internal @string negotiated;
    internal time.Duration heartbeatPeriod;
    internal time.Duration heartbeatDeadline;
}

public static (Executor, error) NewWebSocketExecutor(ж<restclient.Config> config, @string method, @string url) {
    return NewWebSocketExecutorForProtocols(config, method, url, remotecommand.StreamProtocolV5Name);
}

public static (Executor, error) NewWebSocketExecutorForProtocols(ж<restclient.Config> config, @string method, @string url, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp.slice();

    var (transport, upgrader, err) = websocket.RoundTripperFor(config);
    if (err != nil) {
        return (default, fmt.Errorf("error creating websocket transports: %v"u8, err));
    }
    return (new wsStreamExecutorжExecutor(Ꮡ(new wsStreamExecutor(
        transport: transport,
        upgrader: upgrader,
        method: method,
        url: url,
        protocols: protocols,
        heartbeatPeriod: pingPeriod,
        heartbeatDeadline: pingReadDeadline
    ))), default);
}

internal static error Stream⁔(/*this*/ ж<wsStreamExecutor> Ꮡe, StreamOptions options) {
    return Ꮡe.StreamWithContext(context.Background(), options);
}

internal static partial error StreamWithContext⁔(/*this*/ ж<wsStreamExecutor> Ꮡe, context.Context ctx, StreamOptions options) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    var (req, err) = http.NewRequestWithContext(ctx, e.method, e.url, default);
    if (err != nil) {
        return err;
    }
    (var conn, err) = websocket.Negotiate(e.transport, e.upgrader, req, e.protocols.ꓸꓸꓸ);
    if (err != nil) {
        return err;
    }
    if (conn == nil) {
        throw panic(fmt.Errorf("websocket connection is nil"u8));
    }
    var connʗ1 = conn;
    defer(() => connʗ1.Close(), ref ᒐ);
    e.negotiated = conn.Subprotocol();
    ref var logger = ref heap<logr.Logger>(klog.FromContext(ctx), out var Ꮡlogger);
    logger.V(4).Info("Subprotocol negotiated", protocolˢ, e.negotiated);

    streamProtocolHandler streamer = default;
    var exprᴛ1 = e.negotiated;
    var matchᴛ1 = false;
    if (exprᴛ1 == remotecommand.StreamProtocolV5Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV5(options);
    }
    else if (exprᴛ1 == remotecommand.StreamProtocolV4Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV4(options);
    }
    else if (exprᴛ1 == remotecommand.StreamProtocolV3Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV3(options);
    }
    else if (exprᴛ1 == remotecommand.StreamProtocolV2Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV2(options);
    }
    else if (exprᴛ1 == ""u8) {
        logger.V(4).Info("The server did not negotiate a streaming protocol version, falling back", protocolˢ, remotecommand.StreamProtocolV1Name);
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && exprᴛ1 == remotecommand.StreamProtocolV1Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV1(options);
    }

    var panicChan = new channel<any>(1);
    var errorChan = new channel<error>(1);
    var connʗ2 = conn;
    var errorChanʗ1 = errorChan;
    var loggerʗ1 = logger;
    var panicChanʗ1 = panicChan;
    var streamerʗ1 = streamer;
    goǃ([MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*wsStreamExecutor).StreamWithContext.func1")] () => { GoFrame ᒐ = default; try {
        var panicChanʗ2 = panicChanʗ1;
        defer([GoFunc("(*wsStreamExecutor).StreamWithContext.func1.1")] () => {
            var p = recover(); if (p != nil) {
                panicChanʗ2.ᐸꟷ(p);
            }
        }, ref ᒐ);

        var readyChan = new channel<EmptyStruct>(0);
        var creator = newWSStreamCreator(loggerʗ1, connʗ2);
        var creatorʗ1 = creator;
        var readyChanʗ1 = readyChan;
        goǃ([GoFunc("(*wsStreamExecutor).StreamWithContext.func1.2")] () => {
            var readyChanᴛ1 = readyChanʗ1;
            var selᴛ7 = ctx.Done();
            switch (select(ᐸꟷ(readyChanᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ7, ꓸꓸꓸ))) {
            case 0 when readyChanᴛ1.ꟷᐳ(out _): {
                break;
            }
            case 1 when selᴛ7.ꟷᐳ(out _): {
                creatorʗ1.closeAllStreamReaders(ctx.Err());
                return;
            }}

            creatorʗ1.readDemuxLoop(
                Ꮡe.Value.upgrader.DataBufferSize(),
                Ꮡe.Value.heartbeatPeriod,
                Ꮡe.Value.heartbeatDeadline);
        });
        errorChanʗ1.ᐸꟷ(streamerʗ1.stream(loggerʗ1, new wsStreamCreatorжstreamCreator(creator), readyChan.AsSendOnly()));
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    var panicChanᴛ1 = panicChan;
    var errorChanᴛ1 = errorChan;
    var selᴛ10 = ctx.Done();
    switch (select(ᐸꟷ(panicChanᴛ1, ꓸꓸꓸ), ᐸꟷ(errorChanᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ10, ꓸꓸꓸ))) {
    case 0 when panicChanᴛ1.ꟷᐳ(out var p): {
        throw panic(p);
        break;
    }
    case 1 when errorChanᴛ1.ꟷᐳ(out var errΔ1): {
        return errΔ1;
    }
    case 2 when selᴛ10.ꟷᐳ(out _): {
        return ctx.Err();
    }}
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

partial struct wsStreamCreator {
    internal logr.Logger logger;
    internal ж<gwebsocket.Conn> conn;
    internal sync.Mutex connWriteLock;
    internal map<byte, ж<stream>> streams;
    internal sync.Mutex streamsMu;
    internal error setStreamErr;
}

internal static ж<wsStreamCreator> newWSStreamCreator(logr.Logger logger, ж<gwebsocket.Conn> conn) {
    return Ꮡ(new wsStreamCreator(
        logger: logger,
        conn: conn,
        streams: new map<byte, ж<stream>>{}
    ));
}

internal static ж<stream> getStream⁔(/*this*/ ж<wsStreamCreator> Ꮡc, byte id) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.streamsMu.Lock();
    /* defer c.streamsMu.Unlock() */ ᒐd1 = true;
    return c.streams[id];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().streamsMu.Unlock(); ᒐ.Run(); } }

internal static error setStream⁔(/*this*/ ж<wsStreamCreator> Ꮡc, byte id, ж<stream> s) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.streamsMu.Lock();
    /* defer c.streamsMu.Unlock() */ ᒐd1 = true;
    if (c.setStreamErr != nil) {
        return c.setStreamErr;
    }
    c.streams[id] = s;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().streamsMu.Unlock(); ᒐ.Run(); } }

internal static (httpstream.Stream, error) CreateStream⁔(/*this*/ ж<wsStreamCreator> Ꮡc, http.Header headers) {
    ref var c = ref Ꮡc.DerefOrNull();

    @string streamType = headers.Get(v1.StreamType);
    ref var id = ref heap<byte>(out var Ꮡid);
    (id, var ok) = streamType2streamID[streamType, ꟷ];
    if (!ok) {
        return (default, fmt.Errorf("unknown stream type: %s"u8, streamType));
    }
    var sΔ1 = Ꮡc.getStream(id); if (sΔ1 != nil) {
        return (default, fmt.Errorf("duplicate stream for type %s"u8, streamType));
    }
    var (reader, writer) = io.Pipe();
    var s = Ꮡ(new stream(
        logger: klog.LoggerWithValues(c.logger, "id", id),
        headers: headers,
        readPipe: reader,
        writePipe: writer,
        conn: c.conn,
        connWriteLock: Ꮡc.ᏑconnWriteLock,
        id: id
    ));
    var err = Ꮡc.setStream(id, s); if (err != nil) {
        _ = s.writePipe.Close();
        _ = s.readPipe.Close();
        return (default, err);
    }
    return (new streamжStream(s), default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object deadlineˢ = (@string)"deadline"u8;

internal static partial void readDemuxLoop⁔(/*this*/ ж<wsStreamCreator> Ꮡc, nint bufferSize, time.Duration period, time.Duration deadline) {
    ref var c = ref Ꮡc.DerefOrNull();

    var h = newHeartbeat(c.logger, c.conn, period, deadline);
    c.logger.V(5).Info("Websocket read starts", deadlineˢ, deadline);
    {
        var evalᴛ1 = time.Now();
        var evalᴛ2 = evalᴛ1.Add(deadline);
        var err = c.conn.SetReadDeadline(evalᴛ2); if (err != nil) {
            c.logger.Error(err, "Websocket initial setting read deadline failed");
            return;
        }
    }
    var hʗ1 = h;
    goǃ(hʗ1.start);
    var readBuffer = new slice<byte>(bufferSize);
    for (;;) {
        var (messageType, r, err) = c.conn.NextReader();
        if (err != nil) {
            var (websocketErr, ok) = err._<ж<gwebsocket.CloseError>>(ᐧ);
            if (ok && websocketErr.Code == gwebsocket.CloseNormalClosure) {
                err = default;
            } else {
                err = fmt.Errorf("next reader: %w"u8, err);
            }
            Ꮡc.closeAllStreamReaders(err);
            return;
        }
        if (messageType != gwebsocket.BinaryMessage) {
            Ꮡc.closeAllStreamReaders(fmt.Errorf("unexpected message type: %d"u8, messageType));
            return;
        }
        (_, err) = io.ReadFull(r, readBuffer[..1]);
        if (err != nil) {
            Ꮡc.closeAllStreamReaders(fmt.Errorf("read stream id: %w"u8, err));
            return;
        }
        var streamID = readBuffer[0];
        var s = Ꮡc.getStream(streamID);
        if (s == nil) {
            c.logger.Error(default, "Unknown stream, discarding message", (@string)"id", streamID);
            continue;
        }
        for (;;) {
            var (nr, errRead) = r.Read(readBuffer);
            if (nr > 0) {
                var (_, errWrite) = s.writePipe.Write(readBuffer.slice(0, nr));
                if (errWrite != nil) {
                    break;
                }
            }
            if (errRead != nil) {
                if (AreEqual(errRead, io.EOF)) {
                    break;
                }
                Ꮡc.closeAllStreamReaders(fmt.Errorf("read message: %w"u8, errRead));
                return;
            }
        }
    }
}

internal static void closeAllStreamReaders⁔(/*this*/ ж<wsStreamCreator> Ꮡc, error err) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.streamsMu.Lock();
    /* defer c.streamsMu.Unlock() */ ᒐd1 = true;
    foreach (var (_, s) in c.streams) {
        _ = s.writePipe.CloseWithError(err);
    }
    if (err != nil) {
        c.setStreamErr = err;
    } else {
        c.setStreamErr = fmt.Errorf("closed all streams"u8);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().streamsMu.Unlock(); ᒐ.Run(); } }

partial struct stream {
    internal logr.Logger logger;
    internal http.Header headers;
    internal ж<io.PipeReader> readPipe;
    internal ж<io.PipeWriter> writePipe;
    internal ж<gwebsocket.Conn> conn;
    internal ж<sync.Mutex> connWriteLock;
    internal byte id;
}

internal static (nint n, error err) Read⁔(/*this*/ ref stream s, slice<byte> p) {
    return s.readPipe.Read(p);
}

internal static (nint n, error err) Write⁔(/*this*/ ж<stream> Ꮡs, slice<byte> p) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.logger.V(8).Info("Write() on stream");
    defer((ᴛ0, ᴛ1) => ᴛ0.Info(ᴛ1), Ꮡs.Value.logger.V(8), (@string)"Write() done on stream", ref ᒐ);
    s.connWriteLock.Lock();
    defer(Ꮡs.Value.connWriteLock.Unlock, ref ᒐ);
    if (s.conn == nil) {
        (n, err) = (0, fmt.Errorf("write on closed stream %d"u8, s.id)); goto ᒐdone;
    }
    var evalᴛ1 = time.Now();
    var evalᴛ2 = evalᴛ1.Add(writeDeadline);
    err = s.conn.SetWriteDeadline(evalᴛ2);
    if (err != nil) {
        s.logger.V(4).Info("Websocket setting write deadline failed", errˢ, err);
        (n, err) = (0, err); goto ᒐdone;
    }
    ref var w = ref heap<io.WriteCloser>(out var Ꮡw);
    (w, err) = s.conn.NextWriter(gwebsocket.BinaryMessage);
    if (err != nil) {
        (n, err) = (0, err); goto ᒐdone;
    }
    defer([GoFunc("(*stream).Write.func1")] () => {
        if (Ꮡw.ValueSlot != nil) {
            Ꮡw.ValueSlot.Close();
        }
    }, ref ᒐ);
    (_, err) = w.Write([s.id]);
    if (err != nil) {
        (n, err) = (0, err); goto ᒐdone;
    }
    (n, err) = w.Write(p);
    if (err != nil) {
        goto ᒐdone;
    }
    err = w.Close();
    w = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static error Close⁔(/*this*/ ж<stream> Ꮡs) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.logger.V(6).Info("Close() on stream");
    defer((ᴛ0, ᴛ1) => ᴛ0.Info(ᴛ1), Ꮡs.Value.logger.V(6), (@string)"Close() done on stream", ref ᒐ);
    s.connWriteLock.Lock();
    defer(Ꮡs.Value.connWriteLock.Unlock, ref ᒐ);
    if (s.conn == nil) {
        return fmt.Errorf("Close() on already closed stream %d"u8, s.id);
    }
    var err = s.conn.WriteMessage(gwebsocket.BinaryMessage, [remotecommand.StreamClose, s.id]);
    s.conn = default;
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Reset⁔(/*this*/ ж<stream> Ꮡs) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.logger.V(4).Info("Reset() on stream");
    defer((ᴛ0, ᴛ1) => ᴛ0.Info(ᴛ1), Ꮡs.Value.logger.V(4), (@string)"Reset() done on stream", ref ᒐ);
    Ꮡs.Close();
    return s.writePipe.Close();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static http.Header Headers⁔(/*this*/ ref stream s) {
    return s.headers;
}

internal static uint32 Identifier⁔(/*this*/ ref stream s) {
    return (uint32)s.id;
}

partial struct heartbeat {
    internal logr.Logger logger;
    internal ж<gwebsocket.Conn> conn;
    internal time.Duration period;
    internal channel<EmptyStruct> closer;
    internal slice<byte> message;
    internal slice<byte> pongMessage;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object messageˢ = (@string)"message"u8;

internal static ж<heartbeat> newHeartbeat(logr.Logger logger, ж<gwebsocket.Conn> Ꮡconn, time.Duration period, time.Duration deadline) {
    ref var conn = ref Ꮡconn.DerefOrNull();

    var h = Ꮡ(new heartbeat(
        logger: logger,
        conn: Ꮡconn,
        period: period,
        closer: new channel<EmptyStruct>(0)
    ));
    var hʗ1 = h;
    var loggerʗ1 = logger;
    h.conn.SetPongHandler([GoFunc("newHeartbeat.func1")] error (@string msg) => {
        loggerʗ1.V(6).Info("Pong message received -- resetting read deadline", messageˢ, msg);
        var evalᴛ1 = time.Now();
        var evalᴛ2 = evalᴛ1.Add(deadline);
        var err = hʗ1.conn.SetReadDeadline(evalᴛ2);
        if (err != nil) {
            loggerʗ1.Error(err, "Websocket setting read deadline failed");
            return err;
        }
        if (len(msg) > 0) {
            hʗ1.pongMessage = slice<byte>(msg);
        }
        return default;
    });
    var closeHandler = h.conn.CloseHandler();
    var closeHandlerʗ1 = closeHandler;
    var hʗ2 = h;
    h.conn.SetCloseHandler([GoFunc("newHeartbeat.func2")] (nint code, @string text) => {
        close(hʗ2.closer);
        return closeHandlerʗ1(code, text);
    });
    return h;
}

internal static void setMessage⁔(/*this*/ ref heartbeat h, @string msg) {
    h.message = slice<byte>(msg);
}

internal static void start⁔(/*this*/ ж<heartbeat> Ꮡh) { GoFrame ᒐ = default; try {
    ref var h = ref Ꮡh.DerefOrNull();

    var t = time.NewTicker(h.period);
    var tʗ1 = t;
    defer(tʗ1.Stop, ref ᒐ);
    for (;;) {
        var selᴛ11 = h.closer;
        var selᴛ12 = t.C;
        switch (select(ᐸꟷ(selᴛ11, ꓸꓸꓸ), ᐸꟷ(selᴛ12, ꓸꓸꓸ))) {
        case 0 when selᴛ11.ꟷᐳ(out _): {
            h.logger.V(5).Info("Closed channel -- returning");
            return;
        }
        case 1 when selᴛ12.ꟷᐳ(out _): {
            var evalᴛ1 = time.Now();
            var evalᴛ2 = evalᴛ1.Add(pingReadDeadline);
            var err = h.conn.WriteControl(gwebsocket.PingMessage, h.message, evalᴛ2); if (err == nil) {
                h.logger.V(6).Info("Websocket Ping succeeeded");
            } else {
                h.logger.Error(err, "Websocket Ping failed");
                if (errors.Is(err, gwebsocket.ErrCloseSent)) {
                    continue;
                } else if (err._<net.Error>(ᐧ) is var (e, ok) && ok && e.Timeout()) {
                    continue;
                }
                return;
            }
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end remotecommand_package
