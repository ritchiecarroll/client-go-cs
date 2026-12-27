// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using net = net_package;
using netip = go.net.netip_package;
using strings = strings_package;
using go.net;

partial class proxy_package {

partial struct PerHost {
    internal Dialer def, bypass;
    internal slice<ж<net.IPNet>> bypassNetworks;
    internal slice<net.IP> bypassIPs;
    internal slice<@string> bypassZones;
    internal slice<@string> bypassHosts;
}

public static ж<PerHost> NewPerHost(Dialer defaultDialer, Dialer bypass) {
    return Ꮡ(new PerHost(
        def: defaultDialer,
        bypass: bypass
    ));
}

internal static partial (net.Conn c, error err) Dial⁔(/*this*/ ref PerHost p, @string network, @string addr) {
    error err = default;

    (var host, _, err) = net.SplitHostPort(addr);
    if (err != nil) {
        return (default, err);
    }

    return p.dialerForRequest(host).Dial(network, addr);
}

internal static partial (net.Conn c, error err) DialContext⁔(/*this*/ ref PerHost p, context.Context ctx, @string network, @string addr) {
    error err = default;

    (var host, _, err) = net.SplitHostPort(addr);
    if (err != nil) {
        return (default, err);
    }
    var d = p.dialerForRequest(host);
    var (x, ok) = d._<ContextDialer>(ᐧ); if (ok) {
        return x.DialContext(ctx, network, addr);
    }
    return dialContext(ctx, d, network, addr);
}

internal static Dialer dialerForRequest⁔(/*this*/ ref PerHost p, @string host) {
    var (nip, err) = netip.ParseAddr(host); if (err == nil) {
        var ip = (net.IP)nip.AsSlice();
        foreach (var (_, netΔ1) in range(p.bypassNetworks)) {
            if (netΔ1.Contains(ip)) {
                return p.bypass;
            }
        }
        foreach (var (_, bypassIP) in range(p.bypassIPs)) {
            if (bypassIP.Equal(ip)) {
                return p.bypass;
            }
        }
        return p.def;
    }

    foreach (var (_, zone) in range(p.bypassZones)) {
        if (strings.HasSuffix(host, zone)) {
            return p.bypass;
        }
        if (host == zone[1..]) {
            return p.bypass;
        }
    }
    foreach (var (_, bypassHost) in range(p.bypassHosts)) {
        if (bypassHost == host) {
            return p.bypass;
        }
    }
    return p.def;
}

internal static void AddFromString⁔(/*this*/ ref PerHost p, @string s) {
    var hosts = strings.Split(s, ",");
    foreach (var (_, vᴛ1) in range(hosts)) {
        var host = vᴛ1;

        host = strings.TrimSpace(host);
        if (len(host) == 0) {
            continue;
        }
        if (strings.Contains(host, "/")) {
            var (_, netΔ1, err) = net.ParseCIDR(host); if (err == nil) {
                p.AddNetwork(netΔ1);
            }
            continue;
        }
        {
            var (nip, err) = netip.ParseAddr(host); if (err == nil) {
                p.AddIP((net.IP)nip.AsSlice());
                continue;
            }
        }
        if (strings.HasPrefix(host, "*.")) {
            p.AddZone(host[1..]);
            continue;
        }
        p.AddHost(host);
    }
}

internal static void AddIP⁔(/*this*/ ref PerHost p, net.IP ip) {
    p.bypassIPs = append(p.bypassIPs, ip);
}

internal static void AddNetwork⁔(/*this*/ ref PerHost p, ж<net.IPNet> netΔ1) {
    p.bypassNetworks = append(p.bypassNetworks, netΔ1);
}

internal static void AddZone⁔(/*this*/ ref PerHost p, @string zone) {
    zone = strings.TrimSuffix(zone, ".");
    if (!strings.HasPrefix(zone, ".")) {
        zone = "."u8 + zone;
    }
    p.bypassZones = append(p.bypassZones, zone);
}

internal static void AddHost⁔(/*this*/ ref PerHost p, @string host) {
    host = strings.TrimSuffix(host, ".");
    p.bypassHosts = append(p.bypassHosts, host);
}

} // end proxy_package
