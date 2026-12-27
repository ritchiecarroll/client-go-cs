/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using sync = sync_package;
using time = time_package;
using gwebsocket = github.com.gorilla.websocket_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using github.com.gorilla;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using websocket = github.com.gorilla.websocket_package;

partial class portforward_package {

internal static net.Conn _ᴛ3ʗ = new TunnelingConnectionжConn(Ꮡ(new TunnelingConnection()));

partial struct TunnelingConnection {
    internal logr.Logger logger;
    internal ж<gwebsocket.Conn> conn;
    internal io.Reader inProgressMessage;
    internal sync.Once closeOnce;
}

public static ж<TunnelingConnection> NewTunnelingConnection(@string name, ж<gwebsocket.Conn> conn) {
    var logger = klog.LoggerWithName(klog.Background(), name);
    return NewTunnelingConnectionWithLogger(logger, conn);
}

public static ж<TunnelingConnection> NewTunnelingConnectionWithLogger(logr.Logger logger, ж<gwebsocket.Conn> conn) {
    return Ꮡ(new TunnelingConnection(
        logger: logger,
        conn: conn
    ));
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static (nint len, error err) Read⁔(/*this*/ ж<TunnelingConnection> Ꮡc, slice<byte> p) { nint len = default; error err = default; GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.logger.V(7).Info("Tunneling connection read...");
    var pʗ1 = p;
    defer([GoFunc("(*TunnelingConnection).Read.func1")] () => {
        ref var loggerV = ref heap<github.com.go_logr.logr_package.Logger>(Ꮡc.Value.logger.V(8), out var ᏑloggerV); if (loggerV.Enabled()) {
            loggerV.Info("Tunneling connection read...complete", "length", len, "data", pʗ1.slice(0, len), "err", err);
        } else {
            Ꮡc.Value.logger.V(7).Info("Tunneling connection read...complete");
        }
    }, ref ᒐ);
    for (;;) {
        if (c.inProgressMessage == nil) {
            c.logger.V(8).Info("Tunneling connection read before NextReader()...");
            var (messageType, nextReader, errΔ1) = c.conn.NextReader();
            if (errΔ1 != nil) {
                ref var closeError = ref heap<ж<gwebsocket.CloseError>>(Ꮡ(new gwebsocket.CloseError()), out var ᏑcloseError);
                if (errors.As(errΔ1, ᏑcloseError) && closeError.Code == gwebsocket.CloseNormalClosure) {
                    (len, err) = (0, io.EOF); goto ᒐdone;
                }
                c.logger.V(4).Info("Tunneling connection NextReader() failed", errˢ, errΔ1);
                (len, err) = (0, errΔ1); goto ᒐdone;
            }
            if (messageType != gwebsocket.BinaryMessage) {
                (len, err) = (0, fmt.Errorf("invalid message type received"u8)); goto ᒐdone;
            }
            c.inProgressMessage = nextReader;
        }
        c.logger.V(8).Info("Tunneling connection read in progress...");
        var (i, errΔ2) = c.inProgressMessage.Read(p);
        if (i == 0 && AreEqual(errΔ2, io.EOF)) {
            c.inProgressMessage = default;
        } else {
            (len, err) = (i, errΔ2); goto ᒐdone;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (len, err); }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object lengthˢ = (@string)"length"u8;
internal static readonly object dataˢ = (@string)"data"u8;

internal static (nint n, error err) Write⁔(/*this*/ ж<TunnelingConnection> Ꮡc, slice<byte> p) { nint n = default; heap<error>(out var Ꮡerr); GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var err = ref Ꮡerr.ValueSlot;

    c.logger.V(7).Info("Tunneling connection write", lengthˢ, len(p), dataˢ, p);
    defer((ᴛ0, ᴛ1) => ᴛ0.Info(ᴛ1), Ꮡc.Value.logger.V(7), (@string)"Tunneling connection write...complete", ref ᒐ);
    (var w, err) = c.conn.NextWriter(gwebsocket.BinaryMessage);
    if (err != nil) {
        (n, err) = (0, err); goto ᒐdone;
    }
    var wʗ1 = w;
    defer([GoFunc("(*TunnelingConnection).Write.func1")] () => {
        var closeErr = wʗ1.Close();
        if (closeErr != nil && Ꮡerr.ValueSlot == nil) {
            Ꮡerr.ValueSlot = closeErr;
        }
    }, ref ᒐ);

    (n, err) = w.Write(p);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, Ꮡerr.ValueSlot); }

internal static error Close⁔(/*this*/ ж<TunnelingConnection> Ꮡc) {
    ref var err = ref heap<error>(out var Ꮡerr);
    Ꮡc.ᏑcloseOnce.Do([GoFunc("(*TunnelingConnection).Close.func1")] () => {
        Ꮡc.Value.logger.V(7).Info("Tunneling connection Close()...");
        var normalCloseMsg = gwebsocket.FormatCloseMessage(gwebsocket.CloseNormalClosure, "");
        var evalᴛ1 = time.Now();
        var evalᴛ2 = evalᴛ1.Add(time.Second);
        var writeControlErr = Ꮡc.Value.conn.WriteControl(gwebsocket.CloseMessage, normalCloseMsg, evalᴛ2);
        var closeErr = Ꮡc.Value.conn.Close();
        if (closeErr != nil) {
            Ꮡerr.ValueSlot = closeErr;
        } else if (writeControlErr != nil) {
            Ꮡerr.ValueSlot = writeControlErr;
        }
    });
    return err;
}

internal static partial net.Addr LocalAddr⁔(/*this*/ ref TunnelingConnection c) {
    return c.conn.LocalAddr();
}

internal static partial net.Addr RemoteAddr⁔(/*this*/ ref TunnelingConnection c) {
    return c.conn.RemoteAddr();
}

internal static error SetDeadline⁔(/*this*/ ref TunnelingConnection c, time.Time t) {
    var rerr = c.SetReadDeadline(t);
    var werr = c.SetWriteDeadline(t);
    return errors.Join(rerr, werr);
}

internal static partial error SetReadDeadline⁔(/*this*/ ref TunnelingConnection c, time.Time t) {
    return c.conn.SetReadDeadline(t);
}

internal static error SetWriteDeadline⁔(/*this*/ ref TunnelingConnection c, time.Time t) {
    return c.conn.SetWriteDeadline(t);
}

} // end portforward_package
