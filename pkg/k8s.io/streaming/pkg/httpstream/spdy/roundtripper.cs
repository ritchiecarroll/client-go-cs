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

using bufio = bufio_package;
using context = context_package;
using tls = crypto.tls_package;
using base64 = encoding.base64_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using http = go.net.http_package;
using httputil = go.net.http.httputil_package;
using url = go.net.url_package;
using os = os_package;
using strings = strings_package;
using time = time_package;
using proxy = golang.org.x.net.proxy_package;
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using utilnet = go.k8s.io.utils.net_package;
using crypto;
using encoding;
using go.k8s.io.streaming.pkg;
using go.net;
using go.net.http;
using golang.org.x.net;

partial class spdy_package {

partial struct SpdyRoundTripper {
    internal ж<tls.Config> tlsConfig;
    internal net.Conn conn;
    public ж<net.Dialer> Dialer;
    internal Func<ж<http.Request>, (ж<url.URL>, error)> proxier;
    internal time.Duration pingPeriod;
    internal http.RoundTripper upgradeTransport;
}

partial interface tlsClientConfigHolder {
    ж<tls.Config> TLSClientConfig();
}

partial interface roundTripperWrapper :
    http.RoundTripper
{
    http.RoundTripper WrappedRoundTripper();
}

internal delegate (net.Conn, error) dialFunc(context.Context ctx, @string network, @string addr);

internal static tlsClientConfigHolder _ᴛ1ʗ = new SpdyRoundTripperжtlsClientConfigHolder(Ꮡ(new SpdyRoundTripper()));
internal static httpstream.UpgradeRoundTripper _ᴛ2ʗ = new SpdyRoundTripperжUpgradeRoundTripper(Ꮡ(new SpdyRoundTripper()));

public static (ж<SpdyRoundTripper>, error) NewRoundTripper(ж<tls.Config> tlsConfig) {
    return NewRoundTripperWithConfig(new RoundTripperConfig(
        TLS: tlsConfig,
        UpgradeTransport: default
    ));
}

public static (ж<SpdyRoundTripper>, error) NewRoundTripperWithProxy(ж<tls.Config> tlsConfig, Func<ж<http.Request>, (ж<url.URL>, error)> proxier) {
    return NewRoundTripperWithConfig(new RoundTripperConfig(
        TLS: tlsConfig,
        Proxier: proxier,
        UpgradeTransport: default
    ));
}

public static (ж<SpdyRoundTripper>, error) NewRoundTripperWithConfig(RoundTripperConfig cfg) {
    if (cfg.UpgradeTransport != nil) {
        if (cfg.TLS != nil || cfg.Proxier != nil) {
            return (default, fmt.Errorf("SpdyRoundTripper: UpgradeTransport is mutually exclusive to TLSConfig or Proxier"u8));
        }
        var (tlsConfig, err) = tlsConfigForTransport(cfg.UpgradeTransport);
        if (err != nil) {
            return (default, fmt.Errorf("SpdyRoundTripper: unable to retrieve TLS config from UpgradeTransport: %w"u8, err));
        }
        cfg.TLS = tlsConfig;
    }
    if (cfg.Proxier == nil) {
        cfg.Proxier = newProxierWithNoProxyCIDR(http.ProxyFromEnvironment);
    }
    return (Ꮡ(new SpdyRoundTripper(
        tlsConfig: cfg.TLS,
        proxier: cfg.Proxier,
        pingPeriod: cfg.PingPeriod,
        upgradeTransport: cfg.UpgradeTransport
    )), default);
}

internal static Func<ж<http.Request>, (ж<url.URL>, error)> newProxierWithNoProxyCIDR(Func<ж<http.Request>, (ж<url.URL>, error)> @delegate) {
    @string noProxyEnv = os.Getenv("NO_PROXY");
    if (noProxyEnv == ""u8) {
        noProxyEnv = os.Getenv("no_proxy");
    }
    var noProxyRules = strings.Split(noProxyEnv, ",");

    var cidrs = new slice<ж<net.IPNet>>(0, len(noProxyRules));
    foreach (var (_, vᴛ1) in range(noProxyRules)) {
        var noProxyRule = vᴛ1;

        noProxyRule = strings.TrimSpace(noProxyRule);
        if (noProxyRule == ""u8) {
            continue;
        }
        var (_, cidr, err) = utilnet.ParseCIDRSloppy(noProxyRule);
        if (err == nil) {
            cidrs = append(cidrs, cidr);
        }
    }

    if (len(cidrs) == 0) {
        return @delegate;
    }

    var cidrsʗ1 = cidrs;
    return [GoFunc("newProxierWithNoProxyCIDR.func1")] (ж<http.Request> req) => {
        var evalᴛ1 = req.URL.Hostname();
        var ip = utilnet.ParseIPSloppy(evalᴛ1);
        if (ip == nil) {
            return @delegate(req);
        }

        foreach (var (_, cidr) in range(cidrsʗ1)) {
            if (cidr.Contains(ip)) {
                return (default, default);
            }
        }

        return @delegate(req);
    };
}

partial struct RoundTripperConfig {
    public ж<tls.Config> TLS;
    public Func<ж<http.Request>, (ж<url.URL>, error)> Proxier;
    public time.Duration PingPeriod;
    public http.RoundTripper UpgradeTransport;
}

internal static ж<tls.Config> TLSClientConfig⁔(/*this*/ ref SpdyRoundTripper s) {
    return s.tlsConfig;
}

internal static partial (net.Conn, error) Dial⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    net.Conn conn = default;
    error err = default;
    if (s.upgradeTransport != nil) {
        (conn, err) = dialURLWithTransport(req.Context(), req.URL, s.upgradeTransport);
    } else {
        (conn, err) = s.dial(Ꮡreq);
    }
    if (err != nil) {
        return (default, err);
    }

    var errΔ1 = Ꮡreq.Write(net_ConnᴠWriter.ᐧFrom(conn)); if (errΔ1 != nil) {
        conn.Close();
        return (default, errΔ1);
    }

    return (conn, default);
}

internal static (net.Conn, error) dial⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var (proxyURL, err) = s.proxier(Ꮡreq);
    if (err != nil) {
        return (default, err);
    }

    if (proxyURL == nil) {
        return s.dialWithoutProxy(req.Context(), req.URL);
    }

    var exprᴛ1 = proxyURL.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "socks5"u8: {
        return s.dialWithSocks5Proxy(Ꮡreq, proxyURL);
    }
    case {} when exprᴛ1 == "https"u8 || exprᴛ1 == "http"u8 || exprᴛ1 == ""u8: {
        return s.dialWithHttpProxy(Ꮡreq, proxyURL);
    }}

    return (default, fmt.Errorf("proxy URL scheme not supported: %s"u8, proxyURL.Scheme));
}

internal static (net.Conn, error) dialWithHttpProxy⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> Ꮡreq, ж<url.URL> proxyURL) {
    ref var req = ref Ꮡreq.DerefOrNull();

    @string targetHost = canonicalAddr(req.URL);

    ref var proxyReq = ref heap<http.Request>(new http.Request(
        Method: http.MethodConnect,
        URL: Ꮡ(new url.URL()),
        Host: targetHost
    ), out var ᏑproxyReq);

    proxyReq = proxyReq.WithContext(req.Context()).Value;

    @string pa = s.proxyAuth(proxyURL); if (pa != ""u8) {
        proxyReq.Header = new http.Header(new map<@string, slice<@string>>{});
        proxyReq.Header.Set("Proxy-Authorization", pa);
    }

    var (proxyDialConn, err) = s.dialWithoutProxy(proxyReq.Context(), proxyURL);
    if (err != nil) {
        return (default, err);
    }

    var proxyClientConn = httputil.NewProxyClientConn(proxyDialConn, nil);
    (var response, err) = proxyClientConn.Do(ᏑproxyReq);
    if (err != nil && !AreEqual(err, httputil.ErrPersistEOF)) {
        return (default, err);
    }
    if (response != nil && response.StatusCode >= 300 || response.StatusCode < 200) {
        return (default, fmt.Errorf("CONNECT request to %s returned response: %s"u8, proxyURL.Redacted(), response.Status));
    }

    var (rwc, _) = proxyClientConn.Hijack();

    if (req.URL.Scheme == "https"u8) {
        return s.tlsConn(proxyReq.Context(), rwc, targetHost);
    }
    return (rwc, default);
}

internal static partial (net.Conn, error) dialWithSocks5Proxy⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> Ꮡreq, ж<url.URL> ᏑproxyURL) {
    ref var req = ref Ꮡreq.DerefOrNull();
    ref var proxyURL = ref ᏑproxyURL.DerefOrNull();

    @string targetHost = canonicalAddr(req.URL);
    @string proxyDialAddr = canonicalAddr(ᏑproxyURL);

    ж<proxy.Auth> auth = default;
    if (proxyURL.User != nil) {
        ref var pass = ref heap<@string>(out var Ꮡpass);
        (pass, _) = proxyURL.User.Password();
        auth = Ꮡ(new proxy.Auth(
            User: proxyURL.User.Username(),
            Password: pass
        ));
    }

    var dialer = s.Dialer;
    if (dialer == nil) {
        dialer = Ꮡ(new net.Dialer(
            Timeout: (time.Duration)(30000000000L)
        ));
    }

    var (proxyDialer, err) = proxy.SOCKS5("tcp", proxyDialAddr, auth, new net_DialerжDialer(dialer));
    if (err != nil) {
        return (default, err);
    }

    var (contextDialer, ok) = proxyDialer._<proxy.ContextDialer>(ᐧ);
    if (!ok) {
        return (default, errors.New("SOCKS5 Dialer must implement ContextDialer"));
    }

    (var proxyDialConn, err) = contextDialer.DialContext(req.Context(), "tcp", targetHost);
    if (err != nil) {
        return (default, err);
    }

    if (req.URL.Scheme == "https"u8) {
        return s.tlsConn(req.Context(), proxyDialConn, targetHost);
    }
    return (proxyDialConn, default);
}

internal static (net.Conn, error) tlsConn⁔(/*this*/ ref SpdyRoundTripper s, context.Context ctx, net.Conn rwc, @string targetHost) {
    ref var host = ref heap<@string>(out var Ꮡhost);
    (host, _, var err) = net.SplitHostPort(targetHost);
    if (err != nil) {
        return (default, err);
    }

    var tlsConfig = s.tlsConfig;
    switch (ᐧ) {
    case {} when tlsConfig == nil: {
        tlsConfig = Ꮡ(new tls.Config(ServerName: host));
        break;
    }
    case {} when len(tlsConfig.ServerName) is 0: {
        tlsConfig = tlsConfig.Clone();
        tlsConfig.ServerName = host;
        break;
    }}

    var tlsConn = tls.Client(rwc, tlsConfig);

    var errΔ1 = tlsConn.HandshakeContext(ctx); if (errΔ1 != nil) {
        tlsConn.Close();
        return (default, errΔ1);
    }

    return (new tls.ConnжConn(tlsConn), default);
}

internal static (net.Conn, error) dialWithoutProxy⁔(/*this*/ ref SpdyRoundTripper s, context.Context ctx, ж<url.URL> Ꮡurl) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    @string dialAddr = canonicalAddr(Ꮡurl);
    var dialer = s.Dialer;
    if (dialer == nil) {
        dialer = Ꮡ(new net.Dialer());
    }

    if (urlΔ1.Scheme == "http"u8) {
        return dialer.DialContext(ctx, "tcp", dialAddr);
    }

    var tlsDialer = new tls.Dialer(
        NetDialer: dialer,
        Config: s.tlsConfig
    );
    return tlsDialer.DialContext(ctx, "tcp", dialAddr);
}

internal static @string proxyAuth⁔(/*this*/ ref SpdyRoundTripper s, ж<url.URL> ᏑproxyURL) {
    ref var proxyURL = ref ᏑproxyURL.DerefOrNull();

    if (ᏑproxyURL == nil || proxyURL.User == nil) {
        return "";
    }
    @string username = proxyURL.User.Username();
    var (password, _) = proxyURL.User.Password();
    @string auth = username + ":"u8 + password;
    return "Basic "u8 + base64.StdEncoding.EncodeToString(slice<byte>(auth));
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref SpdyRoundTripper s, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    Ꮡreq = req.Clone(req.Context()); req = ref Ꮡreq.DerefOrNull();
    req.Header = req.Header.Clone();
    req.Header.Add(httpstream.HeaderConnection, httpstream.HeaderUpgrade);
    req.Header.Add(httpstream.HeaderUpgrade, HeaderSpdy31);

    var (conn, err) = s.Dial(Ꮡreq);
    if (err != nil) {
        return (default, err);
    }

    var responseReader = bufio.NewReader(net_ConnᴠReader.ᐧFrom(conn));

    (var resp, err) = http.ReadResponse(responseReader, nil);
    if (err != nil) {
        conn.Close();
        return (default, err);
    }

    s.conn = conn;

    return (resp, default);
}

internal static (httpstream.Connection, error) NewConnection⁔(/*this*/ ж<SpdyRoundTripper> Ꮡs, ж<http.Response> Ꮡresp) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var resp = ref Ꮡresp.DerefOrNull();

    @string connectionHeader = strings.ToLower(resp.Header.Get(httpstream.HeaderConnection));
    @string upgradeHeader = strings.ToLower(resp.Header.Get(httpstream.HeaderUpgrade));
    if ((resp.StatusCode != http.StatusSwitchingProtocols) || !strings.Contains(connectionHeader, strings.ToLower(httpstream.HeaderUpgrade)) || !strings.Contains(upgradeHeader, strings.ToLower(HeaderSpdy31))) {
        deferᶠ(Ꮡresp.Value.Body.Close, ref ᒐ);
        var (responseErrorBytes, err) = io.ReadAll(resp.Body);
        if (err != nil) {
            return (default, fmt.Errorf("unable to upgrade connection: unable to read error from server response"u8));
        }
        return (default, fmt.Errorf("unable to upgrade connection: %s"u8, upgradeErrorMessage(responseErrorBytes)));
    }

    return NewClientConnectionWithPings(s.conn, s.pingPeriod);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (ж<tls.Config>, error) tlsConfigForTransport(http.RoundTripper transport) {
    if (transport == nil) {
        return (default, default);
    }
    switch (transport.type()) {
    case ж<http.Transport> transportΔ1: {
        return (transportΔ1.TLSClientConfig, default);
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<tlsClientConfigHolder>(out var transportΔ1): {
        return (transportΔ1.TLSClientConfig(), default);
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<roundTripperWrapper>(out var transportΔ1): {
        return tlsConfigForTransport(transportΔ1.WrappedRoundTripper());
    }
    default: {
        var transportΔ1 = transport;
        return (default, fmt.Errorf("transport %T does not expose TLS client config"u8, transportΔ1));
    }}
}

internal static @string canonicalAddr(ж<url.URL> Ꮡurl) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    @string host = urlΔ1.Hostname();
    @string port = urlΔ1.Port();
    if (len(port) == 0) {
        var exprᴛ1 = strings.ToLower(urlΔ1.Scheme);
        switch (ᐧ) {
        case {} when exprᴛ1 == "http"u8 || exprᴛ1 == "ws"u8: {
            port = "80";
            break;
        }
        case {} when exprᴛ1 == "https"u8 || exprᴛ1 == "wss"u8: {
            port = "443";
            break;
        }}

    }
    return net.JoinHostPort(host, port);
}

internal partial struct upgradeErrorMessage_statusLike /*dyn*/ {
    public @string Message; /*`json:"message"`*/
    public @string Error; /*`json:"error"`*/
}

internal static @string upgradeErrorMessage(slice<byte> responseErrorBytes) {
    ref var status = ref heap(new upgradeErrorMessage_statusLike(), out var Ꮡstatus);
    var err = json.Unmarshal(responseErrorBytes, Ꮡstatus); if (err == nil) {
        @string msgΔ1 = strings.TrimSpace(status.Message); if (msgΔ1 != ""u8) {
            return msgΔ1;
        }
        @string msgΔ2 = strings.TrimSpace(status.Error); if (msgΔ2 != ""u8) {
            return msgΔ2;
        }
    }

    @string msg = strings.TrimSpace((@string)responseErrorBytes);
    if (msg == ""u8) {
        return "empty server response";
    }
    return msg;
}

internal static (net.Conn, error) dialURLWithTransport(context.Context ctx, ж<url.URL> Ꮡurl, http.RoundTripper transport) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    @string dialAddr = canonicalAddr(Ꮡurl);

    var (dialer, err) = dialerFor(transport);
    if (err != nil) {
        dialer = default;
    }

    var exprᴛ1 = urlΔ1.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "http"u8: {
        if (dialer != nil) {
            return dialer(ctx, "tcp", dialAddr);
        }
        ref var d = ref heap(new net.Dialer(), out var Ꮡd);
        return Ꮡd.DialContext(ctx, "tcp", dialAddr);
    }
    case {} when exprᴛ1 == "https"u8: {
        var (tlsConfig, errΔ5) = tlsConfigForTransport(transport);
        if (errΔ5 != nil) {
            tlsConfig = default;
        }

        if (dialer != nil) {
            var (netConn, errΔ6) = dialer(ctx, "tcp", dialAddr);
            if (errΔ6 != nil) {
                return (default, errΔ6);
            }

            if (tlsConfig == nil) {
                tlsConfig = Ꮡ(new tls.Config(InsecureSkipVerify: true));
            } else if (len(tlsConfig.ServerName) == 0 && !tlsConfig.InsecureSkipVerify) {
                @string inferredHost = dialAddr;
                var (host, _, errΔ7) = net.SplitHostPort(dialAddr); if (errΔ7 == nil) {
                    inferredHost = host;
                }
                var tlsConfigCopy = tlsConfig.Clone();
                tlsConfigCopy.ServerName = inferredHost;
                tlsConfig = tlsConfigCopy;
            }

            if (supportsHTTP11(tlsConfig.NextProtos)) {
                tlsConfig = tlsConfig.Clone();
                tlsConfig.NextProtos = ["http/1.1"];
            }

            var tlsConn = tls.Client(netConn, tlsConfig);
            var errΔ8 = tlsConn.HandshakeContext(ctx); if (errΔ8 != nil) {
                netConn.Close();
                return (default, errΔ8);
            }
            return (new tls.ConnжConn(tlsConn), default);
        }

        var tlsDialer = new tls.Dialer(Config: tlsConfig);
        return tlsDialer.DialContext(ctx, "tcp", dialAddr);
    }
    default: {
        return (default, fmt.Errorf("unknown scheme: %s"u8, urlΔ1.Scheme));
    }}

}

internal static (dialFunc, error) dialerFor(http.RoundTripper transport) {
    if (transport == nil) {
        return (default, default);
    }

    switch (transport.type()) {
    case ж<http.Transport> transportΔ1: {
        if (transportΔ1.DialContext != nil) {
            return ((transportΔ1.DialContext is {} fnᴛ1 ? new dialFunc(fnᴛ1) : null), default);
        }
        if (transportΔ1.Dial != nil) {
            return ([GoFunc("dialerFor.func1")] (context.Context ctx, @string network, @string addr) => transportΔ1.Dial(network, addr), default);
        }
        return (default, default);
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<roundTripperWrapper>(out var transportΔ1): {
        return dialerFor(transportΔ1.WrappedRoundTripper());
    }
    default: {
        var transportΔ1 = transport;
        return (default, fmt.Errorf("unknown transport type: %T"u8, transportΔ1));
    }}
}

internal static bool supportsHTTP11(slice<@string> nextProtos) {
    if (len(nextProtos) == 0) {
        return true;
    }
    foreach (var (_, proto) in range(nextProtos)) {
        if (proto == "http/1.1"u8) {
            return true;
        }
    }
    return false;
}

} // end spdy_package
