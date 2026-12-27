// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using @unsafe = unsafe_package;

partial class mangling_package {

internal static slice<byte> hackStringBytes(@string str) {
    return @unsafe.Slice(@unsafe.StringData(str), len(str));
}

} // end mangling_package
