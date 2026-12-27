/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api.apitesting;

using reflect = reflect_package;

partial class fuzzer_package {

public static void ValueFuzz(any obj) {
    valueFuzz(reflect.ValueOf(obj));
}

internal static void valueFuzz(reflect.Value obj) {
    switch (obj.Kind()) {
    case var ᴛ when ᴛ == reflect.Array: {
        for (nint i = 0; i < obj.Len(); i++) {
            valueFuzz(obj.Index(i));
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        if (obj.IsNil()) {
        } else {
            for (nint i = 0; i < obj.Len(); i++) {
                valueFuzz(obj.Index(i));
            }
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Interface || ᴛ == reflect.Pointer: {
        if (obj.IsNil()) {
        } else {
            valueFuzz(obj.Elem());
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for ((nint i, nint n) = (0, obj.NumField()); i < n; i++) {
            valueFuzz(obj.Field(i));
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        if (obj.IsNil()) {
        } else {
            foreach (var (_, k) in range(obj.MapKeys())) {
                var v = obj.MapIndex(k);
                var copy = reflect.New(v.Type());
                copy.Elem().Set(v);
                valueFuzz(copy.Elem());
                obj.SetMapIndex(k, copy.Elem());
            }
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Func: {
        break;
    }
    default: {
        if (!obj.CanSet()) {
            return;
        }
        switch (obj.Kind()) {
        case var ᴛ2 when ᴛ2 == reflect.String: {
            obj.SetString(obj.String() + "x"u8);
            break;
        }
        case var ᴛ2 when ᴛ2 == reflect.Bool: {
            obj.SetBool(!obj.Bool());
            break;
        }
        case var ᴛ2 when ᴛ2 == reflect.Float32 || ᴛ2 == reflect.Float64: {
            obj.SetFloat(obj.Float() * 2.0D + 1.0D);
            break;
        }
        case var ᴛ2 when ᴛ2 == reflect.Int8 || ᴛ2 == reflect.Int16 || ᴛ2 == reflect.Int32 || ᴛ2 == reflect.Int64 || ᴛ2 == reflect.Int: {
            obj.SetInt(obj.Int() + 1);
            break;
        }
        case var ᴛ2 when ᴛ2 == reflect.Uint8 || ᴛ2 == reflect.Uint16 || ᴛ2 == reflect.Uint32 || ᴛ2 == reflect.Uint64 || ᴛ2 == reflect.Uint: {
            obj.SetUint(obj.Uint() + 1);
            break;
        }
        default: {
            break;
        }}

        break;
    }}

}

} // end fuzzer_package
