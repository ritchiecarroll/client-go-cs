/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using context = context_package;
using net = net_package;
using sync = sync_package;
using time = time_package;

partial class connrotation_package {

public delegate (net.Conn, error) DialFunc(context.Context ctx, @string network, @string address);

partial struct Dialer {
    internal DialFunc dial;
    /*embed*/ public ж<ConnectionTracker> ConnectionTracker;
}

public static ж<Dialer> NewDialer(DialFunc dial) {
    return NewDialerWithTracker(dial, nil);
}

public static ж<Dialer> NewDialerWithTracker(DialFunc dial, ж<ConnectionTracker> Ꮡtracker) {
    ref var tracker = ref Ꮡtracker.DerefOrNull();

    if (Ꮡtracker == nil) {
        Ꮡtracker = NewConnectionTracker(); tracker = ref Ꮡtracker.DerefOrNull();
    }
    return Ꮡ(new Dialer(
        dial: dial,
        ConnectionTracker: Ꮡtracker
    ));
}

partial struct ConnectionTracker {
    internal sync.Mutex mu;
    internal map<ж<closableConn>, EmptyStruct> conns;
}

public static ж<ConnectionTracker> NewConnectionTracker() {
    return Ꮡ(new ConnectionTracker(
        conns: new map<ж<closableConn>, EmptyStruct>()
    ));
}

internal static void CloseAll⁔(/*this*/ ж<ConnectionTracker> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    var conns = c.conns;
    c.conns = new map<ж<closableConn>, EmptyStruct>();
    c.mu.Unlock();

    foreach (var (conn, _) in conns) {
        conn.Close();
    }
}

internal static net.Conn Track⁔(/*this*/ ж<ConnectionTracker> Ꮡc, net.Conn conn) {
    ref var c = ref Ꮡc.DerefOrNull();

    var closable = Ꮡ(new closableConn(Conn: conn));

    var closableʗ1 = closable;
    closable.onClose = [GoFunc("(*ConnectionTracker).Track.func1")] () => {
        Ꮡc.Value.mu.Lock();
        delete(Ꮡc.Value.conns, closableʗ1);
        Ꮡc.Value.mu.Unlock();
    };

    c.mu.Lock();
    c.conns[closable] = new EmptyStruct();
    c.mu.Unlock();

    return new closableConnжConn(closable);
}

internal static partial (net.Conn, error) Dial⁔(/*this*/ ref Dialer d, @string network, @string address) {
    return d.DialContext(context.Background(), network, address);
}

internal static partial (net.Conn, error) DialContext⁔(/*this*/ ref Dialer d, context.Context ctx, @string network, @string address) {
    var (conn, err) = d.dial(ctx, network, address);
    if (err != nil) {
        return (default, err);
    }
    return (d.ConnectionTracker.Track(conn), default);
}

partial struct closableConn {
    internal Action onClose;
    /*embed*/ public net_package.Conn Conn;
}

// Go method set entry for the promoted 'Conn.LocalAddr()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static net.Addr LocalAddr⁔(/*this*/ closableConn recvᴛ) => recvᴛ.Conn.LocalAddr();

// Go method set entry for the promoted 'Conn.Read()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static (nint, error) Read⁔(/*this*/ closableConn recvᴛ, slice<byte> b) => recvᴛ.Conn.Read(b);

// Go method set entry for the promoted 'Conn.RemoteAddr()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static net.Addr RemoteAddr⁔(/*this*/ closableConn recvᴛ) => recvᴛ.Conn.RemoteAddr();

// Go method set entry for the promoted 'Conn.SetDeadline()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static error SetDeadline⁔(/*this*/ closableConn recvᴛ, time.Time t) => recvᴛ.Conn.SetDeadline(t);

// Go method set entry for the promoted 'Conn.SetReadDeadline()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static error SetReadDeadline⁔(/*this*/ closableConn recvᴛ, time.Time t) => recvᴛ.Conn.SetReadDeadline(t);

// Go method set entry for the promoted 'Conn.SetWriteDeadline()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static error SetWriteDeadline⁔(/*this*/ closableConn recvᴛ, time.Time t) => recvᴛ.Conn.SetWriteDeadline(t);

// Go method set entry for the promoted 'Conn.Write()' - provided ONLY by the embedded
// interface field in *closableConn's method set; see the pointer-only satisfaction record.
internal static (nint, error) Write⁔(/*this*/ closableConn recvᴛ, slice<byte> b) => recvᴛ.Conn.Write(b);

internal static partial error Close⁔(/*this*/ ref closableConn c) {
    goǃ(c.onClose);
    return c.Conn.Close();
}

} // end connrotation_package
