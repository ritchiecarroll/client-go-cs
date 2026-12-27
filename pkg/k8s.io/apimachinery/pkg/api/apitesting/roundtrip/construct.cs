/*
Copyright 2022 The Kubernetes Authors.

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

using fmt = fmt_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using time = time_package;
using apimeta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class roundtrip_package {

internal static map<reflect.Type, FillFunc> defaultFillFuncs() {
    var funcs = new map<reflect.Type, FillFunc>{};
    funcs[reflect.TypeOf(Ꮡ(new runtime.RawExtension()))] = [GoFunc("defaultFillFuncs.func1")] (@string s, nint i, any obj) => {
        obj._<ж<runtime.RawExtension>>().Raw = slice<byte>(@"{""apiVersion"":""example.com/v1"",""kind"":""CustomType"",""spec"":{""replicas"":1},""status"":{""available"":1}}"u8);
    };
    funcs[reflect.TypeOf(Ꮡ(new metav1.TypeMeta()))] = [GoFunc("defaultFillFuncs.func2")] (@string s, nint i, any obj) => {
        obj._<ж<metav1.TypeMeta>>().APIVersion = "";
        obj._<ж<metav1.TypeMeta>>().Kind = "";
    };
    funcs[reflect.TypeOf(Ꮡ(new metav1.FieldsV1()))] = [GoFunc("defaultFillFuncs.func3")] (@string s, nint i, any obj) => {
        obj._<ж<metav1.FieldsV1>>().SetRawString(@"{}");
    };
    funcs[reflect.TypeOf(Ꮡ(new metav1.Time()))] = [GoFunc("defaultFillFuncs.func4")] (@string s, nint i, any obj) => {
        obj._<ж<metav1.Time>>().ΔTime = time.Date(2000 + i, 1, 1, 1, 1, 1, 0, time.UTC);
    };
    funcs[reflect.TypeOf(Ꮡ(new metav1.MicroTime()))] = [GoFunc("defaultFillFuncs.func5")] (@string s, nint i, any obj) => {
        obj._<ж<metav1.MicroTime>>().Time = time.Date(2000 + i, 1, 1, 1, 1, 1, i * (nint)time.Microsecond, time.UTC);
    };
    funcs[reflect.TypeOf(Ꮡ(new intstr.IntOrString()))] = [GoFunc("defaultFillFuncs.func6")] (@string s, nint i, any obj) => {
        obj._<ж<intstr.IntOrString>>().Type = intstr.String;
        obj._<ж<intstr.IntOrString>>().StrVal = s + "Value"u8;
    };
    return funcs;
}

public static partial (runtime.Object, error) CompatibilityTestObject(ж<runtime.Scheme> Ꮡscheme, schema.GroupVersionKind gvk, map<reflect.Type, FillFunc> fillFuncs) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var (obj, err) = scheme.New(gvk);
    if (err != nil) {
        return (default, err);
    }

    fill("", 0, reflect.TypeOf(obj), reflect.ValueOf(obj), fillFuncs, new map<reflect.Type, bool>{});

    var (typeAcc, errΔ1) = apimeta.TypeAccessor(obj); if (errΔ1 != nil) {
        return (default, errΔ1);
    } else {
        typeAcc.SetKind(gvk.Kind);
        typeAcc.SetAPIVersion(gvk.GroupVersion().String());
    }

    return (obj, default);
}

internal static void fill(@string dataString, nint dataInt, reflect.Type t, reflect.Value v, map<reflect.Type, FillFunc> fillFuncs, map<reflect.Type, bool> filledTypes) { GoFrame ᒐ = default; try {
    if (filledTypes[t]) {
        return;
    }
    filledTypes[t] = true;
    defer((ᴛ1, ᴛ2) => delete(ᴛ1, ᴛ2), filledTypes, t, ref ᒐ);

    if (t.Kind() == reflect.Pointer && v.IsNil()) {
        if (v.CanSet()) {
            v.Set(reflect.New(t.Elem()));
        } else if (v.IsNil()) {
            throw panic(fmt.Errorf("unsettable nil pointer of type %v in field %s"u8, t, dataString));
        }
    }

    var (f, ok) = fillFuncs[t, ꟷ]; if (ok) {
        f(dataString, dataInt, v.Interface());
        return;
    }

    switch (t.Kind()) {
    case var ᴛ when ᴛ == reflect.Slice: {
        v.Set(reflect.MakeSlice(t, 1, 1));
        if (t.Elem().Kind() == reflect.Pointer) {
            fill(dataString, dataInt, t.Elem(), v.Index(0), fillFuncs, filledTypes);
        } else {
            fill(dataString, dataInt, reflect.PointerTo(t.Elem()), v.Index(0).Addr(), fillFuncs, filledTypes);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Map: {
        var key = reflect.ValueOf(dataString + "Key").Convert(t.Key());
        var item = reflect.New(t.Elem());
        fill(dataString, dataInt, t.Elem(), item.Elem(), fillFuncs, filledTypes);
        v.Set(reflect.MakeMap(t));
        v.SetMapIndex(key, item.Elem());
        break;
    }
    case var ᴛ when ᴛ == reflect.Struct: {
        for (nint i = 0; i < t.NumField(); i++) {
            var field = t.Field(i);

            if (!field.IsExported()) {
                continue;
            }

            var (jsonTag, _) = field.Tag.Lookup("json");
            dataString = strings.Split(jsonTag, ",")[0];
            if (dataString == "-"u8) {
                continue;
            }
            if (len(dataString) == 0) {
                dataString = "<no json tag> "u8 + field.Name;
            }

            nint dataIntΔ2 = 0;
            var protobufTagParts = strings.Split(field.Tag.Get("protobuf"), ","); if (len(protobufTagParts) > 1) {
                var (tag, err) = strconv.Atoi(protobufTagParts[1]); if (err != nil) {
                    throw panic(err);
                } else {
                    dataIntΔ2 = tag;
                }
            }
            if (dataIntΔ2 == 0) {
                dataIntΔ2 = -len(dataString);
            }

            var fieldType = field.Type;
            var fieldValue = v.Field(i);

            fill(dataString, dataIntΔ2, reflect.PointerTo(fieldType), fieldValue.Addr(), fillFuncs, filledTypes);
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Pointer: {
        fill(dataString, dataInt, t.Elem(), v.Elem(), fillFuncs, filledTypes);
        break;
    }
    case var ᴛ when ᴛ == reflect.String: {
        v.Set(reflect.ValueOf(dataString + "Value").Convert(t));
        break;
    }
    case var ᴛ when ᴛ == reflect.Bool: {
        v.Set(reflect.ValueOf(true).Convert(t));
        break;
    }
    case var ᴛ when ᴛ == reflect.Int8 || ᴛ == reflect.Int16 || ᴛ == reflect.Int32 || ᴛ == reflect.Int64 || ᴛ == reflect.Uint8 || ᴛ == reflect.Uint16 || ᴛ == reflect.Uint32 || ᴛ == reflect.Uint64: {
        v.Set(reflect.ValueOf(dataInt).Convert(t));
        break;
    }
    case var ᴛ when ᴛ == reflect.Float32 || ᴛ == reflect.Float64: {
        v.Set(reflect.ValueOf((float32)dataInt + 0.5F).Convert(t));
        break;
    }
    default: {
        throw panic(fmt.Errorf("unhandled type %v in field %s"u8, t, dataString));
        break;
    }}

} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end roundtrip_package
