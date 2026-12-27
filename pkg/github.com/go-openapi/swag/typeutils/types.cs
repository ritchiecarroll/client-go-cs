// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

using reflect = reflect_package;

partial class typeutils_package {

partial interface zeroable {
    bool IsZero();
}

public static bool IsZero(any data) {
    var v = reflect.ValueOf(data);
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Func || ᴛ == reflect.Chan || ᴛ == reflect.Pointer || ᴛ == reflect.UnsafePointer || ᴛ == reflect.Map || ᴛ == reflect.Slice: {
        if (v.IsNil()) {
            return true;
        }
        break;
    }}

    var (vv, ok) = data._<zeroable>(ᐧ); if (ok) {
        return vv.IsZero();
    }

    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.String: {
        return v.Len() == 0;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        return !v.Bool();
    }
    case var ᴛ when ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64: {
        return v.Int() == 0;
    }
    case var ᴛ when ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Uintptr: {
        return v.Uint() == 0;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        return v.Float() == 0D;
    }
    case var ᴛ when ᴛ == reflect.Struct || ᴛ == reflect.Array: {
        return reflect.DeepEqual(data, reflect.Zero(v.Type()).Interface());
    }
    case var ᴛ when ᴛ == reflect.Invalid: {
        return true;
    }
    default: {
        return false;
    }}

}

public static bool IsNil(any input) {
    if (input == nil) {
        return true;
    }

    reflect.Kind kind = reflect.TypeOf(input).Kind();
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Pointer || ᴛ == reflect.UnsafePointer || ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.Chan || ᴛ == reflect.Interface || ᴛ == reflect.Func: {
        return reflect.ValueOf(input).IsNil();
    }
    default: {
        return false;
    }}

}

} // end typeutils_package
