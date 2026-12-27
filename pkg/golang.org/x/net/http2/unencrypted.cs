// Copyright 2024 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using tls = crypto.tls_package;
using errors = errors_package;
using net = net_package;
using crypto;

partial class http2_package {

internal static readonly @string nextProtoUnencryptedHTTP2 = "unencrypted_http2"u8;

internal partial interface unencryptedNetConnFromTLSConn_type /*dyn*/ {
    net.Conn UnencryptedNetConn();
}

internal static partial (net.Conn, error) unencryptedNetConnFromTLSConn(ж<tls.Conn> Ꮡtc) {
    ref var tc = ref Ꮡtc.DerefOrNull();

    var (conner, ok) = tc.NetConn()._<unencryptedNetConnFromTLSConn_type>(ᐧ);
    if (!ok) {
        return (default, errors.New("http2: TLS conn unexpectedly found in unencrypted handoff"));
    }
    return (conner.UnencryptedNetConn(), default);
}

} // end http2_package
