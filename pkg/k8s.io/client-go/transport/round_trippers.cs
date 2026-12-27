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

namespace go.k8s.io.client_go;

using tls = crypto.tls_package;
using fmt = fmt_package;
using http = go.net.http_package;
using httptrace = go.net.http.httptrace_package;
using sort = sort_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using logr = github.com.go_logr.logr_package;
using oauth2 = golang.org.x.oauth2_package;
using utilnet = go.k8s.io.apimachinery.pkg.util.net_package;
using klog = go.k8s.io.klog.v2.klog_package;
using context = context_package;
using crypto;
using github.com.go_logr;
using go.k8s.io.klog.v2;
using go.net;
using go.net.http;
using golang.org.x;
using io = io_package;
using net = go.k8s.io.apimachinery.pkg.util.net_package;
using ꓸꓸꓸDebugLevel = variadic<transport_package.DebugLevel>;

partial class transport_package {

public static (http.RoundTripper, error) HTTPWrappersForConfig(ж<Config> Ꮡconfig, http.RoundTripper rt) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (config.WrapTransport != nil) {
        rt = config.WrapTransport(rt);
    }

    rt = DebugWrappers(rt);

    switch (ᐧ) {
    case {} when config.HasBasicAuth() && config.HasTokenAuth(): {
        return (default, fmt.Errorf("username/password or bearer token may be set, but not both"u8));
    }
    case {} when config.HasTokenAuth(): {
        error err = default;
        (rt, err) = NewBearerAuthWithRefreshRoundTripper(config.BearerToken, config.BearerTokenFile, rt);
        if (err != nil) {
            return (default, err);
        }
        break;
    }
    case {} when config.HasBasicAuth(): {
        rt = NewBasicAuthRoundTripper(config.Username, config.Password, rt);
        break;
    }}

    if (len(config.UserAgent) > 0) {
        rt = NewUserAgentRoundTripper(config.UserAgent, rt);
    }
    if (len(config.Impersonate.UserName) > 0 || len(config.Impersonate.UID) > 0 || len(config.Impersonate.Groups) > 0 || len(config.Impersonate.Extra) > 0) {
        rt = NewImpersonatingRoundTripper(config.Impersonate, rt);
    }
    return (rt, default);
}

public static http.RoundTripper DebugWrappers(http.RoundTripper rt) {
    if (klog.V(6).Enabled()) {
        rt = NewDebuggingRoundTripper(rt, DebugByContext);
    }
    return rt;
}

partial struct authProxyRoundTripper {
    internal @string username;
    internal @string uid;
    internal slice<@string> groups;
    internal map<@string, slice<@string>> extra;
    internal http.RoundTripper rt;
}

internal static utilnet.RoundTripperWrapper _ᴛ5ʗ = new authProxyRoundTripperжRoundTripperWrapper(Ꮡ(new authProxyRoundTripper()));

public static http.RoundTripper NewAuthProxyRoundTripper(@string username, @string uid, slice<@string> groups, map<@string, slice<@string>> extra, http.RoundTripper rt) {
    return new authProxyRoundTripperжRoundTripper(Ꮡ(new authProxyRoundTripper(
        username: username,
        uid: uid,
        groups: groups,
        extra: extra,
        rt: rt
    )));
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref authProxyRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    Ꮡreq = utilnet.CloneRequest(Ꮡreq); req = ref Ꮡreq.DerefOrNull();
    SetAuthProxyHeaders(Ꮡreq, rt.username, rt.uid, rt.groups, rt.extra);

    return rt.rt.RoundTrip(Ꮡreq);
}

public static void SetAuthProxyHeaders(ж<http.Request> Ꮡreq, @string username, @string uid, slice<@string> groups, map<@string, slice<@string>> extra) {
    ref var req = ref Ꮡreq.DerefOrNull();

    req.Header.Del("X-Remote-User");
    req.Header.Del("X-Remote-Uid");
    req.Header.Del("X-Remote-Group");
    foreach (var (key, _) in req.Header) {
        if (strings.HasPrefix(strings.ToLower(key), strings.ToLower("X-Remote-Extra-"))) {
            req.Header.Del(key);
        }
    }

    req.Header.Set("X-Remote-User", username);
    if (len(uid) > 0) {
        req.Header.Set("X-Remote-Uid", uid);
    }
    foreach (var (_, group) in range(groups)) {
        req.Header.Add("X-Remote-Group", group);
    }
    foreach (var (key, values) in extra) {
        foreach (var (_, value) in range(values)) {
            var evalᴛ1 = headerKeyEscape(key);
            req.Header.Add("X-Remote-Extra-"u8 + evalᴛ1, value);
        }
    }
}

internal static void CancelRequest⁔(/*this*/ ref authProxyRoundTripper rt, ж<http.Request> req) {
    tryCancelRequest(rt.WrappedRoundTripper(), req);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref authProxyRoundTripper rt) { return rt.rt; }

partial struct userAgentRoundTripper {
    internal @string agent;
    internal http.RoundTripper rt;
}

internal static utilnet.RoundTripperWrapper _ᴛ6ʗ = new userAgentRoundTripperжRoundTripperWrapper(Ꮡ(new userAgentRoundTripper()));

public static http.RoundTripper NewUserAgentRoundTripper(@string agent, http.RoundTripper rt) {
    return new userAgentRoundTripperжRoundTripper(Ꮡ(new userAgentRoundTripper(agent, rt)));
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref userAgentRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(req.Header.Get("User-Agent")) != 0) {
        return rt.rt.RoundTrip(Ꮡreq);
    }
    Ꮡreq = utilnet.CloneRequest(Ꮡreq); req = ref Ꮡreq.DerefOrNull();
    req.Header.Set("User-Agent", rt.agent);
    return rt.rt.RoundTrip(Ꮡreq);
}

internal static void CancelRequest⁔(/*this*/ ref userAgentRoundTripper rt, ж<http.Request> req) {
    tryCancelRequest(rt.WrappedRoundTripper(), req);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref userAgentRoundTripper rt) { return rt.rt; }

partial struct basicAuthRoundTripper {
    internal @string username;
    internal @string password; /*`datapolicy:"password"`*/
    internal http.RoundTripper rt;
}

internal static utilnet.RoundTripperWrapper _ᴛ7ʗ = new basicAuthRoundTripperжRoundTripperWrapper(Ꮡ(new basicAuthRoundTripper()));

public static http.RoundTripper NewBasicAuthRoundTripper(@string username, @string password, http.RoundTripper rt) {
    return new basicAuthRoundTripperжRoundTripper(Ꮡ(new basicAuthRoundTripper(username, password, rt)));
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref basicAuthRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(req.Header.Get("Authorization")) != 0) {
        return rt.rt.RoundTrip(Ꮡreq);
    }
    Ꮡreq = utilnet.CloneRequest(Ꮡreq); req = ref Ꮡreq.DerefOrNull();
    req.SetBasicAuth(rt.username, rt.password);
    return rt.rt.RoundTrip(Ꮡreq);
}

internal static void CancelRequest⁔(/*this*/ ref basicAuthRoundTripper rt, ж<http.Request> req) {
    tryCancelRequest(rt.WrappedRoundTripper(), req);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref basicAuthRoundTripper rt) { return rt.rt; }

public static readonly @string ImpersonateUserHeader = "Impersonate-User"u8;
public static readonly @string ImpersonateUIDHeader = "Impersonate-Uid"u8;
public static readonly @string ImpersonateGroupHeader = "Impersonate-Group"u8;
public static readonly @string ImpersonateUserExtraHeaderPrefix = "Impersonate-Extra-"u8;

partial struct impersonatingRoundTripper {
    internal ImpersonationConfig impersonate;
    internal http.RoundTripper @delegate;
}

internal static utilnet.RoundTripperWrapper _ᴛ8ʗ = new impersonatingRoundTripperжRoundTripperWrapper(Ꮡ(new impersonatingRoundTripper()));

public static http.RoundTripper NewImpersonatingRoundTripper(ImpersonationConfig impersonate, http.RoundTripper @delegate) {
    return new impersonatingRoundTripperжRoundTripper(Ꮡ(new impersonatingRoundTripper(impersonate, @delegate)));
}

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref impersonatingRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(req.Header.Get(ImpersonateUserHeader)) != 0) {
        return rt.@delegate.RoundTrip(Ꮡreq);
    }
    Ꮡreq = utilnet.CloneRequest(Ꮡreq); req = ref Ꮡreq.DerefOrNull();
    req.Header.Set(ImpersonateUserHeader, rt.impersonate.UserName);
    if (rt.impersonate.UID != ""u8) {
        req.Header.Set(ImpersonateUIDHeader, rt.impersonate.UID);
    }
    foreach (var (_, group) in range(rt.impersonate.Groups)) {
        req.Header.Add(ImpersonateGroupHeader, group);
    }
    foreach (var (k, vv) in rt.impersonate.Extra) {
        foreach (var (_, v) in range(vv)) {
            var evalᴛ1 = headerKeyEscape(k);
            req.Header.Add(ImpersonateUserExtraHeaderPrefix + evalᴛ1, v);
        }
    }

    return rt.@delegate.RoundTrip(Ꮡreq);
}

internal static void CancelRequest⁔(/*this*/ ref impersonatingRoundTripper rt, ж<http.Request> req) {
    tryCancelRequest(rt.WrappedRoundTripper(), req);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref impersonatingRoundTripper rt) { return rt.@delegate; }

partial struct bearerAuthRoundTripper {
    internal @string bearer;
    internal oauth2.TokenSource source;
    internal http.RoundTripper rt;
}

internal static utilnet.RoundTripperWrapper _ᴛ9ʗ = new bearerAuthRoundTripperжRoundTripperWrapper(Ꮡ(new bearerAuthRoundTripper()));

public static http.RoundTripper NewBearerAuthRoundTripper(@string bearer, http.RoundTripper rt) {
    return new bearerAuthRoundTripperжRoundTripper(Ꮡ(new bearerAuthRoundTripper(bearer, default, rt)));
}

public static (http.RoundTripper, error) NewBearerAuthWithRefreshRoundTripper(@string bearer, @string tokenFile, http.RoundTripper rt) {
    if (len(tokenFile) == 0) {
        return (new bearerAuthRoundTripperжRoundTripper(Ꮡ(new bearerAuthRoundTripper(bearer, default, rt))), default);
    }
    var source = NewCachedFileTokenSource(tokenFile);
    if (len(bearer) == 0) {
        var (token, err) = source.Token();
        if (err != nil) {
            return (default, err);
        }
        bearer = token.AccessToken;
    }
    return (new bearerAuthRoundTripperжRoundTripper(Ꮡ(new bearerAuthRoundTripper(bearer, new cachingTokenSourceжTokenSource(source), rt))), default);
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref bearerAuthRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(req.Header.Get("Authorization")) != 0) {
        return rt.rt.RoundTrip(Ꮡreq);
    }

    Ꮡreq = utilnet.CloneRequest(Ꮡreq); req = ref Ꮡreq.DerefOrNull();
    @string token = rt.bearer;
    if (rt.source != nil) {
        var (refreshedToken, err) = rt.source.Token(); if (err == nil) {
            token = refreshedToken.AccessToken;
        }
    }
    req.Header.Set("Authorization", "Bearer "u8 + token);
    return rt.rt.RoundTrip(Ꮡreq);
}

internal static void CancelRequest⁔(/*this*/ ref bearerAuthRoundTripper rt, ж<http.Request> req) {
    tryCancelRequest(rt.WrappedRoundTripper(), req);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref bearerAuthRoundTripper rt) { return rt.rt; }

partial struct requestInfo {
    public http.Header RequestHeaders; /*`datapolicy:"token"`*/
    public @string RequestVerb;
    public @string RequestURL;
    public @string ResponseStatus;
    public http.Header ResponseHeaders;
    public error ResponseErr;
    internal sync.Mutex muTrace;
    public time.Duration DNSLookup;
    public time.Duration Dialing;
    public time.Duration GetConnection;
    public time.Duration TLSHandshake;
    public time.Duration ServerProcessing;
    public bool ConnectionReused;
    public time.Duration Duration;
}

internal static ж<requestInfo> newRequestInfo(ref http.Request req) {
    return Ꮡ(new requestInfo(
        RequestURL: req.URL.String(),
        RequestVerb: req.Method,
        RequestHeaders: req.Header
    ));
}

internal static void complete⁔(/*this*/ ref requestInfo r, ж<http.Response> Ꮡresponse, error err) {
    ref var response = ref Ꮡresponse.DerefOrNull();

    if (err != nil) {
        r.ResponseErr = err;
        return;
    }
    r.ResponseStatus = response.Status;
    r.ResponseHeaders = response.Header;
}

internal static @string toCurl⁔(/*this*/ ref requestInfo r) {
    @string headers = "";
    foreach (var (key, values) in r.RequestHeaders) {
        foreach (var (_, vᴛ1) in range(values)) {
            var value = vᴛ1;

            value = maskValue(key, value);
            headers += fmt.Sprintf(@" -H %q"u8, fmt.Sprintf("%s: %s"u8, key, value));
        }
    }

    return fmt.Sprintf("curl -v -X%s %s '%s'\n"u8, r.RequestVerb, headers, r.RequestURL);
}

partial struct debuggingRoundTripper {
    internal http.RoundTripper delegatedRoundTripper;
    internal nint levels;
}

internal static utilnet.RoundTripperWrapper _ᴛ10ʗ = new debuggingRoundTripperжRoundTripperWrapper(Ꮡ(new debuggingRoundTripper()));

partial struct DebugLevel /*num:nint*/;

public static DebugLevel DebugJustURL => /* iota */ 0;
public static DebugLevel DebugURLTiming => 1;
public static DebugLevel DebugCurlCommand => 2;
public static DebugLevel DebugRequestHeaders => 3;
public static DebugLevel DebugResponseStatus => 4;
public static DebugLevel DebugResponseHeaders => 5;
public static DebugLevel DebugDetailedTiming => 6;
public static DebugLevel DebugByContext => 7;

internal static UntypedInt levelsV6 => /* (1 << DebugURLTiming) */ 2;
internal static UntypedInt levelsV7 => /* (1 << DebugJustURL) | (1 << DebugRequestHeaders) | (1 << DebugResponseStatus) */ 25;
internal static UntypedInt levelsV8 => /* (1 << DebugJustURL) | (1 << DebugRequestHeaders) | (1 << DebugResponseStatus) | (1 << DebugResponseHeaders) */ 57;
internal static UntypedInt levelsV9 => /* (1 << DebugCurlCommand) | (1 << DebugURLTiming) | (1 << DebugDetailedTiming) | (1 << DebugResponseHeaders) */ 102;

public static http.RoundTripper NewDebuggingRoundTripper(http.RoundTripper rt, params ꓸꓸꓸDebugLevel levelsʗp) {
    var levels = levelsʗp.sslice();

    var drt = Ꮡ(new debuggingRoundTripper(
        delegatedRoundTripper: rt
    ));
    foreach (var (_, v) in range(levels)) {
        drt.levels |= (nint)(((nint)1).Lsh((int64)(v)));
    }
    return new debuggingRoundTripperжRoundTripper(drt);
}

internal static void CancelRequest⁔(/*this*/ ref debuggingRoundTripper rt, ж<http.Request> req) {
    tryCancelRequest(rt.WrappedRoundTripper(), req);
}

internal static map<@string, bool> knownAuthTypes = new map<@string, bool>{
    ["bearer"] = true,
    ["basic"] = true,
    ["negotiate"] = true
};

internal static @string maskValue(@string key, @string value) {
    if (!strings.EqualFold(key, "Authorization")) {
        return value;
    }
    if (len(value) == 0) {
        return "";
    }
    @string authType = default;
    nint i = strings.Index(value, " "); if (i > 0) {
        authType = value.slice(0, i);
    } else {
        authType = value;
    }
    var evalᴛ1 = strings.ToLower(authType);
    if (!knownAuthTypes[evalᴛ1]) {
        return "<masked>";
    }
    if (len(value) > len(authType) + 1) {
        value = authType + " <masked>"u8;
    } else {
        value = authType;
    }
    return value;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object verbˢ = (@string)"verb"u8;
internal static readonly object urlˢ = (@string)"url"u8;
internal static readonly object curlCommandˢ = (@string)"curlCommand"u8;
internal static readonly object headersˢ = (@string)"headers"u8;
internal static readonly object statusˢ = (@string)"status"u8;
internal static readonly object millisecondsˢ = (@string)"milliseconds"u8;
internal static readonly object dnsLookupMillisecondsˢ = (@string)"dnsLookupMilliseconds"u8;
internal static readonly object dialMillisecondsˢ = (@string)"dialMilliseconds"u8;
internal static readonly object tlsHandshakeMillisecondsˢ = (@string)"tlsHandshakeMilliseconds"u8;

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref debuggingRoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    ref var logger = ref heap<logr.Logger>(klog.FromContext(req.Context()), out var Ꮡlogger);
    nint levels = rt.levels;

    if ((levels & (nint)(1 << (int)(DebugByContext))) != 0) {
        var loggerV = logger.V(9); if (loggerV.Enabled()) {
            logger = loggerV;
            levels |= (nint)(levelsV9);
        } else if (logger.V(8) is var loggerVΔ1 && loggerVΔ1.Enabled()) {
            logger = loggerVΔ1;
            levels |= (nint)(levelsV8);
        } else if (logger.V(7) is var loggerVΔ2 && loggerVΔ2.Enabled()) {
            logger = loggerVΔ2;
            levels |= (nint)(levelsV7);
        } else if (logger.V(6) is var loggerVΔ3 && loggerVΔ3.Enabled()) {
            logger = loggerVΔ3;
            levels |= (nint)(levelsV6);
        }
    }

    var reqInfo = newRequestInfo(ref (Ꮡreq).DerefOrNull());

    var kvs = new slice<any>(0, 8);
    if ((levels & (nint)(1 << (int)(DebugJustURL))) != 0) {
        kvs = append(kvs,
            (any)(verbˢ), (any)(reqInfo.RequestVerb),
            (any)(urlˢ), (any)(reqInfo.RequestURL));
    }
    if ((levels & (nint)(1 << (int)(DebugCurlCommand))) != 0) {
        kvs = append(kvs, (any)(curlCommandˢ), (any)(reqInfo.toCurl()));
    }
    if ((levels & (nint)(1 << (int)(DebugRequestHeaders))) != 0) {
        kvs = append(kvs, (any)(headersˢ), (any)(newHeadersMap(reqInfo.RequestHeaders)));
    }
    if (len(kvs) > 0) {
        logger.Info("Request"u8, kvs.ꓸꓸꓸ);
    }

    var startTime = time.Now();

    if ((levels & (nint)(1 << (int)(DebugDetailedTiming))) != 0) {
        ref var getConn = ref heap(new time.Time(), out var ᏑgetConn);
        ref var dnsStart = ref heap(new time.Time(), out var ᏑdnsStart);
        ref var dialStart = ref heap(new time.Time(), out var ᏑdialStart);
        ref var tlsStart = ref heap(new time.Time(), out var ᏑtlsStart);
        ref var serverStart = ref heap(new time.Time(), out var ᏑserverStart);
        @string host = default;
            var reqInfoʗ1 = reqInfo;

            var loggerʗ1 = logger;
            var reqInfoʗ3 = reqInfo;

            var reqInfoʗ5 = reqInfo;

            var loggerʗ2 = logger;
            var reqInfoʗ7 = reqInfo;


            var reqInfoʗ9 = reqInfo;


            var reqInfoʗ11 = reqInfo;

            var reqInfoʗ13 = reqInfo;

            var reqInfoʗ15 = reqInfo;
        var trace = Ꮡ(new httptrace.ClientTrace(
            DNSStart: [GoFunc("(*debuggingRoundTripper).RoundTrip.func1")] (httptrace.DNSStartInfo info) => { GoFrame ᒐ = default; try {
                reqInfoʗ1.ᏑmuTrace.Lock();
                var reqInfoʗ2 = reqInfoʗ1;
                defer(reqInfoʗ2.ᏑmuTrace.Unlock, ref ᒐ);
                ᏑdnsStart.Value = time.Now();
                host = info.Host;
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            DNSDone: [GoFunc("(*debuggingRoundTripper).RoundTrip.func2")] (httptrace.DNSDoneInfo info) => { GoFrame ᒐ = default; try {
                reqInfoʗ3.ᏑmuTrace.Lock();
                var reqInfoʗ4 = reqInfoʗ3;
                defer(reqInfoʗ4.ᏑmuTrace.Unlock, ref ᒐ);
                reqInfoʗ3.DNSLookup = time.Since(ᏑdnsStart.Value);
                loggerʗ1.Info("HTTP Trace: DNS Lookup resolved", "host", host, "address", info.Addrs);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            ConnectStart: [GoFunc("(*debuggingRoundTripper).RoundTrip.func3")] (@string network, @string addr) => { GoFrame ᒐ = default; try {
                reqInfoʗ5.ᏑmuTrace.Lock();
                var reqInfoʗ6 = reqInfoʗ5;
                defer(reqInfoʗ6.ᏑmuTrace.Unlock, ref ᒐ);
                ᏑdialStart.Value = time.Now();
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            ConnectDone: [GoFunc("(*debuggingRoundTripper).RoundTrip.func4")] (@string network, @string addr, error errΔ1) => { GoFrame ᒐ = default; try {
                reqInfoʗ7.ᏑmuTrace.Lock();
                var reqInfoʗ8 = reqInfoʗ7;
                defer(reqInfoʗ8.ᏑmuTrace.Unlock, ref ᒐ);
                reqInfoʗ7.Dialing = time.Since(ᏑdialStart.Value);
                if (errΔ1 != nil) {
                    loggerʗ2.Info("HTTP Trace: Dial failed", "network", network, "address", addr, "err", errΔ1);
                } else {
                    loggerʗ2.Info("HTTP Trace: Dial succeed", "network", network, "address", addr);
                }
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            TLSHandshakeStart: [GoFunc("(*debuggingRoundTripper).RoundTrip.func5")] () => {
                ᏑtlsStart.Value = time.Now();
            },
            TLSHandshakeDone: [GoFunc("(*debuggingRoundTripper).RoundTrip.func6")] (tls.ConnectionState _Δp0, error _Δp1) => { GoFrame ᒐ = default; try {
                reqInfoʗ9.ᏑmuTrace.Lock();
                var reqInfoʗ10 = reqInfoʗ9;
                defer(reqInfoʗ10.ᏑmuTrace.Unlock, ref ᒐ);
                reqInfoʗ9.TLSHandshake = time.Since(ᏑtlsStart.Value);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            GetConn: [GoFunc("(*debuggingRoundTripper).RoundTrip.func7")] (@string hostPort) => {
                ᏑgetConn.Value = time.Now();
            },
            GotConn: [GoFunc("(*debuggingRoundTripper).RoundTrip.func8")] (httptrace.GotConnInfo info) => { GoFrame ᒐ = default; try {
                reqInfoʗ11.ᏑmuTrace.Lock();
                var reqInfoʗ12 = reqInfoʗ11;
                defer(reqInfoʗ12.ᏑmuTrace.Unlock, ref ᒐ);
                reqInfoʗ11.GetConnection = time.Since(ᏑgetConn.Value);
                reqInfoʗ11.ConnectionReused = info.Reused;
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            WroteRequest: [GoFunc("(*debuggingRoundTripper).RoundTrip.func9")] (httptrace.WroteRequestInfo info) => { GoFrame ᒐ = default; try {
                reqInfoʗ13.ᏑmuTrace.Lock();
                var reqInfoʗ14 = reqInfoʗ13;
                defer(reqInfoʗ14.ᏑmuTrace.Unlock, ref ᒐ);
                ᏑserverStart.Value = time.Now();
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } },
            GotFirstResponseByte: [GoFunc("(*debuggingRoundTripper).RoundTrip.func10")] () => { GoFrame ᒐ = default; try {
                reqInfoʗ15.ᏑmuTrace.Lock();
                var reqInfoʗ16 = reqInfoʗ15;
                defer(reqInfoʗ16.ᏑmuTrace.Unlock, ref ᒐ);
                reqInfoʗ15.ServerProcessing = time.Since(ᏑserverStart.Value);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }
        ));
        Ꮡreq = req.WithContext(httptrace.WithClientTrace(req.Context(), trace)); req = ref Ꮡreq.DerefOrNull();
    }

    var (response, err) = rt.delegatedRoundTripper.RoundTrip(Ꮡreq);
    reqInfo.Duration = time.Since(startTime);

    reqInfo.complete(response, err);

    kvs = new slice<any>(0, 20);
    if ((levels & (nint)(1 << (int)(DebugURLTiming))) != 0) {
        kvs = append(kvs, (any)(verbˢ), (any)(reqInfo.RequestVerb), (any)(urlˢ), (any)(reqInfo.RequestURL));
    }
    if ((levels & (nint)((nint)((nint)(1 << (int)(DebugURLTiming)) | (nint)(1 << (int)(DebugResponseStatus))))) != 0) {
        kvs = append(kvs, (any)(statusˢ), (any)(reqInfo.ResponseStatus));
    }
    if ((levels & (nint)(1 << (int)(DebugResponseHeaders))) != 0) {
        kvs = append(kvs, (any)(headersˢ), (any)(newHeadersMap(reqInfo.ResponseHeaders)));
    }
    if ((levels & (nint)((nint)((nint)(UntypedInt)(1 << (int)(DebugURLTiming) | 1 << (int)(DebugDetailedTiming)) | (nint)(1 << (int)(DebugResponseStatus))))) != 0) {
        kvs = append(kvs, (any)(millisecondsˢ), (any)(reqInfo.Duration.Nanoseconds() / (int64)time.Millisecond));
    }
    if ((levels & (nint)(1 << (int)(DebugDetailedTiming))) != 0) {
        if (!reqInfo.ConnectionReused) {
            kvs = append(kvs,
                (any)(dnsLookupMillisecondsˢ), (any)(reqInfo.DNSLookup.Nanoseconds() / (int64)time.Millisecond),
                (any)(dialMillisecondsˢ), (any)(reqInfo.Dialing.Nanoseconds() / (int64)time.Millisecond),
                (any)(tlsHandshakeMillisecondsˢ), (any)(reqInfo.TLSHandshake.Nanoseconds() / (int64)time.Millisecond));
        } else {
            kvs = append(kvs, (any)((@string)"getConnectionMilliseconds"), (any)(reqInfo.GetConnection.Nanoseconds() / (int64)time.Millisecond));
        }
        if (reqInfo.ServerProcessing != 0) {
            kvs = append(kvs, (any)((@string)"serverProcessingMilliseconds"), (any)(reqInfo.ServerProcessing.Nanoseconds() / (int64)time.Millisecond));
        }
    }
    if (len(kvs) > 0) {
        logger.Info("Response"u8, kvs.ꓸꓸꓸ);
    }

    return (response, err);
}

partial struct headersMap /*global::go.net.http_package.Header*/;

internal static headersMap newHeadersMap(http.Header header) {
    var h = new headersMap(len(header));
    foreach (var (key, values) in header) {
        var maskedValues = new slice<@string>(0, len(values));
        foreach (var (_, value) in range(values)) {
            maskedValues = append(maskedValues, maskValue(key, value));
        }
        h[key] = maskedValues;
    }
    return h;
}

internal static fmt.Stringer _ᴛ11ʗ = new headersMap(new map<@string, slice<@string>>{});
internal static logr.Marshaler _ᴛ12ʗ = new headersMap(new map<@string, slice<@string>>{});

internal static @string String⁔(/*this*/ headersMap h) {
    var keys = new slice<@string>(0, 20);
    foreach (var (key, _) in h) {
        keys = append(keys, key);
    }
    sort.Strings(keys);
    ref var buffer = ref heap(new strings.Builder(), out var Ꮡbuffer);
    foreach (var (_, key) in range(keys)) {
        foreach (var (_, value) in range(h[key])) {
            (_, _) = Ꮡbuffer.WriteString(key);
            (_, _) = Ꮡbuffer.WriteString(": ");
            (_, _) = Ꮡbuffer.WriteString(value);
            (_, _) = Ꮡbuffer.WriteString("\n");
        }
    }
    return buffer.String();
}

internal static any MarshalLog⁔(/*this*/ headersMap h) {
    return (map<@string, slice<@string>>)h;
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref debuggingRoundTripper rt) {
    return rt.delegatedRoundTripper;
}

internal static bool legalHeaderByte(byte b) {
    return (nint)b < len(legalHeaderKeyBytes) && legalHeaderKeyBytes[b];
}

internal static bool shouldEscape(byte b) {
    return !legalHeaderByte(b) || b == '%';
}

internal static @string headerKeyEscape(@string key) {
    ref var buf = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡbuf);
    for (nint i = 0; i < len(key); i++) {
        var b = key[i];
        if (shouldEscape(b)) {
            fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuf), "%%%02X"u8, b);
            continue;
        }
        Ꮡbuf.WriteByte(b);
    }
    return buf.String();
}

[GoLazy] partial class lazyᴛlegalHeaderKeyBytes { internal static array<bool> legalHeaderKeyBytes = new array<bool>(127){
    ['%'] = true,
    ['!'] = true,
    ['#'] = true,
    ['$'] = true,
    ['&'] = true,
    ['\''] = true,
    ['*'] = true,
    ['+'] = true,
    ['-'] = true,
    ['.'] = true,
    ['0'] = true,
    ['1'] = true,
    ['2'] = true,
    ['3'] = true,
    ['4'] = true,
    ['5'] = true,
    ['6'] = true,
    ['7'] = true,
    ['8'] = true,
    ['9'] = true,
    ['A'] = true,
    ['B'] = true,
    ['C'] = true,
    ['D'] = true,
    ['E'] = true,
    ['F'] = true,
    ['G'] = true,
    ['H'] = true,
    ['I'] = true,
    ['J'] = true,
    ['K'] = true,
    ['L'] = true,
    ['M'] = true,
    ['N'] = true,
    ['O'] = true,
    ['P'] = true,
    ['Q'] = true,
    ['R'] = true,
    ['S'] = true,
    ['T'] = true,
    ['U'] = true,
    ['W'] = true,
    ['V'] = true,
    ['X'] = true,
    ['Y'] = true,
    ['Z'] = true,
    ['^'] = true,
    ['_'] = true,
    ['`'] = true,
    ['a'] = true,
    ['b'] = true,
    ['c'] = true,
    ['d'] = true,
    ['e'] = true,
    ['f'] = true,
    ['g'] = true,
    ['h'] = true,
    ['i'] = true,
    ['j'] = true,
    ['k'] = true,
    ['l'] = true,
    ['m'] = true,
    ['n'] = true,
    ['o'] = true,
    ['p'] = true,
    ['q'] = true,
    ['r'] = true,
    ['s'] = true,
    ['t'] = true,
    ['u'] = true,
    ['v'] = true,
    ['w'] = true,
    ['x'] = true,
    ['y'] = true,
    ['z'] = true,
    ['|'] = true,
    ['~'] = true
}; }

} // end transport_package
