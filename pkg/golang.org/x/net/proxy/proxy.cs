// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using errors = errors_package;
using net = net_package;
using url = go.net.url_package;
using os = os_package;
using sync = sync_package;
using go.net;

partial class proxy_package {

partial interface Dialer {
    (net.Conn c, error err) Dial(@string network, @string addr);
}

partial struct Auth {
    public @string User, Password;
}

public static Dialer FromEnvironment() {
    return FromEnvironmentUsing(Direct);
}

public static Dialer FromEnvironmentUsing(Dialer forward) {
    @string allProxy = allProxyEnv.Get();
    if (len(allProxy) == 0) {
        return forward;
    }

    var (proxyURL, err) = url.Parse(allProxy);
    if (err != nil) {
        return forward;
    }
    (var proxy, err) = FromURL(proxyURL, forward);
    if (err != nil) {
        return forward;
    }

    @string noProxy = noProxyEnv.Get();
    if (len(noProxy) == 0) {
        return proxy;
    }

    var perHost = NewPerHost(proxy, forward);
    perHost.AddFromString(noProxy);
    return new PerHostжDialer(perHost);
}

internal static map<@string, Func<ж<url.URL>, Dialer, (Dialer, error)>> proxySchemes;

public static void RegisterDialerType(@string scheme, Func<ж<url.URL>, Dialer, (Dialer, error)> f) {
    if (proxySchemes == nil) {
        proxySchemes = new map<@string, Func<ж<url.URL>, Dialer, (Dialer, error)>>();
    }
    proxySchemes[scheme] = f;
}

public static (Dialer, error) FromURL(ж<url.URL> Ꮡu, Dialer forward) {
    ref var u = ref Ꮡu.DerefOrNull();

    ж<Auth> auth = default;
    if (u.User != nil) {
        auth = @new<Auth>();
        auth.User = u.User.Username();
        var (p, ok) = u.User.Password(); if (ok) {
            auth.Password = p;
        }
    }

    var exprᴛ1 = u.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "socks5"u8 || exprᴛ1 == "socks5h"u8: {
        @string addr = u.Hostname();
        @string port = u.Port();
        if (port == ""u8) {
            port = "1080";
        }
        return SOCKS5("tcp", net.JoinHostPort(addr, port), auth, forward);
    }}

    if (proxySchemes != nil) {
        var (f, ok) = proxySchemes[u.Scheme, ꟷ]; if (ok) {
            return f(Ꮡu, forward);
        }
    }

    return (default, errors.New("proxy: unknown scheme: "u8 + u.Scheme));
}

internal static ж<envOnce> allProxyEnv = Ꮡ(new envOnce(
    names: ["ALL_PROXY", "all_proxy"]
));
internal static ж<envOnce> noProxyEnv = Ꮡ(new envOnce(
    names: ["NO_PROXY", "no_proxy"]
));

partial struct envOnce {
    internal slice<@string> names;
    internal sync.Once once;
    internal @string val;
}

internal static @string Get⁔(/*this*/ ж<envOnce> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    Ꮡe.Ꮡonce.Do(Ꮡe.init);
    return e.val;
}

internal static void init⁔(/*this*/ ref envOnce e) {
    foreach (var (_, n) in range(e.names)) {
        e.val = os.Getenv(n);
        if (e.val != ""u8) {
            return;
        }
    }
}

internal static void reset⁔(/*this*/ ref envOnce e) {
    e.once = new sync.Once();
    e.val = "";
}

} // end proxy_package
