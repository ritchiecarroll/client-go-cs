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

namespace go.k8s.io.apimachinery.pkg.util.net.testing;

using io = io_package;
using net = net_package;
using http = go.net.http_package;
using httputil = go.net.http.httputil_package;
using sync = sync_package;
using testing = go.testing_package;
using bufio = bufio_package;
using go;
using go.net;
using go.net.http;

partial class nettesting_package {

public static ж<HTTPProxyHandler> NewHTTPProxyHandler(testing.TB t, Func<ж<http.Request>, bool> hook) {
    var h = Ꮡ(new HTTPProxyHandler(
        hook: hook,
        httpProxy: new httputil.ReverseProxy(
            Director: [GoFunc("NewHTTPProxyHandler.func1")] (ж<http.Request> req) => {
                req.URL.Scheme = "http";
                req.URL.Host = req.Host;
            }
        ),
        t: t
    ));
    return h;
}

partial struct HTTPProxyHandler {
    internal sync.WaitGroup handlerDone;
    internal Func<ж<http.Request>, bool> hook;
    internal httputil.ReverseProxy httpProxy;
    internal testing.TB t;
}

internal static partial void ServeHTTP⁔(/*this*/ ж<HTTPProxyHandler> Ꮡh, http.ResponseWriter rw, ж<http.Request> Ꮡreq) { GoFrame ᒐ = default; try {
    ref var h = ref Ꮡh.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    Ꮡh.ᏑhandlerDone.Add(1);
    defer(Ꮡh.ᏑhandlerDone.Done, ref ᒐ);

    if (h.hook != nil) {
        var okΔ1 = h.hook(Ꮡreq); if (!okΔ1) {
            rw.WriteHeader(http.StatusInternalServerError);
            return;
        }
    }

    var (b, err) = httputil.DumpRequest(Ꮡreq, false);
    if (err != nil) {
        h.t.Logf("Failed to dump request, host=%s: %v", req.Host, err);
    } else {
        h.t.Logf("Proxy Request: %s", (@string)b);
    }

    if (req.Method != http.MethodConnect) {
        Ꮡh.ᏑhttpProxy.ServeHTTP(rw, Ꮡreq);
        return;
    }

    (var sconn, err) = net.Dial("tcp", req.Host);
    if (err != nil) {
        h.t.Logf("Failed to dial proxy backend, host=%s: %v", req.Host, err);
        rw.WriteHeader(http.StatusInternalServerError);
        return;
    }
    deferᶠ(sconn.Close, ref ᒐ);

    var (hj, ok) = rw._<http.Hijacker>(ᐧ);
    if (!ok) {
        h.t.Logf("Can't switch protocols using non-Hijacker ResponseWriter: type=%T, host=%s", rw, req.Host);
        rw.WriteHeader(http.StatusInternalServerError);
        return;
    }

    rw.WriteHeader(http.StatusOK);

    (var conn, var brw, err) = hj.Hijack();
    if (err != nil) {
        h.t.Logf("Failed to hijack client connection, host=%s: %v", req.Host, err);
        return;
    }
    deferᶠ(conn.Close, ref ᒐ);

    var errΔ1 = brw.Value.Writer.Flush(); if (errΔ1 != nil) {
        h.t.Logf("Failed to flush pending writes to client, host=%s: %v", req.Host, errΔ1);
        return;
    }
    var (_, errΔ2) = io.Copy(net_ConnᴠWriter.ᐧFrom(sconn), io.LimitReader(new bufio_ReadWriterжReader(brw), (int64)brw.Reader.Buffered())); if (errΔ2 != nil) {
        h.t.Logf("Failed to flush buffered reads to server, host=%s: %v", req.Host, errΔ2);
        return;
    }

    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    Ꮡwg.Add(2);

    var connʗ1 = conn;
    var sconnʗ1 = sconn;
    goǃ([GoFunc("(*HTTPProxyHandler).ServeHTTP.func1")] () => { GoFrame ᒐ = default; try {
        defer(Ꮡwg.Done, ref ᒐ);
        defer((ᴛ0, ᴛ1, ᴛ2) => ᴛ0.Logf(ᴛ1, ᴛ2), builtin.nonnil(Ꮡh.Value.t), (@string)"Server read close, host=%s", Ꮡreq.Value.Host, ref ᒐ);
        io.Copy(net_ConnᴠWriter.ᐧFrom(connʗ1), net_ConnᴠReader.ᐧFrom(sconnʗ1));
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    var connʗ2 = conn;
    var sconnʗ2 = sconn;
    goǃ([GoFunc("(*HTTPProxyHandler).ServeHTTP.func2")] () => { GoFrame ᒐ = default; try {
        defer(Ꮡwg.Done, ref ᒐ);
        defer((ᴛ0, ᴛ1, ᴛ2) => ᴛ0.Logf(ᴛ1, ᴛ2), builtin.nonnil(Ꮡh.Value.t), (@string)"Server write close, host=%s", Ꮡreq.Value.Host, ref ᒐ);
        io.Copy(net_ConnᴠWriter.ᐧFrom(sconnʗ2), net_ConnᴠReader.ᐧFrom(connʗ2));
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    Ꮡwg.Wait();
    h.t.Logf("Done handling CONNECT request, host=%s", req.Host);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void Wait⁔(/*this*/ ж<HTTPProxyHandler> Ꮡh) {
    Ꮡh.ᏑhandlerDone.Wait();
}

} // end nettesting_package
