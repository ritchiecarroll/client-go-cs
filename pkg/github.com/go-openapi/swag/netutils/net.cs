// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using net = net_package;
using strconv = strconv_package;

partial class netutils_package {

public static (@string host, nint port, error err) SplitHostPort(@string addr) {
    error err = default;

    (var h, var p, err) = net.SplitHostPort(addr);
    if (err != nil) {
        return ("", -1, err);
    }
    if (p == ""u8) {
        return ("", -1, new net.AddrErrorжerror(Ꮡ(new net.AddrError(Err: "missing port in address", Addr: addr))));
    }

    (var pi, err) = strconv.Atoi(p);
    if (err != nil) {
        return ("", -1, err);
    }

    return (h, pi, default);
}

} // end netutils_package
