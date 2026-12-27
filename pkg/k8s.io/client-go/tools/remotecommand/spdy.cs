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
using fmt = fmt_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using remotecommand = global::go.k8s.io.apimachinery.pkg.util.remotecommand_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using spdy = global::go.k8s.io.client_go.transport.spdy_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using httpstream = global::go.k8s.io.streaming.pkg.httpstream_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.transport;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using global::go.net;
using io = io_package;
using logr = github.com.go_logr.logr_package;
using rest = global::go.k8s.io.client_go.rest_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class remotecommand_package {

partial struct spdyStreamExecutor {
    internal spdy.Upgrader upgrader;
    internal http.RoundTripper transport;
    internal @string method;
    internal ж<url.URL> url;
    internal slice<@string> protocols;
    internal bool rejectRedirects;
}

public static (Executor, error) NewSPDYExecutor(ж<restclient.Config> config, @string method, ж<url.URL> urlΔ1) {
    var (wrapper, upgradeRoundTripper, err) = spdy.RoundTripperFor(config);
    if (err != nil) {
        return (default, err);
    }
    return NewSPDYExecutorForTransports(wrapper, upgradeRoundTripper, method, urlΔ1);
}

public static (Executor, error) NewSPDYExecutorRejectRedirects(http.RoundTripper transport, spdy.Upgrader upgrader, @string method, ж<url.URL> urlΔ1) {
    var (executor, err) = NewSPDYExecutorForTransports(transport, upgrader, method, urlΔ1);
    if (err != nil) {
        return (default, err);
    }
    var spdyExecutor = executor._<ж<spdyStreamExecutor>>();
    spdyExecutor.rejectRedirects = true;
    return (new spdyStreamExecutorжExecutor(spdyExecutor), default);
}

public static (Executor, error) NewSPDYExecutorForTransports(http.RoundTripper transport, spdy.Upgrader upgrader, @string method, ж<url.URL> urlΔ1) {
    return NewSPDYExecutorForProtocols(
        transport, upgrader, method, urlΔ1,
        remotecommand.StreamProtocolV5Name,
        remotecommand.StreamProtocolV4Name,
        remotecommand.StreamProtocolV3Name,
        remotecommand.StreamProtocolV2Name,
        remotecommand.StreamProtocolV1Name);
}

public static (Executor, error) NewSPDYExecutorForProtocols(http.RoundTripper transport, spdy.Upgrader upgrader, @string method, ж<url.URL> urlΔ1, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp.slice();

    return (new spdyStreamExecutorжExecutor(Ꮡ(new spdyStreamExecutor(
        upgrader: upgrader,
        transport: transport,
        method: method,
        url: urlΔ1,
        protocols: protocols
    ))), default);
}

internal static error Stream⁔(/*this*/ ж<spdyStreamExecutor> Ꮡe, StreamOptions options) {
    return Ꮡe.StreamWithContext(context.Background(), options);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object protocolˢ = (@string)"protocol"u8;

internal static (httpstream.Connection, streamProtocolHandler, error) newConnectionAndStream⁔(/*this*/ ref spdyStreamExecutor e, context.Context ctx, StreamOptions options) {
    var evalᴛ1 = e.url.String();
    var (req, err) = http.NewRequestWithContext(ctx, e.method, evalᴛ1, default);
    if (err != nil) {
        return (default, default, fmt.Errorf("error creating request: %v"u8, err));
    }

    ref var client = ref heap<http.Client>(new http.Client(Transport: e.transport), out var Ꮡclient);
    if (e.rejectRedirects) {
        client.CheckRedirect = [GoFunc("(*spdyStreamExecutor).newConnectionAndStream.func1")] (ж<http.Request> reqΔ1, slice<ж<http.Request>> via) => fmt.Errorf("redirect not allowed"u8);
    }
    (var conn, var protocol, err) = spdy.NegotiateStreaming(
        e.upgrader,
        Ꮡclient,
        req,
        e.protocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, default, err);
    }

    streamProtocolHandler streamer = default;

    var logger = klog.FromContext(ctx);
    var matchᴛ1 = false;
    if (protocol == remotecommand.StreamProtocolV5Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV5(options);
    }
    else if (protocol == remotecommand.StreamProtocolV4Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV4(options);
    }
    else if (protocol == remotecommand.StreamProtocolV3Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV3(options);
    }
    else if (protocol == remotecommand.StreamProtocolV2Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV2(options);
    }
    else if (protocol == ""u8) {
        logger.V(4).Info("The server did not negotiate a streaming protocol version, falling back", protocolˢ, remotecommand.StreamProtocolV1Name);
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && protocol == remotecommand.StreamProtocolV1Name) { matchᴛ1 = true;
        streamer = newStreamProtocolV1(options);
    }

    return (conn, streamer, default);
}

internal static partial error StreamWithContext⁔(/*this*/ ж<spdyStreamExecutor> Ꮡe, context.Context ctx, StreamOptions options) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    var (conn, streamer, err) = e.newConnectionAndStream(ctx, options);
    if (err != nil) {
        return err;
    }
    deferᶠ(conn.Close, ref ᒐ);

    var panicChan = new channel<any>(1);
    var errorChan = new channel<error>(1);
    var connʗ1 = conn;
    var errorChanʗ1 = errorChan;
    var panicChanʗ1 = panicChan;
    var streamerʗ1 = streamer;
    goǃ([GoFunc("(*spdyStreamExecutor).StreamWithContext.func1")] () => { GoFrame ᒐ = default; try {
        var panicChanʗ2 = panicChanʗ1;
        defer([GoFunc("(*spdyStreamExecutor).StreamWithContext.func1.1")] () => {
            var p = recover(); if (p != nil) {
                panicChanʗ2.ᐸꟷ(p);
            }
        }, ref ᒐ);

        errorChanʗ1.ᐸꟷ(streamerʗ1.stream(klog.FromContext(ctx), httpstream_ConnectionᴠstreamCreator.ᐧFrom(connʗ1), default));
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    var panicChanᴛ1 = panicChan;
    var errorChanᴛ1 = errorChan;
    var selᴛ3 = ctx.Done();
    switch (select(ᐸꟷ(panicChanᴛ1, ꓸꓸꓸ), ᐸꟷ(errorChanᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
    case 0 when panicChanᴛ1.ꟷᐳ(out var p): {
        throw panic(p);
        break;
    }
    case 1 when errorChanᴛ1.ꟷᐳ(out var errΔ1): {
        return errΔ1;
    }
    case 2 when selᴛ3.ꟷᐳ(out _): {
        return ctx.Err();
    }}
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end remotecommand_package
