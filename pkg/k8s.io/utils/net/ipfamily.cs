/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using fmt = fmt_package;
using net = go.net_package;
using go;

partial class net_package {

partial struct IPFamily /*@string*/;

public static readonly IPFamily IPFamilyUnknown = ""u8;
public static readonly IPFamily IPv4 = "4"u8;
public static readonly IPFamily IPv6 = "6"u8;

public static (bool, error) IsDualStackIPs(slice<netꓸIP> ips) {
    var v4Found = false;
    var v6Found = false;
    foreach (var (i, ip) in range(ips)) {
        var exprᴛ1 = IPFamilyOf(ip);
        switch (ᐧ) {
        case {} when exprᴛ1 == IPv4: {
            v4Found = true;
            break;
        }
        case {} when exprᴛ1 == IPv6: {
            v6Found = true;
            break;
        }
        default: {
            return (false, fmt.Errorf("invalid IP[%d]: %v"u8, i, ip));
        }}

    }

    return ((v4Found && v6Found), default);
}

public static (bool, error) IsDualStackIPStrings(slice<@string> ips) {
    var parsedIPs = new slice<netꓸIP>(0, len(ips));
    foreach (var (i, ip) in range(ips)) {
        var parsedIP = ParseIPSloppy(ip);
        if (parsedIP == nil) {
            return (false, fmt.Errorf("invalid IP[%d]: %v"u8, i, ip));
        }
        parsedIPs = append(parsedIPs, parsedIP);
    }
    return IsDualStackIPs(parsedIPs);
}

public static (bool, error) IsDualStackCIDRs(slice<ж<netꓸIPNet>> cidrs) {
    var v4Found = false;
    var v6Found = false;
    foreach (var (i, cidr) in range(cidrs)) {
        var exprᴛ1 = IPFamilyOfCIDR(cidr);
        switch (ᐧ) {
        case {} when exprᴛ1 == IPv4: {
            v4Found = true;
            break;
        }
        case {} when exprᴛ1 == IPv6: {
            v6Found = true;
            break;
        }
        default: {
            return (false, fmt.Errorf("invalid CIDR[%d]: %v"u8, i, cidr.OrTypedNil()));
        }}

    }

    return ((v4Found && v6Found), default);
}

public static (bool, error) IsDualStackCIDRStrings(slice<@string> cidrs) {
    var (parsedCIDRs, err) = ParseCIDRs(cidrs);
    if (err != nil) {
        return (false, err);
    }
    return IsDualStackCIDRs(parsedCIDRs);
}

public static IPFamily IPFamilyOf(netꓸIP ip) {
    switch (ᐧ) {
    case {} when ip.To4() != nil: {
        return IPv4;
    }
    case {} when ip.To16() != nil: {
        return IPv6;
    }
    default: {
        return IPFamilyUnknown;
    }}

}

public static partial IPFamily IPFamilyOfString(@string ip) {
    return IPFamilyOf(ParseIPSloppy(ip));
}

public static IPFamily IPFamilyOfCIDR(ж<netꓸIPNet> Ꮡcidr) {
    ref var cidr = ref Ꮡcidr.DerefOrNull();

    if (Ꮡcidr == nil) {
        return IPFamilyUnknown;
    }
    return IPFamilyOf(cidr.IP);
}

public static partial IPFamily IPFamilyOfCIDRString(@string cidr) {
    var (ip, _, _) = ParseCIDRSloppy(cidr);
    return IPFamilyOf(ip);
}

public static bool IsIPv6(netꓸIP netIP) {
    return IPFamilyOf(netIP) == IPv6;
}

public static bool IsIPv6String(@string ip) {
    return IPFamilyOfString(ip) == IPv6;
}

public static bool IsIPv6CIDR(ж<netꓸIPNet> cidr) {
    return IPFamilyOfCIDR(cidr) == IPv6;
}

public static bool IsIPv6CIDRString(@string cidr) {
    return IPFamilyOfCIDRString(cidr) == IPv6;
}

public static bool IsIPv4(netꓸIP netIP) {
    return IPFamilyOf(netIP) == IPv4;
}

public static bool IsIPv4String(@string ip) {
    return IPFamilyOfString(ip) == IPv4;
}

public static bool IsIPv4CIDR(ж<netꓸIPNet> cidr) {
    return IPFamilyOfCIDR(cidr) == IPv4;
}

public static bool IsIPv4CIDRString(@string cidr) {
    return IPFamilyOfCIDRString(cidr) == IPv4;
}

} // end net_package
