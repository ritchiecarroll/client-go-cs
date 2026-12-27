// Copyright 2017 The Gorilla WebSocket Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.github.com.gorilla;

using bufio = bufio_package;
using bytes = bytes_package;
using context = context_package;
using base64 = encoding.base64_package;
using errors = errors_package;
using net = net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using strings = strings_package;
using proxy = golang.org.x.net.proxy_package;
using encoding;
using go.net;
using golang.org.x.net;
using io = io_package;

partial class websocket_package {

internal delegate (net.Conn, error) netDialerFunc(context.Context ctx, @string network, @string addr);

internal static partial (net.Conn, error) Dial⁔(/*this*/ netDialerFunc fn, @string network, @string addr) {
    return fn(context.Background(), network, addr);
}

internal static partial (net.Conn, error) DialContext⁔(/*this*/ netDialerFunc fn, context.Context ctx, @string network, @string addr) {
    return fn(ctx, network, addr);
}

internal static (netDialerFunc, error) proxyFromURL(ж<url.URL> ᏑproxyURL, netDialerFunc forwardDial) {
    ref var proxyURL = ref ᏑproxyURL.DerefOrNull();

    if (proxyURL.Scheme == "http"u8 || proxyURL.Scheme == "https"u8) {
        return ((Ꮡ(new httpProxyDialer(proxyURL: ᏑproxyURL, forwardDial: forwardDial))).DialContext, default);
    }
    var (dialer, err) = proxy.FromURL(ᏑproxyURL, new netDialerFuncᴠDialer(forwardDial));
    if (err != nil) {
        return (default, err);
    }
    {
        var (d, ok) = dialer._<proxy.ContextDialer>(ᐧ); if (ok) {
            return (d.DialContext, default);
        }
    }
    var dialerʗ1 = dialer;
    return ([GoFunc("proxyFromURL.func1")] (context.Context ctx, @string netΔ1, @string addr) => dialerʗ1.Dial(netΔ1, addr), default);
}

partial struct httpProxyDialer {
    internal ж<url.URL> proxyURL;
    internal netDialerFunc forwardDial;
}

internal static partial (net.Conn, error) DialContext⁔(/*this*/ ref httpProxyDialer hpd, context.Context ctx, @string network, @string addr) {
    var (hostPort, _) = hostPortNoPort(ref (hpd.proxyURL).DerefOrNull());
    var (conn, err) = hpd.forwardDial(ctx, network, hostPort);
    if (err != nil) {
        return (default, err);
    }

    var connectHeader = new http.Header(0);
    var user = hpd.proxyURL.User; if (user != nil) {
        @string proxyUser = user.Username();
        var (proxyPassword, passwordSet) = user.Password(); if (passwordSet) {
            @string credential = base64.StdEncoding.EncodeToString(slice<byte>(proxyUser + ":" + proxyPassword));
            connectHeader.Set("Proxy-Authorization", "Basic "u8 + credential);
        }
    }
    var connectReq = Ꮡ(new http.Request(
        Method: http.MethodConnect,
        URL: Ꮡ(new url.URL(Opaque: addr)),
        Host: addr,
        Header: connectHeader
    ));

    var errΔ1 = connectReq.Write(net_ConnᴠWriter.ᐧFrom(conn)); if (errΔ1 != nil) {
        conn.Close();
        return (default, errΔ1);
    }

    var br = bufio.NewReader(net_ConnᴠReader.ᐧFrom(conn));
    (var resp, err) = http.ReadResponse(br, connectReq);
    if (err != nil) {
        conn.Close();
        return (default, err);
    }

    br.Reset(new bytes_ReaderжReader(bytes.NewReader(default)));
    _ = resp.Body.Close();

    if (resp.StatusCode != http.StatusOK) {
        _ = conn.Close();
        var f = strings.SplitN(resp.Status, " ", 2);
        return (default, errors.New(f[1]));
    }
    return (conn, default);
}

} // end websocket_package
