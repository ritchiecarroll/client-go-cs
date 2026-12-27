// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using errors = errors_package;
using fs = global::go.io.fs_package;
using http = net.http_package;
using os = os_package;
using time = time_package;
using global::go.io;
using net;

partial class loading_package {

public delegate void Option(ж<options> _);

partial struct httpOptions {
    internal time.Duration httpTimeout;
    internal @string basicAuthUsername;
    internal @string basicAuthPassword;
    internal map<@string, @string> customHeaders;
    internal ж<http.Client> client;
}

partial struct fileOptions {
    internal fs.ReadFileFS fs;
    internal @string root;
}

public partial struct options {
    /*embed*/ internal httpOptions httpOptions;
    /*embed*/ internal fileOptions fileOptions;
}

internal static Func<@string, (slice<byte>, error)> ReadFileFunc⁔(/*this*/ fileOptions fo) {
    if (fo.root != ""u8) {
        @string root = fo.root;

        return [GoFunc("fileOptions.ReadFileFunc.func1")] (@string name) => { GoFrame ᒐ = default; try {
            var (r, err) = os.OpenRoot(root);
            if (err != nil) {
                return (default, errors.Join(err, ErrLoader));
            }
            var rʗ1 = r;
            defer([GoFunc("fileOptions.ReadFileFunc.func1.1")] () => {
                _ = rʗ1.Close();
            }, ref ᒐ);

            return r.ReadFile(name);
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } };
    }

    if (fo.fs == nil) {
        return os.ReadFile;
    }

    return fo.fs.ReadFile;
}

public static Option WithTimeout(time.Duration timeout) {
    return [GoFunc("WithTimeout.func1")] (ж<options> o) => {
        o.httpTimeout = timeout;
    };
}

public static Option WithBasicAuth(@string username, @string password) {
    return [GoFunc("WithBasicAuth.func1")] (ж<options> o) => {
        o.basicAuthUsername = username;
        o.basicAuthPassword = password;
    };
}

public static Option WithCustomHeaders(map<@string, @string> headers) {
    var headersʗ1 = headers;
    return [GoFunc("WithCustomHeaders.func1")] (ж<options> o) => {
        if (o.customHeaders == nil) {
            o.customHeaders = new map<@string, @string>(len(headersʗ1));
        }

        foreach (var (header, value) in headersʗ1) {
            o.customHeaders[header] = value;
        }
    };
}

public static Option WithHTTPClient(ж<http.Client> Ꮡclient) {
    ref var client = ref Ꮡclient.DerefOrNull();

    return [GoFunc("WithHTTPClient.func1")] (ж<options> o) => {
        o.client = Ꮡclient;
    };
}

public static Option WithFS(fs.FS filesystem) {
    return [GoFunc("WithFS.func1")] (ж<options> o) => {
        o.root = "";
        var (rfs, ok) = filesystem._<fs.ReadFileFS>(ᐧ); if (ok) {
            o.fs = rfs;

            return;
        }
        o.fs = new readFileFS(FS: filesystem);
    };
}

public static Option WithRoot(@string dir) {
    return [GoFunc("WithRoot.func1")] (ж<options> o) => {
        o.root = dir;
        o.fs = default;
    };
}

partial struct readFileFS {
    /*embed*/ public global::go.io.fs_package.FS FS;
}

internal static (slice<byte>, error) ReadFile⁔(/*this*/ readFileFS r, @string name) {
    return fs.ReadFile(r.FS, name);
}

internal static options optionsWithDefaults(slice<Option> opts) {
    time.Duration defaultTimeout = /* 30 * time.Second */ 30000000000;

    ref var o = ref heap<options>(new options(
        httpOptions: new httpOptions(
            httpTimeout: defaultTimeout,
            client: http.DefaultClient
        )
    ), out var Ꮡo);

    foreach (var (_, apply) in range(opts)) {
        apply(Ꮡo);
    }

    return o;
}

} // end loading_package
