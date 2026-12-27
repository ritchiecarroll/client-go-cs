// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using math = math_package;
using strconv = strconv_package;
using strings = strings_package;

partial class conv_package {

internal const float64 maxJSONFloat = /* float64(1<<53 - 1) */ 9.007199254740991e+15;
internal const float64 minJSONFloat = /* -float64(1<<53 - 1) */ -9.007199254740991e+15;
internal const float64 epsilon = 1e-9;

public static bool IsFloat64AJSONInteger(float64 f) {
    if (math.IsNaN(f) || math.IsInf(f, 0) || f < minJSONFloat || f > maxJSONFloat) {
        return false;
    }
    var rounded = math.Round(f);
    if (f == rounded) {
        return true;
    }
    if (rounded == 0D) {
        return false;
    }

    var diff = math.Abs(f - rounded);
    if (diff == 0D) {
        return true;
    }

    return diff < epsilon * math.Abs(rounded);
}

public static (T, error) ConvertFloat<T>(@string str)
    where T : /* Float */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    T v = builtin.GoZero<T>();
    var (f, err) = strconv.ParseFloat(str, bitsize(v));
    if (err != nil) {
        return (builtin.ConvertToType<T>(0), err);
    }

    return (builtin.ConvertToType<T>((double)f), default);
}

public static (T, error) ConvertInteger<T>(@string str)
    where T : /* Signed */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    T v = builtin.GoZero<T>();
    var (f, err) = strconv.ParseInt(str, 10, bitsize(v));
    if (err != nil) {
        return (builtin.ConvertToType<T>(0), err);
    }

    return (builtin.ConvertToType<T>(f), default);
}

public static (T, error) ConvertUinteger<T>(@string str)
    where T : /* Unsigned */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    T v = builtin.GoZero<T>();
    var (f, err) = strconv.ParseUint(str, 10, bitsize(v));
    if (err != nil) {
        return (builtin.ConvertToType<T>(0), err);
    }

    return (builtin.ConvertToType<T>(f), default);
}

public static (bool, error) ConvertBool(@string str) {
    var exprᴛ1 = strings.ToLower(str);
    switch (ᐧ) {
    case {} when exprᴛ1 == "true"u8 || exprᴛ1 == "1"u8 || exprᴛ1 == "yes"u8 || exprᴛ1 == "ok"u8 || exprᴛ1 == "y"u8 || exprᴛ1 == "on"u8 || exprᴛ1 == "selected"u8 || exprᴛ1 == "checked"u8 || exprᴛ1 == "t"u8 || exprᴛ1 == "enabled"u8: {
        return (true, default);
    }
    default: {
        return (false, default);
    }}

}

public static (float32, error) ConvertFloat32(@string str) { return ConvertFloat<float32>(str); }

public static (float64, error) ConvertFloat64(@string str) { return ConvertFloat<float64>(str); }

public static (int8, error) ConvertInt8(@string str) { return ConvertInteger<int8>(str); }

public static (int16, error) ConvertInt16(@string str) {
    var (i, err) = strconv.ParseInt(str, 10, 16);
    if (err != nil) {
        return (0, err);
    }
    return ((int16)i, default);
}

public static (int32, error) ConvertInt32(@string str) {
    var (i, err) = strconv.ParseInt(str, 10, 32);
    if (err != nil) {
        return (0, err);
    }
    return ((int32)i, default);
}

public static (int64, error) ConvertInt64(@string str) {
    return strconv.ParseInt(str, 10, 64);
}

public static (uint8, error) ConvertUint8(@string str) {
    var (i, err) = strconv.ParseUint(str, 10, 8);
    if (err != nil) {
        return (0, err);
    }
    return ((uint8)i, default);
}

public static (uint16, error) ConvertUint16(@string str) {
    var (i, err) = strconv.ParseUint(str, 10, 16);
    if (err != nil) {
        return (0, err);
    }
    return ((uint16)i, default);
}

public static (uint32, error) ConvertUint32(@string str) {
    var (i, err) = strconv.ParseUint(str, 10, 32);
    if (err != nil) {
        return (0, err);
    }
    return ((uint32)i, default);
}

public static (uint64, error) ConvertUint64(@string str) {
    return strconv.ParseUint(str, 10, 64);
}

} // end conv_package
