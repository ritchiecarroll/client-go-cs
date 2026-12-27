// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using os = os_package;
using filepath = path.filepath_package;
using runtime = runtime_package;
using strings = strings_package;
using fs = io.fs_package;
using path;

partial class fileutils_package {

public static readonly @string GOPATHKey = "GOPATH"u8;

public static @string FindInSearchPath(@string searchPath, @string pkg) {
    var pathsList = filepath.SplitList(searchPath);
    foreach (var (_, path) in range(pathsList)) {
        var (evaluatedPath, err) = filepath.EvalSymlinks(filepath.Join(path, "src", pkg)); if (err == nil) {
            var (_, errΔ1) = os.Stat(evaluatedPath); if (errΔ1 == nil) {
                return evaluatedPath;
            }
        }
    }
    return "";
}

public static @string FindInGoSearchPath(@string pkg) {
    return FindInSearchPath(FullGoSearchPath(), pkg);
}

public static @string FullGoSearchPath() {
    @string allPaths = os.Getenv(GOPATHKey);
    if (allPaths == ""u8) {
        allPaths = filepath.Join(os.Getenv("HOME"), "go");
    }
    if (allPaths != ""u8) {
        allPaths = strings.Join(slice<@string>([allPaths, runtime.GOROOT()]), ":");
    } else {
        allPaths = runtime.GOROOT();
    }
    return allPaths;
}

} // end fileutils_package
