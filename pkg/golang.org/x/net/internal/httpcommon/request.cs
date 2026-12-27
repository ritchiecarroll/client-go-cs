// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.@internal;

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using httptrace = go.net.http.httptrace_package;
using textproto = go.net.textproto_package;
using url = go.net.url_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using httpguts = go.golang.org.x.net.http.httpguts_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using go.golang.org.x.net.http;
using go.golang.org.x.net.http2;
using go.net;
using go.net.http;

partial class httpcommon_package {

public static error ErrRequestHeaderListSize = errors.New("request header list larger than peer's advertised limit");

partial struct Request {
    public ж<url.URL> URL;
    public @string Method;
    public @string Host;
    public map<@string, slice<@string>> Header;
    public map<@string, slice<@string>> Trailer;
    public int64 ActualContentLength;
}

partial struct EncodeHeadersParam {
    public Request Request;
    public bool AddGzipHeader;
    public uint64 PeerMaxHeaderListSize;
    public @string DefaultUserAgent;
}

partial struct EncodeHeadersResult {
    public bool HasBody;
    public bool HasTrailers;
}

public static (EncodeHeadersResult res, error) EncodeHeaders(context.Context ctx, EncodeHeadersParam param, Action<@string, @string> headerf) {
    EncodeHeadersResult res = default;

    ref var req = ref heap<Request>(param.Request, out var Ꮡreq);

    var errΔ1 = checkConnHeaders(req.Header); if (errΔ1 != nil) {
        return (res, errΔ1);
    }

    if (req.URL == nil) {
        return (res, errors.New("Request.URL is nil"));
    }

    @string host = req.Host;
    if (host == ""u8) {
        host = req.URL.Host;
    }
    (host, var err) = httpguts.PunycodeHostPort(host);
    if (err != nil) {
        return (res, err);
    }
    if (!httpguts.ValidHostHeader(host)) {
        return (res, errors.New("invalid Host header"));
    }

    var isNormalConnect = false;
    @string protocol = default;
    {
        var vv = req.Header[":protocol"]; if (len(vv) > 0) {
            protocol = vv[0];
        }
    }
    if (req.Method == "CONNECT"u8 && protocol == ""u8) {
        isNormalConnect = true;
    } else if (protocol != ""u8 && req.Method != "CONNECT"u8) {
        return (res, errors.New("invalid :protocol header in non-CONNECT request"));
    }

    @string path = default;
    if (!isNormalConnect) {
        path = req.URL.RequestURI();
        if (!validPseudoPath(path)) {
            @string orig = path;
            path = strings.TrimPrefix(path, req.URL.Scheme + "://"u8 + host);
            if (!validPseudoPath(path)) {
                if (req.URL.Opaque != ""u8) {
                    return (res, fmt.Errorf("invalid request :path %q from URL.Opaque = %q"u8, orig, req.URL.Opaque));
                } else {
                    return (res, fmt.Errorf("invalid request :path %q"u8, orig));
                }
            }
        }
    }

    @string errΔ2 = validateHeaders(req.Header); if (errΔ2 != ""u8) {
        return (res, fmt.Errorf("invalid HTTP header %s"u8, errΔ2));
    }
    @string errΔ3 = validateHeaders(req.Trailer); if (errΔ3 != ""u8) {
        return (res, fmt.Errorf("invalid HTTP trailer %s"u8, errΔ3));
    }

    (var trailers, err) = commaSeparatedTrailers(req.Trailer);
    if (err != nil) {
        return (res, err);
    }

    var paramʗ1 = param;
    var reqʗ1 = req;
    [GoFunc("EncodeHeaders.func1")] void enumerateHeaders(Action<@string, @string> f) {
        f(":authority", host);
        @string m = reqʗ1.Method;
        if (m == ""u8) {
            m = "GET";
        }
        f(":method", m);
        if (!isNormalConnect) {
            f(":path", path);
            f(":scheme", reqʗ1.URL.Scheme);
        }
        if (protocol != ""u8) {
            f(":protocol", protocol);
        }
        if (trailers != ""u8) {
            f("trailer", trailers);
        }

        bool didUA = default;
        foreach (var (k, vᴛ1) in reqʗ1.Header) {
            var vv = vᴛ1;

            if (asciiEqualFold(k, "host") || asciiEqualFold(k, "content-length")) {
                continue;
            } else if (asciiEqualFold(k, "connection") || asciiEqualFold(k, "proxy-connection") || asciiEqualFold(k, "transfer-encoding") || asciiEqualFold(k, "upgrade") || asciiEqualFold(k, "keep-alive")) {
                continue;
            } else if (asciiEqualFold(k, "user-agent")) {
                didUA = true;
                if (len(vv) < 1) {
                    continue;
                }
                vv = vv[..1];
                if (vv[0] == "") {
                    continue;
                }
            } else if (asciiEqualFold(k, "cookie")) {
                foreach (var (_, vᴛ2) in range(vv)) {
                    var v = vᴛ2;

                    for (;;) {
                        nint p = strings.IndexByte(v, (byte)';');
                        if (p < 0) {
                            break;
                        }
                        f("cookie", v.slice(0, p));
                        p++;
                        while (p + 1 <= len(v) && v[p] == ' ') {
                            p++;
                        }
                        v = v.slice(p);
                    }
                    if (len(v) > 0) {
                        f("cookie", v);
                    }
                }
                continue;
            } else if (k == ":protocol"u8) {
                continue;
            }

            foreach (var (_, v) in range(vv)) {
                f(k, v);
            }
        }
        if (shouldSendReqContentLength(reqʗ1.Method, reqʗ1.ActualContentLength)) {
            f("content-length", strconv.FormatInt(reqʗ1.ActualContentLength, 10));
        }
        if (paramʗ1.AddGzipHeader) {
            f("accept-encoding", "gzip");
        }
        if (!didUA) {
            f("user-agent", paramʗ1.DefaultUserAgent);
        }
    }

    if (param.PeerMaxHeaderListSize > 0) {
        var hlSize = (uint64)0;
        enumerateHeaders([GoFunc("EncodeHeaders.func2")] (@string name, @string value) => {
            var hf = new hpack.HeaderField(Name: name, Value: value);
            var evalᴛ1 = hf.Size();
            hlSize += (uint64)evalᴛ1;
        });

        if (hlSize > param.PeerMaxHeaderListSize) {
            return (res, ErrRequestHeaderListSize);
        }
    }

    var trace = httptrace.ContextClientTrace(ctx);

    var traceʗ1 = trace;
    enumerateHeaders([GoFunc("EncodeHeaders.func3")] (@string name, @string value) => {
        (name, var ascii) = LowerHeader(name);
        if (!ascii) {
            return;
        }

        headerf(name, value);

        if (traceʗ1 != nil && traceʗ1.WroteHeaderField != nil) {
            traceʗ1.WroteHeaderField(name, [value]);
        }
    });

    res.HasBody = req.ActualContentLength != 0;
    res.HasTrailers = trailers != ""u8;
    return (res, default);
}

public static bool IsRequestGzip(@string method, map<@string, slice<@string>> header, bool disableCompression) {
    if (!disableCompression && len(header["Accept-Encoding"]) == 0 && len(header["Range"]) == 0 && method != "HEAD"u8) {
        return true;
    }
    return false;
}

internal static error checkConnHeaders(map<@string, slice<@string>> h) {
    {
        var vv = h["Upgrade"]; if (len(vv) > 0 && (vv[0] != "" && vv[0] != "chunked")) {
            return fmt.Errorf("invalid Upgrade request header: %q"u8, vv);
        }
    }
    {
        var vv = h["Transfer-Encoding"]; if (len(vv) > 0 && (len(vv) > 1 || vv[0] != "" && vv[0] != "chunked")) {
            return fmt.Errorf("invalid Transfer-Encoding request header: %q"u8, vv);
        }
    }
    {
        var vv = h["Connection"]; if (len(vv) > 0 && (len(vv) > 1 || vv[0] != "" && !asciiEqualFold(vv[0], "close") && !asciiEqualFold(vv[0], "keep-alive"))) {
            return fmt.Errorf("invalid Connection request header: %q"u8, vv);
        }
    }
    return default;
}

internal static (@string, error) commaSeparatedTrailers(map<@string, slice<@string>> trailer) {
    var keys = new slice<@string>(0, len(trailer));
    foreach (var (kᴛ1, _) in trailer) {
        var k = kᴛ1;

        k = CanonicalHeader(k);
        switch (ᐧ) {
        case {} when k == "Transfer-Encoding"u8 || k == "Trailer"u8 || k == "Content-Length"u8: {
            return ("", fmt.Errorf("invalid Trailer key %q"u8, k));
        }}

        keys = append(keys, k);
    }
    if (len(keys) > 0) {
        sort.Strings(keys);
        return (strings.Join(keys, ","), default);
    }
    return ("", default);
}

internal static bool validPseudoPath(@string v) {
    return (len(v) > 0 && v[0] == '/') || v == "*"u8;
}

internal static @string validateHeaders(map<@string, slice<@string>> hdrs) {
    foreach (var (k, vv) in hdrs) {
        if (!httpguts.ValidHeaderFieldName(k) && k != ":protocol"u8) {
            return fmt.Sprintf("name %q"u8, k);
        }
        foreach (var (_, v) in range(vv)) {
            if (!httpguts.ValidHeaderFieldValue(v)) {
                return fmt.Sprintf("value for header %q"u8, k);
            }
        }
    }
    return "";
}

internal static bool shouldSendReqContentLength(@string method, int64 contentLength) {
    if (contentLength > 0) {
        return true;
    }
    if (contentLength < 0) {
        return false;
    }
    switch (ᐧ) {
    case {} when method == "POST"u8 || method == "PUT"u8 || method == "PATCH"u8: {
        return true;
    }
    default: {
        return false;
    }}

}

partial struct ServerRequestParam {
    public @string Method;
    public @string Scheme, Authority, Path;
    public @string Protocol;
    public map<@string, slice<@string>> Header;
}

partial struct ServerRequestResult {
    public ж<url.URL> URL;
    public @string RequestURI;
    public map<@string, slice<@string>> Trailer;
    public bool NeedsContinue;
    public @string InvalidReason;
}

public static ServerRequestResult NewServerRequest(ServerRequestParam rp) {
    var needsContinue = httpguts.HeaderValuesContainsToken(rp.Header["Expect"], "100-continue");
    if (needsContinue) {
        delete(rp.Header, "Expect"u8);
    }
    var cookies = rp.Header["Cookie"]; if (len(cookies) > 1) {
        rp.Header["Cookie"] = slice<@string>([strings.Join(cookies, "; ")]);
    }

    map<@string, slice<@string>> trailer = default;
    foreach (var (_, v) in range(rp.Header["Trailer"])) {
        foreach (var (_, vᴛ1) in range(strings.Split(v, ","))) {
            var key = vᴛ1;

            key = textproto.CanonicalMIMEHeaderKey(textproto.TrimString(key));
            switch (ᐧ) {
            case {} when key == "Transfer-Encoding"u8 || key == "Trailer"u8 || key == "Content-Length"u8: {
                break;
            }
            default: {
                if (trailer == nil) {
                    trailer = new map<@string, slice<@string>>();
                }
                trailer[key] = default;
                break;
            }}

        }
    }
    delete(rp.Header, "Trailer"u8);

    if (strings.IndexByte(rp.Authority, (byte)'@') != -1 && (rp.Scheme == "http"u8 || rp.Scheme == "https"u8)) {
        return new ServerRequestResult(
            InvalidReason: "userinfo_in_authority"
        );
    }

    ж<url.URL> url_ = default;
    @string requestURI = default;
    if (rp.Method == "CONNECT"u8 && rp.Protocol == ""u8) {
        url_ = Ꮡ(new url.URL(Host: rp.Authority));
        requestURI = rp.Authority;
    } else {
        if (rp.Path == ""u8 || (rp.Path[0] != '/' && rp.Path != "*"u8)) {
            return new ServerRequestResult(
                InvalidReason: "bad_path"
            );
        }

        error err = default;
        (url_, err) = url.ParseRequestURI(rp.Path);
        if (err != nil) {
            return new ServerRequestResult(
                InvalidReason: "bad_path"
            );
        }
        requestURI = rp.Path;
    }

    return new ServerRequestResult(
        URL: url_,
        NeedsContinue: needsContinue,
        RequestURI: requestURI,
        Trailer: trailer
    );
}

} // end httpcommon_package
