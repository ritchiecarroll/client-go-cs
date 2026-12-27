namespace go.golang.org.x;

using context = context_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using mime = mime_package;
using http = net.http_package;
using url = net.url_package;
using strings = strings_package;
using time = time_package;
using @internal = go.golang.org.x.oauth2.internal_package;
using encoding;
using go.golang.org.x.oauth2;
using net;
using ꓸꓸꓸAuthCodeOption = variadic<oauth2_package.AuthCodeOption>;

partial class oauth2_package {

internal static readonly @string errAuthorizationPending = "authorization_pending"u8;
internal static readonly @string errSlowDown = "slow_down"u8;
internal static readonly @string errAccessDenied = "access_denied"u8;
internal static readonly @string errExpiredToken = "expired_token"u8;

partial struct DeviceAuthResponse {
    public @string DeviceCode; /*`json:"device_code"`*/
    public @string UserCode; /*`json:"user_code"`*/
    public @string VerificationURI; /*`json:"verification_uri"`*/
    public @string VerificationURIComplete; /*`json:"verification_uri_complete,omitempty"`*/
    public time.Time Expiry; /*`json:"expires_in,omitempty"`*/
    public int64 Interval; /*`json:"interval,omitempty"`*/
}

internal partial struct MarshalJSON_Alias /*DeviceAuthResponse*/;

internal partial struct MarshalJSON_type /*dyn*/ {
    public int64 ExpiresIn; /*`json:"expires_in,omitempty"`*/
    /*embed*/ public ж<MarshalJSON_Alias> Alias;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ DeviceAuthResponse dʗp) {
    ref var d = ref heap(dʗp, out var Ꮡd);

    ref var expiresIn = ref heap(new int64(), out var ᏑexpiresIn);
    if (!d.Expiry.IsZero()) {
        expiresIn = (int64)time.Until(d.Expiry).Seconds();
    }
    return json.Marshal(Ꮡ(new MarshalJSON_type(
        ExpiresIn: expiresIn,
        Alias: Ꮡd.Reinterpret<DeviceAuthResponse, MarshalJSON_Alias>()
    )));
}

internal partial struct UnmarshalJSON_Alias /*DeviceAuthResponse*/;

internal partial struct UnmarshalJSON_aux /*dyn*/ {
    public int64 ExpiresIn; /*`json:"expires_in"`*/
    public @string VerificationURL; /*`json:"verification_url"`*/
    /*embed*/ public ж<UnmarshalJSON_Alias> Alias;
}

internal static error UnmarshalJSON⁔(/*this*/ ж<DeviceAuthResponse> Ꮡc, slice<byte> data) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var aux = ref heap<ж<UnmarshalJSON_aux>>(Ꮡ(new UnmarshalJSON_aux(
        Alias: Ꮡc.Reinterpret<DeviceAuthResponse, UnmarshalJSON_Alias>()
    )), out var Ꮡaux);
    var err = json.Unmarshal(data, Ꮡaux); if (err != nil) {
        return err;
    }
    if ((~aux).ExpiresIn != 0) {
        c.Expiry = time.Now().UTC().Add(time.Second * ((time.Duration)(~aux).ExpiresIn));
    }
    if (c.VerificationURI == ""u8) {
        c.VerificationURI = aux.Value.VerificationURL;
    }
    return default;
}

internal static (ж<DeviceAuthResponse>, error) DeviceAuth⁔(/*this*/ ж<Config> Ꮡc, context.Context ctx, params ꓸꓸꓸAuthCodeOption optsʗp) {
    var opts = optsʗp.sslice();
    ref var c = ref Ꮡc.DerefOrNull();

    var v = new url.Values(new map<@string, slice<@string>>{
        ["client_id"] = [c.ClientID]
    });
    if (len(c.Scopes) > 0) {
        v.Set("scope", strings.Join(c.Scopes, " "));
    }
    foreach (var (_, opt) in range(opts)) {
        opt.setValue(v);
    }
    return retrieveDeviceAuth(ctx, ref (Ꮡc).DerefOrNull(), v);
}

internal partial struct retrieveDeviceAuth_tj /*dyn*/ {
    public @string ErrorCode; /*`json:"error"`*/
    public @string ErrorDescription; /*`json:"error_description"`*/
    public @string ErrorURI; /*`json:"error_uri"`*/
}

internal static (ж<DeviceAuthResponse>, error) retrieveDeviceAuth(context.Context ctx, ref Config c, url.Values v) {
    if (c.Endpoint.DeviceAuthURL == ""u8) {
        return (default, errors.New("endpoint missing DeviceAuthURL"));
    }

    var evalᴛ1 = v.Encode();
    var evalᴛ2 = strings.NewReader(evalᴛ1);
    var (req, err) = http.NewRequest("POST", c.Endpoint.DeviceAuthURL, new strings_ReaderжReader(evalᴛ2));
    if (err != nil) {
        return (default, err);
    }
    req.Header.Set("Content-Type", "application/x-www-form-urlencoded");
    req.Header.Set("Accept", "application/json");

    var t = time.Now();
    (var r, err) = @internal.ContextClient(ctx).Do(req);
    if (err != nil) {
        return (default, err);
    }

    (var body, err) = io.ReadAll(io.LimitReader(r.Body, (int64)1 << 20));
    if (err != nil) {
        return (default, fmt.Errorf("oauth2: cannot auth device: %v"u8, err));
    }
    nint code = r.StatusCode; if (code < 200 || code > 299) {
        var retrieveError = Ꮡ(new RetrieveError(
            Response: r,
            Body: body
        ));

        var (content, _, _) = mime.ParseMediaType(r.Header.Get("Content-Type"));
        switch (ᐧ) {
        case {} when content == "application/x-www-form-urlencoded"u8 || content == "text/plain"u8: {
            var (vals, errΔ2) = url.ParseQuery((@string)body);
            if (errΔ2 != nil) {
                return (default, new RetrieveErrorжerror(retrieveError));
            }
            retrieveError.ErrorCode = vals.Get("error");
            retrieveError.ErrorDescription = vals.Get("error_description");
            retrieveError.ErrorURI = vals.Get("error_uri");
            break;
        }
        default: {
            ref var tj = ref heap(new retrieveDeviceAuth_tj(), out var Ꮡtj);
            if (json.Unmarshal(body, Ꮡtj) != nil) {
                return (default, new RetrieveErrorжerror(retrieveError));
            }
            retrieveError.ErrorCode = tj.ErrorCode;
            retrieveError.ErrorDescription = tj.ErrorDescription;
            retrieveError.ErrorURI = tj.ErrorURI;
            break;
        }}

        return (default, new RetrieveErrorжerror(retrieveError));
    }

    ref var da = ref heap<ж<DeviceAuthResponse>>(Ꮡ(new DeviceAuthResponse()), out var Ꮡda);
    err = json.Unmarshal(body, Ꮡda);
    if (err != nil) {
        return (default, fmt.Errorf("unmarshal %s"u8, err));
    }

    if (!da.Expiry.IsZero()) {
        var evalᴛ3 = time.Since(t);
        var evalᴛ4 = da.Expiry.Add(-evalᴛ3);
        da.Expiry = evalᴛ4;
    }

    return (da, default);
}

internal static (ж<Token>, error) DeviceAccessToken⁔(/*this*/ ж<Config> Ꮡc, context.Context ctx, ж<DeviceAuthResponse> Ꮡda, params ꓸꓸꓸAuthCodeOption optsʗp) { GoFrame ᒐ = default; try {
    var opts = optsʗp.sslice();
    ref var c = ref Ꮡc.DerefOrNull();
    ref var da = ref Ꮡda.DerefOrNull();

    if (!da.Expiry.IsZero()) {
        context.CancelFunc cancel = default;
        (ctx, cancel) = context.WithDeadline(ctx, da.Expiry);
        var cancelʗ1 = cancel;
        defer(() => cancelʗ1(), ref ᒐ);
    }

    var v = new url.Values(new map<@string, slice<@string>>{
        ["client_id"] = [c.ClientID],
        ["grant_type"] = ["urn:ietf:params:oauth:grant-type:device_code"],
        ["device_code"] = [da.DeviceCode]
    });
    if (len(c.Scopes) > 0) {
        v.Set("scope", strings.Join(c.Scopes, " "));
    }
    foreach (var (_, opt) in range(opts)) {
        opt.setValue(v);
    }

    var interval = da.Interval;
    if (interval == 0) {
        interval = 5;
    }

    var ticker = time.NewTicker(((time.Duration)interval) * time.Second);
    var tickerʗ1 = ticker;
    defer(tickerʗ1.Stop, ref ᒐ);
    for (;;) {
        var selᴛ1 = ctx.Done();
        var selᴛ2 = ticker.C;
        switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            return (default, ctx.Err());
        }
        case 1 when selᴛ2.ꟷᐳ(out _): {
            var (tok, err) = retrieveToken(ctx, Ꮡc, v);
            if (err == nil) {
                return (tok, default);
            }

            var (e, ok) = err._<ж<RetrieveError>>(ᐧ);
            if (!ok) {
                return (default, err);
            }
            var exprᴛ1 = e.ErrorCode;
            var matchᴛ1 = false;
            if (exprᴛ1 == errSlowDown) { matchᴛ1 = true;
                interval += 5;
                ticker.Reset(((time.Duration)interval) * time.Second);
            }
            else if (exprᴛ1 == errAuthorizationPending) { matchᴛ1 = true;
            }
            else if (exprᴛ1 == errAccessDenied || exprᴛ1 == errExpiredToken) { matchᴛ1 = true;
                fallthrough = true;
            }
            if (fallthrough || !matchᴛ1) { /* default: */
                return (tok, err);
            }

            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end oauth2_package
