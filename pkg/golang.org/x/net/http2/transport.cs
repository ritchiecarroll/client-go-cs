// Copyright 2015 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using bytes = bytes_package;
using flate = compress.flate_package;
using gzip = compress.gzip_package;
using context = context_package;
using rand = crypto.rand_package;
using tls = crypto.tls_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using fs = go.io.fs_package;
using log = log_package;
using math = math_package;
using bits = go.math.bits_package;
using net = net_package;
using Δhttp = go.net.http_package;
using httptrace = go.net.http.httptrace_package;
using textproto = go.net.textproto_package;
using strconv = strconv_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using time = time_package;
using httpguts = go.golang.org.x.net.http.httpguts_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using httpcommon = go.golang.org.x.net.@internal.httpcommon_package;
using System.Runtime.CompilerServices;
using compress;
using crypto;
using go.golang.org.x.net.@internal;
using go.golang.org.x.net.http;
using go.golang.org.x.net.http2;
using go.io;
using go.math;
using go.net;
using go.net.http;
using go.sync;
using ꓸꓸꓸany = variadic<any>;

partial class http2_package {

internal static UntypedInt transportDefaultConnFlow => /* 1 << 30 */ 1073741824;
internal static UntypedInt transportDefaultStreamFlow => /* 4 << 20 */ 4194304;
internal static readonly @string defaultUserAgent = "Go-http-client/2.0"u8;
internal static UntypedInt initialMaxConcurrentStreams => 100;
internal static UntypedInt defaultMaxConcurrentStreams => 1000;

partial struct transportInternal {
    internal ж<Δhttp.Transport> t1;
    internal sync.Once connPoolOnce;
    internal ClientConnPool connPoolOrDef;
    /*embed*/ internal ж<transportTestHooks> transportTestHooks;
}

partial struct transportTestHooks {
    internal Action<ж<ClientConn>> newclientconn;
}

internal static uint32 maxHeaderListSize⁔(/*this*/ ref Transport t) {
    var n = (int64)t.MaxHeaderListSize;
    if (t.t1 != nil && t.t1.MaxResponseHeaderBytes != 0) {
        n = t.t1.MaxResponseHeaderBytes;
        if (n > 0) {
            n = adjustHTTP1MaxHeaderSize(n);
        }
    }
    if (n <= 0) {
        return (uint32)10 << 20;
    }
    if (n >= 0xffffffffL) {
        return 0;
    }
    return (uint32)n;
}

internal static bool disableCompression⁔(/*this*/ ref Transport t) {
    return t.DisableCompression || (t.t1 != nil && t.t1.DisableCompression);
}

internal static error configureTransport(ж<Δhttp.Transport> t1) {
    var (_, err) = configureTransports(t1);
    return err;
}

internal static (ж<Transport>, error) configureTransports(ж<Δhttp.Transport> Ꮡt1) {
    ref var t1 = ref Ꮡt1.DerefOrNull();

    var connPool = @new<clientConnPool>();
    var t2 = Ꮡ(new Transport(
        ConnPool: new noDialClientConnPool(connPool),
        transportInternal: new transportInternal(
            t1: Ꮡt1
        )
    ));
    connPool.t = t2;
    {
        var err = registerHTTPSProtocol(Ꮡt1, new noDialH2RoundTripper(t2)); if (err != nil) {
            return (default, err);
        }
    }
    if (t1.TLSClientConfig == nil) {
        t1.TLSClientConfig = @new<tls.Config>();
    }
    if (!strSliceContains(t1.TLSClientConfig.NextProtos, "h2")) {
        t1.TLSClientConfig.NextProtos = appendꓸꓸꓸ(slice<@string>(["h2"]), t1.TLSClientConfig.NextProtos);
    }
    if (!strSliceContains(t1.TLSClientConfig.NextProtos, "http/1.1")) {
        t1.TLSClientConfig.NextProtos = append(t1.TLSClientConfig.NextProtos, (@string)"http/1.1");
    }
    var connPoolʗ1 = connPool;
    var t2ʗ1 = t2;
    [MethodImpl(MethodImplOptions.NoInlining), GoFunc("configureTransports.func1")] Δhttp.RoundTripper upgradeFn(@string scheme, @string authority, net.Conn c) {
        @string addr = authorityAddr(scheme, authority);
        {
            var (used, err) = connPoolʗ1.addConnIfNeeded(addr, t2ʗ1, c); if (err != nil) {
                goǃ(ᴛ0 => ᴛ0.Close(), builtin.nonnil(c));
                return new erringRoundTripper(err);
            } else if (!used) {
                goǃ(ᴛ0 => ᴛ0.Close(), builtin.nonnil(c));
            }
        }
        if (scheme == "http"u8) {
            return new unencryptedTransportжRoundTripper(t2ʗ1.Reinterpret<Transport, unencryptedTransport>());
        }
        return new TransportжRoundTripper(t2ʗ1);
    }
    if (t1.TLSNextProto == nil) {
        t1.TLSNextProto = new map<@string, Func<@string, ж<tls.Conn>, Δhttp.RoundTripper>>();
    }
    var upgradeFnʗ1 = upgradeFn;
    t1.TLSNextProto[NextProtoTLS] = [GoFunc("configureTransports.func2")] (@string authority, ж<tls.Conn> c) => upgradeFnʗ1("https", authority, new tls.ConnжConn(c));
    var upgradeFnʗ2 = upgradeFn;
    t1.TLSNextProto[nextProtoUnencryptedHTTP2] = [MethodImpl(MethodImplOptions.NoInlining), GoFunc("configureTransports.func3")] Δhttp.RoundTripper (@string authority, ж<tls.Conn> c) => {
        var (nc, err) = unencryptedNetConnFromTLSConn(c);
        if (err != nil) {
            goǃ(() => c.Close());
            return new erringRoundTripper(err);
        }
        return upgradeFnʗ2("http", authority, nc);
    };
    return (t2, default);
}

partial struct unencryptedTransport /*Transport*/;

internal static (ж<Δhttp.Response>, error) RoundTrip⁔(/*this*/ ж<unencryptedTransport> Ꮡt, ж<Δhttp.Request> req) {
    return (Ꮡt.Reinterpret<unencryptedTransport, Transport>()).RoundTripOpt(req, new RoundTripOpt(allowHTTP: true));
}

internal static ClientConnPool connPool⁔(/*this*/ ж<Transport> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.of(Transport.ᏑconnPoolOnce).Do(Ꮡt.initConnPool);
    return t.connPoolOrDef;
}

internal static void initConnPool⁔(/*this*/ ж<Transport> Ꮡt) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's
    ref var t = ref Ꮡt.DerefOrNull();

    if (t.ConnPool != nil) {
        t.connPoolOrDef = t.ConnPool;
    } else {
        t.connPoolOrDef = new clientConnPoolжClientConnPool(Ꮡ(new clientConnPool(t: Ꮡt)));
    }
}

partial struct ClientConn {
    internal ж<Transport> t;
    internal net.Conn tconn;
    internal ж<tls.ConnectionState> tlsState;
    internal uint32 atomicReused;
    internal bool singleUse;
    internal bool getConnCalled;
    internal channel<EmptyStruct> readerDone;
    internal error readerErr;
    internal time.Duration idleTimeout;
    internal ж<time.Timer> idleTimer;
    internal sync.Mutex mu;
    internal ж<sync.Cond> cond;
    internal outflow flow;
    internal inflow inflow;
    internal bool doNotReuse;
    internal bool closing;
    internal bool closed;
    internal bool closedOnIdle;
    internal bool seenSettings;
    internal channel<EmptyStruct> seenSettingsChan;
    internal bool wantSettingsAck;
    internal ж<GoAwayFrame> goAway;
    internal @string goAwayDebug;
    internal map<uint32, ж<clientStream>> streams;
    internal nint streamsReserved;
    internal uint32 nextStreamID;
    internal nint pendingRequests;
    internal map</*[8]*/ array<byte>, channel<EmptyStruct>> pings;
    internal ж<bufio.Reader> br;
    internal time.Time lastActive;
    internal time.Time lastIdle;
    internal uint32 maxFrameSize;
    internal uint32 maxConcurrentStreams;
    internal uint64 peerMaxHeaderListSize;
    internal uint32 peerMaxHeaderTableSize;
    internal uint32 initialWindowSize;
    internal int32 initialStreamRecvWindowSize;
    internal time.Duration readIdleTimeout;
    internal time.Duration pingTimeout;
    internal bool extendedConnectAllowed;
    internal bool strictMaxConcurrentStreams;
    internal bool rstStreamPingsBlocked;
    internal nint pendingResets;
    internal uint32 readBeforeStreamID;
    internal channel<EmptyStruct> reqHeaderMu;
    internal Action internalStateHook;
    internal sync.Mutex wmu;
    internal ж<bufio.Writer> bw;
    internal ж<Framer> fr;
    internal error werr;
    internal bytes.Buffer hbuf;
    internal ж<hpack.Encoder> henc;
}

partial struct clientStream {
    internal ж<ClientConn> cc;
    internal context.Context ctx;
    internal /*<-*/channel<EmptyStruct> reqCancel = /*<-*/channel<EmptyStruct>.RecvOnly;
    internal ж<httptrace.ClientTrace> trace;
    public uint32 ID;
    internal pipe bufPipe;
    internal bool requestedGzip;
    internal bool isHead;
    internal sync.Once abortOnce;
    internal channel<EmptyStruct> abort;
    internal error abortErr;
    internal channel<EmptyStruct> peerClosed;
    internal channel<EmptyStruct> donec;
    internal channel<EmptyStruct> on100;
    internal channel<EmptyStruct> respHeaderRecv;
    internal ж<Δhttp.Response> res;
    internal outflow flow;
    internal inflow inflow;
    internal int64 bytesRemain;
    internal error readErr;
    internal io.ReadCloser reqBody;
    internal int64 reqBodyContentLength;
    internal channel<EmptyStruct> reqBodyClosed;
    internal bool sentEndStream;
    internal bool sentHeaders;
    internal bool firstByte;
    internal bool pastHeaders;
    internal bool pastTrailers;
    internal bool readClosed;
    internal bool readAborted;
    internal int64 totalHeaderSize;
    internal Δhttp.Header trailer;
    internal ж<Δhttp.Header> resTrailer;
}

internal static readonly ж<Func<nint, textproto.MIMEHeader, error>> Ꮡgot1xxFuncForTests = new StaticBox<Func<nint, textproto.MIMEHeader, error>>(default(Func<nint, textproto.MIMEHeader, error>));
internal static ref Func<nint, textproto.MIMEHeader, error> got1xxFuncForTests => ref ((StaticBox<Func<nint, textproto.MIMEHeader, error>>)Ꮡgot1xxFuncForTests).ValueSlot;

internal static Func<nint, textproto.MIMEHeader, error> get1xxTraceFunc⁔(/*this*/ ref clientStream cs) {
    var fn = got1xxFuncForTests; if (fn != nil) {
        return fn;
    }
    return traceGot1xxResponseFunc(cs.trace);
}

internal static void abortStream⁔(/*this*/ ж<clientStream> Ꮡcs, error err) { GoFrame ᒐ = default; try {
    ref var cs = ref Ꮡcs.DerefOrNull();

    cs.cc.Ꮡmu.Lock();
    defer(Ꮡcs.Value.cc.Ꮡmu.Unlock, ref ᒐ);
    Ꮡcs.abortStreamLocked(err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void abortStreamLocked⁔(/*this*/ ж<clientStream> Ꮡcs, error err) {
    ref var cs = ref Ꮡcs.DerefOrNull();

    Ꮡcs.ᏑabortOnce.Do([GoFunc("(*clientStream).abortStreamLocked.func1")] () => {
        Ꮡcs.Value.abortErr = err;
        close(Ꮡcs.Value.abort);
    });
    if (cs.reqBody != nil) {
        Ꮡcs.closeReqBodyLocked();
    }
    if (cs.cc.cond != nil) {
        cs.cc.cond.Broadcast();
    }
}

internal static void abortRequestBodyWrite⁔(/*this*/ ж<clientStream> Ꮡcs) { GoFrame ᒐ = default; try {
    ref var cs = ref Ꮡcs.DerefOrNull();

    var cc = cs.cc;
    cc.Ꮡmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.Ꮡmu.Unlock, ref ᒐ);
    if (cs.reqBody != nil && cs.reqBodyClosed == nil) {
        Ꮡcs.closeReqBodyLocked();
        cc.cond.Broadcast();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void closeReqBodyLocked⁔(/*this*/ ж<clientStream> Ꮡcs) {
    ref var cs = ref Ꮡcs.DerefOrNull();

    if (cs.reqBodyClosed != nil) {
        return;
    }
    cs.reqBodyClosed = new channel<EmptyStruct>(0);
    var reqBodyClosed = cs.reqBodyClosed;
    var reqBodyClosedʗ1 = reqBodyClosed;
    goǃ([GoFunc("(*clientStream).closeReqBodyLocked.func1")] () => {
        Ꮡcs.Value.reqBody.Close();
        close(reqBodyClosedʗ1);
    });
}

partial struct stickyErrWriter {
    internal net.Conn conn;
    internal time.Duration timeout;
    internal ж<error> err;
}

internal static (nint n, error err) Write⁔(/*this*/ stickyErrWriter sew, slice<byte> p) {
    nint n = default;
    error err = default;

    if (sew.err.ValueSlot != nil) {
        return (0, sew.err.ValueSlot);
    }
    (n, err) = writeWithByteTimeout(sew.conn, sew.timeout, p);
    sew.err.ValueSlot = err;
    return (n, err);
}

internal static (ж<Δhttp.Response>, error) roundTripOpt⁔(/*this*/ ж<Transport> Ꮡt, ж<Δhttp.Request> Ꮡreq, RoundTripOpt opt) {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var exprᴛ1 = req.URL.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "https"u8: {
        break;
    }
    case {} when exprᴛ1 == "http"u8: {
        if (!t.AllowHTTP && !opt.allowHTTP) {
            return (default, errors.New("http2: unencrypted HTTP/2 not enabled"));
        }
        break;
    }
    default: {
        return (default, errors.New("http2: unsupported scheme"));
    }}

    return t.roundTripViaPool(Ꮡreq, opt, Ꮡt.connPool());
}

internal static partial void closeIdleConnections⁔(/*this*/ ж<Transport> Ꮡt) {
    var (cp, ok) = Ꮡt.connPool()._<clientConnPoolIdleCloser>(ᐧ); if (ok) {
        cp.closeIdleConnections();
    }
}

internal static (ж<ClientConn>, error) dialClientConn⁔(/*this*/ ж<Transport> Ꮡt, context.Context ctx, @string addr, bool singleUse) {
    ref var t = ref Ꮡt.DerefOrNull();

    var (host, _, err) = net.SplitHostPort(addr);
    if (err != nil) {
        return (default, err);
    }
    (var tconn, err) = t.dialTLS(ctx, "tcp", addr, t.newTLSConfig(host));
    if (err != nil) {
        return (default, err);
    }
    return Ꮡt.newClientConn(tconn, singleUse, default);
}

internal static ж<tls.Config> newTLSConfig⁔(/*this*/ ref Transport t, @string host) {
    var cfg = @new<tls.Config>();
    if (t.TLSClientConfig != nil) {
        cfg.Value.AssignFrom(t.TLSClientConfig.Clone().Value);
    }
    if (!strSliceContains(cfg.NextProtos, NextProtoTLS)) {
        cfg.NextProtos = appendꓸꓸꓸ(slice<@string>([NextProtoTLS]), cfg.NextProtos);
    }
    if (cfg.ServerName == ""u8) {
        cfg.ServerName = host;
    }
    return cfg;
}

internal static bool disableKeepAlives⁔(/*this*/ ref Transport t) {
    return t.t1 != nil && t.t1.DisableKeepAlives;
}

internal static time.Duration expectContinueTimeout⁔(/*this*/ ref Transport t) {
    if (t.t1 == nil) {
        return 0;
    }
    return t.t1.ExpectContinueTimeout;
}

internal static (ж<ClientConn>, error) newUserClientConn⁔(/*this*/ ж<Transport> Ꮡt, net.Conn c) {
    ref var t = ref Ꮡt.DerefOrNull();

    return Ꮡt.newClientConn(c, t.disableKeepAlives(), default);
}

internal static partial (ж<ClientConn>, error) newClientConn⁔(/*this*/ ж<Transport> Ꮡt, net.Conn c, bool singleUse, Action internalStateHook) {
    ref var t = ref Ꮡt.DerefOrNull();

    var conf = configFromTransport(ref (Ꮡt).DerefOrNull());
    var cc = Ꮡ(new ClientConn(
        t: Ꮡt,
        tconn: c,
        readerDone: new channel<EmptyStruct>(0),
        nextStreamID: 1,
        maxFrameSize: ((uint32)16 << 10),
        initialWindowSize: 65535,
        initialStreamRecvWindowSize: conf.MaxUploadBufferPerStream,
        maxConcurrentStreams: initialMaxConcurrentStreams,
        strictMaxConcurrentStreams: conf.StrictMaxConcurrentRequests,
        peerMaxHeaderListSize: 0xffffffffffffffffUL,
        streams: new map<uint32, ж<clientStream>>(),
        singleUse: singleUse,
        seenSettingsChan: new channel<EmptyStruct>(0),
        wantSettingsAck: true,
        readIdleTimeout: conf.SendPingTimeout,
        pingTimeout: conf.PingTimeout,
        pings: GoReflect.WithMapKeyDims(new map<array<byte>, channel<EmptyStruct>>(), 8),
        reqHeaderMu: new channel<EmptyStruct>(1),
        lastActive: time.Now(),
        internalStateHook: internalStateHook
    ));
    if (t.transportTestHooks != nil) {
        t.transportTestHooks.newclientconn(cc);
        c = cc.tconn;
    }
    if (VerboseLogs) {
        t.vlogf("http2: Transport creating client conn %p to %v", cc.OrTypedNil(), c.RemoteAddr());
    }

    cc.cond = sync.NewCond(new sync.MutexжLocker(cc.Ꮡmu));
    cc.Ꮡflow.add((int32)initialWindowSize);

    cc.bw = bufio.NewWriter(new stickyErrWriter(
        conn: c,
        timeout: conf.WriteByteTimeout,
        err: cc.Ꮡwerr
    ));
    cc.br = bufio.NewReader(net_ConnᴠReader.ᐧFrom(c));
    cc.fr = NewFramer(new bufio_WriterжWriter(cc.bw), new bufio_ReaderжReader(cc.br));
    cc.fr.SetMaxReadFrameSize(conf.MaxReadFrameSize);
    if (t.CountError != nil) {
        cc.fr.countError = t.CountError;
    }
    var maxHeaderTableSize = conf.MaxDecoderHeaderTableSize;
    var evalᴛ1 = hpack.NewDecoder(maxHeaderTableSize, default);
    cc.fr.ReadMetaHeaders = evalᴛ1;
    var evalᴛ2 = t.maxHeaderListSize();
    cc.fr.MaxHeaderListSize = evalᴛ2;

    cc.henc = hpack.NewEncoder(new bytes_BufferжWriter(cc.Ꮡhbuf));
    cc.henc.SetMaxDynamicTableSizeLimit(conf.MaxEncoderHeaderTableSize);
    cc.peerMaxHeaderTableSize = initialHeaderTableSize;

    var (cs, ok) = c._<connectionStater>(ᐧ); if (ok) {
        ref var state = ref heap<tls.ConnectionState>(cs.ConnectionState(), out var Ꮡstate);
        cc.tlsState = Ꮡstate;
    }

    var initialSettings = slice<Setting>([
        new(ID: SettingEnablePush, Val: 0),
        new(ID: SettingInitialWindowSize, Val: (uint32)cc.initialStreamRecvWindowSize)
    ]);
    initialSettings = append(initialSettings, new Setting(ID: SettingMaxFrameSize, Val: conf.MaxReadFrameSize));
    var max = t.maxHeaderListSize(); if (max != 0) {
        initialSettings = append(initialSettings, new Setting(ID: SettingMaxHeaderListSize, Val: max));
    }
    if (maxHeaderTableSize != initialHeaderTableSize) {
        initialSettings = append(initialSettings, new Setting(ID: SettingHeaderTableSize, Val: maxHeaderTableSize));
    }

    cc.bw.Write(clientPreface);
    cc.fr.WriteSettings(initialSettings.ꓸꓸꓸ);
    cc.fr.WriteWindowUpdate(0, (uint32)conf.MaxUploadBufferPerConnection);
    cc.Ꮡinflow.init(conf.MaxUploadBufferPerConnection + (int32)initialWindowSize);
    cc.bw.Flush();
    if (cc.werr != nil) {
        cc.Close();
        return (default, cc.werr);
    }

    {
        var d = t.idleConnTimeout(); if (d != 0) {
            cc.idleTimeout = d;
            cc.idleTimer = time.AfterFunc(d, cc.onIdleTimeout);
        }
    }

    var ccʗ1 = cc;
    goǃ(ccʗ1.readLoop);
    return (cc, default);
}

internal static void healthCheck⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; try {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's
    ref var cc = ref Ꮡcc.DerefOrNull();

    var pingTimeout = cc.pingTimeout;
    var (ctx, cancel) = context.WithTimeout(context.Background(), pingTimeout);
    defer((cancel is {} fnᴛ1 ? new Action(fnᴛ1) : null), ref ᒐ, recovers: true);
    cc.vlogf("http2: Transport sending health check");
    var err = Ꮡcc.Ping(ctx);
    if (err != nil) {
        cc.vlogf("http2: Transport health check failure: %v", err);
        Ꮡcc.closeForLostPing();
    } else {
        cc.vlogf("http2: Transport health check success");
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void setDoNotReuse⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    cc.doNotReuse = true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void setGoAway⁔(/*this*/ ж<ClientConn> Ꮡcc, ж<GoAwayFrame> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;

    var old = cc.goAway;
    cc.goAway = Ꮡf;

    if (cc.goAwayDebug == ""u8) {
        cc.goAwayDebug = (@string)f.DebugData();
    }
    if (old != nil && old.ErrCode != ErrCodeNo) {
        cc.goAway.ErrCode = old.ErrCode;
    }
    var last = f.LastStreamID;
    foreach (var (streamID, cs) in cc.streams) {
        if (streamID <= last) {
            continue;
        }
        if (streamID == 1 && cc.goAway.ErrCode != ErrCodeNo) {
            cs.abortStreamLocked(fmt.Errorf("http2: Transport received GOAWAY from server ErrCode:%v"u8, cc.goAway.ErrCode));
        } else {
            cs.abortStreamLocked(errClientConnGotGoAway);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static bool canTakeNewRequest⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    return cc.canTakeNewRequestLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static bool reserveNewRequest⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    var st = cc.idleStateLocked(); if (!st.canTakeNewRequest) {
        return false;
    }
    cc.streamsReserved++;
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static ClientConnState state⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.wmu.Lock();
    var maxConcurrent = cc.maxConcurrentStreams;
    if (!cc.seenSettings) {
        maxConcurrent = 0;
    }
    cc.wmu.Unlock();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    return new ClientConnState(
        Closed: cc.closed,
        Closing: cc.closing || cc.singleUse || cc.doNotReuse || cc.goAway != nil,
        StreamsActive: len(cc.streams) + cc.pendingResets,
        StreamsReserved: cc.streamsReserved,
        StreamsPending: cc.pendingRequests,
        LastIdle: cc.lastIdle,
        MaxConcurrentStreams: maxConcurrent
    );
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

partial struct clientConnIdleState {
    internal bool canTakeNewRequest;
}

internal static clientConnIdleState idleState⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    return cc.idleStateLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static clientConnIdleState /*st*/ idleStateLocked⁔(/*this*/ ref ClientConn cc) {
    clientConnIdleState st = default;

    if (cc.singleUse && cc.nextStreamID > 1) {
        return st;
    }
    bool maxConcurrentOkay = default;
    if (cc.strictMaxConcurrentStreams) {
        maxConcurrentOkay = true;
    } else {
        maxConcurrentOkay = cc.currentRequestCountLocked() < (nint)cc.maxConcurrentStreams;
    }

    st.canTakeNewRequest = maxConcurrentOkay && cc.isUsableLocked();

    if (cc.nextStreamID == 1 && cc.streamsReserved == 0 && cc.closed && !cc.closedOnIdle) {
        st.canTakeNewRequest = true;
    }

    return st;
}

internal static bool isUsableLocked⁔(/*this*/ ref ClientConn cc) {
    return cc.goAway == nil && !cc.closed && !cc.closing && !cc.doNotReuse && (int64)cc.nextStreamID + 2 * (int64)cc.pendingRequests < math.MaxInt32 && !cc.tooIdleLocked();
}

internal static bool canReserveLocked⁔(/*this*/ ref ClientConn cc) {
    if (cc.currentRequestCountLocked() >= (nint)cc.maxConcurrentStreams) {
        return false;
    }
    if (!cc.isUsableLocked()) {
        return false;
    }
    return true;
}

internal static nint currentRequestCountLocked⁔(/*this*/ ref ClientConn cc) {
    return len(cc.streams) + cc.streamsReserved + cc.pendingResets;
}

internal static bool canTakeNewRequestLocked⁔(/*this*/ ref ClientConn cc) {
    var st = cc.idleStateLocked();
    return st.canTakeNewRequest;
}

internal static nint availableLocked⁔(/*this*/ ref ClientConn cc) {
    if (!cc.canTakeNewRequestLocked()) {
        return 0;
    }
    var evalᴛ1 = cc.currentRequestCountLocked();
    return max(0, (nint)cc.maxConcurrentStreams - evalᴛ1);
}

internal static bool tooIdleLocked⁔(/*this*/ ref ClientConn cc) {
    return cc.idleTimeout != 0 && !cc.lastIdle.IsZero() && time.Since(cc.lastIdle.Round(0)) > cc.idleTimeout;
}

internal static void onIdleTimeout⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    Ꮡcc.closeIfIdle();
}

internal static void closeConn⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    var t = time.AfterFunc(250 * time.Millisecond, Ꮡcc.forceCloseConn);
    var tʗ1 = t;
    defer(() => tʗ1.Stop(), ref ᒐ);
    cc.tconn.Close();
    cc.maybeCallStateHook();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void forceCloseConn⁔(/*this*/ ref ClientConn cc) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    var (tc, ok) = cc.tconn._<ж<tls.Conn>>(ᐧ);
    if (!ok) {
        return;
    }
    var nc = tc.NetConn(); if (nc != nil) {
        nc.Close();
    }
}

internal static void closeIfIdle⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    if (len(cc.streams) > 0 || cc.streamsReserved > 0) {
        cc.mu.Unlock();
        return;
    }
    cc.closed = true;
    cc.closedOnIdle = true;
    var nextID = cc.nextStreamID;
    cc.mu.Unlock();

    if (VerboseLogs) {
        cc.vlogf("http2: Transport closing idle conn %p (forSingleUse=%v, maxStream=%v)", Ꮡcc.OrTypedNil(), cc.singleUse, nextID - 2);
    }
    Ꮡcc.closeConn();
}

internal static void stopIdleTimer⁔(/*this*/ ref ClientConn cc) {
    if (cc.idleTimer != nil) {
        cc.idleTimer.Stop();
    }
}

internal static bool isDoNotReuseAndIdle⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    return cc.doNotReuse && len(cc.streams) == 0;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static Action shutdownEnterWaitStateHook = [GoFunc("init.func13")] () => {
};

internal static partial error shutdown⁔(/*this*/ ж<ClientConn> Ꮡcc, context.Context ctx) {
    ref var cc = ref Ꮡcc.DerefOrNull();

    var err = Ꮡcc.sendGoAway(); if (err != nil) {
        return err;
    }
    var done = new channel<EmptyStruct>(0);
    var cancelled = false;
    var doneʗ1 = done;
    goǃ([GoFunc("(*ClientConn).shutdown.func1")] () => { GoFrame ᒐ = default; try {
        Ꮡcc.Value.mu.Lock();
        defer(Ꮡcc.Ꮡmu.Unlock, ref ᒐ);
        for (;;) {
            if (len(Ꮡcc.Value.streams) == 0 || Ꮡcc.Value.closed) {
                Ꮡcc.Value.closed = true;
                close(doneʗ1);
                break;
            }
            if (cancelled) {
                break;
            }
            Ꮡcc.Value.cond.Wait();
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    shutdownEnterWaitStateHook();
    var doneᴛ1 = done;
    var selᴛ35 = ctx.Done();
    switch (select(ᐸꟷ(doneᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ35, ꓸꓸꓸ))) {
    case 0 when doneᴛ1.ꟷᐳ(out _): {
        Ꮡcc.closeConn();
        return default;
    }
    case 1 when selᴛ35.ꟷᐳ(out _): {
        cc.mu.Lock();
        cancelled = true;
        cc.cond.Broadcast();
        cc.mu.Unlock();
        return ctx.Err();
    }}
    return default;
}

internal static error sendGoAway⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    var closing = cc.closing;
    cc.closing = true;
    var maxStreamID = cc.nextStreamID;
    cc.mu.Unlock();
    if (closing) {
        return default;
    }

    cc.wmu.Lock();
    /* defer cc.wmu.Unlock() */ ᒐd1 = true;
    {
        var err = cc.fr.WriteGoAway(maxStreamID, ErrCodeNo, default); if (err != nil) {
            return err;
        }
    }
    {
        var err = cc.bw.Flush(); if (err != nil) {
            return err;
        }
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡcc.DerefOrNull().wmu.Unlock(); ᒐ.Run(); } }

internal static void closeForError⁔(/*this*/ ж<ClientConn> Ꮡcc, error err) {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    cc.closed = true;
    foreach (var (_, cs) in cc.streams) {
        cs.abortStreamLocked(err);
    }
    cc.cond.Broadcast();
    cc.mu.Unlock();
    Ꮡcc.closeConn();
}

internal static error close⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    Ꮡcc.closeForError(errClientConnForceClosed);
    return default;
}

internal static partial void closeForLostPing⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    ref var cc = ref Ꮡcc.DerefOrNull();

    var err = errors.New("http2: client connection lost");
    var f = cc.t.CountError; if (f != nil) {
        f("conn_close_lost_ping");
    }
    Ꮡcc.closeForError(err);
}

internal static error errRequestCanceled = errors.New("net/http: request canceled");

internal static time.Duration responseHeaderTimeout⁔(/*this*/ ref ClientConn cc) {
    if (cc.t.t1 != nil) {
        return cc.t.t1.ResponseHeaderTimeout;
    }
    return 0;
}

internal static int64 actualContentLength(ref Δhttp.Request req) {
    if (req.Body == nil || AreEqual(req.Body, Δhttp.NoBody)) {
        return 0;
    }
    if (req.ContentLength != 0) {
        return req.ContentLength;
    }
    return -1;
}

internal static void decrStreamReservations⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    /* defer cc.mu.Unlock() */ ᒐd1 = true;
    cc.decrStreamReservationsLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡcc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void decrStreamReservationsLocked⁔(/*this*/ ref ClientConn cc) {
    if (cc.streamsReserved > 0) {
        cc.streamsReserved--;
    }
}

internal static (ж<Δhttp.Response>, error) roundTrip⁔(/*this*/ ж<ClientConn> Ꮡcc, ж<Δhttp.Request> req) {
    return Ꮡcc.internalRoundTrip(req, default);
}

internal static partial (ж<Δhttp.Response>, error) internalRoundTrip⁔(/*this*/ ж<ClientConn> Ꮡcc, ж<Δhttp.Request> Ꮡreq, Action<ж<clientStream>> streamf) {
    ref var cc = ref Ꮡcc.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var ctx = req.Context();
    var evalᴛ1 = actualContentLength(ref (Ꮡreq).DerefOrNull());
    var evalᴛ2 = httptrace.ContextClientTrace(ctx);
    var cs = Ꮡ(new clientStream(
        cc: Ꮡcc,
        ctx: ctx,
        reqCancel: req.Cancel,
        isHead: req.Method == "HEAD"u8,
        reqBody: req.Body,
        reqBodyContentLength: evalᴛ1,
        trace: evalᴛ2,
        peerClosed: new channel<EmptyStruct>(0),
        abort: new channel<EmptyStruct>(0),
        respHeaderRecv: new channel<EmptyStruct>(0),
        donec: new channel<EmptyStruct>(0)
    ));

    var evalᴛ3 = cc.t.disableCompression();
    cs.requestedGzip = httpcommon.IsRequestGzip(req.Method, req.Header, evalᴛ3);

    var csʗ1 = cs;
    goǃ(csʗ1.doRequest, Ꮡreq, streamf);

    var csʗ2 = cs;
    var ctxʗ1 = ctx;
    [GoFunc("(*ClientConn).internalRoundTrip.func1")] error waitDone() {
        var selᴛ36 = csʗ2.donec;
        var selᴛ37 = ctxʗ1.Done();
        var selᴛ38 = csʗ2.reqCancel;
        switch (select(ᐸꟷ(selᴛ36, ꓸꓸꓸ), ᐸꟷ(selᴛ37, ꓸꓸꓸ), ᐸꟷ(selᴛ38, ꓸꓸꓸ))) {
        case 0 when selᴛ36.ꟷᐳ(out _): {
            return default;
        }
        case 1 when selᴛ37.ꟷᐳ(out _): {
            return ctxʗ1.Err();
        }
        case 2 when selᴛ38.ꟷᐳ(out _): {
            return errRequestCanceled;
        }}
        return default;
    }

    var csʗ3 = cs;
    var waitDoneʗ1 = waitDone;
    [GoFunc("(*ClientConn).internalRoundTrip.func2")] (ж<Δhttp.Response>, error) handleResponseHeaders() {
        var res = csʗ3.res;
        if (res.StatusCode > 299) {
            csʗ3.abortRequestBodyWrite();
        }
        res.Request = Ꮡreq;
        res.TLS = Ꮡcc.Value.tlsState;
        if (AreEqual(res.Body, noBody) && actualContentLength(ref (Ꮡreq).DerefOrNull()) == 0) {
            var err = waitDoneʗ1(); if (err != nil) {
                return (default, err);
            }
        }
        return (res, default);
    }

    [GoFunc("(*ClientConn).internalRoundTrip.func3")] error cancelRequest(ж<clientStream> csΔ1, error err) {
        csΔ1.cc.Ꮡmu.Lock();
        var bodyClosed = csΔ1.reqBodyClosed;
        csΔ1.cc.Ꮡmu.Unlock();
        if (bodyClosed != nil) {
            ᐸꟷ(bodyClosed);
        }
        return err;
    }

    for (;;) {
        var selᴛ39 = cs.respHeaderRecv;
        var selᴛ40 = cs.abort;
        var selᴛ41 = ctx.Done();
        var selᴛ42 = cs.reqCancel;
        switch (select(ᐸꟷ(selᴛ39, ꓸꓸꓸ), ᐸꟷ(selᴛ40, ꓸꓸꓸ), ᐸꟷ(selᴛ41, ꓸꓸꓸ), ᐸꟷ(selᴛ42, ꓸꓸꓸ))) {
        case 0 when selᴛ39.ꟷᐳ(out _): {
            return handleResponseHeaders();
        }
        case 1 when selᴛ40.ꟷᐳ(out _): {
            var selᴛ43 = cs.respHeaderRecv;
            switch (builtin.trySelect(ᐸꟷ(selᴛ43, ꓸꓸꓸ))) {
            case 0 when selᴛ43.ꟷᐳ(out _): {
                return handleResponseHeaders();
            }
            default: {
                waitDone();
                return (default, cs.abortErr);
            }}
            break;
        }
        case 2 when selᴛ41.ꟷᐳ(out _): {
            var err = ctx.Err();
            cs.abortStream(err);
            return (default, cancelRequest(cs, err));
        }
        case 3 when selᴛ42.ꟷᐳ(out _): {
            cs.abortStream(errRequestCanceled);
            return (default, cancelRequest(cs, errRequestCanceled));
        }}
        return default;
    }
}

internal static void doRequest⁔(/*this*/ ж<clientStream> Ꮡcs, ж<Δhttp.Request> req, Action<ж<clientStream>> streamf) {
    var err = Ꮡcs.writeRequest(req, streamf);
    Ꮡcs.cleanupWriteRequest(err);
}

internal static error errExtendedConnectNotSupported = errors.New("net/http: extended connect not supported by peer");

internal static error /*err*/ writeRequest⁔(/*this*/ ж<clientStream> Ꮡcs, ж<Δhttp.Request> Ꮡreq, Action<ж<clientStream>> streamf) { error err = default; GoFrame ᒐ = default; try {
    ref var cs = ref Ꮡcs.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var cc = cs.cc;
    var ctx = cs.ctx;

    bool isExtendedConnect = default;
    if (req.Method == "CONNECT"u8 && req.Header.Get(":protocol") != ""u8) {
        isExtendedConnect = true;
    }

    if (cc.reqHeaderMu == nil) {
        throw panic("RoundTrip on uninitialized ClientConn");
    }
    if (isExtendedConnect) {
        var selᴛ44 = cs.reqCancel;
        var selᴛ45 = ctx.Done();
        var selᴛ46 = cc.seenSettingsChan;
        switch (select(ᐸꟷ(selᴛ44, ꓸꓸꓸ), ᐸꟷ(selᴛ45, ꓸꓸꓸ), ᐸꟷ(selᴛ46, ꓸꓸꓸ))) {
        case 0 when selᴛ44.ꟷᐳ(out _): {
            err = errRequestCanceled; goto ᒐdone;
        }
        case 1 when selᴛ45.ꟷᐳ(out _): {
            err = ctx.Err(); goto ᒐdone;
        }
        case 2 when selᴛ46.ꟷᐳ(out _): {
            if (!cc.extendedConnectAllowed) {
                err = errExtendedConnectNotSupported; goto ᒐdone;
            }
            break;
        }}
    }
    var selᴛ47 = cc.reqHeaderMu.ᐸꟷ(new EmptyStruct(), ꓸꓸꓸ);
    var selᴛ48 = cs.reqCancel;
    var selᴛ49 = ctx.Done();
    switch (select(selᴛ47, ᐸꟷ(selᴛ48, ꓸꓸꓸ), ᐸꟷ(selᴛ49, ꓸꓸꓸ))) {
    case 0: {
        break;
    }
    case 1 when selᴛ48.ꟷᐳ(out _): {
        err = errRequestCanceled; goto ᒐdone;
    }
    case 2 when selᴛ49.ꟷᐳ(out _): {
        err = ctx.Err(); goto ᒐdone;
    }}

    cc.Ꮡmu.Lock();
    if (cc.idleTimer != nil) {
        cc.idleTimer.Stop();
    }
    cc.decrStreamReservationsLocked();
    var errΔ1 = cc.awaitOpenSlotForStreamLocked(Ꮡcs); if (errΔ1 != nil) {
        cc.Ꮡmu.Unlock();
        ᐸꟷ(cc.reqHeaderMu);
        err = errΔ1; goto ᒐdone;
    }
    cc.addStreamLocked(Ꮡcs);
    if (isConnectionCloseRequest(ref (Ꮡreq).DerefOrNull())) {
        cc.doNotReuse = true;
    }
    cc.Ꮡmu.Unlock();

    if (streamf != nil) {
        streamf(Ꮡcs);
    }

    var continueTimeout = cc.t.expectContinueTimeout();
    if (continueTimeout != 0) {
        if (!httpguts.HeaderValuesContainsToken(req.Header["Expect"], "100-continue")) {
            continueTimeout = 0;
        } else {
            cs.on100 = new channel<EmptyStruct>(1);
        }
    }

    err = Ꮡcs.encodeAndWriteHeaders(Ꮡreq);
    ᐸꟷ(cc.reqHeaderMu);
    if (err != nil) {
        goto ᒐdone;
    }

    var hasBody = cs.reqBodyContentLength != 0;
    if (!hasBody) {
        cs.sentEndStream = true;
    } else {
        if (continueTimeout != 0) {
            traceWait100Continue(cs.trace);
            var timer = time.NewTimer(continueTimeout);
            var selᴛ50 = timer.C;
            var selᴛ51 = cs.on100;
            var selᴛ52 = cs.abort;
            var selᴛ53 = ctx.Done();
            var selᴛ54 = cs.reqCancel;
            switch (select(ᐸꟷ(selᴛ50, ꓸꓸꓸ), ᐸꟷ(selᴛ51, ꓸꓸꓸ), ᐸꟷ(selᴛ52, ꓸꓸꓸ), ᐸꟷ(selᴛ53, ꓸꓸꓸ), ᐸꟷ(selᴛ54, ꓸꓸꓸ))) {
            case 0 when selᴛ50.ꟷᐳ(out _): {
                err = default;
                break;
            }
            case 1 when selᴛ51.ꟷᐳ(out _): {
                err = default;
                break;
            }
            case 2 when selᴛ52.ꟷᐳ(out _): {
                err = cs.abortErr;
                break;
            }
            case 3 when selᴛ53.ꟷᐳ(out _): {
                err = ctx.Err();
                break;
            }
            case 4 when selᴛ54.ꟷᐳ(out _): {
                err = errRequestCanceled;
                break;
            }}
            timer.Stop();
            if (err != nil) {
                traceWroteRequest(cs.trace, err);
                goto ᒐdone;
            }
        }

        err = Ꮡcs.writeRequestBody(Ꮡreq); if (err != nil) {
            if (!AreEqual(err, errStopReqBodyWrite)) {
                traceWroteRequest(cs.trace, err);
                goto ᒐdone;
            }
        } else {
            cs.sentEndStream = true;
        }
    }

    traceWroteRequest(cs.trace, err);

    /*<-*/channel<time.Time> respHeaderTimer = /*<-*/channel<time.Time>.RecvOnly;
    channel<EmptyStruct> respHeaderRecv = default;
    {
        var d = cc.responseHeaderTimeout(); if (d != 0) {
            var timer = time.NewTimer(d);
            var timerʗ1 = timer;
            defer(() => timerʗ1.Stop(), ref ᒐ);
            respHeaderTimer = timer.C;
            respHeaderRecv = cs.respHeaderRecv;
        }
    }
    for (;;) {
        var selᴛ55 = cs.peerClosed;
        var respHeaderTimerᴛ1 = respHeaderTimer;
        var respHeaderRecvᴛ1 = respHeaderRecv;
        var selᴛ58 = cs.abort;
        var selᴛ59 = ctx.Done();
        var selᴛ60 = cs.reqCancel;
        switch (select(ᐸꟷ(selᴛ55, ꓸꓸꓸ), ᐸꟷ(respHeaderTimerᴛ1, ꓸꓸꓸ), ᐸꟷ(respHeaderRecvᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ58, ꓸꓸꓸ), ᐸꟷ(selᴛ59, ꓸꓸꓸ), ᐸꟷ(selᴛ60, ꓸꓸꓸ))) {
        case 0 when selᴛ55.ꟷᐳ(out _): {
            err = default; goto ᒐdone;
        }
        case 1 when respHeaderTimerᴛ1.ꟷᐳ(out _): {
            err = errTimeout; goto ᒐdone;
        }
        case 2 when respHeaderRecvᴛ1.ꟷᐳ(out _): {
            respHeaderRecv = default;
            respHeaderTimer = default;
            break;
        }
        case 3 when selᴛ58.ꟷᐳ(out _): {
            err = cs.abortErr; goto ᒐdone;
        }
        case 4 when selᴛ59.ꟷᐳ(out _): {
            err = ctx.Err(); goto ᒐdone;
        }
        case 5 when selᴛ60.ꟷᐳ(out _): {
            err = errRequestCanceled; goto ᒐdone;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static error encodeAndWriteHeaders⁔(/*this*/ ж<clientStream> Ꮡcs, ж<Δhttp.Request> req) { GoFrame ᒐ = default; try {
    ref var cs = ref Ꮡcs.DerefOrNull();

    var cc = cs.cc;
    var ctx = cs.ctx;

    cc.Ꮡwmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.Ꮡwmu.Unlock, ref ᒐ);

    var selᴛ61 = cs.abort;
    var selᴛ62 = ctx.Done();
    var selᴛ63 = cs.reqCancel;
    switch (builtin.trySelect(ᐸꟷ(selᴛ61, ꓸꓸꓸ), ᐸꟷ(selᴛ62, ꓸꓸꓸ), ᐸꟷ(selᴛ63, ꓸꓸꓸ))) {
    case 0 when selᴛ61.ꟷᐳ(out _): {
        return cs.abortErr;
    }
    case 1 when selᴛ62.ꟷᐳ(out _): {
        return ctx.Err();
    }
    case 2 when selᴛ63.ꟷᐳ(out _): {
        return errRequestCanceled;
    }
    default: {
        break;
    }}

    cc.Ꮡhbuf.Reset();
    var ccʗ2 = cc;
    var (res, err) = encodeRequestHeaders(req, cs.requestedGzip, cc.peerMaxHeaderListSize, [GoFunc("(*clientStream).encodeAndWriteHeaders.func1")] (@string name, @string value) => {
        ccʗ2.writeHeader(name, value);
    });
    if (err != nil) {
        return fmt.Errorf("http2: %w"u8, err);
    }
    var hdrs = cc.Ꮡhbuf.Bytes();

    var endStream = !res.HasBody && !res.HasTrailers;
    cs.sentHeaders = true;
    err = cc.writeHeaders(cs.ID, endStream, (nint)cc.maxFrameSize, hdrs);
    traceWroteHeaders(cs.trace);
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (httpcommon.EncodeHeadersResult, error) encodeRequestHeaders(ж<Δhttp.Request> Ꮡreq, bool addGzipHeader, uint64 peerMaxHeaderListSize, Action<@string, @string> headerf) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var evalᴛ1 = req.Context();
    var evalᴛ2 = actualContentLength(ref (Ꮡreq).DerefOrNull());
    return httpcommon.EncodeHeaders(evalᴛ1, new httpcommon.EncodeHeadersParam(
        Request: new httpcommon.Request(
            Header: req.Header,
            Trailer: req.Trailer,
            URL: req.URL,
            Host: req.Host,
            Method: req.Method,
            ActualContentLength: evalᴛ2
        ),
        AddGzipHeader: addGzipHeader,
        PeerMaxHeaderListSize: peerMaxHeaderListSize,
        DefaultUserAgent: defaultUserAgent
    ), headerf);
}

internal static void cleanupWriteRequest⁔(/*this*/ ж<clientStream> Ꮡcs, error err) {
    ref var cs = ref Ꮡcs.DerefOrNull();

    var cc = cs.cc;

    if (cs.ID == 0) {
        cc.decrStreamReservations();
    }

    cc.Ꮡmu.Lock();
    var mustCloseBody = false;
    if (cs.reqBody != nil && cs.reqBodyClosed == nil) {
        mustCloseBody = true;
        cs.reqBodyClosed = new channel<EmptyStruct>(0);
    }
    var bodyClosed = cs.reqBodyClosed;
    var closeOnIdle = cc.singleUse || cc.doNotReuse || cc.t.disableKeepAlives() || cc.goAway != nil;
    var readSinceStream = cc.readBeforeStreamID > cs.ID;
    cc.Ꮡmu.Unlock();
    if (mustCloseBody) {
        cs.reqBody.Close();
        close(bodyClosed);
    }
    if (bodyClosed != nil) {
        ᐸꟷ(bodyClosed);
    }

    if (err != nil && cs.sentEndStream) {
        var selᴛ64 = cs.peerClosed;
        switch (builtin.trySelect(ᐸꟷ(selᴛ64, ꓸꓸꓸ))) {
        case 0 when selᴛ64.ꟷᐳ(out _): {
            err = default;
            break;
        }
        default: {
            break;
        }}
    }
    if (err != nil) {
        Ꮡcs.abortStream(err);
        if (cs.sentHeaders) {
            var (se, ok) = err._<StreamError>(ᐧ); if (ok) {
                if (!AreEqual(se.Cause, errFromPeer)) {
                    cc.writeStreamReset(cs.ID, se.Code, false, err);
                }
            } else {
                var ping = false;
                if (!closeOnIdle && !readSinceStream) {
                    cc.Ꮡmu.Lock();
                    if (!cc.rstStreamPingsBlocked) {
                        if (cc.pendingResets == 0) {
                            ping = true;
                        }
                        cc.pendingResets++;
                    }
                    cc.Ꮡmu.Unlock();
                }
                cc.writeStreamReset(cs.ID, ErrCodeCancel, ping, err);
            }
        }
        Ꮡcs.ᏑbufPipe.CloseWithError(err);
    } else {
        if (cs.sentHeaders && !cs.sentEndStream) {
            cc.writeStreamReset(cs.ID, ErrCodeNo, false, default);
        }
        Ꮡcs.ᏑbufPipe.CloseWithError(errRequestCanceled);
    }
    if (cs.ID != 0) {
        cc.forgetStreamID(cs.ID);
    }

    cc.Ꮡwmu.Lock();
    var werr = cc.werr;
    cc.Ꮡwmu.Unlock();
    if (werr != nil) {
        cc.Close();
    }

    close(cs.donec);
    cc.maybeCallStateHook();
}

internal static error awaitOpenSlotForStreamLocked⁔(/*this*/ ref ClientConn cc, ж<clientStream> Ꮡcs) {
    ref var cs = ref Ꮡcs.DerefOrNull();

    for (;;) {
        if (cc.closed && cc.nextStreamID == 1 && cc.streamsReserved == 0) {
            return errClientConnNotEstablished;
        }
        cc.lastActive = time.Now();
        if (cc.closed || !cc.canTakeNewRequestLocked()) {
            return errClientConnUnusable;
        }
        cc.lastIdle = new time.Time();
        if (cc.currentRequestCountLocked() < (nint)cc.maxConcurrentStreams) {
            return default;
        }
        cc.pendingRequests++;
        cc.cond.Wait();
        cc.pendingRequests--;
        var selᴛ65 = cs.abort;
        switch (builtin.trySelect(ᐸꟷ(selᴛ65, ꓸꓸꓸ))) {
        case 0 when selᴛ65.ꟷᐳ(out _): {
            return cs.abortErr;
        }
        default: {
            break;
        }}
    }
}

internal static error writeHeaders⁔(/*this*/ ref ClientConn cc, uint32 streamID, bool endStream, nint maxFrameSize, slice<byte> hdrs) {
    var first = true;
    while (len(hdrs) > 0 && cc.werr == nil) {
        var chunk = hdrs;
        if (len(chunk) > maxFrameSize) {
            chunk = chunk.slice(0, maxFrameSize);
        }
        hdrs = hdrs.slice(len(chunk));
        var endHeaders = len(hdrs) == 0;
        if (first) {
            cc.fr.WriteHeaders(new HeadersFrameParam(
                StreamID: streamID,
                BlockFragment: chunk,
                EndStream: endStream,
                EndHeaders: endHeaders
            ));
            first = false;
        } else {
            cc.fr.WriteContinuation(streamID, endHeaders, chunk);
        }
    }
    cc.bw.Flush();
    return cc.werr;
}

internal static error errStopReqBodyWrite = errors.New("http2: aborting request body write");
internal static error errStopReqBodyWriteAndCancel = errors.New("http2: canceling request");
internal static error errReqBodyTooLong = errors.New("http2: request body larger than specified content length");

internal static nint frameScratchBufferLen⁔(/*this*/ ref clientStream cs, nint maxFrameSize) {
    const int64 max = /* 512 << 10 */ 524288;
    var n = (int64)maxFrameSize;
    if (n > max) {
        n = max;
    }
    var cl = cs.reqBodyContentLength; if (cl != -1 && cl + 1 < n) {
        n = cl + 1;
    }
    if (n < 1) {
        return 1;
    }
    return (nint)n;
}

internal static readonly ж<array<sync.Pool>> ᏑbufPools = new StaticBox<array<sync.Pool>>(new array<sync.Pool>(7));
internal static ref array<sync.Pool> bufPools => ref ((StaticBox<array<sync.Pool>>)ᏑbufPools).ValueSlot;
internal static nint bufPoolIndex(nint size) {
    if (size <= 16384) {
        return 0;
    }
    size -= 1;
    nint bitsΔ1 = bits.Len((nuint)size);
    nint index = bitsΔ1 - 14;
    if (index >= len(bufPools)) {
        return len(bufPools) - 1;
    }
    return index;
}

internal static error /*err*/ writeRequestBody⁔(/*this*/ ж<clientStream> Ꮡcs, ж<Δhttp.Request> Ꮡreq) { error err = default; GoFrame ᒐ = default; try {
    ref var cs = ref Ꮡcs.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var cc = cs.cc;
    var body = cs.reqBody;
    var sentEnd = false;

    var hasTrailers = req.Trailer != nil;
    var remainLen = cs.reqBodyContentLength;
    var hasContentLen = remainLen != -1;

    cc.Ꮡmu.Lock();
    nint maxFrameSize = (nint)cc.maxFrameSize;
    cc.Ꮡmu.Unlock();

    nint scratchLen = cs.frameScratchBufferLen(maxFrameSize);
    ref var buf = ref heap<slice<byte>>(out var Ꮡbuf);
    nint index = bufPoolIndex(scratchLen);
    {
        var (bp, ok) = ᏑbufPools.at<sync.Pool>(index).Get()._<ж<slice<byte>>>(ᐧ); if (ok && len(bp.ValueSlot) >= scratchLen) {
            defer(ᏑbufPools.at<sync.Pool>(index).Put, bp.OrTypedNil(), ref ᒐ);
            buf = bp.ValueSlot;
        } else {
            buf = new slice<byte>(scratchLen);
            defer(ᏑbufPools.at<sync.Pool>(index).Put, Ꮡbuf, ref ᒐ);
        }
    }

    bool sawEOF = default;
    while (!sawEOF) {
        var (n, errΔ1) = body.Read(buf);
        if (hasContentLen) {
            remainLen -= (int64)n;
            if (remainLen == 0 && errΔ1 == nil) {
                array<byte> scratch = new(1);
                nint n1 = default;
                (n1, errΔ1) = body.Read(scratch[..]);
                remainLen -= (int64)n1;
            }
            if (remainLen < 0) {
                errΔ1 = errReqBodyTooLong;
                err = errΔ1; goto ᒐdone;
            }
        }
        if (errΔ1 != nil) {
            cc.Ꮡmu.Lock();
            var bodyClosed = cs.reqBodyClosed != nil;
            cc.Ꮡmu.Unlock();
            switch (ᐧ) {
            case {} when bodyClosed: {
                err = errStopReqBodyWrite; goto ᒐdone;
            }
            case {} when AreEqual(errΔ1, io.EOF): {
                sawEOF = true;
                errΔ1 = default;
                break;
            }
            default: {
                err = errΔ1; goto ᒐdone;
            }}

        }

        var remain = buf.slice(0, n);
        while (len(remain) > 0 && errΔ1 == nil) {
            int32 allowed = default;
            (allowed, errΔ1) = Ꮡcs.awaitFlowControl(len(remain));
            if (errΔ1 != nil) {
                err = errΔ1; goto ᒐdone;
            }
            cc.Ꮡwmu.Lock();
            var data = remain.slice(0, allowed);
            remain = remain.slice(allowed);
            sentEnd = sawEOF && len(remain) == 0 && !hasTrailers;
            errΔ1 = cc.fr.WriteData(cs.ID, sentEnd, data);
            if (errΔ1 == nil) {
                errΔ1 = cc.bw.Flush();
            }
            cc.Ꮡwmu.Unlock();
        }
        if (errΔ1 != nil) {
            err = errΔ1; goto ᒐdone;
        }
    }

    if (sentEnd) {
        err = default; goto ᒐdone;
    }

    cc.Ꮡmu.Lock();
    var trailer = req.Trailer;
    err = cs.abortErr;
    cc.Ꮡmu.Unlock();
    if (err != nil) {
        goto ᒐdone;
    }

    cc.Ꮡwmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.Ꮡwmu.Unlock, ref ᒐ);
    slice<byte> trls = default;
    if (len(trailer) > 0) {
        (trls, err) = cc.encodeTrailers(trailer);
        if (err != nil) {
            goto ᒐdone;
        }
    }

    if (len(trls) > 0) {
        err = cc.writeHeaders(cs.ID, true, maxFrameSize, trls);
    } else {
        err = cc.fr.WriteData(cs.ID, true, default);
    }
    var ferr = cc.bw.Flush(); if (ferr != nil && err == nil) {
        err = ferr;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return err; }

internal static (int32 taken, error err) awaitFlowControl⁔(/*this*/ ж<clientStream> Ꮡcs, nint maxBytes) { int32 taken = default; error err = default; GoFrame ᒐ = default; try {
    ref var cs = ref Ꮡcs.DerefOrNull();

    var cc = cs.cc;
    var ctx = cs.ctx;
    cc.Ꮡmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.Ꮡmu.Unlock, ref ᒐ);
    for (;;) {
        if (cc.closed) {
            (taken, err) = (0, errClientConnClosed); goto ᒐdone;
        }
        if (cs.reqBodyClosed != nil) {
            (taken, err) = (0, errStopReqBodyWrite); goto ᒐdone;
        }
        var selᴛ66 = cs.abort;
        var selᴛ67 = ctx.Done();
        var selᴛ68 = cs.reqCancel;
        switch (builtin.trySelect(ᐸꟷ(selᴛ66, ꓸꓸꓸ), ᐸꟷ(selᴛ67, ꓸꓸꓸ), ᐸꟷ(selᴛ68, ꓸꓸꓸ))) {
        case 0 when selᴛ66.ꟷᐳ(out _): {
            (taken, err) = (0, cs.abortErr); goto ᒐdone;
        }
        case 1 when selᴛ67.ꟷᐳ(out _): {
            (taken, err) = (0, ctx.Err()); goto ᒐdone;
        }
        case 2 when selᴛ68.ꟷᐳ(out _): {
            (taken, err) = (0, errRequestCanceled); goto ᒐdone;
        }
        default: {
            break;
        }}
        var a = cs.flow.available(); if (a > 0) {
            var take = a;
            if ((nint)take > maxBytes) {
                take = (int32)maxBytes;
            }
            if (take > (int32)cc.maxFrameSize) {
                take = (int32)cc.maxFrameSize;
            }
            cs.flow.take(take);
            (taken, err) = (take, default); goto ᒐdone;
        }
        cc.cond.Wait();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (taken, err); }

internal static (slice<byte>, error) encodeTrailers⁔(/*this*/ ref ClientConn cc, Δhttp.Header trailer) {
    cc.hbuf.Reset();

    var hlSize = (uint64)0;
    foreach (var (k, vv) in trailer) {
        foreach (var (_, v) in range(vv)) {
            var hf = new hpack.HeaderField(Name: k, Value: v);
            hlSize += (uint64)hf.Size();
        }
    }
    if (hlSize > cc.peerMaxHeaderListSize) {
        return (default, errRequestHeaderListSize);
    }

    foreach (var (k, vv) in trailer) {
        var (lowKey, ascii) = httpcommon.LowerHeader(k);
        if (!ascii) {
            continue;
        }
        foreach (var (_, v) in range(vv)) {
            cc.writeHeader(lowKey, v);
        }
    }
    return (cc.hbuf.Bytes(), default);
}

internal static void writeHeader⁔(/*this*/ ref ClientConn cc, @string name, @string value) {
    if (VerboseLogs) {
        log.Printf("http2: Transport encoding header %q = %q", name, value);
    }
    cc.henc.WriteField(new hpack.HeaderField(Name: name, Value: value));
}

partial struct resAndError {
    internal incomparable _;
    internal ж<Δhttp.Response> res;
    internal error err;
}

internal static void addStreamLocked⁔(/*this*/ ж<ClientConn> Ꮡcc, ж<clientStream> Ꮡcs) {
    ref var cc = ref Ꮡcc.DerefOrNull();
    ref var cs = ref Ꮡcs.DerefOrNull();

    cs.flow.add((int32)cc.initialWindowSize);
    cs.flow.setConnFlow(Ꮡcc.Ꮡflow);
    cs.inflow.init(cc.initialStreamRecvWindowSize);
    cs.ID = cc.nextStreamID;
    cc.nextStreamID += 2;
    cc.streams[cs.ID] = Ꮡcs;
    if (cs.ID == 0) {
        throw panic("assigned stream ID 0");
    }
}

internal static void forgetStreamID⁔(/*this*/ ж<ClientConn> Ꮡcc, uint32 id) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.mu.Lock();
    nint slen = len(cc.streams);
    delete(cc.streams, id);
    if (len(cc.streams) != slen - 1) {
        throw panic("forgetting unknown stream id");
    }
    cc.lastActive = time.Now();
    if (len(cc.streams) == 0 && cc.idleTimer != nil) {
        cc.idleTimer.Reset(cc.idleTimeout);
        cc.lastIdle = time.Now();
    }
    cc.cond.Broadcast();

    var closeOnIdle = cc.singleUse || cc.doNotReuse || cc.t.disableKeepAlives() || cc.goAway != nil;
    if (closeOnIdle && cc.streamsReserved == 0 && len(cc.streams) == 0) {
        if (VerboseLogs) {
            cc.vlogf("http2: Transport closing idle conn %p (forSingleUse=%v, maxStream=%v)", Ꮡcc.OrTypedNil(), cc.singleUse, cc.nextStreamID - 2);
        }
        cc.closed = true;
        /* defer cc.closeConn() */ ᒐd1 = true;
    }

    cc.mu.Unlock();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡcc.closeConn(); ᒐ.Run(); } }

partial struct clientConnReadLoop {
    internal incomparable _;
    internal ж<ClientConn> cc;
}

internal static void readLoop⁔(/*this*/ ж<ClientConn> Ꮡcc) { GoFrame ᒐ = default; try {
    ref var cc = ref Ꮡcc.DerefOrNull();

    var rl = Ꮡ(new clientConnReadLoop(cc: Ꮡcc));
    var rlʗ1 = rl;
    defer(rlʗ1.cleanup, ref ᒐ);
    cc.readerErr = rl.run();
    var (ce, ok) = cc.readerErr._<ConnectionError>(ᐧ); if (ok) {
        cc.wmu.Lock();
        cc.fr.WriteGoAway(0, (ErrCode)(uint32)ce, default);
        cc.wmu.Unlock();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool isEOFOrNetReadError(error err) {
    if (AreEqual(err, io.EOF)) {
        return true;
    }
    var (ne, ok) = err._<ж<net.OpError>>(ᐧ);
    return ok && ne.Op == "read"u8;
}

internal static void cleanup⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();

    var cc = rl.cc;
    var ccʗ1 = cc;
    defer(ccʗ1.closeConn, ref ᒐ);
    defer(ᴛ1 => close(ᴛ1), cc.readerDone, ref ᒐ);

    if (cc.idleTimer != nil) {
        cc.idleTimer.Stop();
    }

    var err = cc.readerErr;
    cc.Ꮡmu.Lock();
    if (cc.goAway != nil && isEOFOrNetReadError(err)) {
        err = new GoAwayError(
            LastStreamID: cc.goAway.LastStreamID,
            ErrCode: cc.goAway.ErrCode,
            DebugData: cc.goAwayDebug
        );
    } else if (AreEqual(err, io.EOF)) {
        err = io.ErrUnexpectedEOF;
    }
    cc.closed = true;

    var unusedWaitTime = (time.Duration)(5000000000L);
    if (cc.idleTimeout > 0 && unusedWaitTime > cc.idleTimeout) {
        unusedWaitTime = cc.idleTimeout;
    }
    var idleTime = time.Now().Sub(cc.lastActive);
    if (atomic.LoadUint32(cc.ᏑatomicReused) == 0 && idleTime < unusedWaitTime && !cc.closedOnIdle) {
        var ccʗ2 = cc;
        cc.idleTimer = time.AfterFunc(unusedWaitTime - idleTime, [GoFunc("(*clientConnReadLoop).cleanup.func1")] () => {
            ccʗ2.t.connPool().MarkDead(ccʗ2);
        });
    } else {
        cc.Ꮡmu.Unlock();
        cc.t.connPool().MarkDead(cc);
        cc.Ꮡmu.Lock();
    }

    foreach (var (_, cs) in cc.streams) {
        var selᴛ69 = cs.peerClosed;
        switch (builtin.trySelect(ᐸꟷ(selᴛ69, ꓸꓸꓸ))) {
        case 0 when selᴛ69.ꟷᐳ(out _): {
            break;
        }
        default: {
            cs.abortStreamLocked(err);
            break;
        }}
    }
    cc.cond.Broadcast();
    cc.Ꮡmu.Unlock();

    if (!cc.seenSettings) {
        cc.extendedConnectAllowed = true;
        close(cc.seenSettingsChan);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void countReadFrameError⁔(/*this*/ ref ClientConn cc, error err) {
    var f = cc.t.CountError;
    if (f == nil || err == nil) {
        return;
    }
    var (ce, ok) = err._<ConnectionError>(ᐧ); if (ok) {
        var errCode = (ErrCode)(uint32)ce;
        f(fmt.Sprintf("read_frame_conn_error_%s"u8, errCode.stringToken()));
        return;
    }
    if (errors.Is(err, io.EOF)) {
        f("read_frame_eof");
        return;
    }
    if (errors.Is(err, io.ErrUnexpectedEOF)) {
        f("read_frame_unexpected_eof");
        return;
    }
    if (errors.Is(err, ErrFrameTooLarge)) {
        f("read_frame_too_large");
        return;
    }
    f("read_frame_other");
}

internal static error run⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl) {
    ref var rl = ref Ꮡrl.DerefOrNull();

    var cc = rl.cc;
    var gotSettings = false;
    var readIdleTimeout = cc.readIdleTimeout;
    ж<time.Timer> t = default;
    if (readIdleTimeout != 0) {
        t = time.AfterFunc(readIdleTimeout, cc.healthCheck);
    }
    for (;;) {
        var (f, err) = cc.fr.ReadFrame();
        if (t != nil) {
            t.Reset(readIdleTimeout);
        }
        if (err != nil) {
            cc.vlogf("http2: Transport readFrame error on conn %p: (%T) %v", cc.OrTypedNil(), err, err);
        }
        if (err._<StreamError>(out var se)) {
            var cs = Ꮡrl.streamByID(se.StreamID, notHeaderOrDataFrame); if (cs != nil) {
                if (se.Cause == nil) {
                    se.Cause = cc.fr.errDetail;
                }
                rl.endStreamError(cs, se);
            }
            continue;
        } else if (err != nil) {
            cc.countReadFrameError(err);
            return err;
        }
        if (VerboseLogs) {
            cc.vlogf("http2: Transport received %s", summarizeFrame(f));
        }
        if (!gotSettings) {
            var (_, ok) = f._<ж<SettingsFrame>>(ᐧ); if (!ok) {
                cc.logf("protocol error: received %T before a SETTINGS frame", f);
                return ((ConnectionError)(uint32)ErrCodeProtocol);
            }
            gotSettings = true;
        }

        switch (f.type()) {
        case ж<MetaHeadersFrame> fΔ1: {
            err = Ꮡrl.processHeaders(fΔ1);
            break;
        }
        case ж<DataFrame> fΔ1: {
            err = Ꮡrl.processData(fΔ1);
            break;
        }
        case ж<GoAwayFrame> fΔ1: {
            err = rl.processGoAway(fΔ1);
            break;
        }
        case ж<RSTStreamFrame> fΔ1: {
            err = Ꮡrl.processResetStream(fΔ1);
            break;
        }
        case ж<SettingsFrame> fΔ1: {
            err = Ꮡrl.processSettings(fΔ1);
            break;
        }
        case ж<PushPromiseFrame> fΔ1: {
            err = rl.processPushPromise(fΔ1);
            break;
        }
        case ж<WindowUpdateFrame> fΔ1: {
            err = Ꮡrl.processWindowUpdate(fΔ1);
            break;
        }
        case ж<PingFrame> fΔ1: {
            err = Ꮡrl.processPing(fΔ1);
            break;
        }
        default: {
            var fΔ1 = f;
            cc.logf("Transport: unhandled response frame type %T", fΔ1);
            break;
        }}
        if (err != nil) {
            if (VerboseLogs) {
                cc.vlogf("http2: Transport conn %p received error from processing frame %v: %v", cc.OrTypedNil(), summarizeFrame(f), err);
            }
            return err;
        }
    }
}

internal static error processHeaders⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<MetaHeadersFrame> Ꮡf) {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var cs = Ꮡrl.streamByID(f.StreamID, headerOrDataFrame);
    if (cs == nil) {
        return default;
    }
    if (cs.readClosed) {
        var evalᴛ1 = errors.New("protocol error: headers after END_STREAM");
        rl.endStreamError(cs, new StreamError(
            StreamID: f.StreamID,
            Code: ErrCodeProtocol,
            Cause: evalᴛ1
        ));
        return default;
    }
    if (!cs.firstByte) {
        if (cs.trace != nil) {
            traceFirstResponseByte(cs.trace);
        }
        cs.firstByte = true;
    }
    if (!cs.pastHeaders) {
        cs.pastHeaders = true;
    } else {
        return Ꮡrl.processTrailers(cs, Ꮡf);
    }

    var (res, err) = rl.handleResponse(cs, Ꮡf);
    if (err != nil) {
        var (_, ok) = err._<ConnectionError>(ᐧ); if (ok) {
            return err;
        }
        rl.endStreamError(cs, new StreamError(
            StreamID: f.StreamID,
            Code: ErrCodeProtocol,
            Cause: err
        ));
        return default;
    }
    if (res == nil) {
        return default;
    }
    cs.resTrailer = res.ᏑTrailer;
    cs.res = res;
    close(cs.respHeaderRecv);
    if (f.StreamEnded()) {
        Ꮡrl.endStream(cs);
    }
    return default;
}

internal static (ж<Δhttp.Response>, error) handleResponse⁔(/*this*/ ref clientConnReadLoop rl, ж<clientStream> Ꮡcs, ж<MetaHeadersFrame> Ꮡf) {
    ref var cs = ref Ꮡcs.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.Truncated) {
        return (default, errResponseHeaderListSize);
    }

    @string status = f.PseudoValue("status");
    if (status == ""u8) {
        return (default, errors.New("malformed response from server: missing status pseudo header"));
    }
    ref var statusCode = ref heap<nint>(out var ᏑstatusCode);
    (statusCode, var err) = strconv.Atoi(status);
    if (err != nil) {
        return (default, errors.New("malformed response from server: malformed non-numeric status pseudo header"));
    }

    var regularFields = f.RegularFields();
    var strs = new slice<@string>(len(regularFields));
    var header = new Δhttp.Header(len(regularFields));
    var res = Ꮡ(new Δhttp.Response(
        Proto: "HTTP/2.0",
        ProtoMajor: 2,
        Header: header,
        StatusCode: statusCode,
        Status: status + " "u8 + Δhttp.StatusText(statusCode)
    ));
    foreach (var (_, hf) in range(regularFields)) {
        @string key = httpcommon.CanonicalHeader(hf.Name);
        if (key == "Trailer"u8) {
            ref var t = ref heap<Δhttp.Header>(res.Trailer, out var Ꮡt);
            if (t == nil) {
                t = new Δhttp.Header(0);
                res.Trailer = t;
            }
            foreachHeaderElement(hf.Value, [GoFunc("(*clientConnReadLoop).handleResponse.func1")] (@string v) => {
                var evalᴛ1 = httpcommon.CanonicalHeader(v);
                Ꮡt.ValueSlot[evalᴛ1] = default;
            });
        } else {
            var vv = header[key];
            if (vv == nil && len(strs) > 0) {
                (vv, strs) = (strs.slice(0, 1, 1), strs[1..]);
                vv[0] = hf.Value;
                header[key] = vv;
            } else {
                header[key] = append(vv, hf.Value);
            }
        }
    }

    if (statusCode >= 100 && statusCode <= 199) {
        if (f.StreamEnded()) {
            return (default, errors.New("1xx informational response with END_STREAM flag"));
        }
        var fn = cs.get1xxTraceFunc(); if (fn != nil) {
            var errΔ1 = fn(statusCode, (textproto.MIMEHeader)(map<@string, slice<@string>>)header); if (errΔ1 != nil) {
                return (default, errΔ1);
            }
        } else {
            var limit = (int64)cs.cc.t.maxHeaderListSize();
            var t1 = cs.cc.t.t1; if (t1 != nil && t1.MaxResponseHeaderBytes > limit) {
                limit = t1.MaxResponseHeaderBytes;
            }
            foreach (var (_, h) in range(f.Fields)) {
                var evalᴛ2 = h.Size();
                cs.totalHeaderSize += (int64)evalᴛ2;
            }
            if (cs.totalHeaderSize > limit) {
                if (VerboseLogs) {
                    log.Printf("http2: 1xx informational responses too large");
                }
                return (default, errors.New("header list too large"));
            }
        }
        if (statusCode == 100) {
            traceGot100Continue(cs.trace);
            var selᴛ70 = cs.on100.ᐸꟷ(new EmptyStruct(), ꓸꓸꓸ);
            switch (builtin.trySelect(selᴛ70)) {
            case 0: {
                break;
            }
            default: {
                break;
            }}
        }
        cs.pastHeaders = false;
        return (default, default);
    }

    res.ContentLength = -1;
    var clens = res.Header["Content-Length"]; if (len(clens) == 1) {
        var (cl, errΔ2) = strconv.ParseUint(clens[0], 10, 63); if (errΔ2 == nil) {
            res.ContentLength = (int64)cl;
        } else {
        }
    } else if (len(clens) > 1) {
    } else if (f.StreamEnded() && !cs.isHead) {
        res.ContentLength = 0;
    }

    if (cs.isHead) {
        res.Body = noBody;
        return (res, default);
    }

    if (f.StreamEnded()) {
        if (res.ContentLength > 0) {
            res.Body = new missingBody();
        } else {
            res.Body = noBody;
        }
        return (res, default);
    }

    Ꮡcs.ᏑbufPipe.setBuffer(new dataBufferжpipeBuffer(Ꮡ(new dataBuffer(expected: res.ContentLength))));
    cs.bytesRemain = res.ContentLength;
    res.Body = new transportResponseBody(Ꮡcs);

    if (cs.requestedGzip && asciiEqualFold(res.Header.Get("Content-Encoding"), "gzip")) {
        res.Header.Del("Content-Encoding");
        res.Header.Del("Content-Length");
        res.ContentLength = -1;
        res.Body = new gzipReaderжReadCloser(Ꮡ(new gzipReader(body: res.Body)));
        res.Uncompressed = true;
    }
    return (res, default);
}

internal static error processTrailers⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<clientStream> Ꮡcs, ж<MetaHeadersFrame> Ꮡf) {
    ref var cs = ref Ꮡcs.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    if (cs.pastTrailers) {
        return ((ConnectionError)(uint32)ErrCodeProtocol);
    }
    cs.pastTrailers = true;
    if (!f.StreamEnded()) {
        return ((ConnectionError)(uint32)ErrCodeProtocol);
    }
    if (len(f.PseudoFields()) > 0) {
        return ((ConnectionError)(uint32)ErrCodeProtocol);
    }

    var trailer = new Δhttp.Header(0);
    foreach (var (_, hf) in range(f.RegularFields())) {
        @string key = httpcommon.CanonicalHeader(hf.Name);
        trailer[key] = append(trailer[key], hf.Value);
    }
    cs.trailer = trailer;

    Ꮡrl.endStream(Ꮡcs);
    return default;
}

partial struct transportResponseBody {
    internal ж<clientStream> cs;
}

internal static (nint n, error err) Read⁔(/*this*/ transportResponseBody b, slice<byte> p) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    var cs = b.cs;
    var cc = cs.cc;

    if (cs.readErr != nil) {
        (n, err) = (0, cs.readErr); goto ᒐdone;
    }
    (n, err) = b.cs.ᏑbufPipe.Read(p);
    if (cs.bytesRemain != -1) {
        if ((int64)n > cs.bytesRemain) {
            n = (nint)cs.bytesRemain;
            if (err == nil) {
                err = errors.New("net/http: server replied with more than declared Content-Length; truncated");
                cs.abortStream(err);
            }
            cs.readErr = err;
            (n, err) = ((nint)cs.bytesRemain, err); goto ᒐdone;
        }
        cs.bytesRemain -= (int64)n;
        if (AreEqual(err, io.EOF) && cs.bytesRemain > 0) {
            err = io.ErrUnexpectedEOF;
            cs.readErr = err;
            goto ᒐdone;
        }
    }
    if (n == 0) {
        goto ᒐdone;
    }

    cc.Ꮡmu.Lock();
    var connAdd = cc.Ꮡinflow.add(n);
    int32 streamAdd = default;
    if (err == nil) {
        streamAdd = cs.Ꮡinflow.add(n);
    }
    cc.Ꮡmu.Unlock();

    if (connAdd != 0 || streamAdd != 0) {
        cc.Ꮡwmu.Lock();
        var ccʗ1 = cc;
        defer(ccʗ1.Ꮡwmu.Unlock, ref ᒐ);
        if (connAdd != 0) {
            var evalᴛ1 = mustUint31(connAdd);
            cc.fr.WriteWindowUpdate(0, evalᴛ1);
        }
        if (streamAdd != 0) {
            var evalᴛ2 = mustUint31(streamAdd);
            cc.fr.WriteWindowUpdate(cs.ID, evalᴛ2);
        }
        cc.bw.Flush();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static error errClosedResponseBody = errors.New("http2: response body closed");

internal static error Close⁔(/*this*/ transportResponseBody b) {
    var cs = b.cs;
    var cc = cs.cc;

    cs.ᏑbufPipe.BreakWithError(errClosedResponseBody);
    cs.abortStream(errClosedResponseBody);

    nint unread = cs.ᏑbufPipe.Len();
    if (unread > 0) {
        cc.Ꮡmu.Lock();
        var connAdd = cc.Ꮡinflow.add(unread);
        cc.Ꮡmu.Unlock();

        cc.Ꮡwmu.Lock();
        if (connAdd > 0) {
            cc.fr.WriteWindowUpdate(0, (uint32)connAdd);
        }
        cc.bw.Flush();
        cc.Ꮡwmu.Unlock();
    }

    var selᴛ71 = cs.donec;
    var selᴛ72 = cs.ctx.Done();
    var selᴛ73 = cs.reqCancel;
    switch (select(ᐸꟷ(selᴛ71, ꓸꓸꓸ), ᐸꟷ(selᴛ72, ꓸꓸꓸ), ᐸꟷ(selᴛ73, ꓸꓸꓸ))) {
    case 0 when selᴛ71.ꟷᐳ(out _): {
        break;
    }
    case 1 when selᴛ72.ꟷᐳ(out _): {
        return default;
    }
    case 2 when selᴛ73.ꟷᐳ(out _): {
        return errRequestCanceled;
    }}
    return default;
}

internal static error processData⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<DataFrame> Ꮡf) {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var cc = rl.cc;
    var cs = Ꮡrl.streamByID(f.StreamID, headerOrDataFrame);
    var data = f.Data();
    if (cs == nil) {
        cc.Ꮡmu.Lock();
        var neverSent = cc.nextStreamID;
        cc.Ꮡmu.Unlock();
        if (f.StreamID >= neverSent) {
            cc.logf("http2: Transport received unsolicited DATA frame; closing connection");
            return ((ConnectionError)(uint32)ErrCodeProtocol);
        }

        if (f.Length > 0) {
            cc.Ꮡmu.Lock();
            var ok = cc.Ꮡinflow.take(f.Length);
            var connAdd = cc.Ꮡinflow.add((nint)f.Length);
            cc.Ꮡmu.Unlock();
            if (!ok) {
                return ((ConnectionError)(uint32)ErrCodeFlowControl);
            }
            if (connAdd > 0) {
                cc.Ꮡwmu.Lock();
                cc.fr.WriteWindowUpdate(0, (uint32)connAdd);
                cc.bw.Flush();
                cc.Ꮡwmu.Unlock();
            }
        }
        return default;
    }
    if (cs.readClosed) {
        cc.logf("protocol error: received DATA after END_STREAM");
        rl.endStreamError(cs, new StreamError(
            StreamID: f.StreamID,
            Code: ErrCodeProtocol
        ));
        return default;
    }
    if (!cs.pastHeaders) {
        cc.logf("protocol error: received DATA before a HEADERS frame");
        rl.endStreamError(cs, new StreamError(
            StreamID: f.StreamID,
            Code: ErrCodeProtocol
        ));
        return default;
    }
    if (f.Length > 0) {
        if (cs.isHead && len(data) > 0) {
            cc.logf("protocol error: received DATA on a HEAD request");
            rl.endStreamError(cs, new StreamError(
                StreamID: f.StreamID,
                Code: ErrCodeProtocol
            ));
            return default;
        }
        cc.Ꮡmu.Lock();
        if (!takeInflows(ref (cc.Ꮡinflow).DerefOrNull(), ref (cs.Ꮡinflow).DerefOrNull(), f.Length)) {
            cc.Ꮡmu.Unlock();
            return ((ConnectionError)(uint32)ErrCodeFlowControl);
        }
        nint refund = default;
        nint pad = (nint)f.Length - len(data); if (pad > 0) {
            refund += pad;
        }

        var didReset = false;
        error err = default;
        if (len(data) > 0) {
            (_, err) = cs.ᏑbufPipe.Write(data); if (err != nil) {
                didReset = true;
                refund += len(data);
            }
        }

        var sendConn = cc.Ꮡinflow.add(refund);
        int32 sendStream = default;
        if (!didReset) {
            sendStream = cs.Ꮡinflow.add(refund);
        }
        cc.Ꮡmu.Unlock();

        if (sendConn > 0 || sendStream > 0) {
            cc.Ꮡwmu.Lock();
            if (sendConn > 0) {
                cc.fr.WriteWindowUpdate(0, (uint32)sendConn);
            }
            if (sendStream > 0) {
                cc.fr.WriteWindowUpdate(cs.ID, (uint32)sendStream);
            }
            cc.bw.Flush();
            cc.Ꮡwmu.Unlock();
        }

        if (err != nil) {
            rl.endStreamError(cs, err);
            return default;
        }
    }

    if (f.StreamEnded()) {
        Ꮡrl.endStream(cs);
    }
    return default;
}

internal static void endStream⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<clientStream> Ꮡcs) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var cs = ref Ꮡcs.DerefOrNull();

    if (!cs.readClosed) {
        cs.readClosed = true;
        rl.cc.Ꮡmu.Lock();
        defer(Ꮡrl.Value.cc.Ꮡmu.Unlock, ref ᒐ);
        Ꮡcs.ᏑbufPipe.closeWithErrorAndCode(io.EOF, Ꮡcs.copyTrailers);
        close(cs.peerClosed);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void endStreamError⁔(/*this*/ ref clientConnReadLoop rl, ж<clientStream> Ꮡcs, error err) {
    ref var cs = ref Ꮡcs.DerefOrNull();

    cs.readAborted = true;
    Ꮡcs.abortStream(err);
}

internal static void endStreamErrorLocked⁔(/*this*/ ref clientConnReadLoop rl, ж<clientStream> Ꮡcs, error err) {
    ref var cs = ref Ꮡcs.DerefOrNull();

    cs.readAborted = true;
    Ꮡcs.abortStreamLocked(err);
}

internal const bool headerOrDataFrame = true;
internal const bool notHeaderOrDataFrame = false;

internal static ж<clientStream> streamByID⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, uint32 id, bool headerOrData) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();

    rl.cc.Ꮡmu.Lock();
    defer(Ꮡrl.Value.cc.Ꮡmu.Unlock, ref ᒐ);
    if (headerOrData) {
        rl.cc.rstStreamPingsBlocked = false;
    }
    rl.cc.readBeforeStreamID = rl.cc.nextStreamID;
    var cs = rl.cc.streams[id];
    if (cs != nil && !cs.readAborted) {
        return cs;
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void copyTrailers⁔(/*this*/ ref clientStream cs) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    foreach (var (k, vv) in cs.trailer) {
        var t = cs.resTrailer;
        if (t.ValueSlot == nil) {
            t.ValueSlot = new Δhttp.Header(0);
        }
        (t.ValueSlot)[k] = vv;
    }
}

internal static partial error processGoAway⁔(/*this*/ ref clientConnReadLoop rl, ж<GoAwayFrame> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    var cc = rl.cc;
    cc.t.connPool().MarkDead(cc);
    if (f.ErrCode != 0) {
        cc.vlogf("transport got GOAWAY with error code = %v", f.ErrCode);
        var fn = cc.t.CountError; if (fn != nil) {
            fn("recv_goaway_"u8 + f.ErrCode.stringToken());
        }
    }
    cc.setGoAway(Ꮡf);
    return default;
}

internal static error processSettings⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<SettingsFrame> Ꮡf) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var cc = rl.cc;
    cc.Ꮡwmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.Ꮡwmu.Unlock, ref ᒐ);

    var err = Ꮡrl.processSettingsNoWrite(Ꮡf); if (err != nil) {
        return err;
    }
    if (!f.IsAck()) {
        cc.fr.WriteSettingsAck();
        cc.bw.Flush();
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error processSettingsNoWrite⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<SettingsFrame> Ꮡf) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var cc = rl.cc;
    var ccʗ1 = cc;
    defer(ccʗ1.maybeCallStateHook, ref ᒐ);
    cc.Ꮡmu.Lock();
    var ccʗ2 = cc;
    defer(ccʗ2.Ꮡmu.Unlock, ref ᒐ);

    if (f.IsAck()) {
        if (cc.wantSettingsAck) {
            cc.wantSettingsAck = false;
            return default;
        }
        return ((ConnectionError)(uint32)ErrCodeProtocol);
    }

    bool seenMaxConcurrentStreams = default;
    var ccʗ3 = cc;
    var err = f.ForeachSetting([GoFunc("(*clientConnReadLoop).processSettingsNoWrite.func1")] error (Setting s) => {
        var errΔ1 = s.Valid(); if (errΔ1 != nil) {
            return errΔ1;
        }
        switch (s.ID) {
        case var ᴛ when ᴛ == SettingMaxFrameSize: {
            ccʗ3.maxFrameSize = s.Val;
            break;
        }
        case var ᴛ when ᴛ == SettingMaxConcurrentStreams: {
            ccʗ3.maxConcurrentStreams = s.Val;
            seenMaxConcurrentStreams = true;
            break;
        }
        case var ᴛ when ᴛ == SettingMaxHeaderListSize: {
            ccʗ3.peerMaxHeaderListSize = (uint64)s.Val;
            break;
        }
        case var ᴛ when ᴛ == SettingInitialWindowSize: {
            if (s.Val > math.MaxInt32) {
                return ((ConnectionError)(uint32)ErrCodeFlowControl);
            }

            var delta = (int32)s.Val - (int32)ccʗ3.initialWindowSize;
            foreach (var (_, cs) in ccʗ3.streams) {
                cs.Ꮡflow.add(delta);
            }
            ccʗ3.cond.Broadcast();

            ccʗ3.initialWindowSize = s.Val;
            break;
        }
        case var ᴛ when ᴛ == SettingHeaderTableSize: {
            ccʗ3.henc.SetMaxDynamicTableSize(s.Val);
            ccʗ3.peerMaxHeaderTableSize = s.Val;
            break;
        }
        case var ᴛ when ᴛ == SettingEnableConnectProtocol: {
            if (!ccʗ3.seenSettings) {
                ccʗ3.extendedConnectAllowed = s.Val == 1;
            }
            break;
        }
        default: {
            ccʗ3.vlogf("Unhandled Setting: %v", s);
            break;
        }}

        return default;
    });
    if (err != nil) {
        return err;
    }

    if (!cc.seenSettings) {
        if (!seenMaxConcurrentStreams) {
            cc.maxConcurrentStreams = defaultMaxConcurrentStreams;
        }
        close(cc.seenSettingsChan);
        cc.seenSettings = true;
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error processWindowUpdate⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<WindowUpdateFrame> Ꮡf) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var cc = rl.cc;
    var cs = Ꮡrl.streamByID(f.StreamID, notHeaderOrDataFrame);
    if (f.StreamID != 0 && cs == nil) {
        return default;
    }

    cc.Ꮡmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.Ꮡmu.Unlock, ref ᒐ);

    var fl = cc.Ꮡflow;
    if (cs != nil) {
        fl = cs.Ꮡflow;
    }
    if (!fl.add((int32)f.Increment)) {
        if (cs != nil) {
            rl.endStreamErrorLocked(cs, new StreamError(
                StreamID: f.StreamID,
                Code: ErrCodeFlowControl
            ));
            return default;
        }

        return ((ConnectionError)(uint32)ErrCodeFlowControl);
    }
    cc.cond.Broadcast();
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial error processResetStream⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<RSTStreamFrame> Ꮡf) {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var cs = Ꮡrl.streamByID(f.StreamID, notHeaderOrDataFrame);
    if (cs == nil) {
        return default;
    }
    var serr = streamError(cs.ID, f.ErrCode);
    serr.Cause = errFromPeer;
    if (f.ErrCode == ErrCodeProtocol) {
        rl.cc.SetDoNotReuse();
    }
    var fn = cs.cc.t.CountError; if (fn != nil) {
        fn("recv_rststream_"u8 + f.ErrCode.stringToken());
    }
    cs.abortStream(serr);

    cs.ᏑbufPipe.CloseWithError(serr);
    return default;
}

internal static partial error ping⁔(/*this*/ ж<ClientConn> Ꮡcc, context.Context ctx) {
    ref var cc = ref Ꮡcc.DerefOrNull();

    var c = new channel<EmptyStruct>(0);
    ref var p = ref heap(new array<byte>(8), out var Ꮡp);
    for (;;) {
        var (_, err) = rand.Read(p[..]); if (err != nil) {
            return err;
        }
        cc.mu.Lock();
        var (_, found) = cc.pings[p, ꟷ]; if (!found) {
            cc.pings[p] = c;
            cc.mu.Unlock();
            break;
        }
        cc.mu.Unlock();
    }
    ref var pingError = ref heap<error>(out var ᏑpingError);
    var errc = new channel<EmptyStruct>(0);
    var errcʗ1 = errc;
    var pʗ1 = p;
    goǃ([GoFunc("(*ClientConn).ping.func1")] () => { GoFrame ᒐ = default; try {
        Ꮡcc.Value.wmu.Lock();
        defer(Ꮡcc.Ꮡwmu.Unlock, ref ᒐ);
        ᏑpingError.ValueSlot = Ꮡcc.Value.fr.WritePing(false, pʗ1); if (ᏑpingError.ValueSlot != nil) {
            close(errcʗ1);
            return;
        }
        ᏑpingError.ValueSlot = Ꮡcc.Value.bw.Flush(); if (ᏑpingError.ValueSlot != nil) {
            close(errcʗ1);
            return;
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    var cᴛ1 = c;
    var errcᴛ1 = errc;
    var selᴛ76 = ctx.Done();
    var selᴛ77 = cc.readerDone;
    switch (select(ᐸꟷ(cᴛ1, ꓸꓸꓸ), ᐸꟷ(errcᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ76, ꓸꓸꓸ), ᐸꟷ(selᴛ77, ꓸꓸꓸ))) {
    case 0 when cᴛ1.ꟷᐳ(out _): {
        return default;
    }
    case 1 when errcᴛ1.ꟷᐳ(out _): {
        return pingError;
    }
    case 2 when selᴛ76.ꟷᐳ(out _): {
        return ctx.Err();
    }
    case 3 when selᴛ77.ꟷᐳ(out _): {
        return cc.readerErr;
    }}
    return default;
}

internal static error processPing⁔(/*this*/ ж<clientConnReadLoop> Ꮡrl, ж<PingFrame> Ꮡf) { GoFrame ᒐ = default; try {
    ref var rl = ref Ꮡrl.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    if (f.IsAck()) {
        var ccΔ1 = rl.cc;
        var ccʗ1 = ccΔ1;
        defer(ccʗ1.maybeCallStateHook, ref ᒐ);
        ccΔ1.Ꮡmu.Lock();
        var ccʗ2 = ccΔ1;
        defer(ccʗ2.Ꮡmu.Unlock, ref ᒐ);
        var (c, ok) = ccΔ1.pings[f.Data, ꟷ]; if (ok) {
            close(c);
            delete(ccΔ1.pings, f.Data);
        }
        if (ccΔ1.pendingResets > 0) {
            ccΔ1.pendingResets = 0;
            ccΔ1.rstStreamPingsBlocked = true;
            ccΔ1.cond.Broadcast();
        }
        return default;
    }
    var cc = rl.cc;
    cc.Ꮡwmu.Lock();
    var ccʗ3 = cc;
    defer(ccʗ3.Ꮡwmu.Unlock, ref ᒐ);
    var err = cc.fr.WritePing(true, f.Data); if (err != nil) {
        return err;
    }
    return cc.bw.Flush();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error processPushPromise⁔(/*this*/ ref clientConnReadLoop rl, ж<PushPromiseFrame> f) {
    return ((ConnectionError)(uint32)ErrCodeProtocol);
}

internal static void writeStreamReset⁔(/*this*/ ж<ClientConn> Ꮡcc, uint32 streamID, ErrCode code, bool ping, error err) {
    ref var cc = ref Ꮡcc.DerefOrNull();

    cc.wmu.Lock();
    cc.fr.WriteRSTStream(streamID, code);
    if (ping) {
        array<byte> payload = new(8);
        rand.Read(payload[..]);
        cc.fr.WritePing(false, payload);
    }
    cc.bw.Flush();
    cc.wmu.Unlock();
}

internal static error errResponseHeaderListSize = errors.New("http2: response header list larger than advertised limit");
internal static error errRequestHeaderListSize;
internal static void initᴛerrRequestHeaderListSize() { errRequestHeaderListSize = httpcommon.ErrRequestHeaderListSize; }

internal static partial void logf⁔(/*this*/ ref ClientConn cc, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    cc.t.logf(format, args.ꓸꓸꓸ);
}

internal static void vlogf⁔(/*this*/ ref ClientConn cc, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    cc.t.vlogf(format, args.ꓸꓸꓸ);
}

internal static io.ReadCloser noBody = new noBodyReader();

partial struct noBodyReader {
}

internal static error Close⁔(/*this*/ noBodyReader _) { return default; }
internal static (nint, error) Read⁔(/*this*/ noBodyReader _Δp0, slice<byte> _Δp1) { return (0, io.EOF); }

partial struct missingBody {
}

internal static error Close⁔(/*this*/ missingBody _) { return default; }
internal static (nint, error) Read⁔(/*this*/ missingBody _Δp0, slice<byte> _Δp1) { return (0, io.ErrUnexpectedEOF); }

internal static bool strSliceContains(slice<@string> ss, @string s) {
    foreach (var (_, v) in range(ss)) {
        if (v == s) {
            return true;
        }
    }
    return false;
}

partial struct erringRoundTripper {
    internal error err;
}

internal static error RoundTripErr⁔(/*this*/ erringRoundTripper rt) { return rt.err; }
internal static (ж<Δhttp.Response>, error) RoundTrip⁔(/*this*/ erringRoundTripper rt, ж<Δhttp.Request> _) { return (default, rt.err); }

internal static error errConcurrentReadOnResBody = errors.New("http2: concurrent read on response body");

partial struct gzipReader {
    internal incomparable _;
    internal io.ReadCloser body;
    internal sync.Mutex mu;
    internal ж<gzip.Reader> zr;
    internal error zerr;
}

partial struct eofReader {
}

internal static (nint, error) Read⁔(/*this*/ eofReader _Δp0, slice<byte> _Δp1) { return (0, io.EOF); }
internal static (byte, error) ReadByte⁔(/*this*/ eofReader _) { return (0, io.EOF); }

internal static readonly ж<sync.Pool> ᏑgzipPool = new StaticBox<sync.Pool>(new sync.Pool(New: [GoFunc("init.func14")] () => @new<gzip.Reader>()));
internal static ref sync.Pool gzipPool => ref ((StaticBox<sync.Pool>)ᏑgzipPool).ValueSlot;

internal static (ж<gzip.Reader>, error) gzipPoolGet(io.Reader r) {
    var zr = ᏑgzipPool.Get()._<ж<gzip.Reader>>();
    var err = zr.Reset(r); if (err != nil) {
        gzipPoolPut(zr);
        return (default, err);
    }
    return (zr, default);
}

internal static void gzipPoolPut(ж<gzip.Reader> Ꮡzr) {
    ref var zr = ref Ꮡzr.DerefOrNull();

    flate.Reader r = new eofReader();
    zr.Reset(r);
    ᏑgzipPool.Put(Ꮡzr.OrTypedNil());
}

internal static (ж<gzip.Reader>, error) acquire⁔(/*this*/ ж<gzipReader> Ꮡgz) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var gz = ref Ꮡgz.DerefOrNull();

    gz.mu.Lock();
    /* defer gz.mu.Unlock() */ ᒐd1 = true;
    if (gz.zerr != nil) {
        return (default, gz.zerr);
    }
    if (gz.zr == nil) {
        (gz.zr, gz.zerr) = gzipPoolGet(gz.body);
        if (gz.zerr != nil) {
            return (default, gz.zerr);
        }
    }
    var ret = gz.zr;
    (gz.zr, gz.zerr) = (default, errConcurrentReadOnResBody);
    return (ret, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡgz.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void release⁔(/*this*/ ж<gzipReader> Ꮡgz, ж<gzip.Reader> Ꮡzr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var gz = ref Ꮡgz.DerefOrNull();
    ref var zr = ref Ꮡzr.DerefOrNull();

    gz.mu.Lock();
    /* defer gz.mu.Unlock() */ ᒐd1 = true;
    if (AreEqual(gz.zerr, errConcurrentReadOnResBody)) {
        (gz.zr, gz.zerr) = (Ꮡzr, default);
    } else {
        gzipPoolPut(Ꮡzr);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡgz.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void close⁔(/*this*/ ж<gzipReader> Ꮡgz) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var gz = ref Ꮡgz.DerefOrNull();

    gz.mu.Lock();
    /* defer gz.mu.Unlock() */ ᒐd1 = true;
    if (gz.zerr == nil && gz.zr != nil) {
        gzipPoolPut(gz.zr);
        gz.zr = default;
    }
    gz.zerr = fs.ErrClosed;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡgz.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static (nint n, error err) Read⁔(/*this*/ ж<gzipReader> Ꮡgz, slice<byte> p) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    (var zr, err) = Ꮡgz.acquire();
    if (err != nil) {
        (n, err) = (0, err); goto ᒐdone;
    }
    defer(Ꮡgz.release, zr, ref ᒐ);

    (n, err) = zr.Read(p);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static partial error Close⁔(/*this*/ ж<gzipReader> Ꮡgz) {
    ref var gz = ref Ꮡgz.DerefOrNull();

    Ꮡgz.close();

    return gz.body.Close();
}

internal static bool isConnectionCloseRequest(ref Δhttp.Request req) {
    return req.Close || httpguts.HeaderValuesContainsToken(req.Header["Connection"], "close");
}

internal static error /*err*/ registerHTTPSProtocol(ж<Δhttp.Transport> t, noDialH2RoundTripper rt) { error err = default; GoFrame ᒐ = default; try {
    defer([GoFunc("registerHTTPSProtocol.func1")] () => {
        var e = recover(); if (e != nil) {
            err = fmt.Errorf("%v"u8, e);
        }
    }, ref ᒐ);
    t.RegisterProtocol("https", rt);
    err = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return err; }

partial struct noDialH2RoundTripper {
    /*embed*/ public ж<Transport> Transport;
}

internal static (ж<Δhttp.Response>, error) RoundTrip⁔(/*this*/ noDialH2RoundTripper rt, ж<Δhttp.Request> req) {
    var (res, err) = rt.Transport.RoundTrip(req);
    if (isNoCachedConnError(err)) {
        return (default, Δhttp.ErrSkipAltProtocol);
    }
    return (res, err);
}

internal static (Δhttp.RoundTripper, error) NewClientConn⁔(/*this*/ noDialH2RoundTripper rt, net.Conn conn, Action internalStateHook) {
    var tr = rt.Transport;
    var (cc, err) = tr.newClientConn(conn, tr.disableKeepAlives(), internalStateHook);
    if (err != nil) {
        return (default, err);
    }

    cc.strictMaxConcurrentStreams = true;

    return (new netHTTPClientConn(cc), default);
}

partial struct netHTTPClientConn {
    internal ж<ClientConn> cc;
}

internal static (ж<Δhttp.Response>, error) RoundTrip⁔(/*this*/ netHTTPClientConn cc, ж<Δhttp.Request> req) {
    return cc.cc.RoundTrip(req);
}

internal static error Close⁔(/*this*/ netHTTPClientConn cc) {
    return cc.cc.Close();
}

internal static error Err⁔(/*this*/ netHTTPClientConn cc) { GoFrame ᒐ = default; try {
    cc.cc.Ꮡmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.cc.Ꮡmu.Unlock, ref ᒐ);
    if (cc.cc.closed) {
        return errors.New("connection closed");
    }
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error Reserve⁔(/*this*/ netHTTPClientConn cc) { GoFrame ᒐ = default; try {
    var ccʗ1 = cc;
    defer(ccʗ1.cc.maybeCallStateHook, ref ᒐ);
    cc.cc.Ꮡmu.Lock();
    var ccʗ2 = cc;
    defer(ccʗ2.cc.Ꮡmu.Unlock, ref ᒐ);
    if (!cc.cc.canReserveLocked()) {
        return errors.New("connection is unavailable");
    }
    cc.cc.streamsReserved++;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void Release⁔(/*this*/ netHTTPClientConn cc) { GoFrame ᒐ = default; try {
    var ccʗ1 = cc;
    defer(ccʗ1.cc.maybeCallStateHook, ref ᒐ);
    cc.cc.Ꮡmu.Lock();
    var ccʗ2 = cc;
    defer(ccʗ2.cc.Ꮡmu.Unlock, ref ᒐ);
    if (cc.cc.streamsReserved > 0) {
        cc.cc.streamsReserved--;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static nint Available⁔(/*this*/ netHTTPClientConn cc) { GoFrame ᒐ = default; try {
    cc.cc.Ꮡmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.cc.Ꮡmu.Unlock, ref ᒐ);
    return cc.cc.availableLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static nint InFlight⁔(/*this*/ netHTTPClientConn cc) { GoFrame ᒐ = default; try {
    cc.cc.Ꮡmu.Lock();
    var ccʗ1 = cc;
    defer(ccʗ1.cc.Ꮡmu.Unlock, ref ᒐ);
    return cc.cc.currentRequestCountLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial void maybeCallStateHook⁔(/*this*/ ref ClientConn cc) {
    if (cc.internalStateHook != nil) {
        cc.internalStateHook();
    }
}

internal static time.Duration idleConnTimeout⁔(/*this*/ ref Transport t) {
    if (t.IdleConnTimeout != 0) {
        return t.IdleConnTimeout;
    }

    if (t.t1 != nil) {
        return t.t1.IdleConnTimeout;
    }

    return 0;
}

internal static partial void traceGetConn(ж<Δhttp.Request> Ꮡreq, @string hostPort) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var trace = httptrace.ContextClientTrace(req.Context());
    if (trace == nil || trace.GetConn == nil) {
        return;
    }
    trace.GetConn(hostPort);
}

internal static partial void traceGotConn(ж<Δhttp.Request> Ꮡreq, ж<ClientConn> Ꮡcc, bool reused) {
    ref var req = ref Ꮡreq.DerefOrNull();
    ref var cc = ref Ꮡcc.DerefOrNull();

    var trace = httptrace.ContextClientTrace(req.Context());
    if (trace == nil || trace.GotConn == nil) {
        return;
    }
    var ci = new httptrace.GotConnInfo(Conn: cc.tconn);
    ci.Reused = reused;
    cc.mu.Lock();
    ci.WasIdle = len(cc.streams) == 0 && reused;
    if (ci.WasIdle && !cc.lastActive.IsZero()) {
        ci.IdleTime = time.Since(cc.lastActive);
    }
    cc.mu.Unlock();

    trace.GotConn(ci);
}

internal static partial void traceWroteHeaders(ж<httptrace.ClientTrace> Ꮡtrace) {
    ref var trace = ref Ꮡtrace.DerefOrNull();

    if (Ꮡtrace != nil && trace.WroteHeaders != nil) {
        trace.WroteHeaders();
    }
}

internal static partial void traceGot100Continue(ж<httptrace.ClientTrace> Ꮡtrace) {
    ref var trace = ref Ꮡtrace.DerefOrNull();

    if (Ꮡtrace != nil && trace.Got100Continue != nil) {
        trace.Got100Continue();
    }
}

internal static partial void traceWait100Continue(ж<httptrace.ClientTrace> Ꮡtrace) {
    ref var trace = ref Ꮡtrace.DerefOrNull();

    if (Ꮡtrace != nil && trace.Wait100Continue != nil) {
        trace.Wait100Continue();
    }
}

internal static partial void traceWroteRequest(ж<httptrace.ClientTrace> Ꮡtrace, error err) {
    ref var trace = ref Ꮡtrace.DerefOrNull();

    if (Ꮡtrace != nil && trace.WroteRequest != nil) {
        trace.WroteRequest(new httptrace.WroteRequestInfo(Err: err));
    }
}

internal static partial void traceFirstResponseByte(ж<httptrace.ClientTrace> Ꮡtrace) {
    ref var trace = ref Ꮡtrace.DerefOrNull();

    if (Ꮡtrace != nil && trace.GotFirstResponseByte != nil) {
        trace.GotFirstResponseByte();
    }
}

internal static Func<nint, textproto.MIMEHeader, error> traceGot1xxResponseFunc(ж<httptrace.ClientTrace> Ꮡtrace) {
    ref var trace = ref Ꮡtrace.DerefOrNull();

    if (Ꮡtrace != nil) {
        return trace.Got1xxResponse;
    }
    return default;
}

} // end http2_package
