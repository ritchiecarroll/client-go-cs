/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using reflect = reflect_package;
using strings = strings_package;

partial class clientcmd_package {

internal static error merge<T>(ж<T> dst, ж<T> src) {
    if (dst == nil) {
        return fmt.Errorf("cannot merge into nil pointer"u8);
    }
    if (src == nil) {
        return default;
    }
    return mergeValues(default, reflect.ValueOf(dst.OrTypedNil()).Elem(), reflect.ValueOf(src.OrTypedNil()).Elem());
}

internal static error mergeValues(slice<@string> fieldNames, reflect.Value dst, reflect.Value src) {
    var dstType = dst.Type();
    if (!src.IsValid()) {
        return default;
    }
    var srcType = src.Type(); if (!AreEqual(dstType, srcType)) {
        return fmt.Errorf("cannot merge mismatched types (%s, %s) at %s"u8, dstType, srcType, strings.Join(fieldNames, "."));
    }

    switch (dstType.Kind()) {
    case var ᴛ when ᴛ == reflect.Struct: {
        if (hasExportedField(dstType)) {
            for ((nint i, nint n) = (0, dstType.NumField()); i < n; i++) {
                var err = mergeValues(append(fieldNames, dstType.Field(i).Name), dst.Field(i), src.Field(i)); if (err != nil) {
                    return err;
                }
            }
        } else if (dst.CanSet()) {
            dst.Set(src);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        if (dst.CanSet() && !src.IsZero()) {
            if (dst.IsZero()) {
                dst.Set(reflect.MakeMap(dstType));
            }
            foreach (var (_, mapKey) in range(src.MapKeys())) {
                dst.SetMapIndex(mapKey, src.MapIndex(mapKey));
            }
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (dst.CanSet() && src.Len() > 0) {
            dst.Set(src);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        if (dst.CanSet() && !src.IsZero()) {
            if (dstType.Elem().Kind() == reflect.Struct) {
                dst.Set(src);
            } else {
                dst.Set(reflect.New(dstType.Elem()));
                dst.Elem().Set(src.Elem());
            }
        }
        break;
    }
    default: {
        if (dst.CanSet() && !src.IsZero()) {
            dst.Set(src);
        }
        break;
    }}

    return default;
}

internal static bool hasExportedField(reflect.Type dstType) {
    for ((nint i, nint n) = (0, dstType.NumField()); i < n; i++) {
        var field = dstType.Field(i);
        if (field.Anonymous && field.Type.Kind() == reflect.Struct) {
            if (hasExportedField(dstType.Field(i).Type)) {
                return true;
            }
        } else if (len(field.PkgPath) == 0) {
            return true;
        }
    }
    return false;
}

} // end clientcmd_package
