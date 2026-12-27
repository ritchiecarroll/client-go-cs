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

namespace go.k8s.io.apimachinery.pkg.util.httpstream;

using tls = crypto.tls_package;
using net = net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using time = time_package;
using apihttpstream = go.k8s.io.apimachinery.pkg.util.httpstream_package;
using streamhttp = go.k8s.io.streaming.pkg.httpstream_package;
using streamspdy = go.k8s.io.streaming.pkg.httpstream.spdy_package;
using crypto;
using go.k8s.io.streaming.pkg;
using go.k8s.io.streaming.pkg.httpstream;
using go.net;
using spdy = go.k8s.io.streaming.pkg.httpstream.spdy_package;
using ꓸꓸꓸhttpstreamꓸStream = variadic<go.k8s.io.apimachinery.pkg.util.httpstream_package.Stream>;

partial class spdy_package {

public static readonly @string HeaderSpdy31 = "SPDY/3.1";

partial struct SpdyRoundTripper {
    internal ж<streamspdy.SpdyRoundTripper> @delegate;
}

public static (ж<SpdyRoundTripper>, error) NewRoundTripper(ж<tls.Config> tlsConfig) {
    var (@delegate, err) = streamspdy.NewRoundTripper(tlsConfig);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new SpdyRoundTripper(@delegate: @delegate)), default);
}

public static (ж<SpdyRoundTripper>, error) NewRoundTripperWithProxy(ж<tls.Config> tlsConfig, Func<ж<http.Request>, (ж<url.URL>, error)> proxier) {
    var (@delegate, err) = streamspdy.NewRoundTripperWithProxy(tlsConfig, proxier);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new SpdyRoundTripper(@delegate: @delegate)), default);
}

partial struct RoundTripperConfig {
    public ж<tls.Config> TLS;
    public Func<ж<http.Request>, (ж<url.URL>, error)> Proxier;
    public time.Duration PingPeriod;
    public http.RoundTripper UpgradeTransport;
}

public static (ж<SpdyRoundTripper>, error) NewRoundTripperWithConfig(RoundTripperConfig cfg) {
    var (@delegate, err) = streamspdy.NewRoundTripperWithConfig(new streamspdy.RoundTripperConfig(
        TLS: cfg.TLS,
        Proxier: cfg.Proxier,
        PingPeriod: cfg.PingPeriod,
        UpgradeTransport: cfg.UpgradeTransport
    ));
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new SpdyRoundTripper(@delegate: @delegate)), default);
}

internal static ж<tls.Config> TLSClientConfig⁔(/*this*/ ref SpdyRoundTripper s) {
    return s.@delegate.TLSClientConfig();
}

internal static partial (net.Conn, error) Dial⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> req) {
    return s.@delegate.Dial(req);
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> req) {
    return s.@delegate.RoundTrip(req);
}

internal static (apihttpstream.Connection, error) NewConnection⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Response> resp) {
    var (conn, err) = s.@delegate.NewConnection(resp);
    if (err != nil) {
        return (default, err);
    }
    return (wrapConnection(conn), default);
}

partial struct responseUpgraderAdapter {
    internal streamhttp.ResponseUpgrader @delegate;
}

internal static partial apihttpstream.Connection UpgradeResponse⁔(/*this*/ ref responseUpgraderAdapter r, http.ResponseWriter w, ж<http.Request> req, apihttpstream.NewStreamHandler newStreamHandler) {
    var evalᴛ1 = wrapNewStreamHandler(newStreamHandler);
    var conn = r.@delegate.UpgradeResponse(w, req, evalᴛ1);
    return wrapConnection(conn);
}

public static apihttpstream.ResponseUpgrader NewResponseUpgrader() {
    return new responseUpgraderAdapterжResponseUpgrader(Ꮡ(new responseUpgraderAdapter(@delegate: streamspdy.NewResponseUpgrader())));
}

public static apihttpstream.ResponseUpgrader NewResponseUpgraderWithPings(time.Duration pingPeriod) {
    return new responseUpgraderAdapterжResponseUpgrader(Ꮡ(new responseUpgraderAdapter(@delegate: streamspdy.NewResponseUpgraderWithPings(pingPeriod))));
}

public static (apihttpstream.Connection, error) NewClientConnection(net.Conn conn) {
    var (c, err) = streamspdy.NewClientConnection(conn);
    if (err != nil) {
        return (default, err);
    }
    return (wrapConnection(c), default);
}

public static (apihttpstream.Connection, error) NewClientConnectionWithPings(net.Conn conn, time.Duration pingPeriod) {
    var (c, err) = streamspdy.NewClientConnectionWithPings(conn, pingPeriod);
    if (err != nil) {
        return (default, err);
    }
    return (wrapConnection(c), default);
}

public static (apihttpstream.Connection, error) NewServerConnection(net.Conn conn, apihttpstream.NewStreamHandler newStreamHandler) {
    var (c, err) = streamspdy.NewServerConnection(conn, wrapNewStreamHandler(newStreamHandler));
    if (err != nil) {
        return (default, err);
    }
    return (wrapConnection(c), default);
}

public static (apihttpstream.Connection, error) NewServerConnectionWithPings(net.Conn conn, apihttpstream.NewStreamHandler newStreamHandler, time.Duration pingPeriod) {
    var (c, err) = streamspdy.NewServerConnectionWithPings(conn, wrapNewStreamHandler(newStreamHandler), pingPeriod);
    if (err != nil) {
        return (default, err);
    }
    return (wrapConnection(c), default);
}

partial struct streamAdapter {
    internal streamhttp.Stream @delegate;
}

internal static partial (nint, error) Read⁔(/*this*/ ref streamAdapter s, slice<byte> p) {
    return s.@delegate.Read(p);
}

internal static partial (nint, error) Write⁔(/*this*/ ref streamAdapter s, slice<byte> p) {
    return s.@delegate.Write(p);
}

internal static partial error Close⁔(/*this*/ ref streamAdapter s) {
    return s.@delegate.Close();
}

internal static partial error Reset⁔(/*this*/ ref streamAdapter s) {
    return s.@delegate.Reset();
}

internal static partial http.Header Headers⁔(/*this*/ ref streamAdapter s) {
    return s.@delegate.Headers();
}

internal static partial uint32 Identifier⁔(/*this*/ ref streamAdapter s) {
    return s.@delegate.Identifier();
}

partial struct connectionAdapter {
    internal streamhttp.Connection @delegate;
}

internal static partial (apihttpstream.Stream, error) CreateStream⁔(/*this*/ ref connectionAdapter c, http.Header headers) {
    var (stream, err) = c.@delegate.CreateStream(headers);
    if (err != nil) {
        return (default, err);
    }
    return (new streamAdapterжStream(Ꮡ(new streamAdapter(@delegate: stream))), default);
}

internal static partial error Close⁔(/*this*/ ref connectionAdapter c) {
    return c.@delegate.Close();
}

internal static partial /*<-*/channel<bool> CloseChan⁔(/*this*/ ref connectionAdapter c) {
    return c.@delegate.CloseChan();
}

internal static partial void SetIdleTimeout⁔(/*this*/ ref connectionAdapter c, time.Duration timeout) {
    c.@delegate.SetIdleTimeout(timeout);
}

internal static void RemoveStreams⁔(/*this*/ ref connectionAdapter c, params ꓸꓸꓸhttpstreamꓸStream streamsʗp) {
    var streams = streamsʗp.sslice();

    var streamingStreams = new slice<streamhttp.Stream>(0, len(streams));
    foreach (var (_, stream) in range(streams)) {
        if (stream == nil) {
            continue;
        }
        var (s, ok) = stream._<streamhttp.Stream>(ᐧ); if (ok) {
            streamingStreams = append(streamingStreams, s);
        }
    }
    c.@delegate.RemoveStreams(streamingStreams.ꓸꓸꓸ);
}

internal static apihttpstream.Connection wrapConnection(streamhttp.Connection conn) {
    if (conn == nil) {
        return default;
    }
    return new connectionAdapterжConnection(Ꮡ(new connectionAdapter(@delegate: conn)));
}

internal static streamhttp.NewStreamHandler wrapNewStreamHandler(apihttpstream.NewStreamHandler newStreamHandler) {
    if (newStreamHandler == nil) {
        return default;
    }
    return [GoFunc("wrapNewStreamHandler.func1")] (streamhttp.Stream stream, /*<-*/channel<EmptyStruct> replySent) => newStreamHandler(new streamAdapterжStream(Ꮡ(new streamAdapter(@delegate: stream))), replySent);
}

} // end spdy_package
