namespace go.k8s.io.client_go.third_party.forked;

using bufio = bufio_package;
using bytes = bytes_package;
using errors = errors_package;
using io = io_package;
using http = net.http_package;
using httputil = net.http.httputil_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using net;
using net.http;

partial class httpcache_package {

internal static UntypedInt stale => iota;
internal static UntypedInt fresh => 1;
internal static UntypedInt transparent => 2;
public static readonly @string XFromCache = "X-From-Cache"u8;

partial interface Cache {
    (slice<byte> responseBytes, bool ok) Get(@string key);
    void Set(@string key, slice<byte> responseBytes);
    void Delete(@string key);
}

internal static @string cacheKey(ref http.Request req) {
    if (req.Method == http.MethodGet) {
        return req.URL.String();
    } else {
        var evalᴛ1 = req.URL.String();
        return req.Method + " "u8 + evalᴛ1;
    }
}

public static partial (ж<http.Response> resp, error err) CachedResponse(Cache c, ж<http.Request> req) {
    ж<http.Response> resp = default;
    error err = default;

    var (cachedVal, ok) = c.Get(cacheKey(ref (req).DerefOrNull()));
    if (!ok) {
        return (resp, err);
    }

    var b = bytes.NewBuffer(cachedVal);
    return http.ReadResponse(bufio.NewReader(new bytes_BufferжReader(b)), req);
}

partial struct MemoryCache {
    internal sync.RWMutex mu;
    internal map<@string, slice<byte>> items;
}

internal static (slice<byte> resp, bool ok) Get⁔(/*this*/ ж<MemoryCache> Ꮡc, @string key) {
    slice<byte> resp = default;
    bool ok = default;
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.RLock();
    (resp, ok) = c.items[key, ꟷ];
    Ꮡc.Ꮡmu.RUnlock();
    return (resp, ok);
}

internal static void Set⁔(/*this*/ ж<MemoryCache> Ꮡc, @string key, slice<byte> resp) {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.Lock();
    c.items[key] = resp;
    Ꮡc.Ꮡmu.Unlock();
}

internal static void Delete⁔(/*this*/ ж<MemoryCache> Ꮡc, @string key) {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.Lock();
    delete(c.items, key);
    Ꮡc.Ꮡmu.Unlock();
}

public static ж<MemoryCache> NewMemoryCache() {
    var c = Ꮡ(new MemoryCache(items: new map<@string, slice<byte>>{}));
    return c;
}

partial struct Transport {
    public http.RoundTripper ΔTransport;
    public Cache Cache;
    public bool MarkCachedResponses;
}

public static ж<Transport> NewTransport(Cache c) {
    return Ꮡ(new Transport(Cache: c, MarkCachedResponses: true));
}

internal static ж<http.Client> Client⁔(/*this*/ ж<Transport> Ꮡt) {
    return Ꮡ(new http.Client(Transport: new TransportжRoundTripper(Ꮡt)));
}

internal static bool varyMatches(ref http.Response cachedResp, ref http.Request req) {
    foreach (var (_, vᴛ1) in range(headerAllCommaSepValues(cachedResp.Header, "vary"))) {
        var header = vᴛ1;

        header = http.CanonicalHeaderKey(header);
        if (header != ""u8 && req.Header.Get(header) != cachedResp.Header.Get("X-Varied-"u8 + header)) {
            return false;
        }
    }
    return true;
}

internal static (ж<http.Response> resp, error err) RoundTrip⁔(/*this*/ ж<Transport> Ꮡt, ж<http.Request> Ꮡreq) {
    ж<http.Response> resp = default;
    error err = default;
    ref var t = ref Ꮡt.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    @string cacheKeyΔ1 = cacheKey(ref (Ꮡreq).DerefOrNull());
    var cacheable = (req.Method == "GET"u8 || req.Method == "HEAD"u8) && req.Header.Get("range") == ""u8;
    ж<http.Response> cachedResp = default;
    if (cacheable) {
        (cachedResp, err) = CachedResponse(t.Cache, Ꮡreq);
    } else {
        t.Cache.Delete(cacheKeyΔ1);
    }

    var transport = t.ΔTransport;
    if (transport == nil) {
        transport = http.DefaultTransport;
    }

    if (cacheable && cachedResp != nil && err == nil) {
        if (t.MarkCachedResponses) {
            cachedResp.Header.Set(XFromCache, "1");
        }

        if (varyMatches(ref (cachedResp).DerefOrNull(), ref (Ꮡreq).DerefOrNull())) {
            nint freshness = getFreshness(cachedResp.Header, req.Header);
            if (freshness == fresh) {
                return (resp = cachedResp, default);
            }

            if (freshness == stale) {
                ж<http.Request> req2 = default;
                @string etag = cachedResp.Header.Get("etag");
                if (etag != ""u8 && req.Header.Get("etag") == ""u8) {
                    req2 = cloneRequest(ref (Ꮡreq).DerefOrNull());
                    req2.Header.Set("if-none-match", etag);
                }
                @string lastModified = cachedResp.Header.Get("last-modified");
                if (lastModified != ""u8 && req.Header.Get("last-modified") == ""u8) {
                    if (req2 == nil) {
                        req2 = cloneRequest(ref (Ꮡreq).DerefOrNull());
                    }
                    req2.Header.Set("if-modified-since", lastModified);
                }
                if (req2 != nil) {
                    Ꮡreq = req2; req = ref Ꮡreq.DerefOrNull();
                }
            }
        }

        (resp, err) = transport.RoundTrip(Ꮡreq);
        if (err == nil && req.Method == "GET"u8 && resp.StatusCode == http.StatusNotModified) {
            var endToEndHeaders = getEndToEndHeaders(resp.Header);
            foreach (var (_, header) in range(endToEndHeaders)) {
                cachedResp.Header[header] = resp.Header[header];
            }
            resp = cachedResp;
        } else if ((err != nil || (cachedResp != nil && resp.StatusCode >= 500)) && req.Method == "GET"u8 && canStaleOnError(cachedResp.Header, req.Header)) {
            return (resp = cachedResp, default);
        } else {
            if (err != nil || resp.StatusCode != http.StatusOK) {
                t.Cache.Delete(cacheKeyΔ1);
            }
            if (err != nil) {
                (resp, error ᴛ1) = (default, err); return (resp, ᴛ1);
            }
        }
    } else {
        var reqCacheControl = parseCacheControl(req.Header);
        var (_, ok) = reqCacheControl["only-if-cached", ꟷ]; if (ok) {
            resp = newGatewayTimeoutResponse(Ꮡreq);
        } else {
            (resp, err) = transport.RoundTrip(Ꮡreq);
            if (err != nil) {
                (resp, error ᴛ2) = (default, err); return (resp, ᴛ2);
            }
        }
    }

    if (cacheable && canStore(parseCacheControl(req.Header), parseCacheControl(resp.Header))) {
        foreach (var (_, vᴛ1) in range(headerAllCommaSepValues(resp.Header, "vary"))) {
            var varyKey = vᴛ1;

            varyKey = http.CanonicalHeaderKey(varyKey);
            @string fakeHeader = "X-Varied-"u8 + varyKey;
            @string reqValue = req.Header.Get(varyKey);
            if (reqValue != ""u8) {
                resp.Header.Set(fakeHeader, reqValue);
            }
        }
        var exprᴛ1 = req.Method;
        switch (ᐧ) {
        case {} when exprᴛ1 == "GET"u8: {
            resp.Body = new cachingReadCloserжReadCloser(Ꮡ(new cachingReadCloser(
                R: resp.Body,
                OnEOF: [GoFunc("(*Transport).RoundTrip.func1")] (io.Reader r) => {
                    ref var respΔ2 = ref heap<http.Response>(resp.Value, out var ᏑrespΔ2);
                    respΔ2.Body = io.NopCloser(r);
                    var (respBytes, errΔ3) = httputil.DumpResponse(ᏑrespΔ2, true);
                    if (errΔ3 == nil) {
                        Ꮡt.Value.Cache.Set(cacheKeyΔ1, respBytes);
                    }
                }
            )));
            break;
        }
        default: {
            var (respBytes, errΔ4) = httputil.DumpResponse(resp, true);
            if (errΔ4 == nil) {
                t.Cache.Set(cacheKeyΔ1, respBytes);
            }
            break;
        }}

    } else {
        t.Cache.Delete(cacheKeyΔ1);
    }
    return (resp, default);
}

public static error ErrNoDateHeader = errors.New("no Date header");

public static (time.Time date, error err) Date(http.Header respHeaders) {
    time.Time date = default;
    error err = default;

    @string dateHeader = respHeaders.Get("date");
    if (dateHeader == ""u8) {
        err = ErrNoDateHeader;
        return (date, err);
    }

    return time.Parse(time.RFC1123, dateHeader);
}

partial struct realClock {
}

internal static time.Duration since⁔(/*this*/ ref realClock c, time.Time d) {
    return time.Since(d);
}

partial interface timer {
    time.Duration since(time.Time d);
}

internal static timer clock = new realClockжtimer(Ꮡ(new realClock()));

internal static partial nint /*freshness*/ getFreshness(http.Header respHeaders, http.Header reqHeaders) {
    var respCacheControl = parseCacheControl(respHeaders);
    var reqCacheControl = parseCacheControl(reqHeaders);
    if (reqCacheControl["no-cache", ꟷ] is (_, true)) {
        return transparent;
    }
    if (respCacheControl["no-cache", ꟷ] is (_, true)) {
        return stale;
    }
    if (reqCacheControl["only-if-cached", ꟷ] is (_, true)) {
        return fresh;
    }

    var (date, err) = Date(respHeaders);
    if (err != nil) {
        return stale;
    }
    var currentAge = clock.since(date);

    time.Duration lifetime = default;
    time.Duration zeroDuration = default;

    {
        var (maxAge, ok) = respCacheControl["max-age", ꟷ]; if (ok) {
            (lifetime, err) = time.ParseDuration(maxAge + "s"u8);
            if (err != nil) {
                lifetime = zeroDuration;
            }
        } else {
            @string expiresHeader = respHeaders.Get("Expires");
            if (expiresHeader != ""u8) {
                var (expires, errΔ1) = time.Parse(time.RFC1123, expiresHeader);
                if (errΔ1 != nil) {
                    lifetime = zeroDuration;
                } else {
                    lifetime = expires.Sub(date);
                }
            }
        }
    }

    {
        var (maxAge, ok) = reqCacheControl["max-age", ꟷ]; if (ok) {
            (lifetime, err) = time.ParseDuration(maxAge + "s"u8);
            if (err != nil) {
                lifetime = zeroDuration;
            }
        }
    }
    if (reqCacheControl["min-fresh", ꟷ] is (var minfresh, true)) {
        var (minfreshDuration, errΔ2) = time.ParseDuration(minfresh + "s"u8);
        if (errΔ2 == nil) {
            currentAge = currentAge + minfreshDuration;
        }
    }

    if (reqCacheControl["max-stale", ꟷ] is (var maxstale, true)) {
        if (maxstale == ""u8) {
            return fresh;
        }
        var (maxstaleDuration, errΔ3) = time.ParseDuration(maxstale + "s"u8);
        if (errΔ3 == nil) {
            currentAge = currentAge - maxstaleDuration;
        }
    }

    if (lifetime > currentAge) {
        return fresh;
    }

    return stale;
}

internal static partial bool canStaleOnError(http.Header respHeaders, http.Header reqHeaders) {
    var respCacheControl = parseCacheControl(respHeaders);
    var reqCacheControl = parseCacheControl(reqHeaders);

    error err = default;
    var lifetime = (time.Duration)(-1);

    {
        var (staleMaxAge, ok) = respCacheControl["stale-if-error", ꟷ]; if (ok) {
            if (staleMaxAge != ""u8) {
                (lifetime, err) = time.ParseDuration(staleMaxAge + "s"u8);
                if (err != nil) {
                    return false;
                }
            } else {
                return true;
            }
        }
    }
    {
        var (staleMaxAge, ok) = reqCacheControl["stale-if-error", ꟷ]; if (ok) {
            if (staleMaxAge != ""u8) {
                (lifetime, err) = time.ParseDuration(staleMaxAge + "s"u8);
                if (err != nil) {
                    return false;
                }
            } else {
                return true;
            }
        }
    }

    if (lifetime >= 0) {
        var (date, errΔ1) = Date(respHeaders);
        if (errΔ1 != nil) {
            return false;
        }
        var currentAge = clock.since(date);
        if (lifetime > currentAge) {
            return true;
        }
    }

    return false;
}

internal static slice<@string> getEndToEndHeaders(http.Header respHeaders) {
    var hopByHopHeaders = new map<@string, EmptyStruct>{
        ["Connection"] = new(),
        ["Keep-Alive"] = new(),
        ["Proxy-Authenticate"] = new(),
        ["Proxy-Authorization"] = new(),
        ["Te"] = new(),
        ["Trailers"] = new(),
        ["Transfer-Encoding"] = new(),
        ["Upgrade"] = new()
    };

    foreach (var (_, extra) in range(strings.Split(respHeaders.Get("connection"), ","))) {
        if (strings.Trim(extra, " ") != ""u8) {
            hopByHopHeaders[http.CanonicalHeaderKey(extra)] = new EmptyStruct();
        }
    }
    var endToEndHeaders = slice<@string>([]);
    foreach (var (respHeader, _) in respHeaders) {
        var (_, ok) = hopByHopHeaders[respHeader, ꟷ]; if (!ok) {
            endToEndHeaders = append(endToEndHeaders, respHeader);
        }
    }
    return endToEndHeaders;
}

internal static bool /*canStore*/ canStore(cacheControl reqCacheControl, cacheControl respCacheControl) {
    if (respCacheControl["no-store", ꟷ] is (_, true)) {
        return false;
    }
    if (reqCacheControl["no-store", ꟷ] is (_, true)) {
        return false;
    }
    return true;
}

internal static ж<http.Response> newGatewayTimeoutResponse(ж<http.Request> req) {
    ref var braw = ref heap(new bytes.Buffer(), out var Ꮡbraw);
    braw.WriteString("HTTP/1.1 504 Gateway Timeout\r\n\r\n");
    var (resp, err) = http.ReadResponse(bufio.NewReader(new bytes_BufferжReader(Ꮡbraw)), req);
    if (err != nil) {
        throw panic(err);
    }
    return resp;
}

internal static ж<http.Request> cloneRequest(ref http.Request r) {
    var r2 = @new<http.Request>();
    r2.Value = r;
    r2.Header = new http.Header(0);
    foreach (var (k, s) in r.Header) {
        r2.Header[k] = s;
    }
    return r2;
}

partial struct cacheControl /*map[@string, @string]*/;

internal static cacheControl parseCacheControl(http.Header headers) {
    var cc = new cacheControl(new map<@string, @string>{});
    @string ccHeader = headers.Get("Cache-Control");
    foreach (var (_, vᴛ1) in range(strings.Split(ccHeader, ","))) {
        var part = vᴛ1;

        part = strings.Trim(part, " ");
        if (part == ""u8) {
            continue;
        }
        if (strings.ContainsRune(part, '=')) {
            var keyval = strings.Split(part, "=");
            cc[strings.Trim(keyval[0], " ")] = strings.Trim(keyval[1], ",");
        } else {
            cc[part] = "";
        }
    }
    return cc;
}

internal static slice<@string> headerAllCommaSepValues(http.Header headers, @string name) {
    slice<@string> vals = default;
    foreach (var (_, val) in range(headers[http.CanonicalHeaderKey(name)])) {
        var fields = strings.Split(val, ",");
        foreach (var (i, f) in range(fields)) {
            fields[i] = strings.TrimSpace(f);
        }
        vals = appendꓸꓸꓸ(vals, fields);
    }
    return vals;
}

partial struct cachingReadCloser {
    public io.ReadCloser R;
    public Action<io.Reader> OnEOF;
    internal bytes.Buffer buf;
}

internal static partial (nint n, error err) Read⁔(/*this*/ ref cachingReadCloser r, slice<byte> p) {
    nint n = default;
    error err = default;

    (n, err) = r.R.Read(p);
    r.buf.Write(p.slice(0, n));
    if (AreEqual(err, io.EOF)) {
        r.OnEOF(new bytes_ReaderжReader(bytes.NewReader(r.buf.Bytes())));
    }
    return (n, err);
}

internal static partial error Close⁔(/*this*/ ref cachingReadCloser r) {
    return r.R.Close();
}

public static ж<Transport> NewMemoryCacheTransport() {
    var c = NewMemoryCache();
    var t = NewTransport(new MemoryCacheжCache(c));
    return t;
}

} // end httpcache_package
