/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.transport;

using fmt = fmt_package;
using http = net.http_package;
using url = net.url_package;
using time = time_package;
using httpstream = global::go.k8s.io.apimachinery.pkg.util.httpstream_package;
using httpstreamspdy = global::go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using streamhttp = global::go.k8s.io.streaming.pkg.httpstream_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using io = io_package;
using net;
using rest = global::go.k8s.io.client_go.rest_package;
using spdy = global::go.k8s.io.apimachinery.pkg.util.httpstream.spdy_package;
using tls = crypto.tls_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<global::go.k8s.io.streaming.pkg.httpstream_package.Stream>;
using ꓸꓸꓸstring = variadic<@string>;

partial class spdy_package {

partial interface Upgrader {
    (httpstream.Connection, error) NewConnection(ж<http.Response> resp);
}

public static (http.RoundTripper, Upgrader, error) RoundTripperFor(ж<restclient.Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (tlsConfig, err) = restclient.TLSConfigFor(Ꮡconfig);
    if (err != nil) {
        return (default, default, err);
    }
    var proxy = http.ProxyFromEnvironment;
    if (config.Proxy != nil) {
        proxy = config.Proxy;
    }
    (var upgradeRoundTripper, err) = httpstreamspdy.NewRoundTripperWithConfig(new httpstreamspdy.RoundTripperConfig(
        TLS: tlsConfig,
        Proxier: proxy,
        PingPeriod: (time.Duration)(5000000000L),
        UpgradeTransport: default
    ));
    if (err != nil) {
        return (default, default, err);
    }
    (var wrapper, err) = restclient.HTTPWrappersForConfig(Ꮡconfig, new spdy_SpdyRoundTripperжRoundTripper(upgradeRoundTripper));
    if (err != nil) {
        return (default, default, err);
    }
    return (wrapper, new spdy_SpdyRoundTripperжUpgrader(upgradeRoundTripper), default);
}

partial struct dialer {
    internal ж<http.Client> client;
    internal Upgrader upgrader;
    internal @string method;
    internal ж<url.URL> url;
}

internal static httpstream.Dialer _ᴛ1ʗ = new dialerжDialer(Ꮡ(new dialer()));

public static httpstream.Dialer NewDialer(Upgrader upgrader, ж<http.Client> client, @string method, ж<url.URL> urlΔ1) {
    return new dialerжDialer(Ꮡ(new dialer(
        client: client,
        upgrader: upgrader,
        method: method,
        url: urlΔ1
    )));
}

public static streamhttp.Dialer NewDialerForStreaming(Upgrader upgrader, ж<http.Client> client, @string method, ж<url.URL> urlΔ1) {
    return new streamingDialerAdapterжDialer(Ꮡ(new streamingDialerAdapter(@delegate: NewDialer(upgrader, client, method, urlΔ1))));
}

public static Upgrader NewUpgraderForStreaming(streamhttp.UpgradeRoundTripper upgrader) {
    return new compatUpgraderAdapterжUpgrader(Ꮡ(new compatUpgraderAdapter(@delegate: upgrader)));
}

internal static (httpstream.Connection, @string, error) Dial⁔(/*this*/ ref dialer d, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp;

    var evalᴛ1 = d.url.String();
    var (req, err) = http.NewRequest(d.method, evalᴛ1, default);
    if (err != nil) {
        return (default, "", fmt.Errorf("error creating request: %v"u8, err));
    }
    return Negotiate(d.upgrader, d.client, req, protocols.ꓸꓸꓸ);
}

public static (httpstream.Connection, @string, error) Negotiate(Upgrader upgrader, ж<http.Client> client, ж<http.Request> Ꮡreq, params ꓸꓸꓸstring protocolsʗp) { GoFrame ᒐ = default; try {
    var protocols = protocolsʗp.sslice();
    ref var req = ref Ꮡreq.DerefOrNull();

    foreach (var i in range(len(protocols))) {
        req.Header.Add(httpstream.HeaderProtocolVersion, protocols[i]);
    }
    var (resp, err) = client.Do(Ꮡreq);
    if (err != nil) {
        return (default, "", fmt.Errorf("error sending request: %v"u8, err));
    }
    deferᶠ(resp.Body.Close, ref ᒐ);
    (var conn, err) = upgrader.NewConnection(resp);
    if (err != nil) {
        return (default, "", err);
    }
    return (conn, resp.Header.Get(httpstream.HeaderProtocolVersion), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (streamhttp.Connection, @string, error) NegotiateStreaming(Upgrader upgrader, ж<http.Client> client, ж<http.Request> req, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp;

    var (conn, protocol, err) = Negotiate(upgrader, client, req, protocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, "", err);
    }
    return (wrapStreamingConnection(conn), protocol, default);
}

partial struct streamingDialerAdapter {
    internal httpstream.Dialer @delegate;
}

internal static partial (streamhttp.Connection, @string, error) Dial⁔(/*this*/ ref streamingDialerAdapter d, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp;

    var (conn, protocol, err) = d.@delegate.Dial(protocols.ꓸꓸꓸ);
    if (err != nil) {
        return (default, "", err);
    }
    return (wrapStreamingConnection(conn), protocol, default);
}

partial struct compatUpgraderAdapter {
    internal streamhttp.UpgradeRoundTripper @delegate;
}

internal static partial (httpstream.Connection, error) NewConnection⁔(/*this*/ ref compatUpgraderAdapter u, ж<http.Response> resp) {
    var (conn, err) = u.@delegate.NewConnection(resp);
    if (err != nil) {
        return (default, err);
    }
    return (wrapCompatConnection(conn), default);
}

partial struct streamingStreamAdapter {
    internal httpstream.Stream @delegate;
}

internal static partial (nint, error) Read⁔(/*this*/ ref streamingStreamAdapter s, slice<byte> p) {
    return s.@delegate.Read(p);
}

internal static partial (nint, error) Write⁔(/*this*/ ref streamingStreamAdapter s, slice<byte> p) {
    return s.@delegate.Write(p);
}

internal static partial error Close⁔(/*this*/ ref streamingStreamAdapter s) {
    return s.@delegate.Close();
}

internal static partial error Reset⁔(/*this*/ ref streamingStreamAdapter s) {
    return s.@delegate.Reset();
}

internal static partial http.Header Headers⁔(/*this*/ ref streamingStreamAdapter s) {
    return s.@delegate.Headers();
}

internal static partial uint32 Identifier⁔(/*this*/ ref streamingStreamAdapter s) {
    return s.@delegate.Identifier();
}

partial struct streamingConnectionAdapter {
    internal httpstream.Connection @delegate;
}

internal static partial (streamhttp.Stream, error) CreateStream⁔(/*this*/ ref streamingConnectionAdapter c, http.Header headers) {
    var (stream, err) = c.@delegate.CreateStream(headers);
    if (err != nil) {
        return (default, err);
    }
    return (new streamingStreamAdapterжStream(Ꮡ(new streamingStreamAdapter(@delegate: stream))), default);
}

internal static partial error Close⁔(/*this*/ ref streamingConnectionAdapter c) {
    return c.@delegate.Close();
}

internal static partial /*<-*/channel<bool> CloseChan⁔(/*this*/ ref streamingConnectionAdapter c) {
    return c.@delegate.CloseChan();
}

internal static partial void SetIdleTimeout⁔(/*this*/ ref streamingConnectionAdapter c, time.Duration timeout) {
    c.@delegate.SetIdleTimeout(timeout);
}

internal static void RemoveStreams⁔(/*this*/ ref streamingConnectionAdapter c, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) {
    var streams = streamsʗp.sslice();

    var compatStreams = new slice<httpstream.Stream>(0, len(streams));
    foreach (var (_, stream) in range(streams)) {
        if (stream == nil) {
            continue;
        }
        {
            var (s, ok) = stream._<ж<streamingStreamAdapter>>(ᐧ); if (ok) {
                compatStreams = append(compatStreams, s.@delegate);
                continue;
            }
        }
        {
            var (s, ok) = stream._<httpstream.Stream>(ᐧ); if (ok) {
                compatStreams = append(compatStreams, s);
                continue;
            }
        }
        klog.V(5).Infof("dropping unadaptable streaming stream %T in RemoveStreams", stream);
    }
    c.@delegate.RemoveStreams(compatStreams.ꓸꓸꓸ);
}

internal static streamhttp.Connection wrapStreamingConnection(httpstream.Connection conn) {
    if (conn == nil) {
        return default;
    }
    var (wrapped, ok) = conn._<ж<compatConnectionAdapter>>(ᐧ); if (ok) {
        return wrapped.@delegate;
    }
    return new streamingConnectionAdapterжConnection(Ꮡ(new streamingConnectionAdapter(@delegate: conn)));
}

partial struct compatStreamAdapter {
    internal streamhttp.Stream @delegate;
}

internal static partial (nint, error) Read⁔(/*this*/ ref compatStreamAdapter s, slice<byte> p) {
    return s.@delegate.Read(p);
}

internal static partial (nint, error) Write⁔(/*this*/ ref compatStreamAdapter s, slice<byte> p) {
    return s.@delegate.Write(p);
}

internal static partial error Close⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Close();
}

internal static partial error Reset⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Reset();
}

internal static partial http.Header Headers⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Headers();
}

internal static partial uint32 Identifier⁔(/*this*/ ref compatStreamAdapter s) {
    return s.@delegate.Identifier();
}

partial struct compatConnectionAdapter {
    internal streamhttp.Connection @delegate;
}

internal static partial (httpstream.Stream, error) CreateStream⁔(/*this*/ ref compatConnectionAdapter c, http.Header headers) {
    var (stream, err) = c.@delegate.CreateStream(headers);
    if (err != nil) {
        return (default, err);
    }
    return (new compatStreamAdapterжStream(Ꮡ(new compatStreamAdapter(@delegate: stream))), default);
}

internal static partial error Close⁔(/*this*/ ref compatConnectionAdapter c) {
    return c.@delegate.Close();
}

internal static partial /*<-*/channel<bool> CloseChan⁔(/*this*/ ref compatConnectionAdapter c) {
    return c.@delegate.CloseChan();
}

internal static partial void SetIdleTimeout⁔(/*this*/ ref compatConnectionAdapter c, time.Duration timeout) {
    c.@delegate.SetIdleTimeout(timeout);
}

internal static void RemoveStreams⁔(/*this*/ ref compatConnectionAdapter c, params variadic<global::go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream> streamsʗp) {
    var streams = streamsʗp.sslice();

    var streamingStreams = new slice<streamhttp.Stream>(0, len(streams));
    foreach (var (_, stream) in range(streams)) {
        if (stream == nil) {
            continue;
        }
        {
            var (s, ok) = stream._<ж<compatStreamAdapter>>(ᐧ); if (ok) {
                streamingStreams = append(streamingStreams, s.@delegate);
                continue;
            }
        }
        {
            var (s, ok) = stream._<streamhttp.Stream>(ᐧ); if (ok) {
                streamingStreams = append(streamingStreams, s);
                continue;
            }
        }
        klog.V(5).Infof("dropping unadaptable compat stream %T in RemoveStreams", stream);
    }
    c.@delegate.RemoveStreams(streamingStreams.ꓸꓸꓸ);
}

internal static httpstream.Connection wrapCompatConnection(streamhttp.Connection conn) {
    if (conn == nil) {
        return default;
    }
    var (wrapped, ok) = conn._<ж<streamingConnectionAdapter>>(ᐧ); if (ok) {
        return wrapped.@delegate;
    }
    return new compatConnectionAdapterжConnection(Ꮡ(new compatConnectionAdapter(@delegate: conn)));
}

} // end spdy_package
