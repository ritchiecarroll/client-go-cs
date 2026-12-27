// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using json = encoding.json_package;
using time = time_package;
using loading = global::go.github.com.go_openapi.swag.loading_package;
using encoding;
using global::go.github.com.go_openapi.swag;
using ꓸꓸꓸloadingꓸOption = variadic<global::go.github.com.go_openapi.swag.loading_package.Option>;

partial class swag_package {

public static readonly ж<time.Duration> ᏑLoadHTTPTimeout = new StaticBox<time.Duration>((time.Duration)(30000000000L));
public static ref time.Duration LoadHTTPTimeout => ref ((StaticBox<time.Duration>)ᏑLoadHTTPTimeout).ValueSlot;
public static readonly ж<@string> ᏑLoadHTTPBasicAuthUsername = new StaticBox<@string>("");
public static ref @string LoadHTTPBasicAuthUsername => ref ((StaticBox<@string>)ᏑLoadHTTPBasicAuthUsername).ValueSlot;
public static readonly ж<@string> ᏑLoadHTTPBasicAuthPassword = new StaticBox<@string>("");
public static ref @string LoadHTTPBasicAuthPassword => ref ((StaticBox<@string>)ᏑLoadHTTPBasicAuthPassword).ValueSlot;
public static readonly ж<map<@string, @string>> ᏑLoadHTTPCustomHeaders = new StaticBox<map<@string, @string>>(new map<@string, @string>{});
public static ref map<@string, @string> LoadHTTPCustomHeaders => ref ((StaticBox<map<@string, @string>>)ᏑLoadHTTPCustomHeaders).ValueSlot;

public static partial (slice<byte>, error) LoadFromFileOrHTTP(@string pth, params ꓸꓸꓸloadingꓸOption optsʗp) {
    var opts = optsʗp.slice();

    return loading.LoadFromFileOrHTTP(pth, loadingOptionsWithDefaults(opts).ꓸꓸꓸ);
}

public static (slice<byte>, error) LoadFromFileOrHTTPWithTimeout(@string pth, time.Duration timeout, params ꓸꓸꓸloadingꓸOption optsʗp) {
    var opts = optsʗp.slice();

    opts = append(opts, loading.WithTimeout(timeout));

    return LoadFromFileOrHTTP(pth, opts.ꓸꓸꓸ);
}

public static Func<@string, (slice<byte>, error)> LoadStrategy(@string pth, Func<@string, (slice<byte>, error)> local, Func<@string, (slice<byte>, error)> remote, params ꓸꓸꓸloadingꓸOption optsʗp) {
    var opts = optsʗp.slice();

    return loading.LoadStrategy(pth, local, remote, loadingOptionsWithDefaults(opts).ꓸꓸꓸ);
}

public static bool YAMLMatcher(@string path) { return loading.YAMLMatcher(path); }

public static (json.RawMessage, error) YAMLDoc(@string path) {
    return loading.YAMLDoc(path);
}

public static (any, error) YAMLData(@string path) {
    return loading.YAMLData(path);
}

internal static slice<loading.Option> loadingOptionsWithDefaults(slice<loading.Option> opts) {
    const nint defaultOptions = 3;
    var o = new slice<loading.Option>(0, defaultOptions + len(opts));
    o = appendꓸꓸꓸ(o, slice<loading.Option>([
        loading.WithTimeout(LoadHTTPTimeout),
        loading.WithBasicAuth(LoadHTTPBasicAuthUsername, LoadHTTPBasicAuthPassword),
        loading.WithCustomHeaders(LoadHTTPCustomHeaders)
    ]));
    o = appendꓸꓸꓸ(o, opts);

    return o;
}

} // end swag_package
