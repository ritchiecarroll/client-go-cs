/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

using fmt = fmt_package;
using http = go.net.http_package;
using os = os_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using oauth2 = golang.org.x.oauth2_package;
using utilnet = go.k8s.io.apimachinery.pkg.util.net_package;
using klog = go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using go.k8s.io.klog.v2;
using go.net;
using golang.org.x;
using logr = github.com.go_logr.logr_package;
using net = go.k8s.io.apimachinery.pkg.util.net_package;

partial class transport_package {

public static Func<http.RoundTripper, http.RoundTripper> TokenSourceWrapTransport(oauth2.TokenSource ts) {
    return [GoFunc("TokenSourceWrapTransport.func1")] (http.RoundTripper rt) => new tokenSourceTransportжRoundTripper(Ꮡ(new tokenSourceTransport(
            @base: rt,
            ort: new oauth2.TransportжRoundTripper(Ꮡ(new oauth2.Transport(
                Source: ts,
                Base: rt
            )))
        )));
}

partial interface ResettableTokenSource :
    oauth2.TokenSource
{
    void ResetTokenOlderThan(time.Time _);
}

public static Func<http.RoundTripper, http.RoundTripper> ResettableTokenSourceWrapTransport(ResettableTokenSource ts) {
    return [GoFunc("ResettableTokenSourceWrapTransport.func1")] (http.RoundTripper rt) => new tokenSourceTransportжRoundTripper(Ꮡ(new tokenSourceTransport(
            @base: rt,
            ort: new oauth2.TransportжRoundTripper(Ꮡ(new oauth2.Transport(
                Source: ts,
                Base: rt
            ))),
            src: ts
        )));
}

public static ж<cachingTokenSource> NewCachedFileTokenSource(@string path) {
    return Ꮡ(new cachingTokenSource(
        now: time.Now,
        leeway: (time.Duration)(10000000000L),
        @base: new fileTokenSourceжTokenSource(Ꮡ(new fileTokenSource(
            path: path,
            period: time.Minute
        )))
    ));
}

public static ж<cachingTokenSource> NewCachedTokenSource(oauth2.TokenSource ts) {
    return Ꮡ(new cachingTokenSource(
        now: time.Now,
        @base: ts
    ));
}

partial struct tokenSourceTransport {
    internal http.RoundTripper @base;
    internal http.RoundTripper ort;
    internal ResettableTokenSource src;
}

internal static utilnet.RoundTripperWrapper _ᴛ13ʗ = new tokenSourceTransportжRoundTripperWrapper(Ꮡ(new tokenSourceTransport()));

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref tokenSourceTransport tst, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (req.Header.Get("Authorization") != ""u8) {
        return tst.@base.RoundTrip(Ꮡreq);
    }
    var start = time.Now();
    var (resp, err) = tst.ort.RoundTrip(Ꮡreq);
    if (err == nil && resp != nil && resp.StatusCode == 401 && tst.src != nil) {
        tst.src.ResetTokenOlderThan(start);
    }
    return (resp, err);
}

internal static void CancelRequest⁔(/*this*/ ref tokenSourceTransport tst, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (req.Header.Get("Authorization") != ""u8) {
        tryCancelRequest(tst.@base, Ꮡreq);
        return;
    }
    tryCancelRequest(tst.ort, Ꮡreq);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref tokenSourceTransport tst) { return tst.@base; }

partial struct fileTokenSource {
    internal @string path;
    internal time.Duration period;
}

internal static oauth2.TokenSource _ᴛ14ʗ = ((oauth2.TokenSource)new fileTokenSourceжTokenSource(Ꮡ(new fileTokenSource())));

internal static (ж<oauth2.Token>, error) Token⁔(/*this*/ ref fileTokenSource ts) {
    var (tokb, err) = os.ReadFile(ts.path);
    if (err != nil) {
        return (default, fmt.Errorf("failed to read token file %q: %v"u8, ts.path, err));
    }
    ref var tok = ref heap<@string>(strings.TrimSpace((@string)tokb), out var Ꮡtok);
    if (len(tok) == 0) {
        return (default, fmt.Errorf("read empty token from file %q"u8, ts.path));
    }

    return (Ꮡ(new oauth2.Token(
        AccessToken: tok,
        Expiry: time.Now().Add(ts.period)
    )), default);
}

public partial struct cachingTokenSource {
    internal oauth2.TokenSource @base;
    internal time.Duration leeway;
    /*embed*/ public sync_package.RWMutex RWMutex;
    internal ж<oauth2.Token> tok;
    internal time.Time t;
    internal Func<time.Time> now;
}

internal static (ж<oauth2.Token>, error) Token⁔(/*this*/ ж<cachingTokenSource> Ꮡts) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var ts = ref Ꮡts.DerefOrNull();

    var now = ts.now();
    Ꮡts.of(cachingTokenSource.ᏑRWMutex).RLock();
    var tok = ts.tok;
    Ꮡts.of(cachingTokenSource.ᏑRWMutex).RUnlock();

    if (tok != nil && tok.Expiry.Add(-1 * ts.leeway).After(now)) {
        return (tok, default);
    }

    Ꮡts.of(cachingTokenSource.ᏑRWMutex).Lock();
    /* defer ts.Unlock() */ ᒐd1 = true;
    var tokΔ1 = ts.tok; if (tokΔ1 != nil && tokΔ1.Expiry.Add(-1 * ts.leeway).After(now)) {
        return (tokΔ1, default);
    }

    (tok, var err) = ts.@base.Token();
    if (err != nil) {
        if (ts.tok == nil) {
            return (default, err);
        }
        klog.TODO().Error(err, "Unable to rotate token");
        return (ts.tok, default);
    }

    ts.t = ts.now();
    ts.tok = tok;
    return (tok, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡts.of(cachingTokenSource.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void ResetTokenOlderThan⁔(/*this*/ ж<cachingTokenSource> Ꮡts, time.Time t) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var ts = ref Ꮡts.DerefOrNull();

    Ꮡts.of(cachingTokenSource.ᏑRWMutex).Lock();
    /* defer ts.Unlock() */ ᒐd1 = true;
    if (ts.t.Before(t)) {
        ts.tok = default;
        ts.t = new time.Time();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡts.of(cachingTokenSource.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

} // end transport_package
