// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using @unsafe = unsafe_package;

partial class conv_package {

internal static nint bitsize<T>(T value)
    where T : /* Numerical */ IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>, IIncrementOperators<T>, IDecrementOperators<T>, IUnaryNegationOperators<T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    const nint bitsPerByte = 8;
    return (nint)@unsafe.Sizeof(value) * bitsPerByte;
}

} // end conv_package
