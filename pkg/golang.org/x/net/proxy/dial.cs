// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using net = net_package;

partial class proxy_package {

partial interface ContextDialer {
    (net.Conn, error) DialContext(context.Context ctx, @string network, @string address);
}

public static partial (net.Conn, error) Dial(context.Context ctx, @string network, @string address) {
    var d = FromEnvironment();
    var (xd, ok) = d._<ContextDialer>(ᐧ); if (ok) {
        return xd.DialContext(ctx, network, address);
    }
    return dialContext(ctx, d, network, address);
}

internal static partial (net.Conn, error) dialContext(context.Context ctx, Dialer d, @string network, @string address) {
    ref var conn = ref heap<net.Conn>(out var Ꮡconn);
    channel<EmptyStruct> done = new channel<EmptyStruct>(1);
    ref var err = ref heap<error>(out var Ꮡerr);
    var doneʗ1 = done;
    goǃ([GoFunc("dialContext.func1")] () => {
        (Ꮡconn.ValueSlot, Ꮡerr.ValueSlot) = d.Dial(network, address);
        close(doneʗ1);
        if (Ꮡconn.ValueSlot != nil && ctx.Err() != nil) {
            Ꮡconn.ValueSlot.Close();
        }
    });
    var selᴛ1 = ctx.Done();
    var doneᴛ1 = done;
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(doneᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        err = ctx.Err();
        break;
    }
    case 1 when doneᴛ1.ꟷᐳ(out _): {
        break;
    }}
    return (conn, err);
}

} // end proxy_package
