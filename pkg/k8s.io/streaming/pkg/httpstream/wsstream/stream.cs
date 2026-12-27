/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.streaming.pkg.httpstream;

using context = context_package;
using base64 = encoding.base64_package;
using io = io_package;
using http = net.http_package;
using sync = sync_package;
using time = time_package;
using websocket = golang.org.x.net.websocket_package;
using klog = go.k8s.io.klog.v2.klog_package;
using runtime = go.k8s.io.streaming.pkg.runtime_package;
using System.Runtime.CompilerServices;
using encoding;
using go.k8s.io.klog.v2;
using go.k8s.io.streaming.pkg;
using golang.org.x.net;
using logr = github.com.go_logr.logr_package;
using net;

partial class wsstream_package {

internal static readonly @string binaryWebSocketProtocol = "binary.k8s.io"u8;

internal static readonly @string base64BinaryWebSocketProtocol = "base64.binary.k8s.io"u8;

partial struct ReaderProtocolConfig {
    public bool Binary;
}

public static map<@string, ReaderProtocolConfig> NewDefaultReaderProtocols() {
    return new map<@string, ReaderProtocolConfig>{
        [""] = new(Binary: true),
        [binaryWebSocketProtocol] = new(Binary: true),
        [base64BinaryWebSocketProtocol] = new(Binary: false)
    };
}

partial struct Reader {
    internal logr.Logger logger;
    internal channel<error> err;
    internal io.Reader r;
    internal bool ping;
    internal time.Duration timeout;
    internal map<@string, ReaderProtocolConfig> protocols;
    internal @string selectedProtocol;
    internal Actionꓸꓸꓸ<context.Context, Action<context.Context, any>> handleCrash;
}

public static ж<Reader> NewReader(io.Reader r, bool ping, map<@string, ReaderProtocolConfig> protocols) {
    return NewReaderWithLogger(klog.Background(), r, ping, protocols);
}

public static ж<Reader> NewReaderWithLogger(logr.Logger logger, io.Reader r, bool ping, map<@string, ReaderProtocolConfig> protocols) {
    return Ꮡ(new Reader(
        logger: logger,
        r: r,
        err: new channel<error>(0),
        ping: ping,
        protocols: protocols,
        handleCrash: runtime.HandleCrashWithContext
    ));
}

internal static void SetIdleTimeout⁔(/*this*/ ref Reader r, time.Duration duration) {
    r.timeout = duration;
}

internal static error handshake⁔(/*this*/ ref Reader r, ж<websocket.Config> config, ж<http.Request> req) {
    var supportedProtocols = new slice<@string>(0, len(r.protocols));
    foreach (var (p, _) in r.protocols) {
        supportedProtocols = append(supportedProtocols, p);
    }
    return handshake(ref (config).DerefOrNull(), ref (req).DerefOrNull(), supportedProtocols);
}

internal static partial error Copy⁔(/*this*/ ж<Reader> Ꮡr, http.ResponseWriter w, ж<http.Request> req) {
    ref var r = ref Ꮡr.DerefOrNull();

    goǃ([GoFunc("(*Reader).Copy.func1")] () => { GoFrame ᒐ = default; try {
        var evalᴛ1 = req.Value.Context();
        defer((ᴛ0, ᴛ1) => ᴛ0(ᴛ1), Ꮡr.Value.handleCrash, evalᴛ1, ref ᒐ);
        new websocket.Server(Handshake: Ꮡr.handshake, Handler: new websocket.Handler(Ꮡr.handle)).ServeHTTP(w, req);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    return ᐸꟷ(r.err);
}

internal static partial void handle⁔(/*this*/ ж<Reader> Ꮡr, ж<websocket.Conn> Ꮡws) { GoFrame ᒐ = default; try {
    ref var r = ref Ꮡr.DerefOrNull();
    ref var ws = ref Ꮡws.DerefOrNull();

    var closeConnOnce = Ꮡ(new sync.Once());
    var closeConnOnceʗ1 = closeConnOnce;
    [GoFunc("(*Reader).handle.func1")] void closeConn() {
        closeConnOnceʗ1.Do([MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*Reader).handle.func1.1")] () => {
            Ꮡws.Value.Close();
        });
    }

    var negotiated = ws.Config().Protocol;
    r.selectedProtocol = negotiated[0];
    defer(ᴛ1 => close(ᴛ1), Ꮡr.Value.err, ref ᒐ);
    var closeConnʗ1 = closeConn;
    defer(closeConnʗ1, ref ᒐ);

    var closeConnʗ2 = closeConn;
    goǃ([GoFunc("(*Reader).handle.func2")] () => { GoFrame ᒐ = default; try {
        defer(runtime.HandleCrashWithLogger, Ꮡr.Value.logger, ref ᒐ);
        IgnoreReceivesWithLogger(Ꮡr.Value.logger, Ꮡws, Ꮡr.Value.timeout);
        closeConnʗ2();
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    var evalᴛ1 = messageCopy(Ꮡws, r.r, !r.protocols[r.selectedProtocol].Binary, r.ping, r.timeout);
    r.err.ᐸꟷ(evalᴛ1);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void resetTimeout(ж<websocket.Conn> Ꮡws, time.Duration timeout) {
    ref var ws = ref Ꮡws.DerefOrNull();

    if (timeout > 0) {
        ws.SetDeadline(time.Now().Add(timeout));
    }
}

internal static error messageCopy(ж<websocket.Conn> ws, io.Reader r, bool base64Encode, bool ping, time.Duration timeout) {
    var buf = new slice<byte>(2048);
    if (ping) {
        resetTimeout(ws, timeout);
        if (base64Encode) {
            var err = websocket.Message.Send(ws, (@string)""u8); if (err != nil) {
                return err;
            }
        } else {
            var err = websocket.Message.Send(ws, slice<byte>([])); if (err != nil) {
                return err;
            }
        }
    }
    for (;;) {
        resetTimeout(ws, timeout);
        var (n, err) = r.Read(buf);
        if (err != nil) {
            if (AreEqual(err, io.EOF)) {
                return default;
            }
            return err;
        }
        if (n > 0) {
            if (base64Encode) {
                var evalᴛ1 = buf.slice(0, n);
                var evalᴛ2 = base64.StdEncoding.EncodeToString(evalᴛ1);
                var errΔ1 = websocket.Message.Send(ws, evalᴛ2); if (errΔ1 != nil) {
                    return errΔ1;
                }
            } else {
                var errΔ2 = websocket.Message.Send(ws, buf.slice(0, n)); if (errΔ2 != nil) {
                    return errΔ2;
                }
            }
        }
    }
}

} // end wsstream_package
