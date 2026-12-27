// SPDX-FileCopyrightText: Copyright (c) 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using fmt = fmt_package;

partial class jsonpointer_package {

public partial struct pointerError /*@string*/;

internal static @string Error⁔(/*this*/ pointerError e) {
    return (@string)e;
}

public static readonly pointerError ErrPointer = "JSON pointer error"u8;
public static readonly pointerError ErrInvalidStart = "JSON pointer must be empty or start with a \"/\""u8;
public static readonly pointerError ErrUnsupportedValueType = "only structs, pointers, maps and slices are supported for setting values"u8;
public static readonly pointerError ErrDashToken = @"the ""-"" array token cannot be resolved here"u8;

internal static readonly @string dashToken = "-"u8;

internal static error errNoKey(@string key) {
    return fmt.Errorf("object has no key %q: %w"u8, key, ErrPointer);
}

internal static error errOutOfBounds(nint length, nint idx) {
    return fmt.Errorf("index out of bounds array[0,%d] index '%d': %w"u8, length - 1, idx, ErrPointer);
}

internal static error errInvalidReference(@string token) {
    return fmt.Errorf("invalid token reference %q: %w"u8, token, ErrPointer);
}

internal static error errDashOnGet() {
    return fmt.Errorf("cannot resolve %q token on get: %w: %w"u8, dashToken, ErrDashToken, ErrPointer);
}

internal static error errDashIntermediate() {
    return fmt.Errorf("the %q token may only appear as the terminal token of a pointer: %w: %w"u8, dashToken, ErrDashToken, ErrPointer);
}

internal static error errDashOnOffset() {
    return fmt.Errorf("cannot compute offset for %q token (nonexistent element): %w: %w"u8, dashToken, ErrDashToken, ErrPointer);
}

} // end jsonpointer_package
