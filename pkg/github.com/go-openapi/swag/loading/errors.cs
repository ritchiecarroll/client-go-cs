// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

partial class loading_package {

public partial struct loadingError /*@string*/;

public static readonly loadingError ErrLoader = "loader error"u8;

internal static @string Error⁔(/*this*/ loadingError e) {
    return (@string)e;
}

} // end loading_package
