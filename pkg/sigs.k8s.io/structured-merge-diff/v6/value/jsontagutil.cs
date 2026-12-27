/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;

partial class value_package {

partial interface isZeroer {
    bool IsZero();
}

internal static reflect.Type isZeroerType = reflect.TypeOf((ж<isZeroer>)nil).Elem();

internal static bool reflectIsZero(reflect.Value dv) {
    return dv.IsZero();
}

public static Func<reflect.Value, bool> OmitZeroFunc(reflect.Type t) {
    switch (ᐧ) {
    case {} when t.Kind() == reflect.Interface && t.Implements(isZeroerType): {
        return [GoFunc("OmitZeroFunc.func1")] (reflect.Value v) => safeIsNil(v) || (v.Elem().Kind() == reflect.Pointer && v.Elem().IsNil()) || v.Interface()._<isZeroer>().IsZero();
    }
    case {} when t.Kind() == reflect.Pointer && t.Implements(isZeroerType): {
        return [GoFunc("OmitZeroFunc.func2")] (reflect.Value v) => safeIsNil(v) || v.Interface()._<isZeroer>().IsZero();
    }
    case {} when t.Implements(isZeroerType): {
        return [GoFunc("OmitZeroFunc.func3")] (reflect.Value v) => v.Interface()._<isZeroer>().IsZero();
    }
    case {} when reflect.PointerTo(t).Implements(isZeroerType): {
        return [GoFunc("OmitZeroFunc.func4")] (reflect.Value v) => {
            if (!v.CanAddr()) {
                var v2 = reflect.New(v.Type()).Elem();
                v2.Set(v);
                v = v2;
            }
            return v.Addr().Interface()._<isZeroer>().IsZero();
        };
    }
    default: {
        return reflectIsZero;
    }}

}

internal static (@string name, bool omit, bool inline, bool omitempty, Func<reflect.Value, bool> omitzero) lookupJsonTags(reflect.StructField f) {
    @string name = default;
    bool inline = default;
    Func<reflect.Value, bool> omitzero = default;

    if (f.PkgPath != ""u8 && !f.Anonymous) {
        return ("", true, false, false, default);
    }
    @string tag = f.Tag.Get("json");
    if (tag == "-"u8) {
        return ("", true, false, false, default);
    }
    (name, var opts) = parseTag(tag);
    inline = f.Anonymous && name == ""u8;
    if (name == ""u8) {
        name = f.Name;
    }

    if (opts.Contains("omitzero")) {
        omitzero = OmitZeroFunc(f.Type);
    }

    return (name, false, inline, opts.Contains("omitempty"), omitzero);
}

internal static bool isEmpty(reflect.Value v) {
    switch (v.Kind()) {
    case var ᴛ when ᴛ == reflect.Array || ᴛ == reflect.Map || ᴛ == reflect.Slice || ᴛ == reflect.String: {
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
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Ptr: {
        return v.IsNil();
    }
    case var ᴛ when ᴛ == reflect.Chan || ᴛ == reflect.Func: {
        throw panic(fmt.Sprintf("unsupported type: %v"u8, v.Type()));
        break;
    }}

    return false;
}

partial struct tagOptions /*@string*/;

internal static (@string, tagOptions) parseTag(@string tag) {
    nint idx = strings.Index(tag, ","); if (idx != -1) {
        return (tag.slice(0, idx), (tagOptions)(tag.slice(idx + 1)));
    }
    return (tag, (tagOptions)(@string)""u8);
}

internal static bool Contains⁔(/*this*/ tagOptions o, @string optionName) {
    if (len(o) == 0) {
        return false;
    }
    @string s = (@string)o;
    while (s != ""u8) {
        @string next = default;
        nint i = strings.Index(s, ",");
        if (i >= 0) {
            (s, next) = (s.slice(0, i), s.slice(i + 1));
        }
        if (s == optionName) {
            return true;
        }
        s = next;
    }
    return false;
}

} // end value_package
