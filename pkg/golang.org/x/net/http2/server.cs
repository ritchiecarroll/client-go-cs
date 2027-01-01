// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using bytes = bytes_package;
using context = context_package;
using rand = crypto.rand_package;
using tls = crypto.tls_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using log = log_package;
using math = math_package;
using net = net_package;
using Δhttp = go.net.http_package;
using textproto = go.net.textproto_package;
using url = go.net.url_package;
using os = os_package;
using reflect = reflect_package;
using runtime = runtime_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using httpguts = go.golang.org.x.net.http.httpguts_package;
using hpack = go.golang.org.x.net.http2.hpack_package;
using httpcommon = go.golang.org.x.net.@internal.httpcommon_package;
using System.Runtime.CompilerServices;
using crypto;
using go.golang.org.x.net.@internal;
using go.golang.org.x.net.http;
using go.golang.org.x.net.http2;
using go.net;
using mime;
using ꓸꓸꓸany = variadic<any>;

partial class http2_package {

internal static time.Duration prefaceTimeout => /* 10 * time.Second */ 10000000000;
internal static time.Duration firstSettingsTimeout => /* 2 * time.Second */ 2000000000;
internal static UntypedInt handlerChunkWriteSize => /* 4 << 10 */ 4096;
internal static UntypedInt defaultMaxStreams => 250;
internal static UntypedInt maxQueuedControlFrames => 10000;

internal static error errClientDisconnected = errors.New("client disconnected");
internal static error errClosedBody = errors.New("body closed by handler");
internal static error errHandlerComplete = errors.New("http2: request body closed due to handler exiting");
internal static error errStreamClosed = errors.New("http2: stream closed");

[GoLazy] partial class lazyᴛresponseWriterStatePool { internal static readonly ж<sync.Pool> ᏑresponseWriterStatePool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func10")] () => {
        var rws = Ꮡ(new responseWriterState());
        rws.bw = bufio.NewWriterSize(new chunkWriter(rws), handlerChunkWriteSize);
        return rws.OrTypedNil();
    }
)); }
internal static ref sync.Pool responseWriterStatePool => ref ((StaticBox<sync.Pool>)ᏑresponseWriterStatePool).ValueSlot;

internal static Action testHookOnConn;
internal static readonly ж<Action<ж<serverConn>>> ᏑtestHookGetServerConn = new StaticBox<Action<ж<serverConn>>>(default(Action<ж<serverConn>>));
internal static ref Action<ж<serverConn>> testHookGetServerConn => ref ((StaticBox<Action<ж<serverConn>>>)ᏑtestHookGetServerConn).ValueSlot;
internal static ж<sync.Mutex> testHookOnPanicMu;
internal static Func<ж<serverConn>, any, bool> testHookOnPanic;

partial struct serverInternalState {
    internal sync.Mutex mu;
    internal map<ж<serverConn>, EmptyStruct> activeConns;
    internal sync.Pool errChanPool;
    internal Action<ж<serverConn>> testNewConn;
}

internal static void registerConn⁔(/*this*/ ж<serverInternalState> Ꮡs, ж<serverConn> sc) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (Ꮡs == nil) {
        return;
    }
    s.mu.Lock();
    s.activeConns[sc] = new EmptyStruct();
    s.mu.Unlock();
}

internal static void unregisterConn⁔(/*this*/ ж<serverInternalState> Ꮡs, ж<serverConn> sc) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (Ꮡs == nil) {
        return;
    }
    s.mu.Lock();
    delete(s.activeConns, sc);
    s.mu.Unlock();
}

internal static void startGracefulShutdown⁔(/*this*/ ж<serverInternalState> Ꮡs) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's
    ref var s = ref Ꮡs.DerefOrNull();

    if (Ꮡs == nil) {
        return;
    }
    s.mu.Lock();
    foreach (var (sc, _) in s.activeConns) {
        sc.startGracefulShutdown();
    }
    s.mu.Unlock();
}

internal static readonly ж<sync.Pool> ᏑerrChanPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func11")] () => new channel<error>(1)
));
internal static ref sync.Pool errChanPool => ref ((StaticBox<sync.Pool>)ᏑerrChanPool).ValueSlot;

internal static channel<error> getErrChan⁔(/*this*/ ж<serverInternalState> Ꮡs) {
    if (Ꮡs == nil) {
        return ᏑerrChanPool.Get().AsGoType(typeof(channel<error>))._ᶜʰ<channel<error>>(GoChanDir.Both);
    }
    return Ꮡs.ᏑerrChanPool.Get().AsGoType(typeof(channel<error>))._ᶜʰ<channel<error>>(GoChanDir.Both);
}

internal static void putErrChan⁔(/*this*/ ж<serverInternalState> Ꮡs, channel<error> ch) {
    if (Ꮡs == nil) {
        ᏑerrChanPool.Put(ch);
        return;
    }
    Ꮡs.ᏑerrChanPool.Put(ch);
}

internal partial interface configureServer_baseContexter /*dyn*/ {
    context.Context BaseContext();
}

internal static error configureServer(ж<Δhttp.Server> Ꮡs, ж<Server> Ꮡconf) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var conf = ref Ꮡconf.DerefOrNull();

    if (Ꮡs == nil) {
        throw panic("nil *http.Server");
    }
    if (Ꮡconf == nil) {
        Ꮡconf = @new<Server>(); conf = ref Ꮡconf.DerefOrNull();
    }
    conf.state = Ꮡ(new serverInternalState(
        activeConns: new map<ж<serverConn>, EmptyStruct>(),
        errChanPool: new sync.Pool(New: [GoFunc("configureServer.func1")] () => new channel<error>(1))
    ));
    var (h1, h2) = (Ꮡs, Ꮡconf); if (h2.IdleTimeout == 0) {
        if (h1.IdleTimeout != 0) {
            h2.IdleTimeout = h1.IdleTimeout;
        } else {
            h2.IdleTimeout = h1.ReadTimeout;
        }
    }
    Ꮡs.RegisterOnShutdown(conf.state.startGracefulShutdown);

    if (s.TLSConfig == nil) {
        s.TLSConfig = @new<tls.Config>();
    } else if (s.TLSConfig.CipherSuites != nil && s.TLSConfig.MinVersion < tls.VersionTLS13) {
        var haveRequired = false;
        foreach (var (_, cs) in range(s.TLSConfig.CipherSuites)) {
            switch (cs) {
            case tls.TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256 or tls.TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256: {
                haveRequired = true;
                break;
            }}

        }
        if (!haveRequired) {
            return fmt.Errorf("http2: TLSConfig.CipherSuites is missing an HTTP/2-required AES_128_GCM_SHA256 cipher (need at least one of TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256 or TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256)"u8);
        }
    }

    s.TLSConfig.PreferServerCipherSuites = true;

    if (!strSliceContains(s.TLSConfig.NextProtos, NextProtoTLS)) {
        s.TLSConfig.NextProtos = append(s.TLSConfig.NextProtos, NextProtoTLS);
    }
    if (!strSliceContains(s.TLSConfig.NextProtos, "http/1.1")) {
        s.TLSConfig.NextProtos = append(s.TLSConfig.NextProtos, (@string)"http/1.1");
    }

    if (s.TLSNextProto == nil) {
        s.TLSNextProto = new map<@string, Action<ж<Δhttp.Server>, ж<tls.Conn>, Δhttp.Handler>>{};
    }
    [GoFunc("configureServer.func2")] void protoHandler(ж<Δhttp.Server> hs, net.Conn c, Δhttp.Handler h, bool sawClientPreface) {
        if (testHookOnConn != nil) {
            testHookOnConn();
        }
        context.Context ctx = default;
        var (bc, ok) = h._<configureServer_baseContexter>(ᐧ); if (ok) {
            ctx = bc.BaseContext();
        }
        Ꮡconf.ServeConn(c, Ꮡ(new ServeConnOpts(
            Context: ctx,
            Handler: h,
            BaseConfig: hs,
            SawClientPreface: sawClientPreface
        )));
    }
    var protoHandlerʗ1 = protoHandler;
    s.TLSNextProto[NextProtoTLS] = [GoFunc("configureServer.func3")] (ж<Δhttp.Server> hs, ж<tls.Conn> c, Δhttp.Handler h) => {
        protoHandlerʗ1(hs, new tls.ConnжConn(c), h, false);
    };
    var protoHandlerʗ2 = protoHandler;
    s.TLSNextProto[nextProtoUnencryptedHTTP2] = [MethodImpl(MethodImplOptions.NoInlining), GoFunc("configureServer.func4")] (ж<Δhttp.Server> hs, ж<tls.Conn> c, Δhttp.Handler h) => {
        var (nc, err) = unencryptedNetConnFromTLSConn(c);
        if (err != nil) {
            var lg = hs.ErrorLog; if (lg != nil) {
                lg.Print(err);
            } else {
                log.Print(err);
            }
            goǃ(() => c.Close());
            return;
        }
        protoHandlerʗ2(hs, nc, h, true);
    };
    return default;
}

internal static void serveConn⁔(/*this*/ ж<Server> Ꮡs, net.Conn c, ж<ServeConnOpts> Ꮡopts, Action<ж<serverConn>> newf) { GoFrame ᒐ = default; try {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var opts = ref Ꮡopts.DerefOrNull();

    var (baseCtx, cancel) = serverConnBaseContext(c, Ꮡopts);
    var cancelʗ1 = cancel;
    defer(cancelʗ1, ref ᒐ, recovers: true);

    var http1srv = Ꮡopts.baseConfig();
    var conf = configFromServer(ref (http1srv).DerefOrNull(), ref (Ꮡs).DerefOrNull());
    var sc = Ꮡ(new serverConn(
        srv: Ꮡs,
        hs: http1srv,
        conn: c,
        baseCtx: baseCtx,
        remoteAddrStr: c.RemoteAddr().String(),
        bw: newBufferedWriter(c, conf.WriteByteTimeout),
        handler: Ꮡopts.handler(),
        streams: new map<uint32, ж<stream>>(),
        readFrameCh: new channel<readFrameResult>(0),
        wantWriteFrameCh: new channel<FrameWriteRequest>(8),
        serveMsgCh: new channel<any>(8),
        wroteFrameCh: new channel<frameWriteResult>(1),
        bodyReadCh: new channel<bodyReadMsg>(0),
        doneServing: new channel<EmptyStruct>(0),
        clientMaxStreams: math.MaxUint32,
        advMaxStreams: conf.MaxConcurrentStreams,
        initialStreamSendWindowSize: initialWindowSize,
        initialStreamRecvWindowSize: conf.MaxUploadBufferPerStream,
        maxFrameSize: initialMaxFrameSize,
        pingTimeout: conf.PingTimeout,
        countErrorFunc: conf.CountError,
        serveG: newGoroutineLock(),
        pushEnabled: true,
        sawClientPreface: opts.SawClientPreface
    ));
    if (newf != nil) {
        newf(sc);
    }
    if (s.state != nil && s.state.testNewConn != nil) {
        s.state.testNewConn(sc);
    }

    s.state.registerConn(sc);
    defer(Ꮡs.Value.state.unregisterConn, sc, ref ᒐ);

    if (sc.hs.WriteTimeout > 0) {
        sc.conn.SetWriteDeadline(new time.Time());
    }

    switch (ᐧ) {
    case {} when s.NewWriteScheduler != nil: {
        sc.writeSched = s.NewWriteScheduler();
        break;
    }
    case {} when clientPriorityDisabled(http1srv): {
        sc.writeSched = newRoundRobinWriteScheduler();
        break;
    }
    default: {
        sc.writeSched = newPriorityWriteSchedulerRFC9218();
        break;
    }}

    sc.Ꮡflow.add(initialWindowSize);
    sc.Ꮡinflow.init(initialWindowSize);
    sc.hpackEncoder = hpack.NewEncoder(new bytes_BufferжWriter(sc.ᏑheaderWriteBuf));
    sc.hpackEncoder.SetMaxDynamicTableSizeLimit(conf.MaxEncoderHeaderTableSize);

    var fr = NewFramer(new bufferedWriterжWriter(sc.bw), net_ConnᴠReader.ᐧFrom(c));
    if (conf.CountError != nil) {
        fr.countError = conf.CountError;
    }
    fr.ReadMetaHeaders = hpack.NewDecoder(conf.MaxDecoderHeaderTableSize, default);
    fr.MaxHeaderListSize = sc.maxHeaderListSize();
    fr.SetMaxReadFrameSize(conf.MaxReadFrameSize);
    sc.framer = fr;

    var (tc, ok) = c._<connectionStater>(ᐧ); if (ok) {
        sc.tlsState = @new<tls.ConnectionState>();
        var evalᴛ1 = tc.ConnectionState();
        sc.tlsState.Value = evalᴛ1;
        if (sc.tlsState.Version < tls.VersionTLS12) {
            sc.rejectConn(ErrCodeInadequateSecurity, "TLS version too low");
            return;
        }

        if (sc.tlsState.ServerName == ""u8) {
        }

        if (!conf.PermitProhibitedCipherSuites && isBadCipher(sc.tlsState.CipherSuite)) {
            sc.rejectConn(ErrCodeInadequateSecurity, fmt.Sprintf("Prohibited TLS 1.2 Cipher Suite: %x"u8, sc.tlsState.CipherSuite));
            return;
        }
    }

    if (opts.Settings != nil) {
        var frΔ1 = Ꮡ(new SettingsFrame(
            FrameHeader: new FrameHeader(valid: true),
            p: opts.Settings
        ));
        {
            var err = frΔ1.ForeachSetting(sc.processSetting); if (err != nil) {
                sc.rejectConn(ErrCodeProtocol, "invalid settings");
                return;
            }
        }
        opts.Settings = default;
    }

    var hook = testHookGetServerConn; if (hook != nil) {
        hook(sc);
    }

    if (opts.UpgradeRequest != nil) {
        sc.upgradeRequest(opts.UpgradeRequest);
        opts.UpgradeRequest = default;
    }

    sc.serve(conf);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void rejectConn⁔(/*this*/ ref serverConn sc, ErrCode err, @string debug) {
    sc.vlogf("http2: server rejecting conn: %v, %s", err, debug);
    sc.framer.WriteGoAway(0, err, slice<byte>(debug));
    sc.bw.Flush();
    sc.conn.Close();
}

public partial struct serverConn {
    internal ж<Server> srv;
    internal ж<Δhttp.Server> hs;
    internal net.Conn conn;
    internal ж<bufferedWriter> bw;
    internal Δhttp.Handler handler;
    internal context.Context baseCtx;
    internal ж<Framer> framer;
    internal channel<EmptyStruct> doneServing;
    internal channel<readFrameResult> readFrameCh;
    internal channel<FrameWriteRequest> wantWriteFrameCh;
    internal channel<frameWriteResult> wroteFrameCh;
    internal channel<bodyReadMsg> bodyReadCh;
    internal channel<any> serveMsgCh;
    internal outflow flow;
    internal inflow inflow;
    internal ж<tls.ConnectionState> tlsState;
    internal @string remoteAddrStr;
    internal WriteScheduler writeSched;
    internal Action<@string> countErrorFunc;
    internal goroutineLock serveG;
    internal bool pushEnabled;
    internal bool sawClientPreface;
    internal bool sawFirstSettings;
    internal bool needToSendSettingsAck;
    internal nint unackedSettings;
    internal nint queuedControlFrames;
    internal uint32 clientMaxStreams;
    internal uint32 advMaxStreams;
    internal uint32 curClientStreams;
    internal uint32 curPushedStreams;
    internal uint32 curHandlers;
    internal uint32 maxClientStreamID;
    internal uint32 maxPushPromiseID;
    internal map<uint32, ж<stream>> streams;
    internal slice<unstartedHandler> unstartedHandlers;
    internal int32 initialStreamSendWindowSize;
    internal int32 initialStreamRecvWindowSize;
    internal int32 maxFrameSize;
    internal uint32 peerMaxHeaderListSize;
    internal map<@string, @string> canonHeader;
    internal nint canonHeaderKeysSize;
    internal bool writingFrame;
    internal bool writingFrameAsync;
    internal bool needsFrameFlush;
    internal bool inGoAway;
    internal bool inFrameScheduleLoop;
    internal bool needToSendGoAway;
    internal bool pingSent;
    internal array<byte> sentPingData = new(8);
    internal ErrCode goAwayCode;
    internal ж<time.Timer> shutdownTimer;
    internal ж<time.Timer> idleTimer;
    internal time.Duration readIdleTimeout;
    internal time.Duration pingTimeout;
    internal ж<time.Timer> readIdleTimer;
    internal bytes.Buffer headerWriteBuf;
    internal ж<hpack.Encoder> hpackEncoder;
    internal sync.Once shutdownOnce;
    internal bool hasIntermediary;
    internal bool priorityAware;
}

internal static bool writeSchedIgnoresRFC7540⁔(/*this*/ ref serverConn sc) {
    switch (sc.writeSched.type()) {
    case ж<priorityWriteSchedulerRFC9218>: {
        return true;
    }
    case ж<randomWriteScheduler>: {
        return true;
    }
    case ж<roundRobinWriteScheduler>: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static uint32 maxHeaderListSize⁔(/*this*/ ref serverConn sc) {
    nint n = sc.hs.MaxHeaderBytes;
    if (n <= 0) {
        n = Δhttp.DefaultMaxHeaderBytes;
    }
    return (uint32)adjustHTTP1MaxHeaderSize((int64)n);
}

internal static uint32 curOpenStreams⁔(/*this*/ ref serverConn sc) {
    sc.serveG.check();
    return sc.curClientStreams + sc.curPushedStreams;
}

partial struct stream {
    internal ж<serverConn> sc;
    internal uint32 id;
    internal ж<pipe> body;
    internal closeWaiter cw;
    internal context.Context ctx;
    internal Action cancelCtx;
    internal int64 bodyBytes;
    internal int64 declBodyBytes;
    internal outflow flow;
    internal inflow inflow;
    internal streamState state;
    internal bool resetQueued;
    internal bool gotTrailerHeader;
    internal bool wroteHeaders;
    internal ж<time.Timer> readDeadline;
    internal ж<time.Timer> writeDeadline;
    internal error closeErr;
    internal Δhttp.Header trailer;
    internal Δhttp.Header reqTrailer;
}

internal static ж<Framer> Framer⁔(/*this*/ ref serverConn sc) { return sc.framer; }
internal static partial error CloseConn⁔(/*this*/ ref serverConn sc) { return sc.conn.Close(); }
internal static error Flush⁔(/*this*/ ref serverConn sc) { return sc.bw.Flush(); }
internal static (ж<hpack.Encoder>, ж<bytes.Buffer>) HeaderEncoder⁔(/*this*/ ж<serverConn> Ꮡsc) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    return (sc.hpackEncoder, Ꮡsc.ᏑheaderWriteBuf);
}

internal static (streamState, ж<stream>) state⁔(/*this*/ ref serverConn sc, uint32 streamID) {
    sc.serveG.check();
    var (st, ok) = sc.streams[streamID, ꟷ]; if (ok) {
        return (st.state, st);
    }
    if (streamID % 2 == 1) {
        if (streamID <= sc.maxClientStreamID) {
            return (stateClosed, default);
        }
    } else {
        if (streamID <= sc.maxPushPromiseID) {
            return (stateClosed, default);
        }
    }
    return (stateIdle, default);
}

internal static partial void setConnState⁔(/*this*/ ref serverConn sc, Δhttp.ConnState state) {
    if (sc.hs.ConnState != nil) {
        sc.hs.ConnState(sc.conn, state);
    }
}

internal static void vlogf⁔(/*this*/ ref serverConn sc, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp;

    if (VerboseLogs) {
        sc.logf(format, args.ꓸꓸꓸ);
    }
}

internal static void logf⁔(/*this*/ ref serverConn sc, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();

    var lg = sc.hs.ErrorLog; if (lg != nil) {
        lg.Printf(format, args.ꓸꓸꓸ);
    } else {
        log.Printf(format, args.ꓸꓸꓸ);
    }
}

internal static uintptr errno(error v) {
    var rv = reflect.ValueOf(v); if (rv.Kind() == reflect.Uintptr) {
        return (uintptr)rv.Uint();
    }
    return 0;
}

internal static bool isClosedConnError(error err) {
    if (err == nil) {
        return false;
    }

    if (errors.Is(err, net.ErrClosed)) {
        return true;
    }

    if (runtime.GOOS == "windows"u8) {
        var (oe, ok) = err._<ж<net.OpError>>(ᐧ); if (ok && oe.Op == "read"u8) {
            var (se, okΔ1) = oe.Err._<ж<os.SyscallError>>(ᐧ); if (okΔ1 && se.Syscall == "wsarecv"u8) {
                uintptr WSAECONNABORTED = 10053;
                uintptr WSAECONNRESET = 10054;
                var n = errno(se.Err); if (n == WSAECONNRESET || n == WSAECONNABORTED) {
                    return true;
                }
            }
        }
    }
    return false;
}

internal static void condlogf⁔(/*this*/ ref serverConn sc, error err, @string format, params ꓸꓸꓸany argsʗp) {
    var args = argsʗp.slice();

    if (err == nil) {
        return;
    }
    if (AreEqual(err, io.EOF) || AreEqual(err, io.ErrUnexpectedEOF) || isClosedConnError(err) || AreEqual(err, errPrefaceTimeout)) {
        sc.vlogf(format, args.ꓸꓸꓸ);
    } else {
        sc.logf(format, args.ꓸꓸꓸ);
    }
}

internal static UntypedInt maxCachedCanonicalHeadersKeysSize => 2048;

internal static @string canonicalHeader⁔(/*this*/ ref serverConn sc, @string v) {
    sc.serveG.check();
    var (cv, ok) = httpcommon.CachedCanonicalHeader(v);
    if (ok) {
        return cv;
    }
    (cv, ok) = sc.canonHeader[v, ꟷ];
    if (ok) {
        return cv;
    }
    if (sc.canonHeader == nil) {
        sc.canonHeader = new map<@string, @string>();
    }
    cv = Δhttp.CanonicalHeaderKey(v);
    nint size = 100 + len(v) * 2;
    if (sc.canonHeaderKeysSize + size <= maxCachedCanonicalHeadersKeysSize) {
        sc.canonHeader[v] = cv;
        sc.canonHeaderKeysSize += size;
    }
    return cv;
}

partial struct readFrameResult {
    internal Frame f;
    internal error err;
    internal Action readMore;
}

internal static void readFrames⁔(/*this*/ ref serverConn sc) {
    var gate = new channel<EmptyStruct>(0);
    var gateʗ1 = gate;
    var gateDone = [GoFunc("(*serverConn).readFrames.func1")] () => {
        gateʗ1.ᐸꟷ(new EmptyStruct());
    };
    for (;;) {
        var (f, err) = sc.framer.ReadFrame();
        var selᴛ2 = sc.readFrameCh.ᐸꟷ(new readFrameResult(f, err, gateDone), ꓸꓸꓸ);
        var selᴛ3 = sc.doneServing;
        switch (select(selᴛ2, ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
        case 0: {
            break;
        }
        case 1 when selᴛ3.ꟷᐳ(out _): {
            return;
        }}
        var gateᴛ1 = gate;
        var selᴛ5 = sc.doneServing;
        switch (select(ᐸꟷ(gateᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ5, ꓸꓸꓸ))) {
        case 0 when gateᴛ1.ꟷᐳ(out _): {
            break;
        }
        case 1 when selᴛ5.ꟷᐳ(out _): {
            return;
        }}
        if (terminalReadFrameError(err)) {
            return;
        }
    }
}

partial struct frameWriteResult {
    internal incomparable _;
    internal FrameWriteRequest wr;
    internal error err;
}

internal static partial void writeFrameAsync⁔(/*this*/ ж<serverConn> Ꮡsc, FrameWriteRequest wr, ж<writeData> wd) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    error err = default;
    if (wd == nil) {
        err = wr.write.writeFrame(new serverConnжwriteContext(Ꮡsc));
    } else {
        err = sc.framer.endWrite();
    }
    sc.wroteFrameCh.ᐸꟷ(new frameWriteResult(wr: wr, err: err));
}

internal static void closeAllStreamsOnConnClose⁔(/*this*/ ж<serverConn> Ꮡsc) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    foreach (var (_, st) in sc.streams) {
        Ꮡsc.closeStream(st, errClientDisconnected);
    }
}

internal static void stopShutdownTimer⁔(/*this*/ ref serverConn sc) {
    sc.serveG.check();
    var t = sc.shutdownTimer; if (t != nil) {
        t.Stop();
    }
}

internal static void notePanic⁔(/*this*/ ж<serverConn> Ꮡsc) { GoFrame ᒐ = default; try {
    var calledByDefer = GoFrame.TakeDeferredCall(); // Go: is this call the deferred one?

    if (testHookOnPanicMu != nil) {
        testHookOnPanicMu.Lock();
        defer(testHookOnPanicMu.Unlock, ref ᒐ);
    }
    if (testHookOnPanic != nil) {
        var e = recover(calledByDefer); if (e != nil) {
            if (testHookOnPanic(Ꮡsc, e)) {
                throw panic(e);
            }
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void serve⁔(/*this*/ ж<serverConn> Ꮡsc, http2Config conf) { GoFrame ᒐ = default; try {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    defer(Ꮡsc.notePanic, ref ᒐ, recovers: true);
    deferᶠ(Ꮡsc.Value.conn.Close, ref ᒐ);
    defer(Ꮡsc.closeAllStreamsOnConnClose, ref ᒐ);
    defer(Ꮡsc.stopShutdownTimer, ref ᒐ);
    defer(ᴛ1 => close(ᴛ1), Ꮡsc.Value.doneServing, ref ᒐ);

    if (VerboseLogs) {
        sc.vlogf("http2: server connection from %v on %p", sc.conn.RemoteAddr(), sc.hs.OrTypedNil());
    }

    var evalᴛ1 = sc.maxHeaderListSize();
    var settings = new writeSettings(new Setting[]{
        new(SettingMaxFrameSize, conf.MaxReadFrameSize),
        new(SettingMaxConcurrentStreams, sc.advMaxStreams),
        new(SettingMaxHeaderListSize, evalᴛ1),
        new(SettingHeaderTableSize, conf.MaxDecoderHeaderTableSize),
        new(SettingInitialWindowSize, (uint32)sc.initialStreamRecvWindowSize)
    }.slice());
    if (!disableExtendedConnectProtocol) {
        settings = append(settings, new Setting(SettingEnableConnectProtocol, 1));
    }
    if (sc.writeSchedIgnoresRFC7540()) {
        settings = append(settings, new Setting(SettingNoRFC7540Priorities, 1));
    }
    Ꮡsc.writeFrame(new FrameWriteRequest(
        write: settings
    ));
    sc.unackedSettings++;

    var diff = conf.MaxUploadBufferPerConnection - (int32)initialWindowSize; if (diff > 0) {
        Ꮡsc.sendWindowUpdate(nil, (nint)diff);
    }

    var err = Ꮡsc.readPreface(); if (err != nil) {
        sc.condlogf(err, "http2: server: error reading preface from client %v: %v", sc.conn.RemoteAddr(), err);
        return;
    }
    sc.setConnState(Δhttp.StateActive);
    sc.setConnState(Δhttp.StateIdle);

    if (sc.srv.IdleTimeout > 0) {
        sc.idleTimer = time.AfterFunc(sc.srv.IdleTimeout, Ꮡsc.onIdleTimer);
        defer(ᴛ0 => ᴛ0.Stop(), Ꮡsc.Value.idleTimer, ref ᒐ);
    }

    if (conf.SendPingTimeout > 0) {
        sc.readIdleTimeout = conf.SendPingTimeout;
        sc.readIdleTimer = time.AfterFunc(conf.SendPingTimeout, Ꮡsc.onReadIdleTimer);
        defer(ᴛ0 => ᴛ0.Stop(), Ꮡsc.Value.readIdleTimer, ref ᒐ);
    }

    goǃ(Ꮡsc.readFrames);

    var settingsTimer = time.AfterFunc(firstSettingsTimeout, Ꮡsc.onSettingsTimer);
    var settingsTimerʗ1 = settingsTimer;
    defer(() => settingsTimerʗ1.Stop(), ref ᒐ);

    var lastFrameTime = time.Now();
    nint loopNum = 0;
    for (;;) {
        loopNum++;
        var selᴛ6 = sc.wantWriteFrameCh;
        var selᴛ7 = sc.wroteFrameCh;
        var selᴛ8 = sc.readFrameCh;
        var selᴛ9 = sc.bodyReadCh;
        var selᴛ10 = sc.serveMsgCh;
        switch (select(ᐸꟷ(selᴛ6, ꓸꓸꓸ), ᐸꟷ(selᴛ7, ꓸꓸꓸ), ᐸꟷ(selᴛ8, ꓸꓸꓸ), ᐸꟷ(selᴛ9, ꓸꓸꓸ), ᐸꟷ(selᴛ10, ꓸꓸꓸ))) {
        case 0 when selᴛ6.ꟷᐳ(out var wr): {
            var (se, ok) = wr.write._<StreamError>(ᐧ); if (ok) {
                Ꮡsc.resetStream(se);
                break;
            }
            Ꮡsc.writeFrame(wr);
            break;
        }
        case 1 when selᴛ7.ꟷᐳ(out var res): {
            Ꮡsc.wroteFrame(res);
            break;
        }
        case 2 when selᴛ8.ꟷᐳ(out var res): {
            lastFrameTime = time.Now();
            if (sc.writingFrameAsync) {
                var selᴛ11 = sc.wroteFrameCh;
                switch (builtin.trySelect(ᐸꟷ(selᴛ11, ꓸꓸꓸ))) {
                case 0 when selᴛ11.ꟷᐳ(out var wroteRes): {
                    Ꮡsc.wroteFrame(wroteRes);
                    break;
                }
                default: {
                    break;
                }}
            }
            if (!Ꮡsc.processFrameFromReader(res)) {
                return;
            }
            res.readMore();
            if (settingsTimer != nil) {
                settingsTimer.Stop();
                settingsTimer = default;
            }
            break;
        }
        case 3 when selᴛ9.ꟷᐳ(out var m): {
            Ꮡsc.noteBodyRead(m.st, m.n);
            break;
        }
        case 4 when selᴛ10.ꟷᐳ(out var msg): {
            switch (msg.type()) {
            case {} Δv when Δv._ᶠ<Action<nint>>(out var v): {
                v(loopNum);
                break;
            }
            case ж<serverMessage> v: {
                switch (v) {
                case var ᴛ when ᴛ == settingsTimerMsg: {
                    sc.logf("timeout waiting for SETTINGS frames from %v", sc.conn.RemoteAddr());
                    return;
                }
                case var ᴛ when ᴛ == idleTimerMsg: {
                    sc.vlogf("connection is idle");
                    Ꮡsc.goAway(ErrCodeNo);
                    break;
                }
                case var ᴛ when ᴛ == readIdleTimerMsg: {
                    Ꮡsc.handlePingTimer(lastFrameTime);
                    break;
                }
                case var ᴛ when ᴛ == shutdownTimerMsg: {
                    sc.vlogf("GOAWAY close timer fired; closing conn from %v", sc.conn.RemoteAddr());
                    return;
                }
                case var ᴛ when ᴛ == gracefulShutdownMsg: {
                    Ꮡsc.startGracefulShutdownInternal();
                    break;
                }
                case var ᴛ when ᴛ == handlerDoneMsg: {
                    Ꮡsc.handlerDone();
                    break;
                }
                default: {
                    throw panic("unknown timer");
                    break;
                }}

                break;
            }
            case ж<startPushRequest> v: {
                Ꮡsc.startPush(v);
                break;
            }
            case {} Δv when Δv._ᶠ<Action<ж<serverConn>>>(out var v): {
                v(Ꮡsc);
                break;
            }
            default: {
                var v = msg;
                throw panic(fmt.Sprintf("unexpected type %T"u8, v));
                break;
            }}
            break;
        }}

        if (sc.queuedControlFrames > maxQueuedControlFrames) {
            sc.vlogf("http2: too many control frames in send queue, closing connection");
            return;
        }

        var sentGoAway = sc.inGoAway && !sc.needToSendGoAway && !sc.writingFrame;
        var gracefulShutdownComplete = sc.goAwayCode == ErrCodeNo && sc.curOpenStreams() == 0;
        if (sentGoAway && sc.shutdownTimer == nil && (sc.goAwayCode != ErrCodeNo || gracefulShutdownComplete)) {
            Ꮡsc.shutDownIn(goAwayTimeout);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void handlePingTimer⁔(/*this*/ ж<serverConn> Ꮡsc, time.Time lastFrameReadTime) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    if (sc.pingSent) {
        sc.logf("timeout waiting for PING response");
        var f = sc.countErrorFunc; if (f != nil) {
            f("conn_close_lost_ping");
        }
        sc.conn.Close();
        return;
    }

    var pingAt = lastFrameReadTime.Add(sc.readIdleTimeout);
    var now = time.Now();
    if (pingAt.After(now)) {
        var evalᴛ1 = pingAt.Sub(now);
        sc.readIdleTimer.Reset(evalᴛ1);
        return;
    }

    sc.pingSent = true;
    (_, _) = rand.Read(sc.sentPingData[..]);
    Ꮡsc.writeFrame(new FrameWriteRequest(
        write: new writePingжwriteFramer(Ꮡ(new writePing(data: sc.sentPingData.Clone())))
    ));
    sc.readIdleTimer.Reset(sc.pingTimeout);
}

partial struct serverMessage /*num:nint*/;

internal static ж<serverMessage> settingsTimerMsg = @new<serverMessage>();
internal static ж<serverMessage> idleTimerMsg = @new<serverMessage>();
internal static ж<serverMessage> readIdleTimerMsg = @new<serverMessage>();
internal static ж<serverMessage> shutdownTimerMsg = @new<serverMessage>();
internal static ж<serverMessage> gracefulShutdownMsg = @new<serverMessage>();
internal static ж<serverMessage> handlerDoneMsg = @new<serverMessage>();

internal static void onSettingsTimer⁔(/*this*/ ref serverConn sc) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    sc.sendServeMsg(settingsTimerMsg.OrTypedNil());
}

internal static void onIdleTimer⁔(/*this*/ ref serverConn sc) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    sc.sendServeMsg(idleTimerMsg.OrTypedNil());
}

internal static void onReadIdleTimer⁔(/*this*/ ref serverConn sc) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    sc.sendServeMsg(readIdleTimerMsg.OrTypedNil());
}

internal static void onShutdownTimer⁔(/*this*/ ref serverConn sc) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    sc.sendServeMsg(shutdownTimerMsg.OrTypedNil());
}

internal static void sendServeMsg⁔(/*this*/ ref serverConn sc, any msg) {
    sc.serveG.checkNotOn();
    var selᴛ12 = sc.serveMsgCh.ᐸꟷ(msg, ꓸꓸꓸ);
    var selᴛ13 = sc.doneServing;
    switch (select(selᴛ12, ᐸꟷ(selᴛ13, ꓸꓸꓸ))) {
    case 0: {
        break;
    }
    case 1 when selᴛ13.ꟷᐳ(out _): {
        break;
    }}
}

internal static error errPrefaceTimeout = errors.New("timeout waiting for client preface");

internal static partial error readPreface⁔(/*this*/ ж<serverConn> Ꮡsc) { GoFrame ᒐ = default; try {
    ref var sc = ref Ꮡsc.DerefOrNull();

    if (sc.sawClientPreface) {
        return default;
    }
    var errc = new channel<error>(1);
    var errcʗ1 = errc;
    goǃ([GoFunc("(*serverConn).readPreface.func1")] () => {
        var buf = new slice<byte>(len(ClientPreface));
        var (_, err) = io.ReadFull(net_ConnᴠReader.ᐧFrom(Ꮡsc.Value.conn), buf); if (err != nil) {
            errcʗ1.ᐸꟷ(err);
        } else if (!bytes.Equal(buf, clientPreface)) {
            errcʗ1.ᐸꟷ(fmt.Errorf("bogus greeting %q"u8, buf));
        } else {
            errcʗ1.ᐸꟷ(default);
        }
    });
    var timer = time.NewTimer(prefaceTimeout);
    var timerʗ1 = timer;
    defer(() => timerʗ1.Stop(), ref ᒐ);
    var selᴛ14 = timer.C;
    var errcᴛ1 = errc;
    switch (select(ᐸꟷ(selᴛ14, ꓸꓸꓸ), ᐸꟷ(errcᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ14.ꟷᐳ(out _): {
        return errPrefaceTimeout;
    }
    case 1 when errcᴛ1.ꟷᐳ(out var err): {
        if (err == nil) {
            if (VerboseLogs) {
                sc.vlogf("http2: server: client %v said hello", sc.conn.RemoteAddr());
            }
        }
        return err;
    }}
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static readonly ж<sync.Pool> ᏑwriteDataPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func12")] () => @new<writeData>()
));
internal static ref sync.Pool writeDataPool => ref ((StaticBox<sync.Pool>)ᏑwriteDataPool).ValueSlot;

internal static error writeDataFromHandler⁔(/*this*/ ref serverConn sc, ж<stream> Ꮡstream, slice<byte> data, bool endStream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    var ch = sc.srv.state.getErrChan();
    var writeArg = ᏑwriteDataPool.Get()._<ж<writeData>>();
    writeArg.Value = new writeData(stream.id, data, endStream);
    var err = sc.writeFrameFromHandler(new FrameWriteRequest(
        write: new writeDataжwriteFramer(writeArg),
        stream: Ꮡstream,
        done: ch
    ));
    if (err != nil) {
        return err;
    }
    bool frameWriteDone = default;
    var chᴛ1 = ch;
    var selᴛ17 = sc.doneServing;
    var selᴛ18 = stream.cw;
    switch (select(ᐸꟷ(chᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ17, ꓸꓸꓸ), ᐸꟷ<EmptyStruct>(selᴛ18, ꓸꓸꓸ))) {
    case 0 when chᴛ1.ꟷᐳ(out err): {
        frameWriteDone = true;
        break;
    }
    case 1 when selᴛ17.ꟷᐳ(out _): {
        return errClientDisconnected;
    }
    case 2 when selᴛ18.ꟷᐳ(out _): {
        var chᴛ2 = ch;
        switch (builtin.trySelect(ᐸꟷ(chᴛ2, ꓸꓸꓸ))) {
        case 0 when chᴛ2.ꟷᐳ(out err): {
            frameWriteDone = true;
            break;
        }
        default: {
            return errStreamClosed;
        }}
        break;
    }}
    sc.srv.state.putErrChan(ch);
    if (frameWriteDone) {
        ᏑwriteDataPool.Put(writeArg.OrTypedNil());
    }
    return err;
}

internal static error writeFrameFromHandler⁔(/*this*/ ref serverConn sc, FrameWriteRequest wr) {
    sc.serveG.checkNotOn();
    var selᴛ20 = sc.wantWriteFrameCh.ᐸꟷ(wr, ꓸꓸꓸ);
    var selᴛ21 = sc.doneServing;
    switch (select(selᴛ20, ᐸꟷ(selᴛ21, ꓸꓸꓸ))) {
    case 0: {
        return default;
    }
    case 1 when selᴛ21.ꟷᐳ(out _): {
        return errClientDisconnected;
    }}
    return default;
}

internal static void writeFrame⁔(/*this*/ ж<serverConn> Ꮡsc, FrameWriteRequest wr) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();

    bool ignoreWrite = default;

    if (wr.StreamID() != 0) {
        var (_, isReset) = wr.write._<StreamError>(ᐧ);
        var (state, _) = sc.state(wr.StreamID()); if (state == stateClosed && !isReset) {
            ignoreWrite = true;
        }
    }

    switch (wr.write.type()) {
    case ж<writeResHeaders>: {
        wr.stream.wroteHeaders = true;
        break;
    }
    case write100ContinueHeadersFrame: {
        if (wr.stream.wroteHeaders) {
            if (wr.done != nil) {
                throw panic("wr.done != nil for write100ContinueHeadersFrame");
            }
            ignoreWrite = true;
        }
        break;
    }}

    if (!ignoreWrite) {
        if (wr.isControl()) {
            sc.queuedControlFrames++;
            if (sc.queuedControlFrames < 0) {
                sc.conn.Close();
            }
        }
        sc.writeSched.Push(wr);
    }
    Ꮡsc.scheduleFrameWrite();
}

internal static partial void startFrameWrite⁔(/*this*/ ж<serverConn> Ꮡsc, FrameWriteRequest wr) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    if (sc.writingFrame) {
        throw panic("internal error: can only be writing one frame at a time");
    }

    var st = wr.stream;
    if (st != nil) {
        switch (st.state) {
        case var ᴛ when ᴛ == stateHalfClosedLocal: {
            switch (wr.write.type()) {
            case StreamError _:
            case handlerPanicRST _:
            case writeWindowUpdate _: {
                break;
            }
            default: {
                throw panic(fmt.Sprintf("internal error: attempt to send frame on a half-closed-local stream: %v"u8, wr));
                break;
            }}

            break;
        }
        case var ᴛ when ᴛ == stateClosed: {
            throw panic(fmt.Sprintf("internal error: attempt to send frame on a closed stream: %v"u8, wr));
            break;
        }}

    }
    if (wr.write._<ж<writePushPromise>>(out var wpp)) {
        error err = default;
        (wpp.promisedID, err) = wpp.allocatePromisedID();
        if (err != nil) {
            sc.writingFrameAsync = false;
            wr.replyToWriter(err);
            return;
        }
    }

    sc.writingFrame = true;
    sc.needsFrameFlush = true;
    var evalᴛ1 = sc.bw.Available();
    if (wr.write.staysWithinBuffer(evalᴛ1)) {
        sc.writingFrameAsync = false;
        var err = wr.write.writeFrame(new serverConnжwriteContext(Ꮡsc));
        Ꮡsc.wroteFrame(new frameWriteResult(wr: wr, err: err));
    } else if (wr.write._<ж<writeData>>(out var wd)) {
        sc.framer.startWriteDataPadded(wd.streamID, wd.endStream, wd.p, default);
        sc.writingFrameAsync = true;
        goǃ(Ꮡsc.writeFrameAsync, wr, wd);
    } else {
        sc.writingFrameAsync = true;
        goǃ(Ꮡsc.writeFrameAsync, wr, (ж<writeData>)(nil));
    }
}

internal static error errHandlerPanicked = errors.New("http2: handler panicked");

internal static void wroteFrame⁔(/*this*/ ж<serverConn> Ꮡsc, frameWriteResult res) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    if (!sc.writingFrame) {
        throw panic("internal error: expected to be already writing a frame");
    }
    sc.writingFrame = false;
    sc.writingFrameAsync = false;

    if (res.err != nil) {
        sc.conn.Close();
    }

    var wr = res.wr;

    if (writeEndsStream(wr.write)) {
        var st = wr.stream;
        if (st == nil) {
            throw panic("internal error: expecting non-nil stream");
        }
        switch (st.state) {
        case var ᴛ when ᴛ == stateOpen: {
            st.state = stateHalfClosedLocal;
            Ꮡsc.resetStream(streamError(st.id, ErrCodeNo));
            break;
        }
        case var ᴛ when ᴛ == stateHalfClosedRemote: {
            Ꮡsc.closeStream(st, errHandlerComplete);
            break;
        }}

    } else {
        switch (wr.write.type()) {
        case StreamError v: {
            var (st, ok) = sc.streams[v.StreamID, ꟷ]; if (ok) {
                Ꮡsc.closeStream(st, v);
            }
            break;
        }
        case handlerPanicRST v: {
            Ꮡsc.closeStream(wr.stream, errHandlerPanicked);
            break;
        }}
    }

    wr.replyToWriter(res.err);

    Ꮡsc.scheduleFrameWrite();
}

internal static void scheduleFrameWrite⁔(/*this*/ ж<serverConn> Ꮡsc) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    if (sc.writingFrame || sc.inFrameScheduleLoop) {
        return;
    }
    sc.inFrameScheduleLoop = true;
    while (!sc.writingFrameAsync) {
        if (sc.needToSendGoAway) {
            sc.needToSendGoAway = false;
            Ꮡsc.startFrameWrite(new FrameWriteRequest(
                write: new writeGoAwayжwriteFramer(Ꮡ(new writeGoAway(
                    maxStreamID: sc.maxClientStreamID,
                    code: sc.goAwayCode
                )))
            ));
            continue;
        }
        if (sc.needToSendSettingsAck) {
            sc.needToSendSettingsAck = false;
            Ꮡsc.startFrameWrite(new FrameWriteRequest(write: new writeSettingsAck()));
            continue;
        }
        if (!sc.inGoAway || sc.goAwayCode == ErrCodeNo) {
            var (wr, ok) = sc.writeSched.Pop(); if (ok) {
                if (wr.isControl()) {
                    sc.queuedControlFrames--;
                }
                Ꮡsc.startFrameWrite(wr);
                continue;
            }
        }
        if (sc.needsFrameFlush) {
            Ꮡsc.startFrameWrite(new FrameWriteRequest(write: new flushFrameWriter()));
            sc.needsFrameFlush = false;
            continue;
        }
        break;
    }
    sc.inFrameScheduleLoop = false;
}

internal static void startGracefulShutdown⁔(/*this*/ ж<serverConn> Ꮡsc) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.checkNotOn();
    Ꮡsc.ᏑshutdownOnce.Do([GoFunc("(*serverConn).startGracefulShutdown.func1")] () => {
        Ꮡsc.sendServeMsg(gracefulShutdownMsg.OrTypedNil());
    });
}

internal static time.Duration goAwayTimeout = 1 * time.Second;

internal static void startGracefulShutdownInternal⁔(/*this*/ ж<serverConn> Ꮡsc) {
    Ꮡsc.goAway(ErrCodeNo);
}

internal static void goAway⁔(/*this*/ ж<serverConn> Ꮡsc, ErrCode code) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    if (sc.inGoAway) {
        if (sc.goAwayCode == ErrCodeNo) {
            sc.goAwayCode = code;
        }
        return;
    }
    sc.inGoAway = true;
    sc.needToSendGoAway = true;
    sc.goAwayCode = code;
    Ꮡsc.scheduleFrameWrite();
}

internal static void shutDownIn⁔(/*this*/ ж<serverConn> Ꮡsc, time.Duration d) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    sc.shutdownTimer = time.AfterFunc(d, Ꮡsc.onShutdownTimer);
}

internal static void resetStream⁔(/*this*/ ж<serverConn> Ꮡsc, StreamError se) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    Ꮡsc.writeFrame(new FrameWriteRequest(write: se));
    var (st, ok) = sc.streams[se.StreamID, ꟷ]; if (ok) {
        st.resetQueued = true;
    }
}

internal static bool processFrameFromReader⁔(/*this*/ ж<serverConn> Ꮡsc, readFrameResult res) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    var err = res.err;
    if (err != nil) {
        if (AreEqual(err, ErrFrameTooLarge)) {
            Ꮡsc.goAway(ErrCodeFrameSize);
            return true;
        }
        var clientGone = AreEqual(err, io.EOF) || AreEqual(err, io.ErrUnexpectedEOF) || isClosedConnError(err);
        if (clientGone) {
            return false;
        }
    } else {
        var f = res.f;
        if (VerboseLogs) {
            sc.vlogf("http2: server read frame %v", summarizeFrame(f));
        }
        err = Ꮡsc.processFrame(f);
        if (err == nil) {
            return true;
        }
    }

    switch (err.type()) {
    case StreamError ev: {
        Ꮡsc.resetStream(ev);
        return true;
    }
    case goAwayFlowError ev: {
        Ꮡsc.goAway(ErrCodeFlowControl);
        return true;
    }
    case ConnectionError ev: {
        if (res.f != nil) {
            var id = res.f.Header().StreamID; if (id > sc.maxClientStreamID) {
                sc.maxClientStreamID = id;
            }
        }
        sc.logf("http2: server connection error from %v: %v", sc.conn.RemoteAddr(), ev);
        Ꮡsc.goAway((ErrCode)(uint32)ev);
        return true;
    }
    default: {
        var ev = err;
        if (res.err != nil) {
            sc.vlogf("http2: server closing client connection; error reading frame from client %s: %v", sc.conn.RemoteAddr(), err);
        } else {
            sc.logf("http2: server closing client connection: %v", err);
        }
        return false;
    }}
}

internal static error processFrame⁔(/*this*/ ж<serverConn> Ꮡsc, Frame f) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();

    if (!sc.sawFirstSettings) {
        var (_, ok) = f._<ж<SettingsFrame>>(ᐧ); if (!ok) {
            return Ꮡsc.countError("first_settings", (ConnectionError)(uint32)ErrCodeProtocol);
        }
        sc.sawFirstSettings = true;
    }

    if (sc.inGoAway && (sc.goAwayCode != ErrCodeNo || f.Header().StreamID > sc.maxClientStreamID)) {
        var (fΔ1, ok) = f._<ж<DataFrame>>(ᐧ); if (ok) {
            if (!sc.inflow.take(fΔ1.Length)) {
                return Ꮡsc.countError("data_flow", streamError(fΔ1.Header().StreamID, ErrCodeFlowControl));
            }
            Ꮡsc.sendWindowUpdate(nil, (nint)fΔ1.Length);
        }
        return default;
    }

    switch (f.type()) {
    case ж<SettingsFrame> fΔ2: {
        return Ꮡsc.processSettings(fΔ2);
    }
    case ж<MetaHeadersFrame> fΔ2: {
        return Ꮡsc.processHeaders(fΔ2);
    }
    case ж<WindowUpdateFrame> fΔ2: {
        return Ꮡsc.processWindowUpdate(fΔ2);
    }
    case ж<PingFrame> fΔ2: {
        return Ꮡsc.processPing(fΔ2);
    }
    case ж<DataFrame> fΔ2: {
        return Ꮡsc.processData(fΔ2);
    }
    case ж<RSTStreamFrame> fΔ2: {
        return Ꮡsc.processResetStream(fΔ2);
    }
    case ж<PriorityFrame> fΔ2: {
        return Ꮡsc.processPriority(fΔ2);
    }
    case ж<GoAwayFrame> fΔ2: {
        return Ꮡsc.processGoAway(fΔ2);
    }
    case ж<PushPromiseFrame> fΔ2: {
        return Ꮡsc.countError("push_promise", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    case ж<PriorityUpdateFrame> fΔ2: {
        return Ꮡsc.processPriorityUpdate(fΔ2);
    }
    default: {
        var fΔ2 = f;
        sc.vlogf("http2: server ignoring frame: %v", fΔ2.Header());
        return default;
    }}
}

internal static error processPing⁔(/*this*/ ж<serverConn> Ꮡsc, ж<PingFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();
    if (f.IsAck()) {
        if (sc.pingSent && sc.sentPingData == f.Data) {
            sc.pingSent = false;
            sc.readIdleTimer.Reset(sc.readIdleTimeout);
        }
        return default;
    }
    if (f.StreamID != 0) {
        return Ꮡsc.countError("ping_on_stream", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    Ꮡsc.writeFrame(new FrameWriteRequest(write: new writePingAck(Ꮡf)));
    return default;
}

internal static error processWindowUpdate⁔(/*this*/ ж<serverConn> Ꮡsc, ж<WindowUpdateFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();
    switch (ᐧ) {
    case {} when f.StreamID is not 0: {
        var (state, st) = sc.state(f.StreamID);
        if (state == stateIdle) {
            return Ꮡsc.countError("stream_idle", (ConnectionError)(uint32)ErrCodeProtocol);
        }
        if (st == nil) {
            return default;
        }
        if (!st.Ꮡflow.add((int32)f.Increment)) {
            return Ꮡsc.countError("bad_flow", streamError(f.StreamID, ErrCodeFlowControl));
        }
        break;
    }
    default: {
        if (!sc.flow.add((int32)f.Increment)) {
            return new goAwayFlowError();
        }
        break;
    }}

    Ꮡsc.scheduleFrameWrite();
    return default;
}

internal static partial error processResetStream⁔(/*this*/ ж<serverConn> Ꮡsc, ж<RSTStreamFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();

    var (state, st) = sc.state(f.StreamID);
    if (state == stateIdle) {
        return Ꮡsc.countError("reset_idle_stream", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    if (st != nil) {
        st.cancelCtx();
        Ꮡsc.closeStream(st, streamError(f.StreamID, f.ErrCode));
    }
    return default;
}

internal static partial void closeStream⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> Ꮡst, error err) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var st = ref Ꮡst.DerefOrNull();

    sc.serveG.check();
    if (st.state == stateIdle || st.state == stateClosed) {
        throw panic(fmt.Sprintf("invariant; can't close stream in state %v"u8, st.state));
    }
    st.state = stateClosed;
    if (st.readDeadline != nil) {
        st.readDeadline.Stop();
    }
    if (st.writeDeadline != nil) {
        st.writeDeadline.Stop();
    }
    if (st.isPushed()) {
        sc.curPushedStreams--;
    } else {
        sc.curClientStreams--;
    }
    delete(sc.streams, st.id);
    if (len(sc.streams) == 0) {
        sc.setConnState(Δhttp.StateIdle);
        if (sc.srv.IdleTimeout > 0 && sc.idleTimer != nil) {
            sc.idleTimer.Reset(sc.srv.IdleTimeout);
        }
        if (h1ServerKeepAlivesDisabled(sc.hs)) {
            Ꮡsc.startGracefulShutdownInternal();
        }
    }
    var p = st.body; if (p != nil) {
        Ꮡsc.sendWindowUpdate(nil, p.Len());

        p.CloseWithError(err);
    }
    var (e, ok) = err._<StreamError>(ᐧ); if (ok) {
        if (e.Cause != nil) {
            err = e.Cause;
        } else {
            err = errStreamClosed;
        }
    }
    st.closeErr = err;
    st.cancelCtx();
    st.cw.Close();
    sc.writeSched.CloseStream(st.id);
}

internal static error processSettings⁔(/*this*/ ж<serverConn> Ꮡsc, ж<SettingsFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();
    if (f.IsAck()) {
        sc.unackedSettings--;
        if (sc.unackedSettings < 0) {
            return Ꮡsc.countError("ack_mystery", (ConnectionError)(uint32)ErrCodeProtocol);
        }
        return default;
    }
    if (f.NumSettings() > 100 || f.HasDuplicates()) {
        return Ꮡsc.countError("settings_big_or_dups", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    {
        var err = f.ForeachSetting(Ꮡsc.processSetting); if (err != nil) {
            return err;
        }
    }
    sc.needToSendSettingsAck = true;
    Ꮡsc.scheduleFrameWrite();
    return default;
}

internal static error processSetting⁔(/*this*/ ж<serverConn> Ꮡsc, Setting s) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    var err = s.Valid(); if (err != nil) {
        return err;
    }
    if (VerboseLogs) {
        sc.vlogf("http2: server processing setting %v", s);
    }
    switch (s.ID) {
    case var ᴛ when ᴛ == SettingHeaderTableSize: {
        sc.hpackEncoder.SetMaxDynamicTableSize(s.Val);
        break;
    }
    case var ᴛ when ᴛ == SettingEnablePush: {
        sc.pushEnabled = s.Val != 0;
        break;
    }
    case var ᴛ when ᴛ == SettingMaxConcurrentStreams: {
        sc.clientMaxStreams = s.Val;
        break;
    }
    case var ᴛ when ᴛ == SettingInitialWindowSize: {
        return Ꮡsc.processSettingInitialWindowSize(s.Val);
    }
    case var ᴛ when ᴛ == SettingMaxFrameSize: {
        sc.maxFrameSize = (int32)s.Val;
        break;
    }
    case var ᴛ when ᴛ == SettingMaxHeaderListSize: {
        sc.peerMaxHeaderListSize = s.Val;
        break;
    }
    case var ᴛ when ᴛ == SettingEnableConnectProtocol: {
        break;
    }
    case var ᴛ when ᴛ == SettingNoRFC7540Priorities: {
        if (s.Val > 1) {
            return ((ConnectionError)(uint32)ErrCodeProtocol);
        }
        break;
    }
    default: {
        if (VerboseLogs) {
            sc.vlogf("http2: server ignoring unknown setting %v", s);
        }
        break;
    }}

    return default;
}

internal static error processSettingInitialWindowSize⁔(/*this*/ ж<serverConn> Ꮡsc, uint32 val) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();

    var old = sc.initialStreamSendWindowSize;
    sc.initialStreamSendWindowSize = (int32)val;
    var growth = (int32)val - old;
    foreach (var (_, st) in sc.streams) {
        if (!st.Ꮡflow.add(growth)) {
            return Ꮡsc.countError("setting_win_size", (ConnectionError)(uint32)ErrCodeFlowControl);
        }
    }
    return default;
}

internal static error processData⁔(/*this*/ ж<serverConn> Ꮡsc, ж<DataFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();
    var id = f.Header().StreamID;

    var data = f.Data();
    var (state, st) = sc.state(id);
    if (id == 0 || state == stateIdle) {
        return Ꮡsc.countError("data_on_idle", (ConnectionError)(uint32)ErrCodeProtocol);
    }

    if (st == nil || state != stateOpen || st.gotTrailerHeader || st.resetQueued) {
        if (!sc.inflow.take(f.Length)) {
            return Ꮡsc.countError("data_flow", streamError(id, ErrCodeFlowControl));
        }
        Ꮡsc.sendWindowUpdate(nil, (nint)f.Length);

        if (st != nil && st.resetQueued) {
            return default;
        }
        return Ꮡsc.countError("closed", streamError(id, ErrCodeStreamClosed));
    }
    if (st.body == nil) {
        throw panic("internal error: should have a body in this state");
    }

    if (st.declBodyBytes != -1 && st.bodyBytes + (int64)len(data) > st.declBodyBytes) {
        if (!sc.inflow.take(f.Length)) {
            return Ꮡsc.countError("data_flow", streamError(id, ErrCodeFlowControl));
        }
        Ꮡsc.sendWindowUpdate(nil, (nint)f.Length);

        var evalᴛ1 = fmt.Errorf("sender tried to send more than declared Content-Length of %d bytes"u8, st.declBodyBytes);
        st.body.CloseWithError(evalᴛ1);
        return Ꮡsc.countError("send_too_much", streamError(id, ErrCodeProtocol));
    }
    if (f.Length > 0) {
        if (!takeInflows(ref builtin.nonnil(ref sc).inflow, ref (st.Ꮡinflow).DerefOrNull(), f.Length)) {
            return Ꮡsc.countError("flow_on_data_length", streamError(id, ErrCodeFlowControl));
        }

        if (len(data) > 0) {
            st.bodyBytes += (int64)len(data);
            var (wrote, err) = st.body.Write(data);
            if (err != nil) {
                Ꮡsc.sendWindowUpdate(nil, (nint)f.Length - wrote);
                return default;
            }
            if (wrote != len(data)) {
                throw panic("internal error: bad Writer");
            }
        }

        var pad = (int32)f.Length - (int32)len(data);
        Ꮡsc.sendWindowUpdate32(nil, pad);
        Ꮡsc.sendWindowUpdate32(st, pad);
    }
    if (f.StreamEnded()) {
        st.endStream();
    }
    return default;
}

internal static error processGoAway⁔(/*this*/ ж<serverConn> Ꮡsc, ж<GoAwayFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();
    if (f.ErrCode != ErrCodeNo) {
        sc.logf("http2: received GOAWAY %+v, starting graceful shutdown", Ꮡf.OrTypedNil());
    } else {
        sc.vlogf("http2: received GOAWAY %+v, starting graceful shutdown", Ꮡf.OrTypedNil());
    }
    Ꮡsc.startGracefulShutdownInternal();
    sc.pushEnabled = false;
    return default;
}

internal static bool isPushed⁔(/*this*/ ref stream st) {
    return st.id % 2 == 0;
}

internal static void endStream⁔(/*this*/ ж<stream> Ꮡst) {
    ref var st = ref Ꮡst.DerefOrNull();

    var sc = st.sc;
    sc.serveG.check();

    if (st.declBodyBytes != -1 && st.declBodyBytes != st.bodyBytes) {
        var evalᴛ1 = fmt.Errorf("request declared a Content-Length of %d but only wrote %d bytes"u8,
            st.declBodyBytes, st.bodyBytes);
        st.body.CloseWithError(evalᴛ1);
    } else {
        st.body.closeWithErrorAndCode(io.EOF, Ꮡst.copyTrailersToHandlerRequest);
        st.body.CloseWithError(io.EOF);
    }
    st.state = stateHalfClosedRemote;
}

internal static void copyTrailersToHandlerRequest⁔(/*this*/ ref stream st) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    foreach (var (k, vv) in st.trailer) {
        var (_, ok) = st.reqTrailer[k, ꟷ]; if (ok) {
            st.reqTrailer[k] = vv;
        }
    }
}

internal static void onReadTimeout⁔(/*this*/ ref stream st) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    if (st.body != nil) {
        var evalᴛ1 = fmt.Errorf("%w"u8, os.ErrDeadlineExceeded);
        st.body.CloseWithError(evalᴛ1);
    }
}

internal static void onWriteTimeout⁔(/*this*/ ref stream st) {
    GoFrame.TakeDeferredCall(); // Go: a recover further down is not the deferred call's

    st.sc.writeFrameFromHandler(new FrameWriteRequest(write: new StreamError(
        StreamID: st.id,
        Code: ErrCodeInternal,
        Cause: os.ErrDeadlineExceeded
    )
    ));
}

internal static partial error processHeaders⁔(/*this*/ ж<serverConn> Ꮡsc, ж<MetaHeadersFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();
    var id = f.StreamID;
    if (id % 2 != 1) {
        return Ꮡsc.countError("headers_even", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    var stΔ1 = sc.streams[f.StreamID]; if (stΔ1 != nil) {
        if (stΔ1.resetQueued) {
            return default;
        }
        if (stΔ1.state == stateHalfClosedRemote) {
            return Ꮡsc.countError("headers_half_closed", streamError(id, ErrCodeStreamClosed));
        }
        return stΔ1.processTrailerHeaders(Ꮡf);
    }

    if (id <= sc.maxClientStreamID) {
        return Ꮡsc.countError("stream_went_down", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    sc.maxClientStreamID = id;

    if (sc.idleTimer != nil) {
        sc.idleTimer.Stop();
    }

    if (sc.curClientStreams + 1 > sc.advMaxStreams) {
        if (sc.unackedSettings == 0) {
            return Ꮡsc.countError("over_max_streams", streamError(id, ErrCodeProtocol));
        }
        return Ꮡsc.countError("over_max_streams_race", streamError(id, ErrCodeRefusedStream));
    }

    streamState initialState = stateOpen;
    if (f.StreamEnded()) {
        initialState = stateHalfClosedRemote;
    }

    var initialPriority = defaultRFC9218Priority(sc.priorityAware && !sc.hasIntermediary);
    var (_, ok) = sc.writeSched._<ж<priorityWriteSchedulerRFC9218>>(ᐧ); if (ok && !sc.hasIntermediary) {
        var (headerPriority, priorityAware, hasIntermediary) = f.rfc9218Priority(sc.priorityAware);
        initialPriority = headerPriority;
        sc.hasIntermediary = hasIntermediary;
        if (priorityAware) {
            sc.priorityAware = true;
        }
    }
    var st = Ꮡsc.newStream(id, 0, initialState, initialPriority);

    if (f.HasPriority()) {
        var errΔ1 = Ꮡsc.checkPriority(f.StreamID, f.Priority); if (errΔ1 != nil) {
            return errΔ1;
        }
        if (!sc.writeSchedIgnoresRFC7540()) {
            sc.writeSched.AdjustStream(st.id, f.Priority);
        }
    }

    var (rw, req, err) = Ꮡsc.newWriterAndRequest(st, Ꮡf);
    if (err != nil) {
        return err;
    }
    st.reqTrailer = req.Trailer;
    if (st.reqTrailer != nil) {
        st.trailer = new Δhttp.Header(0);
    }
    st.body = req.Body._<ж<requestBody>>().pipe;
    st.declBodyBytes = req.ContentLength;

    var handler = Ꮡsc.Value.handler.ServeHTTP;
    if (f.Truncated) {
        handler = handleHeaderListTooLong;
    } else if (checkValidHTTP2RequestHeaders(req.Header) is var errΔ2 && errΔ2 != nil) {
        handler = ((new400Handler(errΔ2)) is {} fnᴛ1 ? new Action<Δhttp.ResponseWriter, ж<Δhttp.Request>>(fnᴛ1) : null);
    }

    if (sc.hs.ReadTimeout > 0) {
        sc.conn.SetReadDeadline(new time.Time());
        st.readDeadline = time.AfterFunc(sc.hs.ReadTimeout, st.onReadTimeout);
    }

    return Ꮡsc.scheduleHandler(id, rw, req, handler);
}

internal static partial void upgradeRequest⁔(/*this*/ ж<serverConn> Ꮡsc, ж<Δhttp.Request> Ꮡreq) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    sc.serveG.check();
    var id = (uint32)1;
    sc.maxClientStreamID = id;
    var st = Ꮡsc.newStream(id, 0, stateHalfClosedRemote, defaultRFC9218Priority(sc.priorityAware && !sc.hasIntermediary));
    st.reqTrailer = req.Trailer;
    if (st.reqTrailer != nil) {
        st.trailer = new Δhttp.Header(0);
    }
    var rw = Ꮡsc.newResponseWriter(st, Ꮡreq);

    if (sc.hs.ReadTimeout > 0) {
        sc.conn.SetReadDeadline(new time.Time());
    }

    sc.curHandlers++;
    goǃ(Ꮡsc.runHandler, rw, Ꮡreq, Ꮡsc.Value.handler.ServeHTTP);
}

internal static error processTrailerHeaders⁔(/*this*/ ж<stream> Ꮡst, ж<MetaHeadersFrame> Ꮡf) {
    ref var st = ref Ꮡst.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var sc = st.sc;
    sc.serveG.check();
    if (st.gotTrailerHeader) {
        return sc.countError("dup_trailers", (ConnectionError)(uint32)ErrCodeProtocol);
    }
    st.gotTrailerHeader = true;
    if (!f.StreamEnded()) {
        return sc.countError("trailers_not_ended", streamError(st.id, ErrCodeProtocol));
    }

    if (len(f.PseudoFields()) > 0) {
        return sc.countError("trailers_pseudo", streamError(st.id, ErrCodeProtocol));
    }
    if (st.trailer != nil) {
        foreach (var (_, hf) in range(f.RegularFields())) {
            @string key = sc.canonicalHeader(hf.Name);
            if (!httpguts.ValidTrailerHeader(key)) {
                return sc.countError("trailers_bogus", streamError(st.id, ErrCodeProtocol));
            }
            st.trailer[key] = append(st.trailer[key], hf.Value);
        }
    }
    Ꮡst.endStream();
    return default;
}

internal static error checkPriority⁔(/*this*/ ж<serverConn> Ꮡsc, uint32 streamID, PriorityParam p) {
    if (streamID == p.StreamDep) {
        return Ꮡsc.countError("priority", streamError(streamID, ErrCodeProtocol));
    }
    return default;
}

internal static partial error processPriority⁔(/*this*/ ж<serverConn> Ꮡsc, ж<PriorityFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    var err = Ꮡsc.checkPriority(f.StreamID, f.PriorityParam); if (err != nil) {
        return err;
    }
    if (sc.writeSchedIgnoresRFC7540()) {
        return default;
    }
    sc.writeSched.AdjustStream(f.StreamID, f.PriorityParam);
    return default;
}

internal static partial error processPriorityUpdate⁔(/*this*/ ж<serverConn> Ꮡsc, ж<PriorityUpdateFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.priorityAware = true;
    var (_, okΔ1) = sc.writeSched._<ж<priorityWriteSchedulerRFC9218>>(ᐧ); if (!okΔ1) {
        return default;
    }
    var (p, ok) = parseRFC9218Priority(f.Priority, sc.priorityAware);
    if (!ok) {
        return Ꮡsc.countError("unparsable_priority_update", streamError(f.PrioritizedStreamID, ErrCodeProtocol));
    }
    sc.writeSched.AdjustStream(f.PrioritizedStreamID, p);
    return default;
}

internal static partial ж<stream> newStream⁔(/*this*/ ж<serverConn> Ꮡsc, uint32 id, uint32 pusherID, streamState state, PriorityParam priority) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    if (id == 0) {
        throw panic("internal error: cannot create stream with id 0");
    }

    var (ctx, cancelCtx) = context.WithCancel(sc.baseCtx);
    var st = Ꮡ(new stream(
        sc: Ꮡsc,
        id: id,
        state: state,
        ctx: ctx,
        cancelCtx: (cancelCtx is {} fnᴛ1 ? new Action(fnᴛ1) : null)
    ));
    st.Ꮡcw.Init();
    st.flow.conn = Ꮡsc.Ꮡflow;
    st.Ꮡflow.add(sc.initialStreamSendWindowSize);
    st.Ꮡinflow.init(sc.initialStreamRecvWindowSize);
    if (sc.hs.WriteTimeout > 0) {
        st.writeDeadline = time.AfterFunc(sc.hs.WriteTimeout, st.onWriteTimeout);
    }

    sc.streams[id] = st;
    sc.writeSched.OpenStream(st.id, new OpenStreamOptions(PusherID: pusherID, priority: priority));
    if (st.isPushed()) {
        sc.curPushedStreams++;
    } else {
        sc.curClientStreams++;
    }
    if (sc.curOpenStreams() == 1) {
        sc.setConnState(Δhttp.StateActive);
    }

    return st;
}

internal static (ж<responseWriter>, ж<Δhttp.Request>, error) newWriterAndRequest⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> st, ж<MetaHeadersFrame> Ꮡf) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var f = ref Ꮡf.DerefOrNull();

    sc.serveG.check();

    var rp = new httpcommon.ServerRequestParam(
        Method: f.PseudoValue("method"),
        Scheme: f.PseudoValue("scheme"),
        Authority: f.PseudoValue("authority"),
        Path: f.PseudoValue("path"),
        Protocol: f.PseudoValue("protocol")
    );

    if (disableExtendedConnectProtocol && rp.Protocol != ""u8) {
        return (default, default, Ꮡsc.countError("bad_connect", streamError(f.StreamID, ErrCodeProtocol)));
    }

    var isConnect = rp.Method == "CONNECT"u8;
    if (isConnect) {
        if (rp.Protocol == ""u8 && (rp.Path != ""u8 || rp.Scheme != ""u8 || rp.Authority == ""u8)) {
            return (default, default, Ꮡsc.countError("bad_connect", streamError(f.StreamID, ErrCodeProtocol)));
        }
    } else if (rp.Method == ""u8 || rp.Path == ""u8 || (rp.Scheme != "https"u8 && rp.Scheme != "http"u8)) {
        return (default, default, Ꮡsc.countError("bad_path_method", streamError(f.StreamID, ErrCodeProtocol)));
    }

    var header = new Δhttp.Header(0);
    rp.Header = header;
    foreach (var (_, hf) in range(f.RegularFields())) {
        header.Add(sc.canonicalHeader(hf.Name), hf.Value);
    }
    if (rp.Authority == ""u8) {
        rp.Authority = header.Get("Host");
    }
    if (rp.Protocol != ""u8) {
        header.Set(":protocol", rp.Protocol);
    }

    var (rw, req, err) = Ꮡsc.newWriterAndRequestNoBody(st, rp);
    if (err != nil) {
        return (default, default, err);
    }
    var bodyOpen = !f.StreamEnded();
    if (bodyOpen) {
        var (vv, ok) = rp.Header["Content-Length", ꟷ]; if (ok) {
            var (cl, errΔ1) = strconv.ParseUint(vv[0], 10, 63); if (errΔ1 == nil) {
                req.ContentLength = (int64)cl;
            } else {
                req.ContentLength = 0;
            }
        } else {
            req.ContentLength = -1;
        }
        req.Body._<ж<requestBody>>().pipe = Ꮡ(new pipe(
            b: new dataBufferжpipeBuffer(Ꮡ(new dataBuffer(expected: req.ContentLength)))
        ));
    }
    return (rw, req, default);
}

internal static (ж<responseWriter>, ж<Δhttp.Request>, error) newWriterAndRequestNoBody⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> Ꮡst, httpcommon.ServerRequestParam rp) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var st = ref Ꮡst.DerefOrNull();

    sc.serveG.check();

    ж<tls.ConnectionState> tlsState = default;
    if (rp.Scheme == "https"u8) {
        tlsState = sc.tlsState;
    }

    var res = httpcommon.NewServerRequest(rp);
    if (res.InvalidReason != ""u8) {
        return (default, default, Ꮡsc.countError(res.InvalidReason, streamError(st.id, ErrCodeProtocol)));
    }

    var body = Ꮡ(new requestBody(
        conn: Ꮡsc,
        stream: Ꮡst,
        needsContinue: res.NeedsContinue
    ));
    var req = (Ꮡ(new Δhttp.Request(
        Method: rp.Method,
        URL: res.URL,
        RemoteAddr: sc.remoteAddrStr,
        Header: rp.Header,
        RequestURI: res.RequestURI,
        Proto: "HTTP/2.0",
        ProtoMajor: 2,
        ProtoMinor: 0,
        TLS: tlsState,
        Host: rp.Authority,
        Body: new requestBodyжReadCloser(body),
        Trailer: res.Trailer
    ))).WithContext(st.ctx);
    var rw = Ꮡsc.newResponseWriter(Ꮡst, req);
    return (rw, req, default);
}

internal static ж<responseWriter> newResponseWriter⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> st, ж<Δhttp.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var rws = ᏑresponseWriterStatePool.Get()._<ж<responseWriterState>>();
    var bwSave = rws.bw;
    rws.Value = new responseWriterState();
    rws.conn = Ꮡsc;
    rws.bw = bwSave;
    rws.bw.Reset(new chunkWriter(rws));
    rws.stream = st;
    rws.req = Ꮡreq;
    return Ꮡ(new responseWriter(rws: rws));
}

partial struct unstartedHandler {
    internal uint32 streamID;
    internal ж<responseWriter> rw;
    internal ж<Δhttp.Request> req;
    internal Action<Δhttp.ResponseWriter, ж<Δhttp.Request>> handler;
}

internal static partial error scheduleHandler⁔(/*this*/ ж<serverConn> Ꮡsc, uint32 streamID, ж<responseWriter> rw, ж<Δhttp.Request> req, Action<Δhttp.ResponseWriter, ж<Δhttp.Request>> handler) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    var maxHandlers = sc.advMaxStreams;
    if (sc.curHandlers < maxHandlers) {
        sc.curHandlers++;
        goǃ(Ꮡsc.runHandler, rw, req, handler);
        return default;
    }
    if (len(sc.unstartedHandlers) > (nint)(4 * sc.advMaxStreams)) {
        return Ꮡsc.countError("too_many_early_resets", (ConnectionError)(uint32)ErrCodeEnhanceYourCalm);
    }
    sc.unstartedHandlers = append(sc.unstartedHandlers, new unstartedHandler(
        streamID: streamID,
        rw: rw,
        req: req,
        handler: handler
    ));
    return default;
}

internal static partial void handlerDone⁔(/*this*/ ж<serverConn> Ꮡsc) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    sc.serveG.check();
    sc.curHandlers--;
    nint i = 0;
    var maxHandlers = sc.advMaxStreams;
    for (; i < len(sc.unstartedHandlers); i++) {
        ref var u = ref heap<unstartedHandler>(sc.unstartedHandlers[i], out var Ꮡu);
        if (sc.streams[u.streamID] == nil) {
            continue;
        }
        if (sc.curHandlers >= maxHandlers) {
            break;
        }
        sc.curHandlers++;
        goǃ(Ꮡsc.runHandler, u.rw, u.req, u.handler);
        sc.unstartedHandlers[i] = new unstartedHandler();
    }
    sc.unstartedHandlers = sc.unstartedHandlers.slice(i);
    if (len(sc.unstartedHandlers) == 0) {
        sc.unstartedHandlers = default;
    }
}

internal static void runHandler⁔(/*this*/ ж<serverConn> Ꮡsc, ж<responseWriter> rw, ж<Δhttp.Request> req, Action<Δhttp.ResponseWriter, ж<Δhttp.Request>> handler) { GoFrame ᒐ = default; try {
    defer(Ꮡsc.sendServeMsg, handlerDoneMsg.OrTypedNil(), ref ᒐ);
    var didPanic = true;
    defer([MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*serverConn).runHandler.func1")] () => {
        rw.Value.rws.stream.cancelCtx();
        if (req.Value.MultipartForm != nil) {
            req.Value.MultipartForm.RemoveAll();
        }
        if (didPanic) {
            var e = recover();
            Ꮡsc.writeFrameFromHandler(new FrameWriteRequest(
                write: new handlerPanicRST(rw.Value.rws.stream.id),
                stream: rw.Value.rws.stream
            ));
            if (e != nil && !AreEqual(e, Δhttp.ErrAbortHandler)) {
                const nint size = /* 64 << 10 */ 65536;
                var buf = new slice<byte>(size);
                buf = buf.slice(0, runtime.Stack(buf, false));
                Ꮡsc.logf("http2: panic serving %v: %v\n%s", Ꮡsc.Value.conn.RemoteAddr(), e, buf);
            }
            return;
        }
        rw.handlerDone();
    }, ref ᒐ);
    handler(new responseWriterжResponseWriter(rw), req);
    didPanic = false;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void handleHeaderListTooLong(Δhttp.ResponseWriter w, ж<Δhttp.Request> r) {
    const nint statusRequestHeaderFieldsTooLarge = 431;
    w.WriteHeader(statusRequestHeaderFieldsTooLarge);
    io.WriteString(http_ResponseWriterᴠWriter.ᐧFrom(w), "<h1>HTTP Error 431</h1><p>Request Header Field(s) Too Large</p>");
}

internal static error writeHeaders⁔(/*this*/ ref serverConn sc, ж<stream> Ꮡst, ж<writeResHeaders> ᏑheaderData) {
    ref var st = ref Ꮡst.DerefOrNull();
    ref var headerData = ref ᏑheaderData.DerefOrNull();

    sc.serveG.checkNotOn();
    channel<error> errc = default;
    if (headerData.h != nil) {
        errc = sc.srv.state.getErrChan();
    }
    {
        var err = sc.writeFrameFromHandler(new FrameWriteRequest(
            write: new writeResHeadersжwriteFramer(ᏑheaderData),
            stream: Ꮡst,
            done: errc
        )); if (err != nil) {
            return err;
        }
    }
    if (errc != nil) {
        var errcᴛ1 = errc;
        var selᴛ23 = sc.doneServing;
        var selᴛ24 = st.cw;
        switch (select(ᐸꟷ(errcᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ23, ꓸꓸꓸ), ᐸꟷ<EmptyStruct>(selᴛ24, ꓸꓸꓸ))) {
        case 0 when errcᴛ1.ꟷᐳ(out var err): {
            sc.srv.state.putErrChan(errc);
            return err;
        }
        case 1 when selᴛ23.ꟷᐳ(out _): {
            return errClientDisconnected;
        }
        case 2 when selᴛ24.ꟷᐳ(out _): {
            return errStreamClosed;
        }}
        return default;
    }
    return default;
}

internal static void write100ContinueHeaders⁔(/*this*/ ref serverConn sc, ж<stream> Ꮡst) {
    ref var st = ref Ꮡst.DerefOrNull();

    sc.writeFrameFromHandler(new FrameWriteRequest(
        write: new write100ContinueHeadersFrame(st.id),
        stream: Ꮡst
    ));
}

partial struct bodyReadMsg {
    internal ж<stream> st;
    internal nint n;
}

internal static void noteBodyReadFromHandler⁔(/*this*/ ref serverConn sc, ж<stream> st, nint n, error err) {
    sc.serveG.checkNotOn();
    if (n > 0) {
        var selᴛ25 = sc.bodyReadCh.ᐸꟷ(new bodyReadMsg(st, n), ꓸꓸꓸ);
        var selᴛ26 = sc.doneServing;
        switch (select(selᴛ25, ᐸꟷ(selᴛ26, ꓸꓸꓸ))) {
        case 0: {
            break;
        }
        case 1 when selᴛ26.ꟷᐳ(out _): {
            break;
        }}
    }
}

internal static void noteBodyRead⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> Ꮡst, nint n) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var st = ref Ꮡst.DerefOrNull();

    sc.serveG.check();
    Ꮡsc.sendWindowUpdate(nil, n);
    if (st.state != stateHalfClosedRemote && st.state != stateClosed) {
        Ꮡsc.sendWindowUpdate(Ꮡst, n);
    }
}

internal static void sendWindowUpdate32⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> st, int32 n) {
    Ꮡsc.sendWindowUpdate(st, (nint)n);
}

internal static void sendWindowUpdate⁔(/*this*/ ж<serverConn> Ꮡsc, ж<stream> Ꮡst, nint n) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var st = ref Ꮡst.DerefOrNull();

    sc.serveG.check();
    uint32 streamID = default;
    int32 send = default;
    if (Ꮡst == nil) {
        send = sc.inflow.add(n);
    } else {
        streamID = st.id;
        send = st.inflow.add(n);
    }
    if (send == 0) {
        return;
    }
    Ꮡsc.writeFrame(new FrameWriteRequest(
        write: new writeWindowUpdate(streamID: streamID, n: (uint32)send),
        stream: Ꮡst
    ));
}

partial struct requestBody {
    internal incomparable _;
    internal ж<stream> stream;
    internal ж<serverConn> conn;
    internal sync.Once closeOnce;
    internal bool sawEOF;
    internal ж<pipe> pipe;
    internal bool needsContinue;
}

internal static error Close⁔(/*this*/ ж<requestBody> Ꮡb) {
    Ꮡb.ᏑcloseOnce.Do([GoFunc("(*requestBody).Close.func1")] () => {
        if (Ꮡb.Value.pipe != nil) {
            Ꮡb.Value.pipe.BreakWithError(errClosedBody);
        }
    });
    return default;
}

internal static (nint n, error err) Read⁔(/*this*/ ref requestBody b, slice<byte> p) {
    nint n = default;
    error err = default;

    if (b.needsContinue) {
        b.needsContinue = false;
        b.conn.write100ContinueHeaders(b.stream);
    }
    if (b.pipe == nil || b.sawEOF) {
        return (0, io.EOF);
    }
    (n, err) = b.pipe.Read(p);
    if (AreEqual(err, io.EOF)) {
        b.sawEOF = true;
    }
    if (b.conn == nil) {
        return (n, err);
    }
    b.conn.noteBodyReadFromHandler(b.stream, n, err);
    return (n, err);
}

partial struct responseWriter {
    internal ж<responseWriterState> rws;
}

internal static Δhttp.CloseNotifier _ᴛ3ʗ = new responseWriterжCloseNotifier(((ж<responseWriter>)nil));
internal static Δhttp.Flusher _ᴛ4ʗ = new responseWriterжFlusher(((ж<responseWriter>)nil));
internal static stringWriter _ᴛ5ʗ = new responseWriterжstringWriter(((ж<responseWriter>)nil));

partial struct responseWriterState {
    internal ж<stream> stream;
    internal ж<Δhttp.Request> req;
    internal ж<serverConn> conn;
    internal ж<bufio.Writer> bw;
    internal Δhttp.Header handlerHeader;
    internal Δhttp.Header snapHeader;
    internal slice<@string> trailers;
    internal nint status;
    internal bool wroteHeader;
    internal bool sentHeader;
    internal bool handlerDone;
    internal int64 sentContentLen;
    internal int64 wroteBytes;
    internal sync.Mutex closeNotifierMu;
    internal channel<bool> closeNotifierCh;
}

partial struct chunkWriter {
    internal ж<responseWriterState> rws;
}

internal static (nint n, error err) Write⁔(/*this*/ chunkWriter cw, slice<byte> p) {
    nint n = default;
    error err = default;

    (n, err) = cw.rws.writeChunk(p);
    if (AreEqual(err, errStreamClosed)) {
        err = cw.rws.stream.closeErr;
    }
    return (n, err);
}

internal static bool hasTrailers⁔(/*this*/ ref responseWriterState rws) { return len(rws.trailers) > 0; }

internal static bool hasNonemptyTrailers⁔(/*this*/ ref responseWriterState rws) {
    foreach (var (_, trailer) in range(rws.trailers)) {
        var (_, ok) = rws.handlerHeader[trailer, ꟷ]; if (ok) {
            return true;
        }
    }
    return false;
}

internal static void declareTrailer⁔(/*this*/ ref responseWriterState rws, @string k) {
    k = Δhttp.CanonicalHeaderKey(k);
    if (!httpguts.ValidTrailerHeader(k)) {
        rws.conn.logf("ignoring invalid trailer %q", k);
        return;
    }
    if (!strSliceContains(rws.trailers, k)) {
        rws.trailers = append(rws.trailers, k);
    }
}

internal static (nint n, error err) writeChunk⁔(/*this*/ ж<responseWriterState> Ꮡrws, slice<byte> p) {
    error err = default;
    ref var rws = ref Ꮡrws.DerefOrNull();

    if (!rws.wroteHeader) {
        rws.writeHeader(200);
    }

    if (rws.handlerDone) {
        rws.promoteUndeclaredTrailers();
    }

    var isHeadResp = rws.req.Method == "HEAD"u8;
    if (!rws.sentHeader) {
        rws.sentHeader = true;
        ref var ctype = ref heap(new @string(), out var Ꮡctype);
        ref var clen = ref heap(new @string(), out var Ꮡclen);
        clen = rws.snapHeader.Get("Content-Length"); if (clen != ""u8) {
            rws.snapHeader.Del("Content-Length");
            var (cl, errΔ1) = strconv.ParseUint(clen, 10, 63); if (errΔ1 == nil) {
                rws.sentContentLen = (int64)cl;
            } else {
                clen = "";
            }
        }
        var (_, hasContentLength) = rws.snapHeader["Content-Length", ꟷ];
        if (!hasContentLength && clen == ""u8 && rws.handlerDone && bodyAllowedForStatus(rws.status) && (len(p) > 0 || !isHeadResp)) {
            clen = strconv.Itoa(len(p));
        }
        var (_, hasContentType) = rws.snapHeader["Content-Type", ꟷ];
        @string ce = rws.snapHeader.Get("Content-Encoding");
        var hasCE = len(ce) > 0;
        if (!hasCE && !hasContentType && bodyAllowedForStatus(rws.status) && len(p) > 0) {
            ctype = Δhttp.DetectContentType(p);
        }
        ref var date = ref heap(new @string(), out var Ꮡdate);
        if (rws.snapHeader["Date", ꟷ] is not (_, true)) {
            date = time.Now().UTC().Format(Δhttp.TimeFormat);
        }

        foreach (var (_, v) in range(rws.snapHeader["Trailer"])) {
            foreachHeaderElement(v, Ꮡrws.declareTrailer);
        }

        if (rws.snapHeader["Connection", ꟷ] is (_, true)) {
            @string v = rws.snapHeader.Get("Connection");
            delete(rws.snapHeader, "Connection"u8);
            if (v == "close"u8) {
                rws.conn.startGracefulShutdown();
            }
        }

        ref var endStreamΔ1 = ref heap<bool>((rws.handlerDone && !rws.hasTrailers() && len(p) == 0) || isHeadResp, out var ᏑendStreamΔ1);
        err = rws.conn.writeHeaders(rws.stream, Ꮡ(new writeResHeaders(
            streamID: rws.stream.id,
            httpResCode: rws.status,
            h: rws.snapHeader,
            endStream: endStreamΔ1,
            contentType: ctype,
            contentLength: clen,
            date: date
        )));
        if (err != nil) {
            return (0, err);
        }
        if (endStreamΔ1) {
            return (0, default);
        }
    }
    if (isHeadResp) {
        return (len(p), default);
    }
    if (len(p) == 0 && !rws.handlerDone) {
        return (0, default);
    }

    var hasNonemptyTrailers = rws.hasNonemptyTrailers();
    var endStream = rws.handlerDone && !hasNonemptyTrailers;
    if (len(p) > 0 || endStream) {
        var errΔ2 = rws.conn.writeDataFromHandler(rws.stream, p, endStream); if (errΔ2 != nil) {
            return (0, errΔ2);
        }
    }

    if (rws.handlerDone && hasNonemptyTrailers) {
        err = rws.conn.writeHeaders(rws.stream, Ꮡ(new writeResHeaders(
            streamID: rws.stream.id,
            h: rws.handlerHeader,
            trailers: rws.trailers,
            endStream: true
        )));
        return (len(p), err);
    }
    return (len(p), default);
}

internal static void promoteUndeclaredTrailers⁔(/*this*/ ref responseWriterState rws) {
    foreach (var (k, vv) in rws.handlerHeader) {
        if (!strings.HasPrefix(k, TrailerPrefix)) {
            continue;
        }
        @string trailerKey = strings.TrimPrefix(k, TrailerPrefix);
        rws.declareTrailer(trailerKey);
        var evalᴛ1 = Δhttp.CanonicalHeaderKey(trailerKey);
        rws.handlerHeader[evalᴛ1] = vv;
    }

    if (len(rws.trailers) > 1) {
        var sorter = ᏑsorterPool.Get()._<ж<sorter>>();
        sorter.SortStrings(rws.trailers);
        ᏑsorterPool.Put(sorter.OrTypedNil());
    }
}

internal static error SetReadDeadline⁔(/*this*/ ref responseWriter w, time.Time deadline) {
    var st = w.rws.stream;
    if (!deadline.IsZero() && deadline.Before(time.Now())) {
        st.onReadTimeout();
        return default;
    }
    var deadlineʗ1 = deadline;
    var stʗ1 = st;
    w.rws.conn.sendServeMsg([GoFunc("(*responseWriter).SetReadDeadline.func1")] (ж<serverConn> sc) => {
        if (stʗ1.readDeadline != nil) {
            if (!stʗ1.readDeadline.Stop()) {
                return;
            }
        }
        if (deadlineʗ1.IsZero()) {
            stʗ1.readDeadline = default;
        } else if (stʗ1.readDeadline == nil) {
            stʗ1.readDeadline = time.AfterFunc(deadlineʗ1.Sub(time.Now()), stʗ1.onReadTimeout);
        } else {
            var evalᴛ1 = time.Now();
            var evalᴛ2 = deadlineʗ1.Sub(evalᴛ1);
            stʗ1.readDeadline.Reset(evalᴛ2);
        }
    });
    return default;
}

internal static error SetWriteDeadline⁔(/*this*/ ref responseWriter w, time.Time deadline) {
    var st = w.rws.stream;
    if (!deadline.IsZero() && deadline.Before(time.Now())) {
        st.onWriteTimeout();
        return default;
    }
    var deadlineʗ1 = deadline;
    var stʗ1 = st;
    w.rws.conn.sendServeMsg([GoFunc("(*responseWriter).SetWriteDeadline.func1")] (ж<serverConn> sc) => {
        if (stʗ1.writeDeadline != nil) {
            if (!stʗ1.writeDeadline.Stop()) {
                return;
            }
        }
        if (deadlineʗ1.IsZero()) {
            stʗ1.writeDeadline = default;
        } else if (stʗ1.writeDeadline == nil) {
            stʗ1.writeDeadline = time.AfterFunc(deadlineʗ1.Sub(time.Now()), stʗ1.onWriteTimeout);
        } else {
            var evalᴛ1 = time.Now();
            var evalᴛ2 = deadlineʗ1.Sub(evalᴛ1);
            stʗ1.writeDeadline.Reset(evalᴛ2);
        }
    });
    return default;
}

internal static error EnableFullDuplex⁔(/*this*/ ref responseWriter w) {
    return default;
}

internal static void Flush⁔(/*this*/ ref responseWriter w) {
    w.FlushError();
}

internal static error FlushError⁔(/*this*/ ref responseWriter w) {
    var rws = w.rws;
    if (rws == nil) {
        throw panic("Header called after Handler finished");
    }
    error err = default;
    if (rws.bw.Buffered() > 0) {
        err = rws.bw.Flush();
    } else {
        (_, err) = new chunkWriter(rws).Write(default);
        if (err == nil) {
            var selᴛ27 = rws.stream.cw;
            switch (builtin.trySelect(ᐸꟷ<EmptyStruct>(selᴛ27, ꓸꓸꓸ))) {
            case 0 when selᴛ27.ꟷᐳ(out _): {
                err = rws.stream.closeErr;
                break;
            }
            default: {
                break;
            }}
        }
    }
    return err;
}

internal static partial /*<-*/channel<bool> CloseNotify⁔(/*this*/ ref responseWriter w) {
    var rws = w.rws;
    if (rws == nil) {
        throw panic("CloseNotify called after Handler finished");
    }
    rws.ᏑcloseNotifierMu.Lock();
    var ch = rws.closeNotifierCh;
    if (ch == nil) {
        ch = new channel<bool>(1);
        rws.closeNotifierCh = ch;
        var cw = rws.stream.cw;
        var chʗ1 = ch;
        var cwʗ1 = cw;
        goǃ([GoFunc("(*responseWriter).CloseNotify.func1")] () => {
            cwʗ1.Wait();
            chʗ1.ᐸꟷ(true);
        });
    }
    rws.ᏑcloseNotifierMu.Unlock();
    return ch.AsRecvOnly();
}

internal static Δhttp.Header Header⁔(/*this*/ ref responseWriter w) {
    var rws = w.rws;
    if (rws == nil) {
        throw panic("Header called after Handler finished");
    }
    if (rws.handlerHeader == nil) {
        rws.handlerHeader = new Δhttp.Header(0);
    }
    return rws.handlerHeader;
}

internal static void checkWriteHeaderCode(nint code) {
    if (code < 100 || code > 999) {
        throw panic(fmt.Sprintf("invalid WriteHeader code %v"u8, code));
    }
}

internal static void WriteHeader⁔(/*this*/ ref responseWriter w, nint code) {
    var rws = w.rws;
    if (rws == nil) {
        throw panic("WriteHeader called after Handler finished");
    }
    rws.writeHeader(code);
}

internal static void writeHeader⁔(/*this*/ ref responseWriterState rws, nint code) {
    if (rws.wroteHeader) {
        return;
    }

    checkWriteHeaderCode(code);

    if (code >= 100 && code <= 199) {
        var h = rws.handlerHeader;

        var (_, cl) = h["Content-Length", ꟷ];
        var (_, te) = h["Transfer-Encoding", ꟷ];
        if (cl || te) {
            h = h.Clone();
            h.Del("Content-Length");
            h.Del("Transfer-Encoding");
        }

        var evalᴛ1 = rws.handlerDone && !rws.hasTrailers();
        rws.conn.writeHeaders(rws.stream, Ꮡ(new writeResHeaders(
            streamID: rws.stream.id,
            httpResCode: code,
            h: h,
            endStream: evalᴛ1
        )));

        return;
    }

    rws.wroteHeader = true;
    rws.status = code;
    if (len(rws.handlerHeader) > 0) {
        rws.snapHeader = cloneHeader(rws.handlerHeader);
    }
}

internal static Δhttp.Header cloneHeader(Δhttp.Header h) {
    var h2 = new Δhttp.Header(len(h));
    foreach (var (k, vv) in h) {
        var vv2 = new slice<@string>(len(vv));
        copy(vv2, vv);
        h2[k] = vv2;
    }
    return h2;
}

internal static (nint n, error err) Write⁔(/*this*/ ref responseWriter w, slice<byte> p) {
    return w.write(len(p), p, "");
}

internal static (nint n, error err) WriteString⁔(/*this*/ ref responseWriter w, @string s) {
    return w.write(len(s), default, s);
}

internal static (nint n, error err) write⁔(/*this*/ ref responseWriter w, nint lenData, slice<byte> dataB, @string dataS) {
    var rws = w.rws;
    if (rws == nil) {
        throw panic("Write called after Handler finished");
    }
    if (!rws.wroteHeader) {
        w.WriteHeader(200);
    }
    if (!bodyAllowedForStatus(rws.status)) {
        return (0, Δhttp.ErrBodyNotAllowed);
    }
    rws.wroteBytes += (int64)len(dataB) + (int64)len(dataS);
    if (rws.sentContentLen != 0 && rws.wroteBytes > rws.sentContentLen) {
        return (0, errors.New("http2: handler wrote more than declared Content-Length"));
    }

    if (dataB != nil) {
        return rws.bw.Write(dataB);
    } else {
        return rws.bw.WriteString(dataS);
    }
}

internal static void handlerDone⁔(/*this*/ ref responseWriter w) {
    var rws = w.rws;
    rws.handlerDone = true;
    w.Flush();
    w.rws = default;
    ᏑresponseWriterStatePool.Put(rws.OrTypedNil());
}

internal static Δhttp.Pusher _ᴛ6ʗ = new responseWriterжPusher(((ж<responseWriter>)nil));

internal static error Push⁔(/*this*/ ref responseWriter w, @string target, ж<Δhttp.PushOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    var st = w.rws.stream;
    var sc = st.sc;
    sc.serveG.checkNotOn();

    if (st.isPushed()) {
        return ErrRecursivePush;
    }

    if (Ꮡopts == nil) {
        Ꮡopts = @new<Δhttp.PushOptions>(); opts = ref Ꮡopts.DerefOrNull();
    }

    if (opts.Method == ""u8) {
        opts.Method = "GET";
    }
    if (opts.Header == nil) {
        opts.Header = new Δhttp.Header(new map<@string, slice<@string>>{});
    }
    @string wantScheme = "http";
    if (w.rws.req.TLS != nil) {
        wantScheme = "https";
    }

    var (u, err) = url.Parse(target);
    if (err != nil) {
        return err;
    }
    if (u.Scheme == ""u8) {
        if (!strings.HasPrefix(target, "/")) {
            return fmt.Errorf("target must be an absolute URL or an absolute path: %q"u8, target);
        }
        u.Scheme = wantScheme;
        u.Host = w.rws.req.Host;
    } else {
        if (u.Scheme != wantScheme) {
            return fmt.Errorf("cannot push URL with scheme %q from request with scheme %q"u8, u.Scheme, wantScheme);
        }
        if (u.Host == ""u8) {
            return errors.New("URL must have a host");
        }
    }
    foreach (var (k, _) in opts.Header) {
        if (strings.HasPrefix(k, ":")) {
            return fmt.Errorf("promised request headers cannot include pseudo header %q"u8, k);
        }
        if (asciiEqualFold(k, "content-length") || asciiEqualFold(k, "content-encoding") || asciiEqualFold(k, "trailer") || asciiEqualFold(k, "te") || asciiEqualFold(k, "expect") || asciiEqualFold(k, "host")) {
            return fmt.Errorf("promised request headers cannot include %q"u8, k);
        }
    }
    var errΔ1 = checkValidHTTP2RequestHeaders(opts.Header); if (errΔ1 != nil) {
        return errΔ1;
    }

    if (opts.Method != "GET"u8 && opts.Method != "HEAD"u8) {
        return fmt.Errorf("method %q must be GET or HEAD"u8, opts.Method);
    }

    var evalᴛ1 = cloneHeader(opts.Header);
    var evalᴛ2 = sc.srv.state.getErrChan();
    var msg = Ꮡ(new startPushRequest(
        parent: st,
        method: opts.Method,
        url: u,
        header: evalᴛ1,
        done: evalᴛ2
    ));

    var selᴛ28 = sc.doneServing;
    var selᴛ29 = st.cw;
    var selᴛ30 = sc.serveMsgCh.ᐸꟷ(msg.OrTypedNil(), ꓸꓸꓸ);
    switch (select(ᐸꟷ(selᴛ28, ꓸꓸꓸ), ᐸꟷ<EmptyStruct>(selᴛ29, ꓸꓸꓸ), selᴛ30)) {
    case 0 when selᴛ28.ꟷᐳ(out _): {
        return errClientDisconnected;
    }
    case 1 when selᴛ29.ꟷᐳ(out _): {
        return errStreamClosed;
    }
    case 2: {
        break;
    }}

    var selᴛ31 = sc.doneServing;
    var selᴛ32 = st.cw;
    var selᴛ33 = msg.done;
    switch (select(ᐸꟷ(selᴛ31, ꓸꓸꓸ), ᐸꟷ<EmptyStruct>(selᴛ32, ꓸꓸꓸ), ᐸꟷ(selᴛ33, ꓸꓸꓸ))) {
    case 0 when selᴛ31.ꟷᐳ(out _): {
        return errClientDisconnected;
    }
    case 1 when selᴛ32.ꟷᐳ(out _): {
        return errStreamClosed;
    }
    case 2 when selᴛ33.ꟷᐳ(out var errΔ2): {
        sc.srv.state.putErrChan(msg.done);
        return errΔ2;
    }}
    return default;
}

partial struct startPushRequest {
    internal ж<stream> parent;
    internal @string method;
    internal ж<url.URL> url;
    internal Δhttp.Header header;
    internal channel<error> done;
}

internal static void startPush⁔(/*this*/ ж<serverConn> Ꮡsc, ж<startPushRequest> Ꮡmsg) {
    ref var sc = ref Ꮡsc.DerefOrNull();
    ref var msg = ref Ꮡmsg.DerefOrNull();

    sc.serveG.check();

    if (msg.parent.state != stateOpen && msg.parent.state != stateHalfClosedRemote) {
        msg.done.ᐸꟷ(errStreamClosed);
        return;
    }

    if (!sc.pushEnabled) {
        msg.done.ᐸꟷ(new Δhttp.ProtocolErrorжerror(Δhttp.ErrNotSupported));
        return;
    }

    var allocatePromisedID = [MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*serverConn).startPush.func1")] (uint32, error) () => {
        Ꮡsc.Value.serveG.check();

        if (!Ꮡsc.Value.pushEnabled) {
            return ((uint32)(0), new Δhttp.ProtocolErrorжerror(Δhttp.ErrNotSupported));
        }
        if (Ꮡsc.Value.curPushedStreams + 1 > Ꮡsc.Value.clientMaxStreams) {
            return ((uint32)(0), ErrPushLimitReached);
        }

        if (Ꮡsc.Value.maxPushPromiseID + 2 >= (uint32)1 << 31) {
            Ꮡsc.startGracefulShutdownInternal();
            return ((uint32)(0), ErrPushLimitReached);
        }
        Ꮡsc.Value.maxPushPromiseID += 2;
        var promisedID = Ꮡsc.Value.maxPushPromiseID;

        var evalᴛ1 = Ꮡsc.Value.priorityAware && !Ꮡsc.Value.hasIntermediary;
        var evalᴛ2 = defaultRFC9218Priority(evalᴛ1);
        var promised = Ꮡsc.newStream(promisedID, Ꮡmsg.Value.parent.id, stateHalfClosedRemote, evalᴛ2);
        var evalᴛ3 = Ꮡmsg.Value.url.RequestURI();
        var evalᴛ4 = cloneHeader(Ꮡmsg.Value.header);
        var (rw, req, err) = Ꮡsc.newWriterAndRequestNoBody(promised, new httpcommon.ServerRequestParam(
            Method: Ꮡmsg.Value.method,
            Scheme: Ꮡmsg.Value.url.Scheme,
            Authority: Ꮡmsg.Value.url.Host,
            Path: evalᴛ3,
            Header: evalᴛ4
        ));
        if (err != nil) {
            throw panic(fmt.Sprintf("newWriterAndRequestNoBody(%+v): %v"u8, Ꮡmsg.Value.url.OrTypedNil(), err));
        }

        Ꮡsc.Value.curHandlers++;
        goǃ(Ꮡsc.runHandler, rw, req, Ꮡsc.Value.handler.ServeHTTP);
        return (promisedID, default);
    };

    Ꮡsc.writeFrame(new FrameWriteRequest(
        write: new writePushPromiseжwriteFramer(Ꮡ(new writePushPromise(
            streamID: msg.parent.id,
            method: msg.method,
            url: msg.url,
            h: msg.header,
            allocatePromisedID: allocatePromisedID
        ))),
        stream: msg.parent,
        done: msg.done
    ));
}

internal static void foreachHeaderElement(@string v, Action<@string> fn) {
    v = textproto.TrimString(v);
    if (v == ""u8) {
        return;
    }
    if (!strings.Contains(v, ",")) {
        fn(v);
        return;
    }
    foreach (var (_, vᴛ1) in range(strings.Split(v, ","))) {
        var f = vᴛ1;

        f = textproto.TrimString(f); if (f != ""u8) {
            fn(f);
        }
    }
}

internal static slice<@string> connHeaders = [
    "Connection",
    "Keep-Alive",
    "Proxy-Connection",
    "Transfer-Encoding",
    "Upgrade"
];

internal static error checkValidHTTP2RequestHeaders(Δhttp.Header h) {
    foreach (var (_, k) in range(connHeaders)) {
        var (_, ok) = h[k, ꟷ]; if (ok) {
            return fmt.Errorf("request header %q is not valid in HTTP/2"u8, k);
        }
    }
    var te = h["Te"];
    if (len(te) > 0 && (len(te) > 1 || (te[0] != "trailers" && te[0] != ""))) {
        return errors.New(@"request header ""TE"" may only be ""trailers"" in HTTP/2");
    }
    return default;
}

internal static Δhttp.HandlerFunc new400Handler(error err) {
    return [GoFunc("new400Handler.func1")] (Δhttp.ResponseWriter w, ж<Δhttp.Request> r) => {
        Δhttp.Error(w, err.Error(), Δhttp.StatusBadRequest);
    };
}

internal partial interface h1ServerKeepAlivesDisabled_I /*dyn*/ {
    bool doKeepAlives();
}

internal static partial bool h1ServerKeepAlivesDisabled(ж<Δhttp.Server> hs) {
    any x = hs.OrTypedNil();
    var (hsΔ1, ok) = x._<h1ServerKeepAlivesDisabled_I>(ᐧ); if (ok) {
        return !hsΔ1.doKeepAlives();
    }
    return false;
}

internal static error countError⁔(/*this*/ ж<serverConn> Ꮡsc, @string name, error err) {
    ref var sc = ref Ꮡsc.DerefOrNull();

    if (Ꮡsc == nil || sc.srv == nil) {
        return err;
    }
    var f = sc.countErrorFunc;
    if (f == nil) {
        return err;
    }
    @string typ = default;
    ErrCode code = default;
    switch (err.type()) {
    case ConnectionError e: {
        typ = "conn";
        code = (ErrCode)(uint32)e;
        break;
    }
    case StreamError e: {
        typ = "stream";
        code = e.Code;
        break;
    }
    default: {
        var e = err;
        return err;
    }}
    @string codeStr = errCodeName[code];
    if (codeStr == ""u8) {
        codeStr = strconv.Itoa((nint)code);
    }
    f(fmt.Sprintf("%s_%s_%s"u8, typ, codeStr, name));
    return err;
}

} // end http2_package
