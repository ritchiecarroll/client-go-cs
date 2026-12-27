// Copyright 2015 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using errors = errors_package;
using net = net_package;
using Δhttp = go.net.http_package;
using sync = sync_package;
using go.net;

partial class http2_package {

partial interface clientConnPoolIdleCloser :
    ClientConnPool
{
    void closeIdleConnections();
}

internal static clientConnPoolIdleCloser _ᴛ1ʗ = new clientConnPoolжclientConnPoolIdleCloser(((ж<clientConnPool>)nil));
internal static clientConnPoolIdleCloser _ᴛ2ʗ = new noDialClientConnPool();

partial struct clientConnPool {
    internal ж<Transport> t;
    internal sync.Mutex mu;
    internal map<@string, slice<ж<ClientConn>>> conns;
    internal map<@string, ж<dialCall>> dialing;
    internal map<ж<ClientConn>, slice<@string>> keys;
    internal map<@string, ж<addConnCall>> addConnCalls;
}

internal static (ж<ClientConn>, error) GetClientConn⁔(/*this*/ ж<clientConnPool> Ꮡp, ж<Δhttp.Request> req, @string addr) {
    return Ꮡp.getClientConn(req, addr, dialOnMiss);
}

internal const bool dialOnMiss = true;
internal const bool noDialOnMiss = false;

internal static (ж<ClientConn>, error) getClientConn⁔(/*this*/ ж<clientConnPool> Ꮡp, ж<Δhttp.Request> Ꮡreq, @string addr, bool dialOnMiss) {
    ref var p = ref Ꮡp.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    if (isConnectionCloseRequest(ref (Ꮡreq).DerefOrNull()) && dialOnMiss) {
        traceGetConn(Ꮡreq, addr);
        const bool singleUse = true;
        var evalᴛ1 = req.Context();
        var (cc, err) = p.t.dialClientConn(evalᴛ1, addr, singleUse);
        if (err != nil) {
            return (default, err);
        }
        return (cc, default);
    }
    for (;;) {
        p.mu.Lock();
        foreach (var (_, ccΔ1) in range(p.conns[addr])) {
            if (ccΔ1.ReserveNewRequest()) {
                if (!ccΔ1.getConnCalled) {
                    traceGetConn(Ꮡreq, addr);
                }
                ccΔ1.getConnCalled = false;
                p.mu.Unlock();
                return (ccΔ1, default);
            }
        }
        if (!dialOnMiss) {
            p.mu.Unlock();
            return (default, ErrNoCachedConn);
        }
        traceGetConn(Ꮡreq, addr);
        var call = Ꮡp.getStartDialLocked(req.Context(), addr);
        p.mu.Unlock();
        ᐸꟷ(call.done);
        if (shouldRetryDial(ref (call).DerefOrNull(), Ꮡreq)) {
            continue;
        }
        var (cc, err) = (call.res, call.err);
        if (err != nil) {
            return (default, err);
        }
        if (cc.ReserveNewRequest()) {
            return (cc, default);
        }
    }
}

partial struct dialCall {
    internal incomparable _;
    internal ж<clientConnPool> p;
    internal context.Context ctx;
    internal channel<EmptyStruct> done;
    internal ж<ClientConn> res;
    internal error err;
}

internal static partial ж<dialCall> getStartDialLocked⁔(/*this*/ ж<clientConnPool> Ꮡp, context.Context ctx, @string addr) {
    ref var p = ref Ꮡp.DerefOrNull();

    var (callΔ1, ok) = p.dialing[addr, ꟷ]; if (ok) {
        return callΔ1;
    }
    var call = Ꮡ(new dialCall(p: Ꮡp, done: new channel<EmptyStruct>(0), ctx: ctx));
    if (p.dialing == nil) {
        p.dialing = new map<@string, ж<dialCall>>();
    }
    p.dialing[addr] = call;
    var callʗ1 = call;
    goǃ(callʗ1.dial, callʗ1.ctx, addr);
    return call;
}

internal static void dial⁔(/*this*/ ref dialCall c, context.Context ctx, @string addr) {
    const bool singleUse = false;
    (c.res, c.err) = c.p.t.dialClientConn(ctx, addr, singleUse);

    c.p.Ꮡmu.Lock();
    delete(c.p.dialing, addr);
    if (c.err == nil) {
        c.p.addConnLocked(addr, c.res);
    }
    c.p.Ꮡmu.Unlock();

    close(c.done);
}

internal static partial (bool used, error err) addConnIfNeeded⁔(/*this*/ ж<clientConnPool> Ꮡp, @string key, ж<Transport> t, net.Conn c) {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    foreach (var (_, cc) in range(p.conns[key])) {
        if (cc.CanTakeNewRequest()) {
            p.mu.Unlock();
            return (false, default);
        }
    }
    var (call, dup) = p.addConnCalls[key, ꟷ];
    if (!dup) {
        if (p.addConnCalls == nil) {
            p.addConnCalls = new map<@string, ж<addConnCall>>();
        }
        call = Ꮡ(new addConnCall(
            p: Ꮡp,
            done: new channel<EmptyStruct>(0)
        ));
        p.addConnCalls[key] = call;
        var callʗ1 = call;
        goǃ(callʗ1.run, t, key, c);
    }
    p.mu.Unlock();

    ᐸꟷ(call.done);
    if (call.err != nil) {
        return (false, call.err);
    }
    return (!dup, default);
}

partial struct addConnCall {
    internal incomparable _;
    internal ж<clientConnPool> p;
    internal channel<EmptyStruct> done;
    internal error err;
}

internal static void run⁔(/*this*/ ref addConnCall c, ж<Transport> t, @string key, net.Conn nc) {
    var (cc, err) = t.NewClientConn(nc);

    var p = c.p;
    p.Ꮡmu.Lock();
    if (err != nil) {
        c.err = err;
    } else {
        cc.getConnCalled = true;
        p.addConnLocked(key, cc);
    }
    delete(p.addConnCalls, key);
    p.Ꮡmu.Unlock();
    close(c.done);
}

internal static void addConnLocked⁔(/*this*/ ref clientConnPool p, @string key, ж<ClientConn> cc) {
    foreach (var (_, v) in range(p.conns[key])) {
        if (v == cc) {
            return;
        }
    }
    if (p.conns == nil) {
        p.conns = new map<@string, slice<ж<ClientConn>>>();
    }
    if (p.keys == nil) {
        p.keys = new map<ж<ClientConn>, slice<@string>>();
    }
    p.conns[key] = append(p.conns[key], cc);
    p.keys[cc] = append(p.keys[cc], key);
}

internal static void MarkDead⁔(/*this*/ ж<clientConnPool> Ꮡp, ж<ClientConn> cc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    foreach (var (_, key) in range(p.keys[cc])) {
        var (vv, ok) = p.conns[key, ꟷ];
        if (!ok) {
            continue;
        }
        var newList = filterOutClientConn(vv, cc);
        if (len(newList) > 0) {
            p.conns[key] = newList;
        } else {
            delete(p.conns, key);
        }
    }
    delete(p.keys, cc);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void closeIdleConnections⁔(/*this*/ ж<clientConnPool> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;
    foreach (var (_, vv) in p.conns) {
        foreach (var (_, cc) in range(vv)) {
            cc.closeIfIdle();
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static slice<ж<ClientConn>> filterOutClientConn(slice<ж<ClientConn>> @in, ж<ClientConn> exclude) {
    var @out = @in[..0];
    foreach (var (_, v) in range(@in)) {
        if (v != exclude) {
            @out = append(@out, v);
        }
    }
    if (len(@in) != len(@out)) {
        @in[len(@in) - 1] = default;
    }
    return @out;
}

partial struct noDialClientConnPool {
    /*embed*/ internal ж<clientConnPool> clientConnPool;
}

internal static (ж<ClientConn>, error) GetClientConn⁔(/*this*/ noDialClientConnPool p, ж<Δhttp.Request> req, @string addr) {
    return p.getClientConn(req, addr, noDialOnMiss);
}

internal static partial bool shouldRetryDial(ref dialCall call, ж<Δhttp.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (call.err == nil) {
        return false;
    }
    var evalᴛ1 = req.Context();
    if (AreEqual(call.ctx, evalᴛ1)) {
        return false;
    }
    if (!errors.Is(call.err, context.Canceled) && !errors.Is(call.err, context.DeadlineExceeded)) {
        return false;
    }
    return call.ctx.Err() != nil;
}

} // end http2_package
