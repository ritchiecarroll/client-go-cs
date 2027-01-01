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

namespace go.k8s.io.apimachinery.pkg.util;

using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using math = math_package;
using debug = go.runtime.debug_package;
using strconv = strconv_package;
using strings = strings_package;
using cbor = go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using klog = go.k8s.io.klog.v2.klog_package;
using encoding;
using go.k8s.io.klog.v2;
using go.runtime;

partial class intstr_package {

partial struct IntOrString {
    public Type Type; /*`protobuf:"varint,1,opt,name=type,casttype=Type"`*/
    public int32 IntVal; /*`protobuf:"varint,2,opt,name=intVal"`*/
    public @string StrVal; /*`protobuf:"bytes,3,opt,name=strVal"`*/
}

partial struct Type /*num:int64*/;

public static Type Int => /* iota */ 0;
public static Type String => 1;

public static partial IntOrString FromInt(nint val) {
    if (val > math.MaxInt32 || val < math.MinInt32) {
        klog.Errorf("value: %d overflows int32\n%s\n", val, debug.Stack());
    }
    return new IntOrString(Type: Int, IntVal: (int32)val);
}

public static IntOrString FromInt32(int32 val) {
    return new IntOrString(Type: Int, IntVal: val);
}

public static IntOrString FromString(@string val) {
    return new IntOrString(Type: String, StrVal: val);
}

public static IntOrString Parse(@string val) {
    var (i, err) = strconv.ParseInt(val, 10, 32);
    if (err != nil) {
        return FromString(val);
    }
    return FromInt32((int32)i);
}

internal static error UnmarshalJSON⁔(/*this*/ ж<IntOrString> Ꮡintstr, slice<byte> value) {
    ref var intstr = ref Ꮡintstr.DerefOrNull();

    if (value[0] == '"') {
        intstr.Type = String;
        return json.Unmarshal(value, Ꮡintstr.ᏑStrVal);
    }
    intstr.Type = Int;
    return json.Unmarshal(value, Ꮡintstr.ᏑIntVal);
}

internal static error UnmarshalCBOR⁔(/*this*/ ж<IntOrString> Ꮡintstr, slice<byte> value) {
    ref var intstr = ref Ꮡintstr.DerefOrNull();

    {
        var err = cbor.Unmarshal(value, Ꮡintstr.ᏑStrVal); if (err == nil) {
            intstr.Type = String;
            return default;
        }
    }

    {
        var err = cbor.Unmarshal(value, Ꮡintstr.ᏑIntVal); if (err != nil) {
            return err;
        }
    }

    intstr.Type = Int;
    return default;
}

internal static @string String⁔(/*this*/ ж<IntOrString> Ꮡintstr) {
    ref var intstr = ref Ꮡintstr.DerefOrNull();

    if (Ꮡintstr == nil) {
        return "<nil>";
    }
    if (intstr.Type == String) {
        return intstr.StrVal;
    }
    return strconv.Itoa(intstr.IntValue());
}

internal static nint IntValue⁔(/*this*/ ref IntOrString intstr) {
    if (intstr.Type == String) {
        var (i, _) = strconv.Atoi(intstr.StrVal);
        return i;
    }
    return (nint)intstr.IntVal;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ IntOrString intstr) {
    switch (intstr.Type) {
    case var ᴛ when ᴛ == Int: {
        return json.Marshal(intstr.IntVal);
    }
    case var ᴛ when ᴛ == String: {
        return json.Marshal(intstr.StrVal);
    }
    default: {
        return (slice<byte>([]), fmt.Errorf("impossible IntOrString.Type"u8));
    }}

}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ IntOrString intstr) {
    switch (intstr.Type) {
    case var ᴛ when ᴛ == Int: {
        return cbor.Marshal(intstr.IntVal);
    }
    case var ᴛ when ᴛ == String: {
        return cbor.Marshal(intstr.StrVal);
    }
    default: {
        return (default, fmt.Errorf("impossible IntOrString.Type"u8));
    }}

}

internal static slice<@string> OpenAPISchemaType⁔(/*this*/ IntOrString _) { return ["string"]; }

internal static @string OpenAPISchemaFormat⁔(/*this*/ IntOrString _) { return "int-or-string"; }

internal static slice<@string> OpenAPIV3OneOfTypes⁔(/*this*/ IntOrString _) { return ["integer", "string"]; }

public static ж<IntOrString> ValueOrDefault(ж<IntOrString> intOrPercent, IntOrString defaultValueʗp) {
    ref var defaultValue = ref heap(defaultValueʗp, out var ᏑdefaultValue);

    if (intOrPercent == nil) {
        return ᏑdefaultValue;
    }
    return intOrPercent;
}

public static (nint, error) GetScaledValueFromIntOrPercent(ж<IntOrString> intOrPercent, nint total, bool roundUp) {
    if (intOrPercent == nil) {
        return (0, errors.New("nil value for IntOrString"));
    }
    var (value, isPercent, err) = getIntOrPercentValueSafely(intOrPercent);
    if (err != nil) {
        return (0, fmt.Errorf("invalid value for IntOrString: %v"u8, err));
    }
    if (isPercent) {
        if (roundUp) {
            value = trunc<nint>(math.Ceil((float64)value * ((float64)total) / 100D));
        } else {
            value = trunc<nint>(math.Floor((float64)value * ((float64)total) / 100D));
        }
    }
    return (value, default);
}

public static (nint, error) GetValueFromIntOrPercent(ж<IntOrString> intOrPercent, nint total, bool roundUp) {
    if (intOrPercent == nil) {
        return (0, errors.New("nil value for IntOrString"));
    }
    var (value, isPercent, err) = getIntOrPercentValue(intOrPercent);
    if (err != nil) {
        return (0, fmt.Errorf("invalid value for IntOrString: %v"u8, err));
    }
    if (isPercent) {
        if (roundUp) {
            value = trunc<nint>(math.Ceil((float64)value * ((float64)total) / 100D));
        } else {
            value = trunc<nint>(math.Floor((float64)value * ((float64)total) / 100D));
        }
    }
    return (value, default);
}

internal static (nint, bool, error) getIntOrPercentValue(ж<IntOrString> ᏑintOrStr) {
    ref var intOrStr = ref ᏑintOrStr.DerefOrNull();

    switch (intOrStr.Type) {
    case var ᴛ when ᴛ == Int: {
        return (intOrStr.IntValue(), false, default);
    }
    case var ᴛ when ᴛ == String: {
        @string s = strings.Replace(intOrStr.StrVal, "%", "", -1);
        var (v, err) = strconv.Atoi(s);
        if (err != nil) {
            return (0, false, fmt.Errorf("invalid value %q: %v"u8, intOrStr.StrVal, err));
        }
        return ((nint)v, true, default);
    }}

    return (0, false, fmt.Errorf("invalid type: neither int nor percentage"u8));
}

internal static (nint, bool, error) getIntOrPercentValueSafely(ж<IntOrString> ᏑintOrStr) {
    ref var intOrStr = ref ᏑintOrStr.DerefOrNull();

    switch (intOrStr.Type) {
    case var ᴛ when ᴛ == Int: {
        return (intOrStr.IntValue(), false, default);
    }
    case var ᴛ when ᴛ == String: {
        var isPercent = false;
        @string s = intOrStr.StrVal;
        if (strings.HasSuffix(s, "%")) {
            isPercent = true;
            s = strings.TrimSuffix(intOrStr.StrVal, "%");
        } else {
            return (0, false, fmt.Errorf("invalid type: string is not a percentage"u8));
        }
        var (v, err) = strconv.Atoi(s);
        if (err != nil) {
            return (0, false, fmt.Errorf("invalid value %q: %v"u8, intOrStr.StrVal, err));
        }
        return ((nint)v, isPercent, default);
    }}

    return (0, false, fmt.Errorf("invalid type: neither int nor percentage"u8));
}

} // end intstr_package
