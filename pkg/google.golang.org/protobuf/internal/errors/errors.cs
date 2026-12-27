// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using errors = go.errors_package;
using fmt = fmt_package;
using detrand = go.google.golang.org.protobuf.@internal.detrand_package;
using go;
using go.google.golang.org.protobuf.@internal;
using ꓸꓸꓸany = variadic<any>;

partial class errors_package {

public static error Error = errors.New("protobuf error");

public static error New(@string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp;

    return new prefixErrorжerror(Ꮡ(new prefixError(s: format(f, x.ꓸꓸꓸ))));
}

partial struct prefixError {
    internal @string s;
}

internal static @string prefix = func([GoFunc("init.func1")] @string () => {
    if (detrand.Bool()) {
        return "proto: ";
    } else {
        return "proto: ";
    }
})();

internal static @string Error⁔(/*this*/ ref prefixError e) {
    return prefix + e.s;
}

internal static error Unwrap⁔(/*this*/ ref prefixError e) {
    return Error;
}

public static error Wrap(error err, @string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp;

    return new wrapErrorжerror(Ꮡ(new wrapError(
        s: format(f, x.ꓸꓸꓸ),
        err: err
    )));
}

partial struct wrapError {
    internal @string s;
    internal error err;
}

internal static @string Error⁔(/*this*/ ref wrapError e) {
    return format("%v%v: %v", prefix, e.s, e.err);
}

internal static error Unwrap⁔(/*this*/ ref wrapError e) {
    return e.err;
}

internal static bool Is⁔(/*this*/ ref wrapError e, error target) {
    return AreEqual(target, Error);
}

internal static @string format(@string f, params ꓸꓸꓸany xʗp) {
    var x = xʗp.slice();

    for (nint i = 0; i < len(x); i++) {
        switch (x[i].type()) {
        case ж<prefixError> e: {
            x[i] = e.s;
            break;
        }
        case ж<wrapError> e: {
            x[i] = format("%v: %v", e.s, e.err);
            break;
        }}
    }
    return fmt.Sprintf(f, x.ꓸꓸꓸ);
}

public static error InvalidUTF8(@string name) {
    return New("field %v contains invalid UTF-8", name);
}

public static error RequiredNotSet(@string name) {
    return New("required field %v not set", name);
}

partial struct SizeMismatchError {
    public nint Calculated, Measured;
}

internal static @string Error⁔(/*this*/ ref SizeMismatchError e) {
    return fmt.Sprintf("size mismatch (see https://github.com/golang/protobuf/issues/1609): calculated=%d, measured=%d"u8, e.Calculated, e.Measured);
}

public static error MismatchedSizeCalculation(nint calculated, nint measured) {
    return new SizeMismatchErrorжerror(Ꮡ(new SizeMismatchError(
        Calculated: calculated,
        Measured: measured
    )));
}

} // end errors_package
