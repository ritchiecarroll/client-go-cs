// Copyright 2026 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using errors = errors_package;
using net = net_package;
using Δhttp = go.net.http_package;
using time = time_package;
using go.net;

partial class http2_package {

public static readonly @string TrailerPrefix = "Trailer:"u8;

public static error ErrRecursivePush = errors.New("http2: recursive push not allowed");
public static error ErrPushLimitReached = errors.New("http2: push would exceed peer's SETTINGS_MAX_CONCURRENT_STREAMS");

public static error ConfigureServer(ж<Δhttp.Server> s, ж<Server> conf) {
    return configureServer(s, conf);
}

partial struct Server {
    public nint MaxHandlers;
    public uint32 MaxConcurrentStreams;
    public uint32 MaxDecoderHeaderTableSize;
    public uint32 MaxEncoderHeaderTableSize;
    public uint32 MaxReadFrameSize;
    public bool PermitProhibitedCipherSuites;
    public time.Duration IdleTimeout;
    public time.Duration ReadIdleTimeout;
    public time.Duration PingTimeout;
    public time.Duration WriteByteTimeout;
    public int32 MaxUploadBufferPerConnection;
    public int32 MaxUploadBufferPerStream;
    public Func<WriteScheduler> NewWriteScheduler;
    public Action<@string> CountError;
    internal ж<serverInternalState> state;
}

partial struct ServeConnOpts {
    public context.Context Context;
    public ж<Δhttp.Server> BaseConfig;
    public Δhttp.Handler Handler;
    public ж<Δhttp.Request> UpgradeRequest;
    public slice<byte> Settings;
    public bool SawClientPreface;
}

internal static void ServeConn⁔(/*this*/ ж<Server> Ꮡs, net.Conn c, ж<ServeConnOpts> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    if (Ꮡopts == nil) {
        Ꮡopts = Ꮡ(new ServeConnOpts()); opts = ref Ꮡopts.DerefOrNull();
    }
    Ꮡs.serveConn(c, Ꮡopts, default);
}

internal static context.Context context⁔(/*this*/ ж<ServeConnOpts> Ꮡo) {
    ref var o = ref Ꮡo.DerefOrNull();

    if (Ꮡo != nil && o.Context != nil) {
        return o.Context;
    }
    return context.Background();
}

internal static ж<Δhttp.Server> baseConfig⁔(/*this*/ ж<ServeConnOpts> Ꮡo) {
    ref var o = ref Ꮡo.DerefOrNull();

    if (Ꮡo != nil && o.BaseConfig != nil) {
        return o.BaseConfig;
    }
    return @new<Δhttp.Server>();
}

internal static Δhttp.Handler handler⁔(/*this*/ ж<ServeConnOpts> Ꮡo) {
    ref var o = ref Ꮡo.DerefOrNull();

    if (Ꮡo != nil) {
        if (o.Handler != nil) {
            return o.Handler;
        }
        if (o.BaseConfig != nil && o.BaseConfig.Handler != nil) {
            return o.BaseConfig.Handler;
        }
    }
    return new Δhttp.ServeMuxжHandler(Δhttp.DefaultServeMux);
}

internal static partial (context.Context ctx, Action cancel) serverConnBaseContext(net.Conn c, ж<ServeConnOpts> opts) {
    context.Context ctx = default;
    Action cancel = default;

    (ctx, var cancelᴛ1) = context.WithCancel(opts.context());
    cancel = (cancelᴛ1 is {} fnᴛ1 ? new Action(fnᴛ1) : null);
    var evalᴛ1 = c.LocalAddr();
    ctx = context.WithValue(ctx, Δhttp.LocalAddrContextKey.OrTypedNil(), evalᴛ1);
    var hs = opts.baseConfig(); if (hs != nil) {
        ctx = context.WithValue(ctx, Δhttp.ServerContextKey.OrTypedNil(), hs.OrTypedNil());
    }
    return (ctx, cancel);
}

} // end http2_package
