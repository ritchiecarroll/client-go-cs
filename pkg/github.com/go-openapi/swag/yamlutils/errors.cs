// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

partial class yamlutils_package {

public partial struct yamlError /*@string*/;

public static readonly yamlError ErrYAML = "yaml error"u8;

internal static @string Error⁔(/*this*/ yamlError e) {
    return (@string)e;
}

} // end yamlutils_package
