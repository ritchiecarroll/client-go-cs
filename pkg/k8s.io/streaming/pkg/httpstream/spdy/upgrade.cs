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

using bufio = bufio_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using http = go.net.http_package;
using strings = strings_package;
using atomic = go.sync.atomic_package;
using time = time_package;
using httpstream = go.k8s.io.streaming.pkg.httpstream_package;
using runtime = go.k8s.io.streaming.pkg.runtime_package;
using context = context_package;
using go.k8s.io.streaming.pkg;
using go.net;
using go.sync;

partial class spdy_package {

public static readonly @string HeaderSpdy31 = "SPDY/3.1"u8;

partial struct responseUpgrader {
    internal time.Duration pingPeriod;
}

partial struct connWrapper {
    /*embed*/ public net_package.Conn Conn;
    internal int32 closed;
    internal ж<bufio.Reader> bufReader;
}

// Go method set entry for the promoted 'Conn.LocalAddr()' - provided ONLY by the embedded
// interface field in *connWrapper's method set; see the pointer-only satisfaction record.
internal static net.Addr LocalAddr⁔(/*this*/ connWrapper recvᴛ) => recvᴛ.Conn.LocalAddr();

// Go method set entry for the promoted 'Conn.RemoteAddr()' - provided ONLY by the embedded
// interface field in *connWrapper's method set; see the pointer-only satisfaction record.
internal static net.Addr RemoteAddr⁔(/*this*/ connWrapper recvᴛ) => recvᴛ.Conn.RemoteAddr();

// Go method set entry for the promoted 'Conn.SetDeadline()' - provided ONLY by the embedded
// interface field in *connWrapper's method set; see the pointer-only satisfaction record.
internal static error SetDeadline⁔(/*this*/ connWrapper recvᴛ, time.Time t) => recvᴛ.Conn.SetDeadline(t);

// Go method set entry for the promoted 'Conn.SetReadDeadline()' - provided ONLY by the embedded
// interface field in *connWrapper's method set; see the pointer-only satisfaction record.
internal static error SetReadDeadline⁔(/*this*/ connWrapper recvᴛ, time.Time t) => recvᴛ.Conn.SetReadDeadline(t);

// Go method set entry for the promoted 'Conn.SetWriteDeadline()' - provided ONLY by the embedded
// interface field in *connWrapper's method set; see the pointer-only satisfaction record.
internal static error SetWriteDeadline⁔(/*this*/ connWrapper recvᴛ, time.Time t) => recvᴛ.Conn.SetWriteDeadline(t);

// Go method set entry for the promoted 'Conn.Write()' - provided ONLY by the embedded
// interface field in *connWrapper's method set; see the pointer-only satisfaction record.
internal static (nint, error) Write⁔(/*this*/ connWrapper recvᴛ, slice<byte> b) => recvᴛ.Conn.Write(b);

internal static (nint n, error err) Read⁔(/*this*/ ж<connWrapper> Ꮡw, slice<byte> b) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (atomic.LoadInt32(Ꮡw.Ꮡclosed) == 1) {
        return (0, io.EOF);
    }
    return w.bufReader.Read(b);
}

internal static partial error Close⁔(/*this*/ ж<connWrapper> Ꮡw) {
    ref var w = ref Ꮡw.DerefOrNull();

    var err = w.Conn.Close();
    atomic.StoreInt32(Ꮡw.Ꮡclosed, 1);
    return err;
}

public static httpstream.ResponseUpgrader NewResponseUpgrader() {
    return NewResponseUpgraderWithPings(0);
}

public static httpstream.ResponseUpgrader NewResponseUpgraderWithPings(time.Duration pingPeriod) {
    return new responseUpgrader(pingPeriod: pingPeriod);
}

internal static partial httpstream.Connection UpgradeResponse⁔(/*this*/ responseUpgrader u, http.ResponseWriter w, ж<http.Request> Ꮡreq, httpstream.NewStreamHandler newStreamHandler) {
    ref var req = ref Ꮡreq.DerefOrNull();

    @string connectionHeader = strings.ToLower(req.Header.Get(httpstream.HeaderConnection));
    @string upgradeHeader = strings.ToLower(req.Header.Get(httpstream.HeaderUpgrade));
    if (!strings.Contains(connectionHeader, strings.ToLower(httpstream.HeaderUpgrade)) || !strings.Contains(upgradeHeader, strings.ToLower(HeaderSpdy31))) {
        @string errorMsg = fmt.Sprintf("unable to upgrade: missing upgrade headers in request: %#v"u8, req.Header);
        http.Error(w, errorMsg, http.StatusBadRequest);
        return default;
    }

    var (hijacker, ok) = w._<http.Hijacker>(ᐧ);
    if (!ok) {
        @string errorMsg = "unable to upgrade: unable to hijack response";
        http.Error(w, errorMsg, http.StatusInternalServerError);
        return default;
    }

    w.Header().Add(httpstream.HeaderConnection, httpstream.HeaderUpgrade);
    w.Header().Add(httpstream.HeaderUpgrade, HeaderSpdy31);
    w.WriteHeader(http.StatusSwitchingProtocols);

    var (conn, bufrw, err) = hijacker.Hijack();
    if (err != nil) {
        runtime.HandleErrorWithContext(req.Context(), err, "Unable to upgrade: error hijacking response");
        return default;
    }

    var connWithBuf = Ꮡ(new connWrapper(Conn: conn, bufReader: bufrw.Reader));
    (var spdyConn, err) = NewServerConnectionWithPings(new connWrapperжConn(connWithBuf), newStreamHandler, u.pingPeriod);
    if (err != nil) {
        runtime.HandleErrorWithContext(req.Context(), err, "Unable to upgrade: error creating SPDY server connection");
        return default;
    }

    return spdyConn;
}

} // end spdy_package
