// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using errors = errors_package;
using log = log_package;
using http = net.http_package;
using sync = sync_package;
using System.Runtime.CompilerServices;
using context = context_package;
using net;

partial class oauth2_package {

partial struct Transport {
    public TokenSource Source;
    public http.RoundTripper Base;
}

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ж<Transport> Ꮡt, ж<http.Request> Ꮡreq) { GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();
    ref var req = ref Ꮡreq.DerefOrNull();

    var reqBodyClosed = false;
    if (req.Body != nil) {
        defer([GoFunc("(*Transport).RoundTrip.func1")] () => {
            if (!reqBodyClosed) {
                Ꮡreq.Value.Body.Close();
            }
        }, ref ᒐ);
    }

    if (t.Source == nil) {
        return (default, errors.New("oauth2: Transport's Source is nil"));
    }
    var (token, err) = t.Source.Token();
    if (err != nil) {
        return (default, err);
    }

    var req2 = req.Clone(req.Context());
    token.SetAuthHeader(req2);

    reqBodyClosed = true;
    return t.@base().RoundTrip(req2);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static readonly ж<sync.Once> ᏑcancelOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once cancelOnce => ref ((StaticBox<sync.Once>)ᏑcancelOnce).ValueSlot;

internal static void CancelRequest⁔(/*this*/ ref Transport t, ж<http.Request> req) {
    ᏑcancelOnce.Do([MethodImpl(MethodImplOptions.NoInlining), GoFunc("(*Transport).CancelRequest.func1")] () => {
        log.Printf("deprecated: golang.org/x/oauth2: Transport.CancelRequest no longer does anything; use contexts");
    });
}

internal static http.RoundTripper base⁔(/*this*/ ref Transport t) {
    if (t.Base != nil) {
        return t.Base;
    }
    return http.DefaultTransport;
}

} // end oauth2_package
