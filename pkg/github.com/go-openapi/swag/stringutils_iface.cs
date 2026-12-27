// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using stringutils = global::go.github.com.go_openapi.swag.stringutils_package;
using global::go.github.com.go_openapi.swag;

partial class swag_package {

public static bool ContainsStrings(slice<@string> coll, @string item) {
    return stringutils.ContainsStrings(coll, item);
}

public static bool ContainsStringsCI(slice<@string> coll, @string item) {
    return stringutils.ContainsStringsCI(coll, item);
}

public static slice<@string> JoinByFormat(slice<@string> data, @string format) {
    return stringutils.JoinByFormat(data, format);
}

public static slice<@string> SplitByFormat(@string data, @string format) {
    return stringutils.SplitByFormat(data, format);
}

} // end swag_package
