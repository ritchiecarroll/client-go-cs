namespace go.k8s.io.client_go.third_party.forked.golang;

using errors = errors_package;
using reflect = reflect_package;
using ꓸꓸꓸany = variadic<any>;

partial class template_package {

internal static error errBadComparisonType = errors.New("invalid type for comparison");
internal static error errBadComparison = errors.New("incompatible types for comparison");
internal static error errNoComparison = errors.New("missing argument for comparison");

partial struct kind /*num:nint*/;

internal static kind invalidKind => /* iota */ 0;
internal static kind boolKind => 1;
internal static kind complexKind => 2;
internal static kind intKind => 3;
internal static kind floatKind => 4;
internal static kind integerKind => 5;
internal static kind stringKind => 6;
internal static kind uintKind => 7;

internal static (kind, error) basicKind(reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Bool: {
        return (boolKind, default);
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return (intKind, default);
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        return (uintKind, default);
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        return (floatKind, default);
    }
    case var ᴛ when ᴛ == reflect.Complex64 || ᴛ == reflect.Complex128: {
        return (complexKind, default);
    }
    case var ᴛ when ᴛ == reflect.String: {
        return (stringKind, default);
    }}

    return (invalidKind, errBadComparisonType);
}

public static (bool, error) Equal(any arg1, params ꓸꓸꓸany arg2ʗp) {
    var arg2 = arg2ʗp.sslice();

    var v1 = reflect.ValueOf(arg1);
    var (k1, err) = basicKind(v1);
    if (err != nil) {
        return (false, err);
    }
    if (len(arg2) == 0) {
        return (false, errNoComparison);
    }
    foreach (var (_, arg) in range(arg2)) {
        var v2 = reflect.ValueOf(arg);
        var (k2, errΔ1) = basicKind(v2);
        if (errΔ1 != nil) {
            return (false, errΔ1);
        }
        var truth = false;
        if (k1 != k2) {
            switch (ᐧ) {
            case {} when k1 == intKind && k2 == uintKind: {
                truth = v1.Int() >= 0 && (uint64)v1.Int() == v2.Uint();
                break;
            }
            case {} when k1 == uintKind && k2 == intKind: {
                truth = v2.Int() >= 0 && v1.Uint() == (uint64)v2.Int();
                break;
            }
            default: {
                return (false, errBadComparison);
            }}

        } else {
            switch (k1) {
            case var ᴛ when ᴛ == boolKind: {
                truth = v1.Bool() == v2.Bool();
                break;
            }
            case var ᴛ when ᴛ == complexKind: {
                truth = v1.Complex() == v2.Complex();
                break;
            }
            case var ᴛ when ᴛ == floatKind: {
                truth = v1.Float() == v2.Float();
                break;
            }
            case var ᴛ when ᴛ == intKind: {
                truth = v1.Int() == v2.Int();
                break;
            }
            case var ᴛ when ᴛ == stringKind: {
                truth = v1.String() == v2.String();
                break;
            }
            case var ᴛ when ᴛ == uintKind: {
                truth = v1.Uint() == v2.Uint();
                break;
            }
            default: {
                throw panic("invalid kind");
                break;
            }}

        }
        if (truth) {
            return (true, default);
        }
    }
    return (false, default);
}

public static (bool, error) NotEqual(any arg1, any arg2) {
    var (equal, err) = Equal(arg1, arg2);
    return (!equal, err);
}

public static (bool, error) Less(any arg1, any arg2) {
    var v1 = reflect.ValueOf(arg1);
    var (k1, err) = basicKind(v1);
    if (err != nil) {
        return (false, err);
    }
    var v2 = reflect.ValueOf(arg2);
    (var k2, err) = basicKind(v2);
    if (err != nil) {
        return (false, err);
    }
    var truth = false;
    if (k1 != k2) {
        switch (ᐧ) {
        case {} when k1 == intKind && k2 == uintKind: {
            truth = v1.Int() < 0 || (uint64)v1.Int() < v2.Uint();
            break;
        }
        case {} when k1 == uintKind && k2 == intKind: {
            truth = v2.Int() >= 0 && v1.Uint() < (uint64)v2.Int();
            break;
        }
        default: {
            return (false, errBadComparison);
        }}

    } else {
        switch (k1) {
        case var ᴛ when ᴛ == boolKind || ᴛ == complexKind: {
            return (false, errBadComparisonType);
        }
        case var ᴛ when ᴛ == floatKind: {
            truth = v1.Float() < v2.Float();
            break;
        }
        case var ᴛ when ᴛ == intKind: {
            truth = v1.Int() < v2.Int();
            break;
        }
        case var ᴛ when ᴛ == stringKind: {
            truth = v1.String() < v2.String();
            break;
        }
        case var ᴛ when ᴛ == uintKind: {
            truth = v1.Uint() < v2.Uint();
            break;
        }
        default: {
            throw panic("invalid kind");
            break;
        }}

    }
    return (truth, default);
}

public static (bool, error) LessEqual(any arg1, any arg2) {
    var (lessThan, err) = Less(arg1, arg2);
    if (lessThan || err != nil) {
        return (lessThan, err);
    }
    return Equal(arg1, arg2);
}

public static (bool, error) Greater(any arg1, any arg2) {
    var (lessOrEqual, err) = LessEqual(arg1, arg2);
    if (err != nil) {
        return (false, err);
    }
    return (!lessOrEqual, default);
}

public static (bool, error) GreaterEqual(any arg1, any arg2) {
    var (lessThan, err) = Less(arg1, arg2);
    if (err != nil) {
        return (false, err);
    }
    return (!lessThan, default);
}

} // end template_package
