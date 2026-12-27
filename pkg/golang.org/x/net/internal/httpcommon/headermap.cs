// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.@internal;

using textproto = go.net.textproto_package;
using sync = sync_package;
using go.net;

partial class httpcommon_package {

internal static readonly ж<sync.Once> ᏑcommonBuildOnce = new StaticBox<sync.Once>(default(sync.Once));
internal static ref sync.Once commonBuildOnce => ref ((StaticBox<sync.Once>)ᏑcommonBuildOnce).ValueSlot;
internal static map<@string, @string> commonLowerHeader;
internal static map<@string, @string> commonCanonHeader;

internal static void buildCommonHeaderMapsOnce() {
    ᏑcommonBuildOnce.Do(buildCommonHeaderMaps);
}

internal static void buildCommonHeaderMaps() {
    var common = slice<@string>([
        "accept",
        "accept-charset",
        "accept-encoding",
        "accept-language",
        "accept-ranges",
        "age",
        "access-control-allow-credentials",
        "access-control-allow-headers",
        "access-control-allow-methods",
        "access-control-allow-origin",
        "access-control-expose-headers",
        "access-control-max-age",
        "access-control-request-headers",
        "access-control-request-method",
        "allow",
        "authorization",
        "cache-control",
        "content-disposition",
        "content-encoding",
        "content-language",
        "content-length",
        "content-location",
        "content-range",
        "content-type",
        "cookie",
        "date",
        "etag",
        "expect",
        "expires",
        "from",
        "host",
        "if-match",
        "if-modified-since",
        "if-none-match",
        "if-unmodified-since",
        "last-modified",
        "link",
        "location",
        "max-forwards",
        "origin",
        "proxy-authenticate",
        "proxy-authorization",
        "range",
        "referer",
        "refresh",
        "retry-after",
        "server",
        "set-cookie",
        "strict-transport-security",
        "trailer",
        "transfer-encoding",
        "user-agent",
        "vary",
        "via",
        "www-authenticate",
        "x-forwarded-for",
        "x-forwarded-proto"
    ]);
    commonLowerHeader = new map<@string, @string>(len(common));
    commonCanonHeader = new map<@string, @string>(len(common));
    foreach (var (_, v) in range(common)) {
        @string chk = textproto.CanonicalMIMEHeaderKey(v);
        commonLowerHeader[chk] = v;
        commonCanonHeader[v] = chk;
    }
}

public static (@string lower, bool ascii) LowerHeader(@string v) {
    buildCommonHeaderMapsOnce();
    var (s, ok) = commonLowerHeader[v, ꟷ]; if (ok) {
        return (s, true);
    }
    return asciiToLower(v);
}

public static @string CanonicalHeader(@string v) {
    buildCommonHeaderMapsOnce();
    var (s, ok) = commonCanonHeader[v, ꟷ]; if (ok) {
        return s;
    }
    return textproto.CanonicalMIMEHeaderKey(v);
}

public static (@string, bool) CachedCanonicalHeader(@string v) {
    buildCommonHeaderMapsOnce();
    var (s, ok) = commonCanonHeader[v, ꟷ];
    return (s, ok);
}

} // end httpcommon_package
