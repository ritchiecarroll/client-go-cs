// Copyright 2009 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using IP = go.net_package.IP;
global using IPNet = go.net_package.IPNet;
global using ParseError = go.net_package.ParseError;

namespace go.k8s.io.utils.@internal.third_party.forked.golang;

using stdnet = go.net_package;
using go;
using net = go.net_package;

partial class net_package {

public static UntypedInt IPv4len => /* stdnet.IPv4len */ 4;
public static UntypedInt IPv6len => /* stdnet.IPv6len */ 16;

public static readonly ж<Func<nint, nint, stdnet.IPMask>> ᏑCIDRMask = new StaticBox<Func<nint, nint, stdnet.IPMask>>(stdnet.CIDRMask);
public static ref Func<nint, nint, stdnet.IPMask> CIDRMask => ref ((StaticBox<Func<nint, nint, stdnet.IPMask>>)ᏑCIDRMask).ValueSlot;
public static readonly ж<Func<byte, byte, byte, byte, stdnet.IP>> ᏑIPv4 = new StaticBox<Func<byte, byte, byte, byte, stdnet.IP>>(stdnet.IPv4);
public static ref Func<byte, byte, byte, byte, stdnet.IP> IPv4 => ref ((StaticBox<Func<byte, byte, byte, byte, stdnet.IP>>)ᏑIPv4).ValueSlot;

internal static IP parseIPv4(@string s) {
    array<byte> p = new(4); /* IPv4len */
    for (nint i = 0; i < IPv4len; i++) {
        if (len(s) == 0) {
            return default;
        }
        if (i > 0) {
            if (s[0] != '.') {
                return default;
            }
            s = s[1..];
        }
        var (n, c, ok) = dtoi(s);
        if (!ok || n > 0xFF) {
            return default;
        }
        s = s.slice(c);
        p[i] = (byte)n;
    }
    if (len(s) != 0) {
        return default;
    }
    return IPv4(p[0], p[1], p[2], p[3]);
}

internal static IP /*ip*/ parseIPv6(@string s) {
    IP ip = default;

    ip = new IP(IPv6len);
    nint ellipsis = -1;

    if (len(s) >= 2 && s[0] == ':' && s[1] == ':') {
        ellipsis = 0;
        s = s[2..];
        if (len(s) == 0) {
            return ip;
        }
    }

    nint i = 0;
    while (i < IPv6len) {
        var (n, c, ok) = xtoi(s);
        if (!ok || n > 0xFFFF) {
            return default;
        }

        if (c < len(s) && s[c] == '.') {
            if (ellipsis < 0 && i != (nint)(IPv6len - IPv4len)) {
                return default;
            }
            if (i + (nint)IPv4len > IPv6len) {
                return default;
            }
            var ip4 = parseIPv4(s);
            if (ip4 == nil) {
                return default;
            }
            ip[i] = ip4[12];
            ip[i + 1] = ip4[13];
            ip[i + 2] = ip4[14];
            ip[i + 3] = ip4[15];
            s = "";
            i += IPv4len;
            break;
        }

        ip[i] = (byte)(n >> 8);
        ip[i + 1] = (byte)n;
        i += 2;

        s = s.slice(c);
        if (len(s) == 0) {
            break;
        }

        if (s[0] != ':' || len(s) == 1) {
            return default;
        }
        s = s[1..];

        if (s[0] == ':') {
            if (ellipsis >= 0) {
                return default;
            }
            ellipsis = i;
            s = s[1..];
            if (len(s) == 0) {
                break;
            }
        }
    }

    if (len(s) != 0) {
        return default;
    }

    if (i < IPv6len) {
        if (ellipsis < 0) {
            return default;
        }
        nint n = (nint)IPv6len - i;
        for (nint j = i - 1; j >= ellipsis; j--) {
            ip[j + n] = ip[j];
        }
        for (nint j = ellipsis + n - 1; j >= ellipsis; j--) {
            ip[j] = 0;
        }
    } else if (ellipsis >= 0) {
        return default;
    }
    return ip;
}

public static IP ParseIP(@string s) {
    for (nint i = 0; i < len(s); i++) {
        switch (s[i]) {
        case (byte)'.': {
            return parseIPv4(s);
        }
        case (byte)':': {
            return parseIPv6(s);
        }}

    }
    return default;
}

public static partial (IP, ж<IPNet>, error) ParseCIDR(@string s) {
    nint i = indexByteString(s, (byte)'/');
    if (i < 0) {
        return (default, default, new stdnet.ParseErrorжerror(Ꮡ(new ParseError(Type: "CIDR address", Text: s))));
    }
    @string addr = s.slice(0, i);
    @string mask = s.slice(i + 1);
    nint iplen = IPv4len;
    var ip = parseIPv4(addr);
    if (ip == nil) {
        iplen = IPv6len;
        ip = parseIPv6(addr);
    }
    (var n, i, var ok) = dtoi(mask);
    if (ip == nil || !ok || i != len(mask) || n < 0 || n > 8 * iplen) {
        return (default, default, new stdnet.ParseErrorжerror(Ꮡ(new ParseError(Type: "CIDR address", Text: s))));
    }
    var m = CIDRMask(n, 8 * iplen);
    return (ip, Ꮡ(new IPNet(IP: ip.Mask(m), Mask: m)), default);
}

internal static nint indexByteString(@string s, byte c) {
    for (nint i = 0; i < len(s); i++) {
        if (s[i] == c) {
            return i;
        }
    }
    return -1;
}

} // end net_package
