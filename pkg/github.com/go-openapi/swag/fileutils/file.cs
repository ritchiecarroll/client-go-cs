// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using multipart = mime.multipart_package;
using mime;

partial class fileutils_package {

partial struct File {
    public multipart.File Data;
    public ж<multipart.FileHeader> Header;
}

internal static partial (nint n, error err) Read⁔(/*this*/ ref File f, slice<byte> p) {
    return f.Data.Read(p);
}

internal static partial error Close⁔(/*this*/ ref File f) {
    return f.Data.Close();
}

} // end fileutils_package
