// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.oauth2;

using context = context_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using math = math_package;
using mime = mime_package;
using http = net.http_package;
using url = net.url_package;
using strconv = strconv_package;
using strings = strings_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using time = time_package;
using encoding;
using go.sync;
using net;

partial class internal_package {

partial struct Token {
    public @string AccessToken;
    public @string TokenType;
    public @string RefreshToken;
    public time.Time Expiry;
    public int64 ExpiresIn; /*`json:"expires_in,omitempty"`*/
    public any Raw;
}

partial struct tokenJSON {
    public @string AccessToken; /*`json:"access_token"`*/
    public @string TokenType; /*`json:"token_type"`*/
    public @string RefreshToken; /*`json:"refresh_token"`*/
    public expirationTime ExpiresIn; /*`json:"expires_in"`*/
    public @string ErrorCode; /*`json:"error"`*/
    public @string ErrorDescription; /*`json:"error_description"`*/
    public @string ErrorURI; /*`json:"error_uri"`*/
}

internal static time.Time /*t*/ expiry⁔(/*this*/ ref tokenJSON e) {
    time.Time t = default;

    var v = e.ExpiresIn; if (v != 0) {
        return time.Now().Add(((time.Duration)(int64)v) * time.Second);
    }
    return t;
}

public partial struct expirationTime /*num:int32*/;

internal static error UnmarshalJSON⁔(/*this*/ ref expirationTime e, slice<byte> b) {
    if (len(b) == 0 || ((sstring)b) == "null"u8) {
        return default;
    }
    ref var n = ref heap(new json.Number(), out var Ꮡn);
    var err = json.Unmarshal(b, Ꮡn);
    if (err != nil) {
        return err;
    }
    (var i, err) = n.Int64();
    if (err != nil) {
        return err;
    }
    if (i > math.MaxInt32) {
        i = math.MaxInt32;
    }
    e = (expirationTime)(int32)i;
    return default;
}

partial struct AuthStyle /*num:nint*/;

public static AuthStyle AuthStyleUnknown => 0;
public static AuthStyle AuthStyleInParams => 1;
public static AuthStyle AuthStyleInHeader => 2;

partial struct LazyAuthStyleCache {
    internal atomic.Value v;
}

internal static ж<AuthStyleCache> Get⁔(/*this*/ ж<LazyAuthStyleCache> Ꮡlc) {
    var (cΔ1, ok) = Ꮡlc.Ꮡv.Load()._<ж<AuthStyleCache>>(ᐧ); if (ok) {
        return cΔ1;
    }
    var c = @new<AuthStyleCache>();
    if (!Ꮡlc.Ꮡv.CompareAndSwap(default, c.OrTypedNil())) {
        c = Ꮡlc.Ꮡv.Load()._<ж<AuthStyleCache>>();
    }
    return c;
}

partial struct authStyleCacheKey {
    internal @string url;
    internal @string clientID;
}

partial struct AuthStyleCache {
    internal sync.Mutex mu;
    internal map<authStyleCacheKey, AuthStyle> m;
}

internal static (AuthStyle style, bool ok) lookupAuthStyle⁔(/*this*/ ж<AuthStyleCache> Ꮡc, @string tokenURL, @string clientID) { AuthStyle style = default; bool ok = default; GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    defer(Ꮡc.Ꮡmu.Unlock, ref ᒐ);
    (style, ok) = c.m[new authStyleCacheKey(tokenURL, clientID), ꟷ];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return (style, ok); }

internal static void setAuthStyle⁔(/*this*/ ж<AuthStyleCache> Ꮡc, @string tokenURL, @string clientID, AuthStyle v) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    if (c.m == nil) {
        c.m = new map<authStyleCacheKey, AuthStyle>();
    }
    c.m[new authStyleCacheKey(tokenURL, clientID)] = v;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static (ж<http.Request>, error) newTokenRequest(@string tokenURL, @string clientID, @string clientSecret, url.Values v, AuthStyle authStyle) {
    if (authStyle == AuthStyleInParams) {
        v = cloneURLValues(v);
        if (clientID != ""u8) {
            v.Set("client_id", clientID);
        }
        if (clientSecret != ""u8) {
            v.Set("client_secret", clientSecret);
        }
    }
    var (req, err) = http.NewRequest("POST", tokenURL, new strings_ReaderжReader(strings.NewReader(v.Encode())));
    if (err != nil) {
        return (default, err);
    }
    req.Header.Set("Content-Type", "application/x-www-form-urlencoded");
    if (authStyle == AuthStyleInHeader) {
        req.SetBasicAuth(url.QueryEscape(clientID), url.QueryEscape(clientSecret));
    }
    return (req, default);
}

internal static url.Values cloneURLValues(url.Values v) {
    var v2 = new url.Values(len(v));
    foreach (var (k, vv) in v) {
        v2[k] = appendꓸꓸꓸ(slice<@string>(default), vv);
    }
    return v2;
}

public static (ж<Token>, error) RetrieveToken(context.Context ctx, @string clientID, @string clientSecret, @string tokenURL, url.Values v, AuthStyle authStyle, ж<AuthStyleCache> styleCache) {
    var needsAuthStyleProbe = authStyle == AuthStyleUnknown;
    if (needsAuthStyleProbe) {
        var (style, ok) = styleCache.lookupAuthStyle(tokenURL, clientID); if (ok) {
            authStyle = style;
            needsAuthStyleProbe = false;
        } else {
            authStyle = AuthStyleInHeader;
        }
    }
    var (req, err) = newTokenRequest(tokenURL, clientID, clientSecret, v, authStyle);
    if (err != nil) {
        return (default, err);
    }
    (var token, err) = doTokenRoundTrip(ctx, req);
    if (err != nil && needsAuthStyleProbe) {
        authStyle = AuthStyleInParams;
        (req, _) = newTokenRequest(tokenURL, clientID, clientSecret, v, authStyle);
        (token, err) = doTokenRoundTrip(ctx, req);
    }
    if (needsAuthStyleProbe && err == nil) {
        styleCache.setAuthStyle(tokenURL, clientID, authStyle);
    }
    if (token != nil && token.RefreshToken == ""u8) {
        token.RefreshToken = v.Get("refresh_token");
    }
    return (token, err);
}

internal static (ж<Token>, error) doTokenRoundTrip(context.Context ctx, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    var (r, err) = ContextClient(ctx).Do(req.WithContext(ctx));
    if (err != nil) {
        return (default, err);
    }
    (var body, err) = io.ReadAll(io.LimitReader(r.Body, (int64)1 << 20));
    r.Body.Close();
    if (err != nil) {
        return (default, fmt.Errorf("oauth2: cannot fetch token: %v"u8, err));
    }

    var failureStatus = r.StatusCode < 200 || r.StatusCode > 299;
    var retrieveError = Ꮡ(new RetrieveError(
        Response: r,
        Body: body
    ));

    ж<Token> token = default;
    var (content, _, _) = mime.ParseMediaType(r.Header.Get("Content-Type"));
    switch (ᐧ) {
    case {} when content == "application/x-www-form-urlencoded"u8 || content == "text/plain"u8: {
        var (vals, errΔ2) = url.ParseQuery((@string)body);
        if (errΔ2 != nil) {
            if (failureStatus) {
                return (default, new RetrieveErrorжerror(retrieveError));
            }
            return (default, fmt.Errorf("oauth2: cannot parse response: %v"u8, errΔ2));
        }
        retrieveError.ErrorCode = vals.Get("error");
        retrieveError.ErrorDescription = vals.Get("error_description");
        retrieveError.ErrorURI = vals.Get("error_uri");
        token = Ꮡ(new Token(
            AccessToken: vals.Get("access_token"),
            TokenType: vals.Get("token_type"),
            RefreshToken: vals.Get("refresh_token"),
            Raw: vals
        ));
        @string e = vals.Get("expires_in");
        var (expires, _) = strconv.Atoi(e);
        if (expires != 0) {
            token.Expiry = time.Now().Add(((time.Duration)(int64)expires) * time.Second);
        }
        break;
    }
    default: {
        ref var tj = ref heap(new tokenJSON(), out var Ꮡtj);
        err = json.Unmarshal(body, Ꮡtj); if (err != nil) {
            if (failureStatus) {
                return (default, new RetrieveErrorжerror(retrieveError));
            }
            return (default, fmt.Errorf("oauth2: cannot parse json: %v"u8, err));
        }
        retrieveError.ErrorCode = tj.ErrorCode;
        retrieveError.ErrorDescription = tj.ErrorDescription;
        retrieveError.ErrorURI = tj.ErrorURI;
        var evalᴛ1 = tj.expiry();
        token = Ꮡ(new Token(
            AccessToken: tj.AccessToken,
            TokenType: tj.TokenType,
            RefreshToken: tj.RefreshToken,
            Expiry: evalᴛ1,
            ExpiresIn: (int64)tj.ExpiresIn,
            Raw: new map<@string, any>()
        ));
        json.Unmarshal(body, token.ᏑRaw);
        break;
    }}

    if (failureStatus || retrieveError.ErrorCode != ""u8) {
        return (default, new RetrieveErrorжerror(retrieveError));
    }
    if (token.AccessToken == ""u8) {
        return (default, errors.New("oauth2: server response missing access_token"));
    }
    return (token, default);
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

} // end internal_package
