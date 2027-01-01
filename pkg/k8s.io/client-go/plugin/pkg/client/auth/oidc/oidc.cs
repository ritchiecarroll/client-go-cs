/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.plugin.pkg.client.auth;

using context = context_package;
using base64 = encoding.base64_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using http = global::go.net.http_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using oauth2 = golang.org.x.oauth2_package;
using net = global::go.k8s.io.apimachinery.pkg.util.net_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;
using global::go.net;
using golang.org.x;
using rest = global::go.k8s.io.client_go.rest_package;

partial class oidc_package {

internal static readonly @string cfgIssuerURL = "idp-issuer-url"u8;
internal static readonly @string cfgClientID = "client-id"u8;
internal static readonly @string cfgClientSecret = "client-secret"u8;
internal static readonly @string cfgCertificateAuthority = "idp-certificate-authority"u8;
internal static readonly @string cfgCertificateAuthorityData = "idp-certificate-authority-data"u8;
internal static readonly @string cfgIDToken = "id-token"u8;
internal static readonly @string cfgRefreshToken = "refresh-token"u8;
internal static readonly @string cfgExtraScopes = "extra-scopes"u8;

internal static void init() {
    var err = restclient.RegisterAuthProviderPlugin("oidc", new restclient.Factory(newOIDCAuthProvider)); if (err != nil) {
        klog.Fatalf("Failed to register oidc auth plugin: %v", err);
    }
}

internal static time.Duration expiryDelta => /* 10 * time.Second */ 10000000000;

internal static ж<clientCache> cache = newClientCache();

partial struct clientCache {
    internal sync.RWMutex mu;
    internal map<cacheKey, ж<oidcAuthProvider>> cache;
}

internal static ж<clientCache> newClientCache() {
    return Ꮡ(new clientCache(cache: new map<cacheKey, ж<oidcAuthProvider>>()));
}

partial struct cacheKey {
    internal @string clusterAddress;
    internal @string issuerURL;
    internal @string clientID;
}

internal static (ж<oidcAuthProvider>, bool) getClient⁔(/*this*/ ж<clientCache> Ꮡc, @string clusterAddress, @string issuer, @string clientID) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.RLock();
    /* defer c.mu.RUnlock() */ ᒐd1 = true;
    var (client, ok) = c.cache[new cacheKey(clusterAddress: clusterAddress, issuerURL: issuer, clientID: clientID), ꟷ];
    return (client, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡmu.RUnlock(); ᒐ.Run(); } }

internal static ж<oidcAuthProvider> setClient⁔(/*this*/ ж<clientCache> Ꮡc, @string clusterAddress, @string issuer, @string clientID, ж<oidcAuthProvider> client) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.Ꮡmu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    var key = new cacheKey(clusterAddress: clusterAddress, issuerURL: issuer, clientID: clientID);

    var (oldClient, ok) = c.cache[key, ꟷ]; if (ok) {
        return oldClient;
    }

    c.cache[key] = client;
    return client;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.Ꮡmu.Unlock(); ᒐ.Run(); } }

internal static (restclient.AuthProvider, error) newOIDCAuthProvider(@string clusterAddress, map<@string, @string> cfg, restclient.AuthProviderConfigPersister persister) {
    @string issuer = cfg[cfgIssuerURL];
    if (issuer == ""u8) {
        return (default, fmt.Errorf("Must provide %s"u8, cfgIssuerURL));
    }

    @string clientID = cfg[cfgClientID];
    if (clientID == ""u8) {
        return (default, fmt.Errorf("Must provide %s"u8, cfgClientID));
    }

    var (providerΔ1, ok) = cache.getClient(clusterAddress, issuer, clientID); if (ok) {
        return (new oidcAuthProviderжAuthProvider(providerΔ1), default);
    }

    if (len(cfg[cfgExtraScopes]) > 0) {
        klog.V(2).Infof("%s auth provider field depricated, refresh request don't send scopes",
            cfgExtraScopes);
    }

    slice<byte> certAuthData = default;
    error err = default;
    if (cfg[cfgCertificateAuthorityData] != "") {
        (certAuthData, err) = base64.StdEncoding.DecodeString(cfg[cfgCertificateAuthorityData]);
        if (err != nil) {
            return (default, err);
        }
    }

    ref var clientConfig = ref heap<restclient.Config>(new restclient.Config(
        TLSClientConfig: new restclient.TLSClientConfig(
            CAFile: cfg[cfgCertificateAuthority],
            CAData: certAuthData
        )
    ), out var ᏑclientConfig);

    (var trans, err) = restclient.TransportFor(ᏑclientConfig);
    if (err != nil) {
        return (default, err);
    }
    var hc = Ꮡ(new http.Client(Transport: trans));

    var provider = Ꮡ(new oidcAuthProvider(
        client: hc,
        now: time.Now,
        cfg: cfg,
        persister: persister
    ));

    return (new oidcAuthProviderжAuthProvider(cache.setClient(clusterAddress, issuer, clientID, provider)), default);
}

partial struct oidcAuthProvider {
    internal ж<http.Client> client;
    internal Func<time.Time> now;
    internal sync.Mutex mu;
    internal map<@string, @string> cfg;
    internal restclient.AuthProviderConfigPersister persister;
}

internal static http.RoundTripper WrapTransport⁔(/*this*/ ж<oidcAuthProvider> Ꮡp, http.RoundTripper rt) {
    return new roundTripperжRoundTripper(Ꮡ(new roundTripper(
        wrapped: rt,
        provider: Ꮡp
    )));
}

internal static error Login⁔(/*this*/ ref oidcAuthProvider p) {
    return errors.New("not yet implemented");
}

partial struct roundTripper {
    internal ж<oidcAuthProvider> provider;
    internal http.RoundTripper wrapped;
}

internal static net.RoundTripperWrapper _ᴛ1ʗ = new roundTripperжRoundTripperWrapper(Ꮡ(new roundTripper()));

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref roundTripper r, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (len(req.Header.Get("Authorization")) != 0) {
        return r.wrapped.RoundTrip(Ꮡreq);
    }
    var (token, err) = r.provider.idToken();
    if (err != nil) {
        return (default, err);
    }

    var r2 = @new<http.Request>();
    r2.Value = req;
    r2.Header = new http.Header(0);
    foreach (var (k, s) in req.Header) {
        r2.Header[k] = s;
    }
    var evalᴛ1 = fmt.Sprintf("Bearer %s"u8, token);
    r2.Header.Set("Authorization", evalᴛ1);

    return r.wrapped.RoundTrip(r2);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref roundTripper r) { return r.wrapped; }

internal static (@string, error) idToken⁔(/*this*/ ж<oidcAuthProvider> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    p.mu.Lock();
    /* defer p.mu.Unlock() */ ᒐd1 = true;

    var (idTokenΔ1, okΔ1) = p.cfg[cfgIDToken, ꟷ]; if (okΔ1 && len(idTokenΔ1) > 0) {
        var (valid, errΔ1) = idTokenExpired(p.now, idTokenΔ1);
        if (errΔ1 != nil) {
            return ("", errΔ1);
        }
        if (valid) {
            return (idTokenΔ1, default);
        }
    }

    ref var rt = ref heap<@string>(out var Ꮡrt);
    (rt, var ok) = p.cfg[cfgRefreshToken, ꟷ];
    if (!ok || len(rt) == 0) {
        return ("", errors.New("No valid id-token, and cannot refresh without refresh-token"));
    }

    var (tokenURL, err) = tokenEndpoint(p.client, p.cfg[cfgIssuerURL]);
    if (err != nil) {
        return ("", err);
    }

    ref var config = ref heap<oauth2.Config>(new oauth2.Config(
        ClientID: p.cfg[cfgClientID],
        ClientSecret: p.cfg[cfgClientSecret],
        Endpoint: new oauth2.Endpoint(TokenURL: tokenURL)
    ), out var Ꮡconfig);

    var ctx = context.WithValue(context.Background(), oauth2.HTTPClient, p.client.OrTypedNil());
    (var token, err) = Ꮡconfig.TokenSource(ctx, Ꮡ(new oauth2.Token(RefreshToken: rt))).Token();
    if (err != nil) {
        return ("", fmt.Errorf("failed to refresh token: %v"u8, err));
    }

    (var idToken, ok) = token.Extra("id_token")._<@string>(ᐧ);
    if (!ok) {
        return ("", fmt.Errorf("token response did not contain an id_token, either the scope \"openid\" wasn't requested upon login, or the provider doesn't support id_tokens as part of the refresh response"u8));
    }

    var newCfg = new map<@string, @string>();
    foreach (var (key, val) in p.cfg) {
        newCfg[key] = val;
    }

    if (token.RefreshToken != ""u8 && token.RefreshToken != rt) {
        newCfg[cfgRefreshToken] = token.RefreshToken;
    }
    newCfg[cfgIDToken] = idToken;

    err = p.persister.Persist(newCfg); if (err != nil) {
        return ("", fmt.Errorf("could not persist new tokens: %v"u8, err));
    }
    p.cfg = newCfg;

    return (idToken, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal partial struct tokenEndpoint_metadata /*dyn*/ {
    public @string TokenURL; /*`json:"token_endpoint"`*/
}

internal static (@string, error) tokenEndpoint(ж<http.Client> client, @string issuer) { GoFrame ᒐ = default; try {
    @string wellKnown = strings.TrimSuffix(issuer, "/") + "/.well-known/openid-configuration"u8;
    var (resp, err) = client.Get(wellKnown);
    if (err != nil) {
        return ("", err);
    }
    deferᶠ(resp.Body.Close, ref ᒐ);

    (var body, err) = io.ReadAll(resp.Body);
    if (err != nil) {
        return ("", err);
    }
    if (resp.StatusCode != http.StatusOK) {
        const nint n = 80;
        if (len(body) > n) {
            body = appendꓸꓸꓸ(body[..(int)(n)], slice<byte>("..."u8));
        }
        return ("", fmt.Errorf("oidc: failed to query metadata endpoint %s: %q"u8, resp.Status, body));
    }

    ref var metadata = ref heap(new tokenEndpoint_metadata(), out var Ꮡmetadata);
    var errΔ1 = json.Unmarshal(body, Ꮡmetadata); if (errΔ1 != nil) {
        return ("", fmt.Errorf("oidc: failed to decode provider discovery object: %v"u8, errΔ1));
    }
    if (metadata.TokenURL == ""u8) {
        return ("", fmt.Errorf("oidc: discovery object doesn't contain a token_endpoint"u8));
    }
    return (metadata.TokenURL, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal partial struct idTokenExpired_claims /*dyn*/ {
    public jsonTime Expiry; /*`json:"exp"`*/
}

internal static partial (bool, error) idTokenExpired(Func<time.Time> now, @string idToken) {
    var parts = strings.Split(idToken, ".");
    if (len(parts) != 3) {
        return (false, fmt.Errorf("ID Token is not a valid JWT"u8));
    }

    var (payload, err) = base64.RawURLEncoding.DecodeString(parts[1]);
    if (err != nil) {
        return (false, err);
    }
    ref var claims = ref heap(new idTokenExpired_claims(), out var Ꮡclaims);
    var errΔ1 = json.Unmarshal(payload, Ꮡclaims); if (errΔ1 != nil) {
        return (false, fmt.Errorf("parsing claims: %v"u8, errΔ1));
    }

    return (now().Add(expiryDelta).Before((time.Time)claims.Expiry), default);
}

partial struct jsonTime /*global::go.time_package.Time*/;

internal static error UnmarshalJSON⁔(/*this*/ ref jsonTime j, slice<byte> b) {
    ref var n = ref heap(new json.Number(), out var Ꮡn);
    {
        var err = json.Unmarshal(b, Ꮡn); if (err != nil) {
            return err;
        }
    }
    int64 unix = default;

    {
        var (t, err) = n.Int64(); if (err == nil) {
            unix = t;
        } else {
            var (f, errΔ1) = n.Float64();
            if (errΔ1 != nil) {
                return errΔ1;
            }
            unix = trunc<int64>(f);
        }
    }
    j = (jsonTime)time.Unix(unix, 0);
    return default;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ jsonTime j) {
    return json.Marshal(((time.Time)j).Unix());
}

} // end oidc_package
