// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using netutils = global::go.github.com.go_openapi.swag.netutils_package;
using global::go.github.com.go_openapi.swag;

partial class swag_package {

public static (@string host, nint port, error err) SplitHostPort(@string addr) {
    return netutils.SplitHostPort(addr);
}

} // end swag_package
