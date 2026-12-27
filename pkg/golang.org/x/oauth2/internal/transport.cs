// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.oauth2;

using context = context_package;
using http = net.http_package;
using net;

partial class internal_package {

public static readonly ж<ContextKey> ᏑHTTPClient = new StaticBox<ContextKey>(default(ContextKey));
public static ref ContextKey HTTPClient => ref ((StaticBox<ContextKey>)ᏑHTTPClient).ValueSlot;

partial struct ContextKey {
}

public static partial ж<http.Client> ContextClient(context.Context ctx) {
    if (ctx != nil) {
        var (hc, ok) = ctx.Value(HTTPClient)._<ж<http.Client>>(ᐧ); if (ok) {
            return hc;
        }
    }
    return http.DefaultClient;
}

} // end internal_package
