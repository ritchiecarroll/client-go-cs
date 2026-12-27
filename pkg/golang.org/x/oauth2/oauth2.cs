// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using context = context_package;
using errors = errors_package;
using http = net.http_package;
using url = net.url_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using @internal = go.golang.org.x.oauth2.internal_package;
using go.golang.org.x.oauth2;
using net;
using ꓸꓸꓸAuthCodeOption = variadic<oauth2_package.AuthCodeOption>;

partial class oauth2_package {

public static context.Context NoContext = context.TODO();

public static void RegisterBrokenAuthHeaderProvider(@string tokenURL) { }

partial struct Config {
    public @string ClientID;
    public @string ClientSecret;
    public Endpoint Endpoint;
    public @string RedirectURL;
    public slice<@string> Scopes;
    internal @internal.LazyAuthStyleCache authStyleCache;
}

partial interface TokenSource {
    (ж<Token>, error) Token();
}

partial struct Endpoint {
    public @string AuthURL;
    public @string DeviceAuthURL;
    public @string TokenURL;
    public AuthStyle AuthStyle;
}

partial struct AuthStyle /*num:nint*/;

public static AuthStyle AuthStyleAutoDetect => 0;
public static AuthStyle AuthStyleInParams => 1;
public static AuthStyle AuthStyleInHeader => 2;

public static AuthCodeOption AccessTypeOnline = SetAuthURLParam("access_type", "online");
public static AuthCodeOption AccessTypeOffline = SetAuthURLParam("access_type", "offline");
public static AuthCodeOption ApprovalForce = SetAuthURLParam("prompt", "consent");

partial interface AuthCodeOption {
    void setValue(url.Values _);
}

partial struct setParam {
    internal @string k, v;
}

internal static void setValue⁔(/*this*/ setParam p, url.Values m) { m.Set(p.k, p.v); }

public static AuthCodeOption SetAuthURLParam(@string key, @string value) {
    return new setParam(key, value);
}

internal static @string AuthCodeURL⁔(/*this*/ ref Config c, @string state, params ꓸꓸꓸAuthCodeOption optsʗp) {
    var opts = optsʗp.sslice();

    ref var buf = ref heap(new strings.Builder(), out var Ꮡbuf);
    Ꮡbuf.WriteString(c.Endpoint.AuthURL);
    var v = new url.Values(new map<@string, slice<@string>>{
        ["response_type"] = ["code"],
        ["client_id"] = [c.ClientID]
    });
    if (c.RedirectURL != ""u8) {
        v.Set("redirect_uri", c.RedirectURL);
    }
    if (len(c.Scopes) > 0) {
        v.Set("scope", strings.Join(c.Scopes, " "));
    }
    if (state != ""u8) {
        v.Set("state", state);
    }
    foreach (var (_, opt) in range(opts)) {
        opt.setValue(v);
    }
    if (strings.Contains(c.Endpoint.AuthURL, "?")) {
        Ꮡbuf.WriteByte((byte)'&');
    } else {
        Ꮡbuf.WriteByte((byte)'?');
    }
    Ꮡbuf.WriteString(v.Encode());
    return buf.String();
}

internal static (ж<Token>, error) PasswordCredentialsToken⁔(/*this*/ ж<Config> Ꮡc, context.Context ctx, @string username, @string password) {
    ref var c = ref Ꮡc.DerefOrNull();

    var v = new url.Values(new map<@string, slice<@string>>{
        ["grant_type"] = ["password"],
        ["username"] = [username],
        ["password"] = [password]
    });
    if (len(c.Scopes) > 0) {
        v.Set("scope", strings.Join(c.Scopes, " "));
    }
    return retrieveToken(ctx, Ꮡc, v);
}

internal static (ж<Token>, error) Exchange⁔(/*this*/ ж<Config> Ꮡc, context.Context ctx, @string code, params ꓸꓸꓸAuthCodeOption optsʗp) {
    var opts = optsʗp.sslice();
    ref var c = ref Ꮡc.DerefOrNull();

    var v = new url.Values(new map<@string, slice<@string>>{
        ["grant_type"] = ["authorization_code"],
        ["code"] = [code]
    });
    if (c.RedirectURL != ""u8) {
        v.Set("redirect_uri", c.RedirectURL);
    }
    foreach (var (_, opt) in range(opts)) {
        opt.setValue(v);
    }
    return retrieveToken(ctx, Ꮡc, v);
}

internal static ж<http.Client> Client⁔(/*this*/ ж<Config> Ꮡc, context.Context ctx, ж<Token> t) {
    return NewClient(ctx, Ꮡc.TokenSource(ctx, t));
}

internal static TokenSource TokenSource⁔(/*this*/ ж<Config> Ꮡc, context.Context ctx, ж<Token> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    var tkr = Ꮡ(new tokenRefresher(
        ctx: ctx,
        conf: Ꮡc
    ));
    if (Ꮡt != nil) {
        tkr.refreshToken = t.RefreshToken;
    }
    return new reuseTokenSourceжTokenSource(Ꮡ(new reuseTokenSource(
        t: Ꮡt,
        @new: new tokenRefresherжTokenSource(tkr)
    )));
}

partial struct tokenRefresher {
    internal context.Context ctx;
    internal ж<Config> conf;
    internal @string refreshToken;
}

internal static (ж<Token>, error) Token⁔(/*this*/ ref tokenRefresher tf) {
    if (tf.refreshToken == ""u8) {
        return (default, errors.New("oauth2: token expired and refresh token is not set"));
    }

    var (tk, err) = retrieveToken(tf.ctx, tf.conf, new url.Values(new map<@string, slice<@string>>{
        ["grant_type"] = ["refresh_token"],
        ["refresh_token"] = [tf.refreshToken]
    }));

    if (err != nil) {
        return (default, err);
    }
    if (tf.refreshToken != tk.RefreshToken) {
        tf.refreshToken = tk.RefreshToken;
    }
    return (tk, default);
}

partial struct reuseTokenSource {
    internal TokenSource @new;
    internal sync.Mutex mu;
    internal ж<Token> t;
    internal time.Duration expiryDelta;
}

internal static (ж<Token>, error) Token⁔(/*this*/ ж<reuseTokenSource> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.mu.Lock();
    /* defer s.mu.Unlock() */ ᒐd1 = true;
    if (s.t.Valid()) {
        return (s.t, default);
    }
    var (t, err) = s.@new.Token();
    if (err != nil) {
        return (default, err);
    }
    t.expiryDelta = s.expiryDelta;
    s.t = t;
    return (t, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

public static TokenSource StaticTokenSource(ж<Token> t) {
    return new staticTokenSource(t);
}

partial struct staticTokenSource {
    internal ж<Token> t;
}

internal static (ж<Token>, error) Token⁔(/*this*/ staticTokenSource s) {
    return (s.t, default);
}

public static readonly ж<@internal.ContextKey> ᏑHTTPClient = new StaticBox<@internal.ContextKey>(default(@internal.ContextKey));
public static ref @internal.ContextKey HTTPClient => ref ((StaticBox<@internal.ContextKey>)ᏑHTTPClient).ValueSlot;

public static ж<http.Client> NewClient(context.Context ctx, TokenSource src) {
    if (src == nil) {
        return @internal.ContextClient(ctx);
    }
    var cc = @internal.ContextClient(ctx);
    var evalᴛ1 = ReuseTokenSource(nil, src);
    return Ꮡ(new http.Client(
        Transport: new TransportжRoundTripper(Ꮡ(new Transport(
            Base: cc.Transport,
            Source: evalᴛ1
        ))),
        CheckRedirect: cc.CheckRedirect,
        Jar: cc.Jar,
        Timeout: cc.Timeout
    ));
}

public static TokenSource ReuseTokenSource(ж<Token> t, TokenSource src) {
    var (rt, ok) = src._<ж<reuseTokenSource>>(ᐧ); if (ok) {
        if (t == nil) {
            return new reuseTokenSourceжTokenSource(rt);
        }
        src = rt.@new;
    }
    return new reuseTokenSourceжTokenSource(Ꮡ(new reuseTokenSource(
        t: t,
        @new: src
    )));
}

public static TokenSource ReuseTokenSourceWithExpiry(ж<Token> Ꮡt, TokenSource src, time.Duration earlyExpiry) {
    ref var t = ref Ꮡt.DerefOrNull();

    var (rt, ok) = src._<ж<reuseTokenSource>>(ᐧ); if (ok) {
        if (Ꮡt == nil) {
            rt.expiryDelta = earlyExpiry;
            return new reuseTokenSourceжTokenSource(rt);
        }
        src = rt.@new;
    }
    if (Ꮡt != nil) {
        t.expiryDelta = earlyExpiry;
    }
    return new reuseTokenSourceжTokenSource(Ꮡ(new reuseTokenSource(
        t: Ꮡt,
        @new: src,
        expiryDelta: earlyExpiry
    )));
}

} // end oauth2_package
