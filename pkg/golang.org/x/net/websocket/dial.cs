// Copyright 2015 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using tls = crypto.tls_package;
using net = net_package;
using crypto;
using url = go.net.url_package;

partial class websocket_package {

internal static (net.Conn conn, error err) dialWithDialer(context.Context ctx, ж<net.Dialer> dialer, ref Config config) {
    net.Conn conn = default;
    error err = default;

    var exprᴛ1 = config.Location.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "ws"u8: {
        (conn, err) = dialer.DialContext(ctx, "tcp", parseAuthority(ref (config.Location).DerefOrNull()));
        break;
    }
    case {} when exprᴛ1 == "wss"u8: {
        var tlsDialer = Ꮡ(new tls.Dialer(
            NetDialer: dialer,
            Config: config.TlsConfig
        ));

        (conn, err) = tlsDialer.DialContext(ctx, "tcp", parseAuthority(ref (config.Location).DerefOrNull()));
        break;
    }
    default: {
        err = new ProtocolErrorжerror(ErrBadScheme);
        break;
    }}

    return (conn, err);
}

} // end websocket_package
