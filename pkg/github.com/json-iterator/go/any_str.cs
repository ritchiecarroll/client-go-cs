namespace go.github.com.json_iterator.go;

using fmt = fmt_package;
using strconv = strconv_package;
using ꓸꓸꓸany = variadic<any>;

partial class jsoniter_package {

partial struct stringAny {
    /*embed*/ internal baseAny baseAny;
    internal @string val;
}

internal static Any Get⁔(/*this*/ ж<stringAny> Ꮡany, params ꓸꓸꓸany pathʗp) {
    var path = pathʗp.slice();
    ref var any = ref Ꮡany.DerefOrNull();

    if (len(path) == 0) {
        return new stringAnyжAny(Ꮡany);
    }
    return new invalidAnyжAny(Ꮡ(new invalidAny(new baseAny(), fmt.Errorf("GetIndex %v from simple value"u8, (any)(path)))));
}

internal static ж<Iterator> Parse⁔(/*this*/ ref stringAny any) {
    return default;
}

internal static ValueType ValueType⁔(/*this*/ ref stringAny any) {
    return StringValue;
}

internal static Any MustBeValid⁔(/*this*/ ж<stringAny> Ꮡany) {
    return new stringAnyжAny(Ꮡany);
}

internal static error LastError⁔(/*this*/ ref stringAny any) {
    return default;
}

internal static bool ToBool⁔(/*this*/ ref stringAny any) {
    @string str = any.ΔToString();
    if (str == "0"u8) {
        return false;
    }
    foreach (var (_, c) in str) {
        switch (c) {
        case ' ' or '\n' or '\r' or '\t': {
            break;
        }
        default: {
            return true;
        }}

    }
    return false;
}

internal static nint ToInt⁔(/*this*/ ref stringAny any) {
    return (nint)any.ToInt64();
}

internal static int32 ToInt32⁔(/*this*/ ref stringAny any) {
    return (int32)any.ToInt64();
}

internal static int64 ToInt64⁔(/*this*/ ref stringAny any) {
    if (any.val == ""u8) {
        return 0;
    }

    nint flag = 1;
    nint startPos = 0;
    if (any.val[0] == '+' || any.val[0] == '-') {
        startPos = 1;
    }

    if (any.val[0] == '-') {
        flag = -1;
    }

    nint endPos = startPos;
    for (nint i = startPos; i < len(any.val); i++) {
        if (any.val[i] >= '0' && any.val[i] <= '9') {
            endPos = i + 1;
        } else {
            break;
        }
    }
    var (parsed, _) = strconv.ParseInt(any.val.slice(startPos, endPos), 10, 64);
    return (int64)flag * parsed;
}

internal static nuint ToUint⁔(/*this*/ ref stringAny any) {
    return (nuint)any.ToUint64();
}

internal static uint32 ToUint32⁔(/*this*/ ref stringAny any) {
    return (uint32)any.ToUint64();
}

internal static uint64 ToUint64⁔(/*this*/ ref stringAny any) {
    if (any.val == ""u8) {
        return 0;
    }

    nint startPos = 0;

    if (any.val[0] == '-') {
        return 0;
    }
    if (any.val[0] == '+') {
        startPos = 1;
    }

    nint endPos = startPos;
    for (nint i = startPos; i < len(any.val); i++) {
        if (any.val[i] >= '0' && any.val[i] <= '9') {
            endPos = i + 1;
        } else {
            break;
        }
    }
    var (parsed, _) = strconv.ParseUint(any.val.slice(startPos, endPos), 10, 64);
    return parsed;
}

internal static float32 ToFloat32⁔(/*this*/ ref stringAny any) {
    return (float32)any.ToFloat64();
}

internal static float64 ToFloat64⁔(/*this*/ ref stringAny any) {
    if (len(any.val) == 0) {
        return 0D;
    }

    if (any.val[0] != '+' && any.val[0] != '-' && (any.val[0] > '9' || any.val[0] < '0')) {
        return 0D;
    }

    nint endPos = 1;
    for (nint i = 1; i < len(any.val); i++) {
        if (any.val[i] == '.' || any.val[i] == 'e' || any.val[i] == 'E' || any.val[i] == '+' || any.val[i] == '-') {
            endPos = i + 1;
            continue;
        }

        if (any.val[i] >= '0' && any.val[i] <= '9') {
            endPos = i + 1;
        } else {
            endPos = i;
            break;
        }
    }
    var (parsed, _) = strconv.ParseFloat(any.val.slice(0, endPos), 64);
    return parsed;
}

internal static @string ΔToString⁔(/*this*/ ref stringAny any) {
    return any.val;
}

internal static void WriteTo⁔(/*this*/ ref stringAny any, ж<Stream> stream) {
    stream.WriteString(any.val);
}

internal static any GetInterface⁔(/*this*/ ref stringAny any) {
    return any.val;
}

} // end jsoniter_package
