// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using strconv = strconv_package;

partial class conv_package {

public static @string FormatInteger<T>(T value)
    where T : /* Signed */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return strconv.FormatInt((int64)builtin.ConvertToUInt64<T>(value), 10);
}

public static @string FormatUinteger<T>(T value)
    where T : /* Unsigned */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IModulusOperators<T, T, T>, IBitwiseOperators<T, T, T>, IShiftOperators<T, int, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return strconv.FormatUint(builtin.ConvertToUInt64<T>(value), 10);
}

public static @string FormatFloat<T>(T value)
    where T : /* Float */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    return strconv.FormatFloat(builtin.ConvertToFloat64<T>(value), (byte)'f', -1, bitsize(value));
}

public static @string FormatBool(bool value) {
    return strconv.FormatBool(value);
}

} // end conv_package
