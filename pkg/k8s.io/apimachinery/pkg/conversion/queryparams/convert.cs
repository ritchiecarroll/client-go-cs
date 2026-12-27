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

namespace go.k8s.io.apimachinery.pkg.conversion;

using fmt = fmt_package;
using url = net.url_package;
using reflect = reflect_package;
using strings = strings_package;
using net;

partial class queryparams_package {

partial interface Marshaler {
    (@string, error) MarshalQueryParameter();
}

partial interface Unmarshaler {
    error UnmarshalQueryParameter(@string _);
}

internal static (@string, bool) jsonTag(reflect.StructField field) {
    var (structTag, exists) = field.Tag.Lookup("json");
    if (!exists || len(structTag) == 0) {
        return ("", false);
    }
    var parts = strings.Split(structTag, ",");
    @string tag = parts[0];
    if (tag == "-"u8) {
        tag = "";
    }
    var omitempty = false;
    parts = parts[1..];
    foreach (var (_, part) in range(parts)) {
        if (part == "omitempty"u8) {
            omitempty = true;
            break;
        }
    }
    return (tag, omitempty);
}

internal static bool isPointerKind(reflect.Kind kind) {
    return kind == reflect.Pointer;
}

internal static bool isStructKind(reflect.Kind kind) {
    return kind == reflect.Struct;
}

internal static bool isValueKind(reflect.Kind kind) {
    switch (kind) {
    case var ᴛ when ᴛ == reflect.String || ᴛ == reflect.Bool || ᴛ == reflect.Int || ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64 || ᴛ == reflect.Float32 || ᴛ == reflect.Float64 || ᴛ == reflect.Complex64 || ᴛ == reflect.Complex128: {
        return true;
    }
    default: {
        return false;
    }}

}

internal static bool zeroValue(reflect.Value value) {
    return reflect.DeepEqual(reflect.Zero(value.Type()).Interface(), value.Interface());
}

internal static partial (reflect.Value, bool) customMarshalValue(reflect.Value value) {
    if (!value.CanInterface()) {
        return (new reflect.Value(), false);
    }

    var (marshaler, ok) = value.Interface()._<Marshaler>(ᐧ);
    if (!ok) {
        if (!isPointerKind(value.Kind()) && value.CanAddr()) {
            (marshaler, ok) = value.Addr().Interface()._<Marshaler>(ᐧ);
            if (!ok) {
                return (new reflect.Value(), false);
            }
        } else {
            return (new reflect.Value(), false);
        }
    }

    if (isPointerKind(value.Kind()) && zeroValue(value)) {
        return (reflect.ValueOf(""), true);
    }

    var (v, err) = marshaler.MarshalQueryParameter();
    if (err != nil) {
        return (new reflect.Value(), false);
    }
    return (reflect.ValueOf(v), true);
}

internal static void addParam(url.Values values, @string tag, bool omitempty, reflect.Value value) {
    if (omitempty && zeroValue(value)) {
        return;
    }
    @string val = "";
    @string iValue = fmt.Sprintf("%v"u8, value.Interface());

    if (iValue != "<nil>"u8) {
        val = iValue;
    }
    values.Add(tag, val);
}

internal static void addListOfParams(url.Values values, @string tag, bool omitempty, reflect.Value list) {
    for (nint i = 0; i < list.Len(); i++) {
        addParam(values, tag, omitempty, list.Index(i));
    }
}

public static (url.Values, error) Convert(any obj) {
    var result = new url.Values(new map<@string, slice<@string>>{});
    if (obj == nil) {
        return (result, default);
    }
    reflect.Value sv = new(nil);
    switch (reflect.TypeOf(obj).Kind()) {
    case var ᴛ when ᴛ == reflect.Pointer || ᴛ == reflect.Interface: {
        sv = reflect.ValueOf(obj).Elem();
        break;
    }
    default: {
        return (default, fmt.Errorf("expecting a pointer or interface"u8));
    }}

    var st = sv.Type();
    if (!isStructKind(st.Kind())) {
        return (default, fmt.Errorf("expecting a pointer to a struct"u8));
    }

    convertStruct(result, st, sv);

    return (result, default);
}

internal static void convertStruct(url.Values result, reflect.Type st, reflect.Value sv) {
    for (nint i = 0; i < st.NumField(); i++) {
        var field = sv.Field(i);
        var (tag, omitempty) = jsonTag(st.Field(i));
        if (len(tag) == 0) {
            continue;
        }
        var ft = field.Type();

        reflect.Kind kind = ft.Kind();
        if (isPointerKind(kind)) {
            ft = ft.Elem();
            kind = ft.Kind();
            if (!field.IsNil()) {
                field = reflect.Indirect(field);
                omitempty = false;
            }
        }

        switch (ᐧ) {
        case {} when isValueKind(kind): {
            addParam(result, tag, omitempty, field);
            break;
        }
        case {} when kind == reflect.Array || kind == reflect.Slice: {
            if (isValueKind(ft.Elem().Kind())) {
                addListOfParams(result, tag, omitempty, field);
            }
            break;
        }
        case {} when isStructKind(kind) && !(zeroValue(field) && omitempty): {
            var (marshalValue, ok) = customMarshalValue(field); if (ok) {
                addParam(result, tag, omitempty, marshalValue);
            } else {
                convertStruct(result, ft, field);
            }
            break;
        }}

    }
}

} // end queryparams_package
