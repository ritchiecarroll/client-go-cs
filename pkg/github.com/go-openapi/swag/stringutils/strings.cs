// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using slices = slices_package;
using strings = strings_package;

partial class stringutils_package {

public static bool ContainsStrings(slice<@string> coll, @string item) {
    return slices.Contains(coll, item);
}

public static bool ContainsStringsCI(slice<@string> coll, @string item) {
    return slices.ContainsFunc(coll, [GoFunc("ContainsStringsCI.func1")] (@string e) => strings.EqualFold(e, item));
}

} // end stringutils_package
