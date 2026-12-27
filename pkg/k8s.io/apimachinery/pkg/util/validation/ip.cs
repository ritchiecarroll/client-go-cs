/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using net = net_package;
using netip = go.net.netip_package;
using slices = slices_package;
using field = go.k8s.io.apimachinery.pkg.util.validation.field_package;
using klog = go.k8s.io.klog.v2.klog_package;
using netutils = go.k8s.io.utils.net_package;
using go.k8s.io.apimachinery.pkg.util.validation;
using go.k8s.io.klog.v2;
using go.net;

partial class validation_package {

internal static partial (net.IP, field.ErrorList) parseIP(ж<field.Path> fldPath, @string value, bool strictValidation) {
    field.ErrorList allErrors = default;

    var ip = netutils.ParseIPSloppy(value);
    if (ip == nil) {
        allErrors = append(allErrors, field.Invalid(fldPath, value, "must be a valid IP address, (e.g. 10.9.8.7 or 2001:db8::ffff)"));
        return (default, allErrors);
    }

    if (strictValidation) {
        var (addr, err) = netip.ParseAddr(value);
        if (err != nil) {
            allErrors = append(allErrors, field.Invalid(fldPath, value, "must not have leading 0s"));
        }
        if (addr.Is4In6()) {
            allErrors = append(allErrors, field.Invalid(fldPath, value, "must not be an IPv4-mapped IPv6 address"));
        }
    }

    return (ip, allErrors);
}

public static field.ErrorList IsValidIPForLegacyField(ж<field.Path> fldPath, @string value, bool strictValidation, slice<@string> validOldIPs) {
    if (slices.Contains(validOldIPs, value)) {
        return default;
    }
    var (_, allErrors) = parseIP(fldPath, value, strictValidation);
    return allErrors.WithOrigin("format=ip-sloppy");
}

public static field.ErrorList IsValidIP(ж<field.Path> fldPath, @string value) {
    var (ip, allErrors) = parseIP(fldPath, value, true);
    if (len(allErrors) != 0) {
        return allErrors.WithOrigin("format=ip-strict");
    }

    if (value != ip.String()) {
        allErrors = append(allErrors, field.Invalid(fldPath, value, fmt.Sprintf("must be in canonical form (%q)"u8, ip.String())));
    }
    return allErrors.WithOrigin("format=ip-strict");
}

public static partial slice<@string> GetWarningsForIP(ж<field.Path> fldPath, @string value) {
    var ip = netutils.ParseIPSloppy(value);
    if (ip == nil) {
        klog.ErrorS(default, "GetWarningsForIP called on value that was not validated with IsValidIPForLegacyField", "field", fldPath.OrTypedNil(), "value", value);
        return default;
    }

    var (addr, _) = netip.ParseAddr(value);
    if (!addr.IsValid() || addr.Is4In6()) {
        return slice<@string>([
            fmt.Sprintf("%s: non-standard IP address %q is invalid: use %q"u8, fldPath.OrTypedNil(), value, ip.String())
        ]);
    }

    if (addr.Is6() && addr.String() != value) {
        return slice<@string>([
            fmt.Sprintf("%s: IPv6 address %q should be in RFC 5952 canonical format (%q)"u8, fldPath.OrTypedNil(), value, addr.String())
        ]);
    }

    return default;
}

internal static partial (ж<net.IPNet>, field.ErrorList) parseCIDR(ж<field.Path> fldPath, @string value, bool strictValidation) {
    field.ErrorList allErrors = default;

    var (_, ipnet, err) = netutils.ParseCIDRSloppy(value);
    if (err != nil) {
        allErrors = append(allErrors, field.Invalid(fldPath, value, "must be a valid CIDR value, (e.g. 10.9.8.0/24 or 2001:db8::/64)"));
        return (default, allErrors);
    }

    if (strictValidation) {
        var (prefix, errΔ1) = netip.ParsePrefix(value);
        if (errΔ1 != nil) {
            allErrors = append(allErrors, field.Invalid(fldPath, value, "must not have leading 0s in IP or prefix length"));
        } else if (prefix.Addr().Is4In6()) {
            allErrors = append(allErrors, field.Invalid(fldPath, value, "must not have an IPv4-mapped IPv6 address"));
        } else if (prefix.Addr() != prefix.Masked().Addr()) {
            allErrors = append(allErrors, field.Invalid(fldPath, value, "must not have bits set beyond the prefix length"));
        }
    }

    return (ipnet, allErrors);
}

public static field.ErrorList IsValidCIDRForLegacyField(ж<field.Path> fldPath, @string value, bool strictValidation, slice<@string> validOldCIDRs) {
    if (slices.Contains(validOldCIDRs, value)) {
        return default;
    }

    var (_, allErrors) = parseCIDR(fldPath, value, strictValidation);
    return allErrors;
}

public static field.ErrorList IsValidCIDR(ж<field.Path> fldPath, @string value) {
    var (ipnet, allErrors) = parseCIDR(fldPath, value, true);
    if (len(allErrors) != 0) {
        return allErrors;
    }

    if (value != ipnet.String()) {
        allErrors = append(allErrors, field.Invalid(fldPath, value, fmt.Sprintf("must be in canonical form (%q)"u8, ipnet.String())));
    }
    return allErrors;
}

public static partial slice<@string> GetWarningsForCIDR(ж<field.Path> fldPath, @string value) {
    var (ip, ipnet, err) = netutils.ParseCIDRSloppy(value);
    if (err != nil) {
        klog.ErrorS(err, "GetWarningsForCIDR called on value that was not validated with IsValidCIDRForLegacyField", "field", fldPath.OrTypedNil(), "value", value);
        return default;
    }

    slice<@string> warnings = default;

    if (!ip.Equal(ipnet.IP)) {
        var (_, addrlen) = ipnet.Mask.Size();
        @string singleIPCIDR = fmt.Sprintf("%s/%d"u8, ip.String(), addrlen);
        warnings = append(warnings,
            fmt.Sprintf("%s: CIDR value %q is ambiguous in this context (should be %q or %q?)"u8, fldPath.OrTypedNil(), value, ipnet.String(), singleIPCIDR));
    }

    var (prefix, _) = netip.ParsePrefix(value);
    var addr = prefix.Addr();
    if (!prefix.IsValid() || addr.Is4In6()) {
        warnings = append(warnings,
            fmt.Sprintf("%s: non-standard CIDR value %q is invalid: use %q"u8, fldPath.OrTypedNil(), value, ipnet.String()));
    }

    if (len(warnings) == 0 && addr.Is6() && prefix.String() != value) {
        warnings = append(warnings,
            fmt.Sprintf("%s: IPv6 CIDR value %q should be in RFC 5952 canonical format (%q)"u8, fldPath.OrTypedNil(), value, prefix.String()));
    }

    return warnings;
}

public static partial field.ErrorList IsValidInterfaceAddress(ж<field.Path> fldPath, @string value) {
    field.ErrorList allErrors = default;
    var (ip, ipnet, err) = netutils.ParseCIDRSloppy(value);
    if (err != nil) {
        allErrors = append(allErrors, field.Invalid(fldPath, value, "must be a valid address in CIDR form, (e.g. 10.9.8.7/24 or 2001:db8::1/64)"));
        return allErrors;
    }

    var (maskSize, _) = ipnet.Mask.Size();
    if (netutils.IsIPv4(ip) && maskSize > (nint)(net.IPv4len * 8)) {
        maskSize -= (net.IPv6len - net.IPv4len) * 8;
    }
    @string canonical = fmt.Sprintf("%s/%d"u8, ip.String(), maskSize);
    if (value != canonical) {
        allErrors = append(allErrors, field.Invalid(fldPath, value, fmt.Sprintf("must be in canonical form (%q)"u8, canonical)));
    }
    return allErrors;
}

} // end validation_package
