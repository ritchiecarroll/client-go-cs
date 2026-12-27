/*
Copyright 2016 The Kubernetes Authors.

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

using bufio = bufio_package;
using hex = encoding.hex_package;
using fmt = fmt_package;
using io = io_package;
using net = go.net_package;
using os = os_package;
using strings = strings_package;
using klog = go.k8s.io.klog.v2.klog_package;
using netutils = go.k8s.io.utils.net_package;
using encoding;
using fs = go.io.fs_package;
using github.com.go_logr;
using go;
using go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;

partial class net_package {

partial struct AddressFamily /*num:nuint*/;

internal static AddressFamily familyIPv4 => 4;
internal static AddressFamily familyIPv6 => 6;

partial struct AddressFamilyPreference /*[]AddressFamily*/;

internal static AddressFamilyPreference preferIPv4 = new AddressFamilyPreference(new AddressFamily[]{familyIPv4, familyIPv6}.slice());
internal static AddressFamilyPreference preferIPv6 = new AddressFamilyPreference(new AddressFamily[]{familyIPv6, familyIPv4}.slice());

public static readonly @string LoopbackInterfaceName = "lo"u8;

internal static readonly @string ipv4RouteFile = "/proc/net/route"u8;
internal static readonly @string ipv6RouteFile = "/proc/net/ipv6_route"u8;

partial struct Route {
    public @string Interface;
    public net.IP Destination;
    public net.IP Gateway;
    public AddressFamily Family;
}

partial struct RouteFile {
    internal @string name;
    internal Func<io.Reader, (slice<Route>, error)> parse;
}

partial struct noRoutesError {
    internal @string message;
}

internal static @string Error⁔(/*this*/ noRoutesError e) {
    return e.message;
}

public static bool IsNoRoutesError(error err) {
    if (err == nil) {
        return false;
    }
    switch (err.type()) {
    case noRoutesError: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static RouteFile v4File = new RouteFile(name: ipv4RouteFile, parse: getIPv4DefaultRoutes);
internal static RouteFile v6File = new RouteFile(name: ipv6RouteFile, parse: getIPv6DefaultRoutes);

internal static (slice<Route>, error) extract⁔(/*this*/ RouteFile rf) { GoFrame ᒐ = default; try {
    var (@file, err) = os.Open(rf.name);
    if (err != nil) {
        return (default, err);
    }
    var fileʗ1 = @file;
    defer(() => fileʗ1.Close(), ref ᒐ);
    return rf.parse(new os_FileжReader(@file));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (slice<Route>, error) getIPv4DefaultRoutes(io.Reader input) {
    var routes = slice<Route>([]);
    var scanner = bufio.NewReader(input);
    for (;;) {
        var (line, err) = scanner.ReadString((byte)'\n');
        if (AreEqual(err, io.EOF)) {
            break;
        }
        if (strings.HasPrefix(line, "Iface")) {
            continue;
        }
        var fields = strings.Fields(line);
        (var dest, err) = parseIP(fields[1], familyIPv4);
        if (err != nil) {
            return (default, err);
        }
        (var gw, err) = parseIP(fields[2], familyIPv4);
        if (err != nil) {
            return (default, err);
        }
        if (!dest.Equal(net.IPv4zero)) {
            continue;
        }
        routes = append(routes, new Route(
            Interface: fields[0],
            Destination: dest,
            Gateway: gw,
            Family: familyIPv4
        ));
    }
    return (routes, default);
}

internal static (slice<Route>, error) getIPv6DefaultRoutes(io.Reader input) {
    var routes = slice<Route>([]);
    var scanner = bufio.NewReader(input);
    for (;;) {
        var (line, err) = scanner.ReadString((byte)'\n');
        if (AreEqual(err, io.EOF)) {
            break;
        }
        var fields = strings.Fields(line);
        (var dest, err) = parseIP(fields[0], familyIPv6);
        if (err != nil) {
            return (default, err);
        }
        (var gw, err) = parseIP(fields[4], familyIPv6);
        if (err != nil) {
            return (default, err);
        }
        if (!dest.Equal(net.IPv6zero)) {
            continue;
        }
        if (gw.Equal(net.IPv6zero)) {
            continue;
        }
        routes = append(routes, new Route(
            Interface: fields[9],
            Destination: dest,
            Gateway: gw,
            Family: familyIPv6
        ));
    }
    return (routes, default);
}

internal static (net.IP, error) parseIP(@string str, AddressFamily family) {
    if (str == ""u8) {
        return (default, fmt.Errorf("input is nil"u8));
    }
    var (bytes, err) = hex.DecodeString(str);
    if (err != nil) {
        return (default, err);
    }
    if (family == familyIPv4) {
        if (len(bytes) != net.IPv4len) {
            return (default, fmt.Errorf("invalid IPv4 address in route"u8));
        }
        return ((net.IP)slice<byte>([bytes[3], bytes[2], bytes[1], bytes[0]]), default);
    }
    if (len(bytes) != net.IPv6len) {
        return (default, fmt.Errorf("invalid IPv6 address in route"u8));
    }
    return ((net.IP)bytes, default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object interfaceˢ = (@string)"interface"u8;

internal static bool isInterfaceUp(logr.Logger logger, ж<net.Interface> Ꮡintf) {
    ref var intf = ref Ꮡintf.DerefOrNull();

    if (Ꮡintf == nil) {
        return false;
    }
    if ((net.Flags)(intf.Flags & net.FlagUp) != 0) {
        logger.V(4).Info("Interface is up", interfaceˢ, intf.Name);
        return true;
    }
    return false;
}

internal static bool isLoopbackOrPointToPoint(ref net.Interface intf) {
    return (net.Flags)(intf.Flags & ((net.Flags)(net.FlagLoopback | net.FlagPointToPoint))) != 0;
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object addressˢ = (@string)"address"u8;
internal static readonly object ipVersionˢ = (@string)"IPVersion"u8;

internal static (net.IP, error) getMatchingGlobalIP(logr.Logger logger, slice<net.Addr> addrs, AddressFamily family) {
    if (len(addrs) > 0) {
        foreach (var i in range(len(addrs))) {
            logger.V(4).Info("Checking for matching global IP", addressˢ, addrs[i]);
            var evalᴛ1 = addrs[i].String();
            var (ip, _, err) = netutils.ParseCIDRSloppy(evalᴛ1);
            if (err != nil) {
                return (default, err);
            }
            if (memberOf(ip, family)) {
                if (ip.IsGlobalUnicast()) {
                    logger.V(4).Info("IP found", (@string)"IP", ip);
                    return (ip, default);
                } else {
                    logger.V(4).Info("Non-global unicast address found", (@string)"IP", ip);
                }
            } else {
                logger.V(4).Info("IP address has wrong version", (@string)"IP", ip, ipVersionˢ, (nint)family);
            }
        }
    }
    return (default, default);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object numAddressesˢ = (@string)"numAddresses"u8;
internal static readonly object addressesˢ = (@string)"addresses"u8;

internal static partial (net.IP, error) getIPFromInterface(logr.Logger logger, @string intfName, AddressFamily forFamily, networkInterfacer nw) {
    var (intf, err) = nw.InterfaceByName(intfName);
    if (err != nil) {
        return (default, err);
    }
    if (isInterfaceUp(logger, intf)) {
        var (addrs, errΔ1) = nw.Addrs(intf);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        logger.V(4).Info("Found addresses for interface", interfaceˢ, intfName, numAddressesˢ, len(addrs), addressesˢ, addrs);
        (var matchingIP, errΔ1) = getMatchingGlobalIP(logger, addrs, forFamily);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        if (matchingIP != nil) {
            logger.V(4).Info("Found valid address", ipVersionˢ, (nint)forFamily, (@string)"IP", matchingIP, interfaceˢ, intfName);
            return (matchingIP, default);
        }
    }
    return (default, default);
}

internal static (net.IP, error) getIPFromLoopbackInterface(logr.Logger logger, AddressFamily forFamily, networkInterfacer nw) {
    var (intfs, err) = nw.Interfaces();
    if (err != nil) {
        return (default, err);
    }
    foreach (var (_, vᴛ1) in range(intfs)) {
        ref var intf = ref heap(new net.Interface(), out var Ꮡintf);
        intf = vᴛ1;

        if (!isInterfaceUp(logger, Ꮡintf)) {
            continue;
        }
        if ((net.Flags)(intf.Flags & (net.FlagLoopback)) != 0) {
            var (addrs, errΔ1) = nw.Addrs(Ꮡintf);
            if (errΔ1 != nil) {
                return (default, errΔ1);
            }
            logger.V(4).Info("Found addresses for interface", interfaceˢ, intf.Name, numAddressesˢ, len(addrs), addressesˢ, addrs);
            (var matchingIP, errΔ1) = getMatchingGlobalIP(logger, addrs, forFamily);
            if (errΔ1 != nil) {
                return (default, errΔ1);
            }
            if (matchingIP != nil) {
                logger.V(4).Info("Found valid address", ipVersionˢ, (nint)forFamily, (@string)"IP", matchingIP, interfaceˢ, intf.Name);
                return (matchingIP, default);
            }
        }
    }
    return (default, default);
}

internal static bool memberOf(net.IP ip, AddressFamily family) {
    if (ip.To4() != nil) {
        return family == familyIPv4;
    } else {
        return family == familyIPv6;
    }
}

internal static (net.IP, error) chooseIPFromHostInterfaces(logr.Logger logger, networkInterfacer nw, AddressFamilyPreference addressFamilies) {
    var (intfs, err) = nw.Interfaces();
    if (err != nil) {
        return (default, err);
    }
    if (len(intfs) == 0) {
        return (default, fmt.Errorf("no interfaces found on host."u8));
    }
    foreach (var (_, family) in range<AddressFamily>(addressFamilies)) {
        logger.V(4).Info("Looking for system interface with a global address", ipVersionˢ, (nuint)family);
        foreach (var (_, vᴛ1) in range(intfs)) {
            ref var intf = ref heap(new net.Interface(), out var Ꮡintf);
            intf = vᴛ1;

            if (!isInterfaceUp(logger, Ꮡintf)) {
                logger.V(4).Info("Skipping: interface is down", interfaceˢ, intf.Name);
                continue;
            }
            if (isLoopbackOrPointToPoint(ref intf)) {
                logger.V(4).Info("Skipping: is LB or P2P", interfaceˢ, intf.Name);
                continue;
            }
            var (addrs, errΔ1) = nw.Addrs(Ꮡintf);
            if (errΔ1 != nil) {
                return (default, errΔ1);
            }
            if (len(addrs) == 0) {
                logger.V(4).Info("Skipping: no addresses", interfaceˢ, intf.Name);
                continue;
            }
            foreach (var (_, addr) in range(addrs)) {
                var evalᴛ1 = addr.String();
                var (ip, _, errΔ2) = netutils.ParseCIDRSloppy(evalᴛ1);
                if (errΔ2 != nil) {
                    return (default, fmt.Errorf("unable to parse CIDR for interface %q: %s"u8, intf.Name, errΔ2));
                }
                if (!memberOf(ip, family)) {
                    logger.V(4).Info("Skipping: no address family match", (@string)"IP", ip, interfaceˢ, intf.Name);
                    continue;
                }
                if (!ip.IsGlobalUnicast()) {
                    logger.V(4).Info("Skipping: non-global address", (@string)"IP", ip, interfaceˢ, intf.Name);
                    continue;
                }
                logger.V(4).Info("Found global unicast address", (@string)"IP", ip, interfaceˢ, intf.Name);
                return (ip, default);
            }
        }
    }
    return (default, fmt.Errorf("no acceptable interface with global unicast address found on host"u8));
}

public static (net.IP, error) ChooseHostInterface() {
    return ChooseHostInterfaceWithLogger(klog.Background());
}

public static (net.IP, error) ChooseHostInterfaceWithLogger(logr.Logger logger) {
    return chooseHostInterface(logger, preferIPv4);
}

internal static (net.IP, error) chooseHostInterface(logr.Logger logger, AddressFamilyPreference addressFamilies) {
    networkInterfacer nw = new networkInterface();
    var (_, errΔ1) = os.Stat(ipv4RouteFile); if (os.IsNotExist(errΔ1)) {
        return chooseIPFromHostInterfaces(logger, nw, addressFamilies);
    }
    var (routes, err) = getAllDefaultRoutes();
    if (err != nil) {
        return (default, err);
    }
    return chooseHostInterfaceFromRoute(logger, routes, nw, addressFamilies);
}

partial interface networkInterfacer {
    (ж<net.Interface>, error) InterfaceByName(@string intfName);
    (slice<net.Addr>, error) Addrs(ж<net.Interface> intf);
    (slice<net.Interface>, error) Interfaces();
}

partial struct networkInterface {
}

internal static (ж<net.Interface>, error) InterfaceByName⁔(/*this*/ networkInterface _, @string intfName) {
    return net.InterfaceByName(intfName);
}

internal static (slice<net.Addr>, error) Addrs⁔(/*this*/ networkInterface _, ж<net.Interface> intf) {
    return intf.Addrs();
}

internal static (slice<net.Interface>, error) Interfaces⁔(/*this*/ networkInterface _) {
    return net.Interfaces();
}

internal static (slice<Route>, error) getAllDefaultRoutes() {
    var (routes, err) = v4File.extract();
    if (err != nil) {
        return (default, err);
    }
    var (v6Routes, _) = v6File.extract();
    routes = appendꓸꓸꓸ(routes, v6Routes);
    if (len(routes) == 0) {
        return (default, new noRoutesError(
            message: fmt.Sprintf("no default routes found in %q or %q"u8, v4File.name, v6File.name)
        ));
    }
    return (routes, default);
}

internal static (net.IP, error) chooseHostInterfaceFromRoute(logr.Logger logger, slice<Route> routes, networkInterfacer nw, AddressFamilyPreference addressFamilies) {
    foreach (var (_, family) in range<AddressFamily>(addressFamilies)) {
        logger.V(4).Info("Looking for default routes with IP addresses", ipVersionˢ, (nuint)family);
        foreach (var (_, route) in range(routes)) {
            if (route.Family != family) {
                continue;
            }
            logger.V(4).Info("Default route transits interface", interfaceˢ, route.Interface);
            var (finalIP, err) = getIPFromInterface(logger, route.Interface, family, nw);
            if (err != nil) {
                return (default, err);
            }
            if (finalIP != nil) {
                logger.V(4).Info("Found active IP", (@string)"IP", finalIP);
                return (finalIP, default);
            }
            (var loopbackIP, err) = getIPFromLoopbackInterface(logger, family, nw);
            if (err != nil) {
                return (default, err);
            }
            if (loopbackIP != nil) {
                logger.V(4).Info("Found active IP on Loopback interface", (@string)"IP", loopbackIP);
                return (loopbackIP, default);
            }
        }
    }
    logger.V(4).Info("No active IP found by looking at default routes");
    return (default, fmt.Errorf("unable to select an IP from default routes."u8));
}

public static (net.IP, error) ResolveBindAddress(net.IP bindAddress) {
    return ResolveBindAddressWithLogger(klog.Background(), bindAddress);
}

public static (net.IP, error) ResolveBindAddressWithLogger(logr.Logger logger, net.IP bindAddress) {
    var addressFamilies = preferIPv4;
    if (bindAddress != nil && memberOf(bindAddress, familyIPv6)) {
        addressFamilies = preferIPv6;
    }

    if (bindAddress == nil || bindAddress.IsUnspecified() || bindAddress.IsLoopback()) {
        var (hostIP, err) = chooseHostInterface(logger, addressFamilies);
        if (err != nil) {
            return (default, err);
        }
        bindAddress = hostIP;
    }
    return (bindAddress, default);
}

public static (net.IP, error) ChooseBindAddressForInterface(@string intfName) {
    return ChooseBindAddressForInterfaceWithLogger(klog.Background(), intfName);
}

public static (net.IP, error) ChooseBindAddressForInterfaceWithLogger(logr.Logger logger, @string intfName) {
    networkInterfacer nw = new networkInterface();
    foreach (var (_, family) in range<AddressFamily>(preferIPv4)) {
        var (ip, err) = getIPFromInterface(logger, intfName, family, nw);
        if (err != nil) {
            return (default, err);
        }
        if (ip != nil) {
            return (ip, default);
        }
    }
    return (default, fmt.Errorf("unable to select an IP from %s network interface"u8, intfName));
}

} // end net_package
