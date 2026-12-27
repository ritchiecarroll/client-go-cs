// SPDX-FileCopyrightText: Copyright (c) 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.jsonreference;

using url = net.url_package;
using regexp = regexp_package;
using strings = strings_package;
using net;

partial class internal_package {

internal static readonly @string defaultHTTPPort = ":80"u8;
internal static readonly @string defaultHTTPSPort = ":443"u8;

internal static ж<regexp.Regexp> rxPort = regexp.MustCompile(@"(:\d+)/?$");
internal static ж<regexp.Regexp> rxDupSlashes = regexp.MustCompile(@"/{2,}");

public static void NormalizeURL(ж<url.URL> Ꮡu) {
    ref var u = ref Ꮡu.DerefOrNull();

    lowercaseScheme(ref (Ꮡu).DerefOrNull());
    lowercaseHost(ref (Ꮡu).DerefOrNull());
    removeDefaultPort(ref (Ꮡu).DerefOrNull());
    removeDuplicateSlashes(ref (Ꮡu).DerefOrNull());

    u.RawPath = "";
    u.RawFragment = "";
}

internal static void lowercaseScheme(ref url.URL u) {
    if (len(u.Scheme) > 0) {
        u.Scheme = strings.ToLower(u.Scheme);
    }
}

internal static void lowercaseHost(ref url.URL u) {
    if (len(u.Host) > 0) {
        u.Host = strings.ToLower(u.Host);
    }
}

internal static void removeDefaultPort(ref url.URL u) {
    if (len(u.Host) > 0) {
        @string scheme = strings.ToLower(u.Scheme);
        u.Host = rxPort.ReplaceAllStringFunc(u.Host, [GoFunc("removeDefaultPort.func1")] (@string val) => {
            if ((scheme == "http"u8 && val == defaultHTTPPort) || (scheme == "https"u8 && val == defaultHTTPSPort)) {
                return "";
            }
            return val;
        });
    }
}

internal static void removeDuplicateSlashes(ref url.URL u) {
    if (len(u.Path) > 0) {
        u.Path = rxDupSlashes.ReplaceAllString(u.Path, "/");
    }
}

} // end internal_package
