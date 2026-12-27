/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using bytes = bytes_package;
using context = context_package;
using tls = crypto.tls_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using mime = mime_package;
using net = go.net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using os = os_package;
using path = path_package;
using regexp = regexp_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using unicode = unicode_package;
using utf8 = go.unicode.utf8_package;
using http2 = golang.org.x.net.http2_package;
using klog = go.k8s.io.klog.v2.klog_package;
using netutils = go.k8s.io.utils.net_package;
using crypto;
using go;
using go.k8s.io.klog.v2;
using go.net;
using go.unicode;
using golang.org.x.net;
using ꓸꓸꓸstring = variadic<@string>;

partial class net_package {

public static @string JoinPreservingTrailingSlash(params ꓸꓸꓸstring elemʗp) {
    var elem = elemʗp.slice();

    @string result = path.Join(elem.ꓸꓸꓸ);

    for (nint i = len(elem) - 1; i >= 0; i--) {
        if (len(elem[i]) > 0) {
            if (strings.HasSuffix(elem[i], "/") && !strings.HasSuffix(result, "/")) {
                result += "/"u8;
            }
            break;
        }
    }

    return result;
}

public static partial bool IsTimeout(error err) {
    ref var neterr = ref heap<net.Error>(out var Ꮡneterr);
    if (errors.As(err, Ꮡneterr)) {
        return neterr != nil && neterr.Timeout();
    }
    return false;
}

public static bool IsProbableEOF(error err) {
    if (err == nil) {
        return false;
    }
    ref var uerr = ref heap<ж<url.Error>>(out var Ꮡuerr);
    if (errors.As(err, Ꮡuerr)) {
        err = uerr.Err;
    }
    @string msg = err.Error();
    switch (ᐧ) {
    case {} when AreEqual(err, io.EOF): {
        return true;
    }
    case {} when AreEqual(err, io.ErrUnexpectedEOF): {
        return true;
    }
    case {} when msg == "http: can't write HTTP request on broken connection"u8: {
        return true;
    }
    case {} when strings.Contains(msg, "http2: server sent GOAWAY and closed the connection"): {
        return true;
    }
    case {} when strings.Contains(msg, "connection reset by peer"): {
        return true;
    }
    case {} when strings.Contains(strings.ToLower(msg), "use of closed network connection"): {
        return true;
    }}

    return false;
}

internal static ж<http.Transport> defaultTransport = http.DefaultTransport._<ж<http.Transport>>();

public static ж<http.Transport> SetOldTransportDefaults(ж<http.Transport> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (t.Proxy == nil || isDefault(t.Proxy)) {
        t.Proxy = NewProxierWithNoProxyCIDR(http.ProxyFromEnvironment);
    }
    if (t.DialContext == nil && t.Dial == nil) {
        t.DialContext = defaultTransport.DialContext;
    }
    if (t.TLSHandshakeTimeout == 0) {
        t.TLSHandshakeTimeout = defaultTransport.TLSHandshakeTimeout;
    }
    if (t.IdleConnTimeout == 0) {
        t.IdleConnTimeout = defaultTransport.IdleConnTimeout;
    }
    return Ꮡt;
}

public static ж<http.Transport> SetTransportDefaults(ж<http.Transport> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt = SetOldTransportDefaults(Ꮡt); t = ref Ꮡt.DerefOrNull();
    @string s = os.Getenv("DISABLE_HTTP2"); if (len(s) > 0) {
        klog.Info("HTTP2 has been explicitly disabled");
    } else if (allowsHTTP2(ref (Ꮡt).DerefOrNull())) {
        var err = configureHTTP2Transport(Ꮡt); if (err != nil) {
            klog.Warningf("Transport failed http2 configuration: %v", err);
        }
    }
    return Ꮡt;
}

internal static nint readIdleTimeoutSeconds() {
    nint ret = 30;
    @string s = os.Getenv("HTTP2_READ_IDLE_TIMEOUT_SECONDS"); if (len(s) > 0) {
        var (i, err) = strconv.Atoi(s);
        if (err != nil) {
            klog.Warningf("Illegal HTTP2_READ_IDLE_TIMEOUT_SECONDS(%q): %v."u8 + " Default value %d is used"u8, s, err, ret);
            return ret;
        }
        ret = i;
    }
    return ret;
}

internal static nint pingTimeoutSeconds() {
    nint ret = 15;
    @string s = os.Getenv("HTTP2_PING_TIMEOUT_SECONDS"); if (len(s) > 0) {
        var (i, err) = strconv.Atoi(s);
        if (err != nil) {
            klog.Warningf("Illegal HTTP2_PING_TIMEOUT_SECONDS(%q): %v."u8 + " Default value %d is used"u8, s, err, ret);
            return ret;
        }
        ret = i;
    }
    return ret;
}

internal static error configureHTTP2Transport(ж<http.Transport> t) {
    var (t2, err) = http2.ConfigureTransports(t);
    if (err != nil) {
        return err;
    }
    t2.ReadIdleTimeout = ((time.Duration)(int64)readIdleTimeoutSeconds()) * time.Second;
    t2.PingTimeout = ((time.Duration)(int64)pingTimeoutSeconds()) * time.Second;
    return default;
}

internal static bool allowsHTTP2(ref http.Transport t) {
    if (t.TLSClientConfig == nil || len(t.TLSClientConfig.NextProtos) == 0) {
        return true;
    }
    foreach (var (_, p) in range(t.TLSClientConfig.NextProtos)) {
        if (p == http2.NextProtoTLS) {
            return true;
        }
    }
    return false;
}

partial interface RoundTripperWrapper :
    http.RoundTripper
{
    http.RoundTripper WrappedRoundTripper();
}

public delegate (net.Conn, error) DialFunc(context.Context ctx, @string net, @string addr);

public static (DialFunc, error) DialerFor(http.RoundTripper transport) {
    if (transport == nil) {
        return (default, default);
    }

    switch (transport.type()) {
    case ж<http.Transport> transportΔ1: {
        if (transportΔ1.DialContext != nil) {
            return ((transportΔ1.DialContext is {} fnᴛ1 ? new DialFunc(fnᴛ1) : null), default);
        }
        if (transportΔ1.Dial != nil) {
            return ([GoFunc("DialerFor.func1")] (context.Context ctx, @string netΔ1, @string addr) => transportΔ1.Dial(netΔ1, addr), default);
        }
        return (default, default);
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<RoundTripperWrapper>(out var transportΔ1): {
        return DialerFor(transportΔ1.WrappedRoundTripper());
    }
    default: {
        var transportΔ1 = transport;
        return (default, fmt.Errorf("unknown transport type: %T"u8, transportΔ1));
    }}
}

internal partial interface CloseIdleConnectionsFor_closeIdler /*dyn*/ {
    void CloseIdleConnections();
}

public static void CloseIdleConnectionsFor(http.RoundTripper transport) {
    if (transport == nil) {
        return;
    }

    switch (transport.type()) {
    case {} ΔtransportΔ1 when ΔtransportΔ1._<CloseIdleConnectionsFor_closeIdler>(out var transportΔ1): {
        transportΔ1.CloseIdleConnections();
        break;
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<RoundTripperWrapper>(out var transportΔ1): {
        CloseIdleConnectionsFor(transportΔ1.WrappedRoundTripper());
        break;
    }
    default: {
        var transportΔ1 = transport;
        klog.Warningf("unknown transport type: %T", transportΔ1);
        break;
    }}
}

partial interface TLSClientConfigHolder {
    ж<tls.Config> TLSClientConfig();
}

public static (ж<tls.Config>, error) TLSClientConfig(http.RoundTripper transport) {
    if (transport == nil) {
        return (default, default);
    }

    switch (transport.type()) {
    case ж<http.Transport> transportΔ1: {
        return (transportΔ1.TLSClientConfig, default);
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<TLSClientConfigHolder>(out var transportΔ1): {
        return (transportΔ1.TLSClientConfig(), default);
    }
    case {} ΔtransportΔ1 when ΔtransportΔ1._<RoundTripperWrapper>(out var transportΔ1): {
        return TLSClientConfig(transportΔ1.WrappedRoundTripper());
    }
    default: {
        var transportΔ1 = transport;
        return (default, fmt.Errorf("unknown transport type: %T"u8, transportΔ1));
    }}
}

public static ж<url.URL> FormatURL(@string scheme, @string host, nint port, @string path) {
    return Ꮡ(new url.URL(
        Scheme: scheme,
        Host: net.JoinHostPort(host, strconv.Itoa(port)),
        Path: path
    ));
}

public static @string GetHTTPClient(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    @string ua = req.UserAgent(); if (len(ua) != 0) {
        return ua;
    }
    return "unknown";
}

public static slice<net.IP> SourceIPs(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    slice<net.IP> srcIPs = default;

    var hdr = req.Header;
    @string hdrForwardedFor = hdr.Get("X-Forwarded-For");
    if (hdrForwardedFor != ""u8) {
        var parts = strings.Split(hdrForwardedFor, ",");
        foreach (var (_, part) in range(parts)) {
            var evalᴛ1 = strings.TrimSpace(part);
            var ip = netutils.ParseIPSloppy(evalᴛ1);
            if (ip != nil) {
                srcIPs = append(srcIPs, ip);
            }
        }
    }

    @string hdrRealIp = hdr.Get("X-Real-Ip");
    if (hdrRealIp != ""u8) {
        var ip = netutils.ParseIPSloppy(hdrRealIp);
        if (ip != nil && !containsIP(srcIPs, ip)) {
            srcIPs = append(srcIPs, ip);
        }
    }

    net.IP remoteIP = default;
    var (host, _, err) = net.SplitHostPort(req.RemoteAddr);
    if (err == nil) {
        remoteIP = netutils.ParseIPSloppy(host);
    }
    if (remoteIP == nil) {
        remoteIP = netutils.ParseIPSloppy(req.RemoteAddr);
    }

    if (remoteIP != nil && (len(srcIPs) == 0 || !remoteIP.Equal(srcIPs[len(srcIPs) - 1]))) {
        srcIPs = append(srcIPs, remoteIP);
    }

    return srcIPs;
}

internal static bool containsIP(slice<net.IP> ips, net.IP ip) {
    foreach (var (_, v) in range(ips)) {
        if (v.Equal(ip)) {
            return true;
        }
    }
    return false;
}

public static net.IP GetClientIP(ж<http.Request> req) {
    var ips = SourceIPs(req);
    if (len(ips) == 0) {
        return default;
    }
    return ips[0];
}

public static void AppendForwardedForHeader(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var (clientIP, _, err) = net.SplitHostPort(req.RemoteAddr); if (err == nil) {
        var (prior, ok) = req.Header["X-Forwarded-For", ꟷ]; if (ok) {
            clientIP = strings.Join(prior, ", ") + ", "u8 + clientIP;
        }
        req.Header.Set("X-Forwarded-For", clientIP);
    }
}

internal static @string defaultProxyFuncPointer = fmt.Sprintf("%p"u8, http.ProxyFromEnvironment);

internal static bool isDefault(Func<ж<http.Request>, (ж<url.URL>, error)> transportProxier) {
    @string transportProxierPointer = fmt.Sprintf("%p"u8, (transportProxier).OrTypedNilFunc());
    return transportProxierPointer == defaultProxyFuncPointer;
}

public static Func<ж<http.Request>, (ж<url.URL>, error)> NewProxierWithNoProxyCIDR(Func<ж<http.Request>, (ж<url.URL>, error)> @delegate) {
    @string noProxyEnv = os.Getenv("NO_PROXY");
    if (noProxyEnv == ""u8) {
        noProxyEnv = os.Getenv("no_proxy");
    }
    var noProxyRules = strings.Split(noProxyEnv, ",");

    var cidrs = slice<ж<net.IPNet>>([]);
    foreach (var (_, noProxyRule) in range(noProxyRules)) {
        var (_, cidr, _) = netutils.ParseCIDRSloppy(noProxyRule);
        if (cidr != nil) {
            cidrs = append(cidrs, cidr);
        }
    }

    if (len(cidrs) == 0) {
        return @delegate;
    }

    var cidrsʗ1 = cidrs;
    return [GoFunc("NewProxierWithNoProxyCIDR.func1")] (ж<http.Request> req) => {
        var evalᴛ1 = req.URL.Hostname();
        var ip = netutils.ParseIPSloppy(evalᴛ1);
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

public delegate (net.Conn, error) DialerFunc(ж<http.Request> req);

internal static partial (net.Conn, error) Dial⁔(/*this*/ DialerFunc fn, ж<http.Request> req) {
    return fn(req);
}

partial interface Dialer {
    (net.Conn, error) Dial(ж<http.Request> req);
}

public static ж<http.Request> CloneRequest(ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var r = @new<http.Request>();

    r.Value = req;

    r.Header = CloneHeader(req.Header);

    return r;
}

public static http.Header CloneHeader(http.Header @in) {
    var @out = new http.Header(len(@in));
    foreach (var (key, values) in @in) {
        var newValues = new slice<@string>(len(values));
        copy(newValues, values);
        @out[key] = newValues;
    }
    return @out;
}

partial struct WarningHeader {
    public nint Code;
    public @string Agent;
    public @string Text;
}

public static (slice<WarningHeader>, slice<error>) ParseWarningHeaders(slice<@string> headers) {
    slice<WarningHeader> results = default;
    slice<error> errs = default;
    foreach (var (_, vᴛ1) in range(headers)) {
        var header = vᴛ1;

        while (len(header) > 0) {
            var (result, remainder, err) = ParseWarningHeader(header);
            if (err != nil) {
                errs = append(errs, err);
                break;
            }
            results = append(results, result);
            header = remainder;
        }
    }
    return (results, errs);
}

internal static ж<regexp.Regexp> codeMatcher = regexp.MustCompile(@"^[0-9]{3}$");
internal static ж<mime.WordDecoder> wordDecoder = Ꮡ(new mime.WordDecoder());

public static (WarningHeader result, @string remainder, error err) ParseWarningHeader(@string header) {
    WarningHeader result = default;
    @string remainder = default;
    error err = default;

    header = strings.TrimSpace(header);

    var parts = strings.SplitN(header, " ", 3);
    if (len(parts) != 3) {
        return (new WarningHeader(), "", errors.New("invalid warning header: fewer than 3 segments"));
    }
    @string code = parts[0];
    @string agent = parts[1];
    @string textDateRemainder = parts[2];

    if (!codeMatcher.Match(slice<byte>(code))) {
        return (new WarningHeader(), "", errors.New("invalid warning header: code segment is not 3 digits between 100-299"));
    }
    var (codeInt, _) = strconv.ParseInt(code, 10, 64);

    if (len(agent) == 0) {
        return (new WarningHeader(), "", errors.New("invalid warning header: empty agent segment"));
    }
    if (!utf8.ValidString(agent) || hasAnyRunes(agent, unicode.IsControl)) {
        return (new WarningHeader(), "", errors.New("invalid warning header: invalid agent"));
    }

    if (len(textDateRemainder) == 0) {
        return (new WarningHeader(), "", errors.New("invalid warning header: empty text segment"));
    }

    (var text, var dateAndRemainder, err) = parseQuotedString(textDateRemainder);
    if (err != nil) {
        return (new WarningHeader(), "", fmt.Errorf("invalid warning header: %v"u8, err));
    }
    var (decodedText, errΔ1) = wordDecoder.DecodeHeader(text); if (errΔ1 == nil) {
        text = decodedText;
    }
    if (!utf8.ValidString(text) || hasAnyRunes(text, unicode.IsControl)) {
        return (new WarningHeader(), "", errors.New("invalid warning header: invalid text"));
    }
    result = new WarningHeader(Code: (nint)codeInt, Agent: agent, Text: text);

    if (len(dateAndRemainder) > 0) {
        if (dateAndRemainder[0] == '"') {
            var foundEndQuote = false;
            for (nint i = 1; i < len(dateAndRemainder); i++) {
                if (dateAndRemainder[i] == '"') {
                    foundEndQuote = true;
                    remainder = strings.TrimSpace(dateAndRemainder.slice(i + 1));
                    break;
                }
            }
            if (!foundEndQuote) {
                return (new WarningHeader(), "", errors.New("invalid warning header: unterminated date segment"));
            }
        } else {
            remainder = dateAndRemainder;
        }
    }
    if (len(remainder) > 0) {
        if (remainder[0] == ',') {
            remainder = strings.TrimSpace(remainder[1..]);
        } else {
            return (new WarningHeader(), "", errors.New("invalid warning header: unexpected token after warn-date"));
        }
    }

    return (result, remainder, default);
}

internal static (@string, @string, error) parseQuotedString(@string quotedString) {
    if (len(quotedString) == 0) {
        return ("", "", errors.New("invalid quoted string: 0-length"));
    }

    if (quotedString[0] != '"') {
        return ("", "", errors.New("invalid quoted string: missing initial quote"));
    }

    quotedString = quotedString[1..];
    @string remainder = default;
    var escaping = false;
    var closedQuote = false;
    var result = Ꮡ(new strings.Builder());
loop:
    for (nint i = 0; i < len(quotedString); i++) {
        var b = quotedString[i];
        switch (b) {
        case (byte)'"': {
            if (escaping) {
                result.WriteByte(b);
                escaping = false;
            } else {
                closedQuote = true;
                remainder = strings.TrimSpace(quotedString.slice(i + 1));
                goto break_loop;
            }
            break;
        }
        case (byte)'\\': {
            if (escaping) {
                result.WriteByte(b);
                escaping = false;
            } else {
                escaping = true;
            }
            break;
        }
        default: {
            result.WriteByte(b);
            escaping = false;
            break;
        }}

continue_loop:;
    }
break_loop:;

    if (!closedQuote) {
        return ("", "", errors.New("invalid quoted string: missing closing quote"));
    }
    return (result.String(), remainder, default);
}

public static (@string, error) NewWarningHeader(nint code, @string agent, @string text) {
    if (code < 0 || code > 999) {
        return ("", errors.New("code must be between 0 and 999"));
    }
    if (len(agent) == 0) {
        agent = "-";
    } else if (!utf8.ValidString(agent) || strings.ContainsAny(agent, @"\""") || hasAnyRunes(agent, unicode.IsSpace, unicode.IsControl)) {
        return ("", errors.New("agent must be valid UTF-8 and must not contain spaces, quotes, backslashes, or control characters"));
    }
    if (!utf8.ValidString(text) || hasAnyRunes(text, unicode.IsControl)) {
        return ("", errors.New("text must be valid UTF-8 and must not contain control characters"));
    }
    return (fmt.Sprintf("%03d %s %s"u8, code, agent, makeQuotedString(text)), default);
}

internal static bool hasAnyRunes(@string s, params variadic<Func<rune, bool>> runeCheckersʗp) {
    var runeCheckers = runeCheckersʗp.sslice();

    foreach (var (_, r) in s) {
        foreach (var (_, checker) in range(runeCheckers)) {
            if (checker(r)) {
                return true;
            }
        }
    }
    return false;
}

internal static @string makeQuotedString(@string s) {
    var result = Ꮡ(new bytes.Buffer());
    result.WriteRune('"');
    foreach (var (_, c) in s) {
        switch (c) {
        case '"' or '\\': {
            result.WriteRune('\\');
            result.WriteRune(c);
            break;
        }
        default: {
            result.WriteRune(c);
            break;
        }}

    }
    result.WriteRune('"');
    return result.String();
}

} // end net_package
