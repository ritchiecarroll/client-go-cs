/*
Copyright 2014 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.api.validate;

using fmt = fmt_package;
using reflect = reflect_package;
using constraints = go.k8s.io.apimachinery.pkg.api.validate.constraints_package;
using go.k8s.io.apimachinery.pkg.api.validate;
using ꓸꓸꓸstring = variadic<@string>;

partial class content_package {

public static @string MinError<T>(T min)
    where T : /* constraints.Integer */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return fmt.Sprintf("must be greater than or equal to %d"u8, min);
}

public static @string MaxError<T>(T max)
    where T : /* constraints.Integer */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return fmt.Sprintf("must be less than or equal to %d"u8, max);
}

public static @string MaxLenError(nint length) {
    return fmt.Sprintf("must be no more than %d bytes"u8, length);
}

public static @string EmptyError() {
    return "must be non-empty";
}

public static @string RegexError(@string msg, @string re, params ꓸꓸꓸstring examplesʗp) {
    var examples = examplesʗp.sslice();

    if (len(examples) == 0) {
        return msg + " (regex used for validation is '"u8 + re + "')"u8;
    }
    msg += " (e.g. "u8;
    foreach (var i in range(len(examples))) {
        if (i > 0) {
            msg += " or "u8;
        }
        msg += "'" + examples[i] + "', ";
    }
    msg += "regex used for validation is '"u8 + re + "')"u8;
    return msg;
}

public static @string NEQError<T>(T disallowed) {
    disallowed = disallowed.ΔCopy();

    @string format = "%v";
    if (reflect.ValueOf((disallowed.ΔCopy()).OrTypedNilOf()).Kind() == reflect.String) {
        format = "%q";
    }
    return fmt.Sprintf("must not be equal to "u8 + format, (disallowed).OrTypedNilOf());
}

} // end content_package
