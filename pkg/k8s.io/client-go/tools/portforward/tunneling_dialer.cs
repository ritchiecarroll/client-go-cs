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
using strings = strings_package;
using time = time_package;
using httpstream = global::go.k8s.io.apimachinery.pkg.util.httpstream_package;
using httpstreamspdy = global::go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package;
using constants = global::go.k8s.io.apimachinery.pkg.util.portforward_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using websocket = global::go.k8s.io.client_go.transport.websocket_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using streamhttp = global::go.k8s.io.streaming.pkg.httpstream_package;
using streamspdy = global::go.k8s.io.streaming.pkg.httpstream.spdy_package;
using github.com.go_logr;
using github.com.gorilla;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.transport;
using global::go.k8s.io.klog.v2;
using global::go.net;
using io = io_package;
using logr = github.com.go_logr.logr_package;
using net = net_package;
using rest = global::go.k8s.io.client_go.rest_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class portforward_package {

public static time.Duration PingPeriod => /* 10 * time.Second */ 10000000000;

partial struct tunnelingDialer {
    internal logr.Logger logger;
    internal ж<url.URL> url;
    internal http.RoundTripper transport;
    internal websocket.ConnectionHolder holder;
}

partial struct streamingTunnelingDialer {
    internal logr.Logger logger;
    internal ж<url.URL> url;
    internal http.RoundTripper transport;
    internal websocket.ConnectionHolder holder;
}

public static (httpstream.Dialer, error) NewSPDYOverWebsocketDialer(ж<url.URL> urlΔ1, ж<restclient.Config> config) {
    return NewSPDYOverWebsocketDialerWithLogger(klog.Background(), urlΔ1, config);
}

public static (httpstream.Dialer, error) NewSPDYOverWebsocketDialerWithLogger(logr.Logger logger, ж<url.URL> urlΔ1, ж<restclient.Config> config) {
    var (transport, holder, err) = websocket.RoundTripperFor(config);
    if (err != nil) {
        return (default, err);
    }
    return (new tunnelingDialerжDialer(Ꮡ(new tunnelingDialer(
        logger: logger,
        url: urlΔ1,
        transport: transport,
        holder: holder
    ))), default);
}

public static (streamhttp.Dialer, error) NewSPDYOverWebsocketDialerForStreaming(ж<url.URL> urlΔ1, ж<restclient.Config> config) {
    return NewSPDYOverWebsocketDialerForStreamingWithLogger(klog.Background(), urlΔ1, config);
}

public static (streamhttp.Dialer, error) NewSPDYOverWebsocketDialerForStreamingWithLogger(logr.Logger logger, ж<url.URL> urlΔ1, ж<restclient.Config> config) {
    var (transport, holder, err) = websocket.RoundTripperFor(config);
    if (err != nil) {
        return (default, err);
    }
    return (new streamingTunnelingDialerжDialer(Ꮡ(new streamingTunnelingDialer(
        logger: logger,
        url: urlΔ1,
        transport: transport,
        holder: holder
    ))), default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object protocolˢ = (@string)"protocol"u8;

internal static (ж<TunnelingConnection>, @string, error) negotiateSPDYOverWebsocket(logr.Logger logger, ж<url.URL> Ꮡurl, http.RoundTripper transport, websocket.ConnectionHolder holder, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp.sslice();
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    var ctx = klog.NewContext(context.Background(), logger);

    var (req, err) = http.NewRequestWithContext(ctx, "GET", urlΔ1.String(), default);
    if (err != nil) {
        return (default, "", err);
    }
    var tunnelingProtocols = new slice<@string>(0, len(protocols));
    foreach (var (_, protocolΔ1) in range(protocols)) {
        @string tunnelingProtocol = constants.WebsocketsSPDYTunnelingPrefix + protocolΔ1;
        tunnelingProtocols = append(tunnelingProtocols, tunnelingProtocol);
    }
    logger.V(4).Info("Before WebSocket Upgrade Connection...");
    (var conn, err) = websocket.Negotiate(transport, holder, req, tunnelingProtocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, "", err);
    }
    if (conn == nil) {
        return (default, "", fmt.Errorf("negotiated websocket connection is nil"u8));
    }
    @string protocol = conn.Subprotocol();
    protocol = strings.TrimPrefix(protocol, constants.WebsocketsSPDYTunnelingPrefix);
    logger.V(4).Info("Negotiation complete", protocolˢ, protocol);

    return (NewTunnelingConnectionWithLogger(klog.LoggerWithName(logger, "client"), conn), protocol, default);
}

internal static (httpstream.Connection, @string, error) Dial⁔(/*this*/ ref tunnelingDialer d, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp;

    var (tConn, protocol, err) = negotiateSPDYOverWebsocket(d.logger, d.url, d.transport, d.holder, protocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, "", err);
    }
    (var spdyConn, err) = httpstreamspdy.NewClientConnectionWithPings(new TunnelingConnectionжConn(tConn), PingPeriod);

    return (spdyConn, protocol, err);
}

internal static (streamhttp.Connection, @string, error) Dial⁔(/*this*/ ref streamingTunnelingDialer d, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp;

    var (tConn, protocol, err) = negotiateSPDYOverWebsocket(d.logger, d.url, d.transport, d.holder, protocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, "", err);
    }
    (var spdyConn, err) = streamspdy.NewClientConnectionWithPings(new TunnelingConnectionжConn(tConn), PingPeriod);

    return (spdyConn, protocol, err);
}

} // end portforward_package
