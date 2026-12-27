/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using context = context_package;
using fmt = fmt_package;
using net = go.net_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using go;
using go.sync;
using ꓸꓸꓸstring = variadic<@string>;

partial class net_package {

partial struct connErrPair {
    internal net.Conn conn;
    internal error err;
}

partial struct multiListener {
    internal slice<net.Listener> listeners;
    internal sync.WaitGroup wg;
    internal channel<connErrPair> connCh;
    internal channel<EmptyStruct> stopCh;
    internal atomic.Bool closed;
}

internal static net.Listener _ᴛ1ʗ = new multiListenerжListener(Ꮡ(new multiListener()));

public static (net.Listener, error) MultiListen(context.Context ctx, @string network, params ꓸꓸꓸstring addrsʗp) {
    var addrs = addrsʗp.slice();

    net.ListenConfig lc = default;
    return multiListen(
        ctx,
        network,
        addrs,
        [GoFunc("MultiListen.func1")] (context.Context ctxΔ1, @string networkΔ1, @string address) => lc.Listen(ctxΔ1, networkΔ1, address));
}

internal static partial (net.Listener, error) multiListen(context.Context ctx, @string network, slice<@string> addrs, Func<context.Context, @string, @string, (net.Listener, error)> listenFunc) {
    if (!(network == "tcp"u8 || network == "tcp4"u8 || network == "tcp6"u8)) {
        return (default, fmt.Errorf("network %q not supported"u8, network));
    }
    if (len(addrs) == 0) {
        return (default, fmt.Errorf("no address provided to listen on"u8));
    }

    var ml = Ꮡ(new multiListener(
        connCh: new channel<connErrPair>(0),
        stopCh: new channel<EmptyStruct>(0)
    ));
    foreach (var (_, addr) in range(addrs)) {
        var (l, err) = listenFunc(ctx, network, addr);
        if (err != nil) {
            _ = ml.Close();
            return (default, err);
        }
        ml.listeners = append(ml.listeners, l);
    }

    foreach (var (_, l) in range(ml.listeners)) {
        ml.Ꮡwg.Add(1);
        var mlʗ1 = ml;
        goǃ([GoFunc("multiListen.func1")] (net.Listener lΔ1) => { GoFrame ᒐ = default; try {
            var mlʗ2 = mlʗ1;
            defer(mlʗ2.Ꮡwg.Done, ref ᒐ);
            for (;;) {
                var (conn, err) = lΔ1.Accept();
                var terminate = err != nil;

                var selᴛ1 = mlʗ1.connCh.ᐸꟷ(new connErrPair(conn: conn, err: err), ꓸꓸꓸ);
                var selᴛ2 = mlʗ1.stopCh;
                switch (select(selᴛ1, ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
                case 0: {
                    break;
                }
                case 1 when selᴛ2.ꟷᐳ(out _): {
                    if (conn != nil) {
                        _ = conn.Close();
                    }
                    terminate = true;
                    break;
                }}
                if (terminate) {
                    return;
                }
            }
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }, l);
    }
    return (new multiListenerжListener(ml), default);
}

internal static (net.Conn, error) Accept⁔(/*this*/ ref multiListener ml) {
    var (connErr, ok) = ᐸꟷ(ml.connCh, ꟷ);
    if (!ok) {
        return (default, fmt.Errorf("use of closed network connection"u8));
    }
    return (connErr.conn, connErr.err);
}

internal static error Close⁔(/*this*/ ж<multiListener> Ꮡml) {
    ref var ml = ref Ꮡml.DerefOrNull();

    if (!Ꮡml.Ꮡclosed.CompareAndSwap(false, true)) {
        return fmt.Errorf("use of closed network connection"u8);
    }

    close(ml.stopCh);

    foreach (var (_, l) in range(ml.listeners)) {
        _ = l.Close();
    }

    Ꮡml.Ꮡwg.Wait();
    close(ml.connCh);

    foreach (var connErr in ml.connCh) {
        if (connErr.conn != nil) {
            _ = connErr.conn.Close();
        }
    }
    return default;
}

internal static partial net.Addr Addr⁔(/*this*/ ref multiListener ml) {
    return ml.listeners[0].Addr();
}

internal static slice<net.Addr> Addrs⁔(/*this*/ ref multiListener ml) {
    slice<net.Addr> ret = default;
    foreach (var (_, l) in range(ml.listeners)) {
        ret = append(ret, l.Addr());
    }
    return ret;
}

} // end net_package
