// Copyright 2026 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using tls = crypto.tls_package;
using errors = errors_package;
using fmt = fmt_package;
using log = log_package;
using mathrand = go.math.rand_package;
using net = net_package;
using Δhttp = go.net.http_package;
using strings = strings_package;
using atomic = go.sync.atomic_package;
using time = time_package;
using idna = go.golang.org.x.net.idna_package;
using crypto;
using go.golang.org.x.net;
using go.net;
using go.sync;
using io = io_package;
using ꓸꓸꓸany = variadic<any>;

partial class http2_package {

public static error ConfigureTransport(ж<Δhttp.Transport> t1) {
    return configureTransport(t1);
}

public static (ж<Transport>, error) ConfigureTransports(ж<Δhttp.Transport> t1) {
    return configureTransports(t1);
}

partial struct Transport {
    public Func<context.Context, @string, @string, ж<tls.Config>, (net.Conn, error)> DialTLSContext;
    public Func<@string, @string, ж<tls.Config>, (net.Conn, error)> DialTLS;
    public ж<tls.Config> TLSClientConfig;
    public ClientConnPool ConnPool;
    public bool DisableCompression;
    public bool AllowHTTP;
    public uint32 MaxHeaderListSize;
    public uint32 MaxReadFrameSize;
    public uint32 MaxDecoderHeaderTableSize;
    public uint32 MaxEncoderHeaderTableSize;
    public bool StrictMaxConcurrentStreams;
    public time.Duration IdleConnTimeout;
    public time.Duration ReadIdleTimeout;
    public time.Duration PingTimeout;
    public time.Duration WriteByteTimeout;
    public Action<@string> CountError;
    /*embed*/ internal transportInternal transportInternal;
}

internal static error errClientConnClosed = errors.New("http2: client conn is closed");
internal static error errClientConnNotEstablished = errors.New("http2: client conn could not be established");
internal static error errClientConnGotGoAway = errors.New("http2: Transport received Server's graceful shutdown GOAWAY");
internal static error errClientConnForceClosed = errors.New("http2: client connection force closed via ClientConn.Close");
internal static error errClientConnUnusable = errors.New("http2: client conn not usable");

partial interface ClientConnPool {
    (ж<ClientConn>, error) GetClientConn(ж<Δhttp.Request> req, @string addr);
    void MarkDead(ж<ClientConn> _);
}

partial struct ClientConnState {
    public bool Closed;
    public bool Closing;
    public nint StreamsActive;
    public nint StreamsReserved;
    public nint StreamsPending;
    public uint32 MaxConcurrentStreams;
    public time.Time LastIdle;
}

partial struct RoundTripOpt {
    public bool OnlyCachedConn;
    internal bool allowHTTP;
}

internal static (ж<Δhttp.Response>, error) RoundTrip⁔(/*this*/ ж<Transport> Ꮡt, ж<Δhttp.Request> req) {
    return Ꮡt.RoundTripOpt(req, new RoundTripOpt());
}

internal static (ж<Δhttp.Response>, error) RoundTripOpt⁔(/*this*/ ж<Transport> Ꮡt, ж<Δhttp.Request> req, RoundTripOpt opt) {
    return Ꮡt.roundTripOpt(req, opt);
}

internal static partial void CloseIdleConnections⁔(/*this*/ ж<Transport> Ꮡt) {
    Ꮡt.closeIdleConnections();
}

internal static (ж<ClientConn>, error) NewClientConn⁔(/*this*/ ж<Transport> Ꮡt, net.Conn c) {
    return Ꮡt.newUserClientConn(c);
}

internal static @string /*addr*/ authorityAddr(@string scheme, @string authority) {
    var (host, port, err) = net.SplitHostPort(authority);
    if (err != nil) {
        host = authority;
        port = "";
    }
    if (port == ""u8) {
        port = "443";
        if (scheme == "http"u8) {
            port = "80";
        }
    }
    var (a, errΔ1) = idna.ToASCII(host); if (errΔ1 == nil) {
        host = a;
    }
    if (strings.HasPrefix(host, "[") && strings.HasSuffix(host, "]")) {
        return host + ":"u8 + port;
    }
    return net.JoinHostPort(host, port);
}

internal static (ж<Δhttp.Response>, error) roundTripViaPool⁔(/*this*/ ref Transport t, ж<Δhttp.Request> Ꮡreq, RoundTripOpt opt, ClientConnPool pool) {
    ref var req = ref Ꮡreq.DerefOrNull();

    @string addr = authorityAddr(req.URL.Scheme, req.URL.Host);
    for (nint retry = 0; ; retry++) {
        var (cc, err) = pool.GetClientConn(Ꮡreq, addr);
        if (err != nil) {
            t.vlogf("http2: Transport failed to get client conn for %s: %v", addr, err);
            return (default, err);
        }
        var reused = !atomic.CompareAndSwapUint32(cc.ᏑatomicReused, 0, 1);
        traceGotConn(Ꮡreq, cc, reused);
        (var res, err) = cc.RoundTrip(Ꮡreq);
        if (err != nil && retry <= 6) {
            var roundTripErr = err;
            {
                (Ꮡreq, err) = shouldRetryRequest(Ꮡreq, err); req = ref Ꮡreq.DerefOrNull(); if (err == nil) {
                    if (retry == 0) {
                        t.vlogf("RoundTrip retrying after failure: %v", roundTripErr);
                        continue;
                    }
                    var backoff = (float64)(((nuint)1).Lsh(((nuint)retry - 1)));
                    backoff += backoff * (0.1D * mathrand.Float64());
                    var d = time.Second * ((time.Duration)trunc<int64>(backoff));
                    var tm = time.NewTimer(d);
                    var selᴛ78 = tm.C;
                    var selᴛ79 = req.Context().Done();
                    switch (select(ᐸꟷ(selᴛ78, ꓸꓸꓸ), ᐸꟷ(selᴛ79, ꓸꓸꓸ))) {
                    case 0 when selᴛ78.ꟷᐳ(out _): {
                        t.vlogf("RoundTrip retrying after failure: %v", roundTripErr);
                        continue;
                        break;
                    }
                    case 1 when selᴛ79.ꟷᐳ(out _): {
                        tm.Stop();
                        err = req.Context().Err();
                        break;
                    }}
                }
            }
        }
        if (AreEqual(err, errClientConnNotEstablished)) {
            cc.stopIdleTimer();
            pool.MarkDead(cc);
        }
        if (err != nil) {
            t.vlogf("RoundTrip failure: %v", err);
            return (default, err);
        }
        return (res, default);
    }
}

internal static partial (ж<Δhttp.Request>, error) shouldRetryRequest(ж<Δhttp.Request> Ꮡreq, error err) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (!canRetryError(err)) {
        return (default, err);
    }
    if (req.Body == nil || AreEqual(req.Body, Δhttp.NoBody)) {
        return (Ꮡreq, default);
    }

    if (req.GetBody != nil) {
        var (body, errΔ1) = req.GetBody();
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        ref var newReq = ref heap<Δhttp.Request>(req, out var ᏑnewReq);
        newReq.Body = body;
        return (ᏑnewReq, default);
    }

    if (AreEqual(err, errClientConnUnusable)) {
        return (Ꮡreq, default);
    }

    return (default, fmt.Errorf("http2: Transport: cannot retry err [%v] after Request.Body was written; define Request.GetBody to avoid this error"u8, err));
}

internal static bool canRetryError(error err) {
    if (AreEqual(err, errClientConnUnusable) || AreEqual(err, errClientConnGotGoAway)) {
        return true;
    }
    var (se, ok) = err._<StreamError>(ᐧ); if (ok) {
        return se.Code == ErrCodeRefusedStream;
    }
    return false;
}

internal static void vlogf⁔(/*this*/ ref Transport t, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (VerboseLogs) {
        t.logf(format, args.ꓸꓸꓸ);
    }
}

internal static partial void logf⁔(/*this*/ ref Transport t, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    log.Printf(format, args.ꓸꓸꓸ);
}

internal static partial (net.Conn, error) dialTLS⁔(/*this*/ ref Transport t, context.Context ctx, @string network, @string addr, ж<tls.Config> tlsCfg) {
    if (t.DialTLSContext != nil) {
        return t.DialTLSContext(ctx, network, addr, tlsCfg);
    } else if (t.DialTLS != nil) {
        return t.DialTLS(network, addr, tlsCfg);
    }

    var (tlsCn, err) = t.dialTLSWithContext(ctx, network, addr, tlsCfg);
    if (err != nil) {
        return (default, err);
    }
    var state = tlsCn.ConnectionState();
    @string p = state.NegotiatedProtocol; if (p != NextProtoTLS) {
        return (default, fmt.Errorf("http2: unexpected ALPN protocol %q; want %q"u8, p, NextProtoTLS));
    }
    if (!state.NegotiatedProtocolIsMutual) {
        return (default, errors.New("http2: could not negotiate protocol mutually"));
    }
    return (new tls.ConnжConn(tlsCn), default);
}

internal static (ж<tls.Conn>, error) dialTLSWithContext⁔(/*this*/ ref Transport t, context.Context ctx, @string network, @string addr, ж<tls.Config> cfg) {
    var dialer = Ꮡ(new tls.Dialer(
        Config: cfg
    ));
    var (cn, err) = dialer.DialContext(ctx, network, addr);
    if (err != nil) {
        return (default, err);
    }
    var tlsCn = cn._<ж<tls.Conn>>();
    return (tlsCn, default);
}

partial struct GoAwayError {
    public uint32 LastStreamID;
    public ErrCode ErrCode;
    public @string DebugData;
}

internal static @string Error⁔(/*this*/ GoAwayError e) {
    return fmt.Sprintf("http2: server sent GOAWAY and closed the connection; LastStreamID=%v, ErrCode=%v, debug=%q"u8,
        e.LastStreamID, e.ErrCode, e.DebugData);
}

partial struct noCachedConnError {
}

internal static void IsHTTP2NoCachedConnError⁔(/*this*/ noCachedConnError _) { }
internal static @string Error⁔(/*this*/ noCachedConnError _) { return "http2: no cached connection was available"; }

internal partial interface isNoCachedConnError_type /*dyn*/ {
    void IsHTTP2NoCachedConnError();
}

internal static bool isNoCachedConnError(error err) {
    var (_, ok) = err._<isNoCachedConnError_type>(ᐧ);
    return ok;
}

public static error ErrNoCachedConn = new noCachedConnError();

} // end http2_package
