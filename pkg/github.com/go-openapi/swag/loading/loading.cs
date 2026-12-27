// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using context = context_package;
using embed = embed_package;
using fmt = fmt_package;
using io = io_package;
using log = log_package;
using http = net.http_package;
using url = net.url_package;
using path = path_package;
using filepath = global::go.path.filepath_package;
using runtime = runtime_package;
using strings = strings_package;
using global::go.path;
using net;
using time = time_package;
using ꓸꓸꓸOption = variadic<loading_package.Option>;

partial class loading_package {

public static partial (slice<byte>, error) LoadFromFileOrHTTP(@string pth, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    var o = optionsWithDefaults(opts);
    return LoadStrategy(pth, o.ReadFileFunc(), loadHTTPBytes(opts.ꓸꓸꓸ), opts.ꓸꓸꓸ)(pth);
}

public static Func<@string, (slice<byte>, error)> LoadStrategy(@string pth, Func<@string, (slice<byte>, error)> local, Func<@string, (slice<byte>, error)> remote, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    if (hasHTTPScheme(pth)) {
        return remote;
    }
    var o = optionsWithDefaults(opts);
    var (_, isEmbedFS) = o.fs._<embed.FS>(ᐧ);
    var isFSBacked = o.fs != nil || o.root != ""u8;

    return [GoFunc("LoadStrategy.func1")] (@string p) => {
        var (upth, err) = url.PathUnescape(p);
        if (err != nil) {
            return (default, err);
        }

        var (cpth, hasPrefix) = strings.CutPrefix(upth, "file://");
        if (!hasPrefix || isFSBacked || runtime.GOOS != "windows"u8) {
            if (isEmbedFS) {
                return local(strings.TrimLeft(filepath.ToSlash(cpth), "./"));
            }

            if (isFSBacked) {
                return local(filepath.ToSlash(cpth));
            }

            return local(filepath.FromSlash(cpth));
        }

        (var u, err) = url.Parse(filepath.ToSlash(upth));
        if (err != nil) {
            return (default, err);
        }

        if (u.Host != ""u8) {
            upth = path.Clean(strings.Join([u.Host, u.Path], @"/"));
            if (!strings.HasSuffix(u.Host, ":") && u.Host[0] != '.') {
                upth = "//"u8 + upth;
            }
        } else {
            upth = strings.TrimPrefix(upth, @"file://");
            var (first, _, _) = strings.Cut(strings.TrimPrefix(u.Path, "/"), "/");
            if (strings.HasSuffix(first, ":")) {
                upth = strings.TrimPrefix(upth, @"/");
            }
        }

        return local(filepath.FromSlash(upth));
    };
}

internal static bool hasHTTPScheme(@string pth) {
    foreach (var (_, scheme) in range(array<@string>(["http://", "https://"]))) {
        if (len(pth) >= len(scheme) && strings.EqualFold(pth.slice(0, len(scheme)), scheme)) {
            return true;
        }
    }

    return false;
}

internal static Func<@string, (slice<byte>, error)> loadHTTPBytes(params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    ref var o = ref heap<options>(optionsWithDefaults(opts), out var Ꮡo);

    var oʗ1 = o;
    return [GoFunc("loadHTTPBytes.func1")] (@string path) => { GoFrame ᒐ = default; try {
        var client = oʗ1.client;
        var timeoutCtx = context.Background();
        Action cancel = default;

        if (oʗ1.httpTimeout > 0) {
            (timeoutCtx, var cancelᴛ1) = context.WithTimeout(timeoutCtx, oʗ1.httpTimeout);
            cancel = (cancelᴛ1 is {} fnᴛ1 ? new Action(fnᴛ1) : null);
            var cancelʗ1 = cancel;
            defer(cancelʗ1, ref ᒐ);
        }

        var (req, err) = http.NewRequestWithContext(timeoutCtx, http.MethodGet, path, default);
        if (err != nil) {
            return (default, err);
        }

        if (oʗ1.basicAuthUsername != ""u8 && oʗ1.basicAuthPassword != ""u8) {
            req.SetBasicAuth(oʗ1.basicAuthUsername, oʗ1.basicAuthPassword);
        }

        foreach (var (key, val) in oʗ1.customHeaders) {
            req.Header.Set(key, val);
        }

        (var resp, err) = client.Do(req);
        var respʗ1 = resp;
        defer([GoFunc("loadHTTPBytes.func1.1")] () => {
            if (respʗ1 != nil) {
                var e = respʗ1.Body.Close(); if (e != nil) {
                    log.Println(e);
                }
            }
        }, ref ᒐ);
        if (err != nil) {
            return (default, err);
        }

        if (resp.StatusCode != http.StatusOK) {
            return (default, fmt.Errorf("could not access document at %q [%s]: %w"u8, path, resp.Status, ErrLoader));
        }

        return io.ReadAll(resp.Body);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } };
}

} // end loading_package
