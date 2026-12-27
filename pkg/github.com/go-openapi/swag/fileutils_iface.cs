// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

global using File = go.github.com.go_openapi.swag.fileutils_package.File;

namespace go.github.com.go_openapi;

using fileutils = global::go.github.com.go_openapi.swag.fileutils_package;
using global::go.github.com.go_openapi.swag;

partial class swag_package {

public static readonly @string GOPATHKey = "GOPATH";

public static @string FindInSearchPath(@string searchPath, @string pkg) {
    return fileutils.FindInSearchPath(searchPath, pkg);
}

public static @string FindInGoSearchPath(@string pkg) { return fileutils.FindInGoSearchPath(pkg); }

public static @string FullGoSearchPath() { return fileutils.FullGoSearchPath(); }

} // end swag_package
