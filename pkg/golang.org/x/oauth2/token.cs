// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using context = context_package;
using fmt = fmt_package;
using http = net.http_package;
using url = net.url_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using @internal = go.golang.org.x.oauth2.internal_package;
using go.golang.org.x.oauth2;
using net;

partial class oauth2_package {

internal static time.Duration defaultExpiryDelta => /* 10 * time.Second */ 10000000000;

partial struct Token {
    public @string AccessToken; /*`json:"access_token"`*/
    public @string TokenType; /*`json:"token_type,omitempty"`*/
    public @string RefreshToken; /*`json:"refresh_token,omitempty"`*/
    public time.Time Expiry; /*`json:"expiry,omitempty"`*/
    public int64 ExpiresIn; /*`json:"expires_in,omitempty"`*/
    internal any raw;
    internal time.Duration expiryDelta;
}

internal static @string Type⁔(/*this*/ ref Token t) {
    if (strings.EqualFold(t.TokenType, "bearer")) {
        return "Bearer";
    }
    if (strings.EqualFold(t.TokenType, "mac")) {
        return "MAC";
    }
    if (strings.EqualFold(t.TokenType, "basic")) {
        return "Basic";
    }
    if (t.TokenType != ""u8) {
        return t.TokenType;
    }
    return "Bearer";
}

internal static void SetAuthHeader⁔(/*this*/ ref Token t, ж<http.Request> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    var evalᴛ1 = t.Type();
    r.Header.Set("Authorization", evalᴛ1 + " "u8 + t.AccessToken);
}

internal static ж<Token> WithExtra⁔(/*this*/ ref Token t, any extra) {
    var t2 = @new<Token>();
    t2.Value = t;
    t2.raw = extra;
    return t2;
}

internal static any Extra⁔(/*this*/ ref Token t, @string key) {
    var (raw, okΔ1) = t.raw._<map<@string, any>>(ᐧ); if (okΔ1) {
        return raw[key];
    }

    var (vals, ok) = t.raw._<url.Values>(ᐧ);
    if (!ok) {
        return default;
    }

    @string v = vals.Get(key);
    @string s = strings.TrimSpace(v);
    switch (strings.Count(s, ".")) {
    case 0: {
        {
            var (i, err) = strconv.ParseInt(s, 10, 64); if (err == nil) {
                return i;
            }
        }
        break;
    }
    case 1: {
        {
            var (f, err) = strconv.ParseFloat(s, 64); if (err == nil) {
                return f;
            }
        }
        break;
    }}

    return v;
}

internal static Func<time.Time> timeNow = time.Now;

internal static partial bool expired⁔(/*this*/ ref Token t) {
    if (t.Expiry.IsZero()) {
        return false;
    }

    var expiryDelta = defaultExpiryDelta;
    if (t.expiryDelta != 0) {
        expiryDelta = t.expiryDelta;
    }
    return t.Expiry.Round(0).Add(-expiryDelta).Before(timeNow());
}

internal static bool Valid⁔(/*this*/ ж<Token> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    return Ꮡt != nil && t.AccessToken != ""u8 && !t.expired();
}

internal static ж<Token> tokenFromInternal(ж<@internal.Token> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (Ꮡt == nil) {
        return default;
    }
    return Ꮡ(new Token(
        AccessToken: t.AccessToken,
        TokenType: t.TokenType,
        RefreshToken: t.RefreshToken,
        Expiry: t.Expiry,
        ExpiresIn: t.ExpiresIn,
        raw: t.Raw
    ));
}

internal static (ж<Token>, error) retrieveToken(context.Context ctx, ж<Config> Ꮡc, url.Values v) {
    ref var c = ref Ꮡc.DerefOrNull();

    var evalᴛ1 = Ꮡc.ᏑauthStyleCache.Get();
    var (tk, err) = @internal.RetrieveToken(ctx, c.ClientID, c.ClientSecret, c.Endpoint.TokenURL, v, (@internal.AuthStyle)(nint)c.Endpoint.AuthStyle, evalᴛ1);
    if (err != nil) {
        var (rErr, ok) = err._<ж<@internal.RetrieveError>>(ᐧ); if (ok) {
            return (default, new RetrieveErrorжerror(rErr.Reinterpret<@internal.RetrieveError, RetrieveError>()));
        }
        return (default, err);
    }
    return (tokenFromInternal(tk), default);
}

partial struct RetrieveError {
    public ж<http.Response> Response;
    public slice<byte> Body;
    public @string ErrorCode;
    public @string ErrorDescription;
    public @string ErrorURI;
}

internal static @string Error⁔(/*this*/ ref RetrieveError r) {
    if (r.ErrorCode != ""u8) {
        @string s = fmt.Sprintf("oauth2: %q"u8, r.ErrorCode);
        if (r.ErrorDescription != ""u8) {
            s += fmt.Sprintf(" %q"u8, r.ErrorDescription);
        }
        if (r.ErrorURI != ""u8) {
            s += fmt.Sprintf(" %q"u8, r.ErrorURI);
        }
        return s;
    }
    return fmt.Sprintf("oauth2: cannot fetch token: %v\nResponse: %s"u8, r.Response.Status, r.Body);
}

} // end oauth2_package
