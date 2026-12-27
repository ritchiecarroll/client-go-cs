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

using errors = errors_package;
using fmt = fmt_package;
using math = math_package;
using big = go.math.big_package;
using net = go.net_package;
using strconv = strconv_package;
using go;
using go.math;

partial class net_package {

public static (slice<ж<netꓸIPNet>>, error) ParseCIDRs(slice<@string> cidrsString) {
    var cidrs = new slice<ж<netꓸIPNet>>(0, len(cidrsString));
    foreach (var (i, cidrString) in range(cidrsString)) {
        var (_, cidr, err) = ParseCIDRSloppy(cidrString);
        if (err != nil) {
            return (default, fmt.Errorf("invalid CIDR[%d]: %v (%v)"u8, i, cidr.OrTypedNil(), err));
        }
        cidrs = append(cidrs, cidr);
    }
    return (cidrs, default);
}

public static (nint, error) ParsePort(@string port, bool allowZero) {
    var (portInt, err) = strconv.ParseUint(port, 10, 16);
    if (err != nil) {
        return (0, err);
    }
    if (portInt == 0 && !allowZero) {
        return (0, errors.New("0 is not a valid port number"));
    }
    return ((nint)portInt, default);
}

public static ж<big.Int> BigForIP(netꓸIP ip) {
    return big.NewInt(0).SetBytes(ip.To16());
}

public static netꓸIP AddIPOffset(ж<big.Int> @base, nint offset) {
    var r = big.NewInt(0).Add(@base, big.NewInt((int64)offset)).Bytes();
    r = appendꓸꓸꓸ(new slice<byte>(16), r);
    return (netꓸIP)(r.slice(len(r) - 16));
}

public static int64 RangeSize(ж<netꓸIPNet> Ꮡsubnet) {
    ref var subnet = ref Ꮡsubnet.DerefOrNull();

    var (ones, bits) = subnet.Mask.Size();
    if (bits == 32 && (bits - ones) >= 31 || bits == 128 && (bits - ones) >= 127) {
        return 0;
    }
    if (bits - ones >= 63) {
        return math.MaxInt64;
    }
    return ((int64)1).Lsh((nuint)(bits - ones));
}

public static (netꓸIP, error) GetIndexedIP(ж<netꓸIPNet> Ꮡsubnet, nint index) {
    ref var subnet = ref Ꮡsubnet.DerefOrNull();

    var ip = AddIPOffset(BigForIP(subnet.IP), index);
    if (!Ꮡsubnet.Contains(ip)) {
        return (default, fmt.Errorf("can't generate IP with index %d from subnet. subnet too small. subnet: %q"u8, index, Ꮡsubnet.OrTypedNil()));
    }
    return (ip, default);
}

} // end net_package
