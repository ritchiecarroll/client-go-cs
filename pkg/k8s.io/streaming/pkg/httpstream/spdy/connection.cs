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

using net = net_package;
using http = go.net.http_package;
using sync = sync_package;
using time = time_package;
using spdystream = github.com.moby.spdystream_package;
using klog = go.k8s.io.klog.v2.klog_package;
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using github.com.moby;
using go.k8s.io.klog.v2;
using go.k8s.io.streaming.pkg;
using go.net;
using ꓸꓸꓸhttpstreamꓸStream = variadic<go.k8s.io.streaming.pkg.httpstream_package.Stream>;

partial class spdy_package {

partial struct connection {
    internal ж<spdystream.Connection> conn;
    internal map<uint32, httpstream.Stream> streams;
    internal sync.Mutex streamLock;
    internal httpstream.NewStreamHandler newStreamHandler;
    internal Func<(time.Duration, error)> ping;
}

public static (httpstream.Connection, error) NewClientConnection(net.Conn conn) {
    return NewClientConnectionWithPings(conn, 0);
}

public static (httpstream.Connection, error) NewClientConnectionWithPings(net.Conn conn, time.Duration pingPeriod) { GoFrame ᒐ = default; try {
    var (spdyConn, err) = spdystream.NewConnection(conn, false);
    if (err != nil) {
        deferᶠ(conn.Close, ref ᒐ);
        return (default, err);
    }

    return (newConnection(spdyConn, new httpstream.NewStreamHandler(httpstream.NoOpNewStreamHandler), pingPeriod, spdyConn.Ping), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (httpstream.Connection, error) NewServerConnection(net.Conn conn, httpstream.NewStreamHandler newStreamHandler) {
    return NewServerConnectionWithPings(conn, newStreamHandler, 0);
}

public static (httpstream.Connection, error) NewServerConnectionWithPings(net.Conn conn, httpstream.NewStreamHandler newStreamHandler, time.Duration pingPeriod) { GoFrame ᒐ = default; try {
    var (spdyConn, err) = spdystream.NewConnection(conn, true);
    if (err != nil) {
        deferᶠ(conn.Close, ref ᒐ);
        return (default, err);
    }

    return (newConnection(spdyConn, newStreamHandler, pingPeriod, spdyConn.Ping), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial httpstream.Connection newConnection(ж<spdystream.Connection> conn, httpstream.NewStreamHandler newStreamHandler, time.Duration pingPeriod, Func<(time.Duration, error)> pingFn) {
    var c = Ꮡ(new connection(
        conn: conn,
        newStreamHandler: newStreamHandler,
        ping: pingFn,
        streams: new map<uint32, httpstream.Stream>()
    ));
    goǃ(conn.Serve, new spdystream.StreamHandler(c.newSpdyStream));
    if (pingPeriod > 0 && pingFn != nil) {
        var cʗ1 = c;
        goǃ(cʗ1.sendPings, pingPeriod);
    }
    return new connectionжConnection(c);
}

internal static time.Duration createStreamResponseTimeout => /* 30 * time.Second */ 30000000000;

internal static error Close⁔(/*this*/ ж<connection> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    c.streamLock.Lock();
    foreach (var (_, s) in c.streams) {
        s.Reset();
    }
    c.streams = new map<uint32, httpstream.Stream>(0);
    c.streamLock.Unlock();

    return c.conn.Close();
}

internal static void RemoveStreams⁔(/*this*/ ж<connection> Ꮡc, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) {
    var streams = streamsʗp.sslice();
    ref var c = ref Ꮡc.DerefOrNull();

    c.streamLock.Lock();
    foreach (var (_, stream) in range(streams)) {
        if (stream != nil) {
            var evalᴛ1 = stream.Identifier();
            delete(c.streams, evalᴛ1);
        }
    }
    c.streamLock.Unlock();
}

internal static (httpstream.Stream, error) CreateStream⁔(/*this*/ ж<connection> Ꮡc, http.Header headers) {
    ref var c = ref Ꮡc.DerefOrNull();

    var (stream, err) = c.conn.CreateStream(headers, nil, false);
    if (err != nil) {
        return (default, err);
    }
    err = stream.WaitTimeout(createStreamResponseTimeout); if (err != nil) {
        return (default, err);
    }

    Ꮡc.registerStream(new spdystream_StreamжStream(stream));
    return (new spdystream_StreamжStream(stream), default);
}

internal static partial void registerStream⁔(/*this*/ ж<connection> Ꮡc, httpstream.Stream s) {
    ref var c = ref Ꮡc.DerefOrNull();

    c.streamLock.Lock();
    var evalᴛ1 = s.Identifier();
    c.streams[evalᴛ1] = s;
    c.streamLock.Unlock();
}

internal static /*<-*/channel<bool> CloseChan⁔(/*this*/ ref connection c) {
    return c.conn.CloseChan();
}

internal static partial void newSpdyStream⁔(/*this*/ ж<connection> Ꮡc, ж<spdystream.Stream> stream) {
    ref var c = ref Ꮡc.DerefOrNull();

    var replySent = new channel<EmptyStruct>(0);
    var err = c.newStreamHandler(new spdystream_StreamжStream(stream), replySent.AsRecvOnly());
    var rejectStream = (err != nil);
    if (rejectStream) {
        klog.Warningf("Stream rejected: %v", err);
        stream.Reset();
        return;
    }

    Ꮡc.registerStream(new spdystream_StreamжStream(stream));
    stream.SendReply(new http.Header(new map<@string, slice<@string>>{}), rejectStream);
    close(replySent);
}

internal static void SetIdleTimeout⁔(/*this*/ ref connection c, time.Duration timeout) {
    c.conn.SetIdleTimeout(timeout);
}

internal static void sendPings⁔(/*this*/ ж<connection> Ꮡc, time.Duration period) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    var t = time.NewTicker(period);
    var tʗ1 = t;
    defer(tʗ1.Stop, ref ᒐ);
    for (;;) {
        var selᴛ1 = c.conn.CloseChan();
        var selᴛ2 = t.C;
        switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            return;
        }
        case 1 when selᴛ2.ꟷᐳ(out _): {
            break;
        }}
        var (_, err) = c.ping(); if (err != nil) {
            klog.V(3).Infof("SPDY Ping failed: %v", err);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end spdy_package
