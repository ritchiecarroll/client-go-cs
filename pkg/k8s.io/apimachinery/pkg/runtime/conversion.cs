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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using strconv = strconv_package;
using strings = strings_package;
using Δconversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using global::go.k8s.io.apimachinery.pkg;

partial class runtime_package {

public static (@string, @string, error) DefaultMetaV1FieldSelectorConversion(@string label, @string value) {
    switch (ᐧ) {
    case {} when label == "metadata.name"u8: {
        return (label, value, default);
    }
    case {} when label == "metadata.namespace"u8: {
        return (label, value, default);
    }
    default: {
        return ("", "", fmt.Errorf("%q is not a known field selector: only %q, %q"u8, label, "metadata.name", "metadata.namespace"));
    }}

}

public static error Convert_Slice_string_To_string(ж<slice<@string>> Ꮡin, ж<@string> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) == 0) {
        @out = "";
        return default;
    }
    @out = (@in)[0];
    return default;
}

public static error Convert_Slice_string_To_int(ж<slice<@string>> Ꮡin, ж<nint> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) == 0) {
        @out = 0;
        return default;
    }
    @string str = (@in)[0];
    var (i, err) = strconv.Atoi(str);
    if (err != nil) {
        return err;
    }
    @out = i;
    return default;
}

public static error Convert_Slice_string_To_bool(ж<slice<@string>> Ꮡin, ж<bool> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) == 0) {
        @out = false;
        return default;
    }
    switch (ᐧ) {
    case {} when ((@in)[0] == "0") || (strings.EqualFold((@in)[0], "false")): {
        @out = false;
        break;
    }
    default: {
        @out = true;
        break;
    }}

    return default;
}

public static error Convert_Slice_string_To_Pointer_bool(ж<slice<@string>> Ꮡin, ж<ж<bool>> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) == 0) {
        ref var boolVar = ref heap<bool>(false, out var ᏑboolVar);
        @out = ᏑboolVar;
        return default;
    }
    switch (ᐧ) {
    case {} when ((@in)[0] == "0") || (strings.EqualFold((@in)[0], "false")): {
        ref var boolVar = ref heap<bool>(false, out var ᏑboolVar);
        @out = ᏑboolVar;
        break;
    }
    default: {
        ref var boolVar = ref heap<bool>(true, out var ᏑboolVar);
        @out = ᏑboolVar;
        break;
    }}

    return default;
}

internal static (int64, error) string_to_int64(@string @in) {
    return strconv.ParseInt(@in, 10, 64);
}

public static error Convert_string_To_int64(ж<@string> Ꮡin, ж<int64> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (Ꮡin == nil) {
        @out = 0;
        return default;
    }
    var (i, err) = string_to_int64(@in);
    if (err != nil) {
        return err;
    }
    @out = i;
    return default;
}

public static error Convert_Slice_string_To_int64(ж<slice<@string>> Ꮡin, ж<int64> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) == 0) {
        @out = 0;
        return default;
    }
    var (i, err) = string_to_int64((@in)[0]);
    if (err != nil) {
        return err;
    }
    @out = i;
    return default;
}

public static error Convert_string_To_Pointer_int64(ж<@string> Ꮡin, ж<ж<int64>> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (Ꮡin == nil) {
        @out = default;
        return default;
    }
    ref var i = ref heap<int64>(out var Ꮡi);
    (i, var err) = string_to_int64(@in);
    if (err != nil) {
        return err;
    }
    @out = Ꮡi;
    return default;
}

public static error Convert_Slice_string_To_Pointer_int64(ж<slice<@string>> Ꮡin, ж<ж<int64>> Ꮡout, Δconversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    if (len(@in) == 0) {
        @out = default;
        return default;
    }
    ref var i = ref heap<int64>(out var Ꮡi);
    (i, var err) = string_to_int64((@in)[0]);
    if (err != nil) {
        return err;
    }
    @out = Ꮡi;
    return default;
}

public static error RegisterStringConversions(ж<Scheme> Ꮡs) {
    ref var s = ref Ꮡs.DerefOrNull();

    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<@string>)nil, [GoFunc("RegisterStringConversions.func1")] (any a, any b, Δconversion.Scope scope) => Convert_Slice_string_To_string(a._<ж<slice<@string>>>(), b._<ж<@string>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<nint>)nil, [GoFunc("RegisterStringConversions.func2")] (any a, any b, Δconversion.Scope scope) => Convert_Slice_string_To_int(a._<ж<slice<@string>>>(), b._<ж<nint>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<bool>)nil, [GoFunc("RegisterStringConversions.func3")] (any a, any b, Δconversion.Scope scope) => Convert_Slice_string_To_bool(a._<ж<slice<@string>>>(), b._<ж<bool>>(), scope)); if (err != nil) {
            return err;
        }
    }
    {
        var err = s.AddConversionFunc((ж<slice<@string>>)nil, (ж<int64>)nil, [GoFunc("RegisterStringConversions.func4")] (any a, any b, Δconversion.Scope scope) => Convert_Slice_string_To_int64(a._<ж<slice<@string>>>(), b._<ж<int64>>(), scope)); if (err != nil) {
            return err;
        }
    }
    return default;
}

} // end runtime_package
