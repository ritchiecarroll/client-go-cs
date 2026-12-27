/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using fmt = fmt_package;
using reflect = reflect_package;

partial class ptr_package {

public static bool AllPtrFieldsNil(any obj) {
    var v = reflect.ValueOf(obj);
    if (!v.IsValid()) {
        throw panic(fmt.Sprintf("reflect.ValueOf() produced a non-valid Value for %#v"u8, obj));
    }
    if (v.Kind() == reflect.Ptr) {
        if (v.IsNil()) {
            return true;
        }
        v = v.Elem();
    }
    for (nint i = 0; i < v.NumField(); i++) {
        if (v.Field(i).Kind() == reflect.Ptr && !v.Field(i).IsNil()) {
            return false;
        }
    }
    return true;
}

public static ж<T> To<T>(T vʗp) {
    ref var v = ref heap(vʗp.ΔCopy(), out var Ꮡv);

    return Ꮡv;
}

public static T Deref<T>(ж<T> Ꮡptr, T def) {
    def = def.ΔCopy();
    ref var ptr = ref Ꮡptr.DerefOrNull();

    if (Ꮡptr != nil) {
        return ptr.ΔCopy();
    }
    return def;
}

public static bool Equal<T>(ж<T> Ꮡa, ж<T> Ꮡb) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var b = ref Ꮡb.DerefOrNull();

    if ((Ꮡa == nil) != (Ꮡb == nil)) {
        return false;
    }
    if (Ꮡa == nil) {
        return true;
    }
    return AreEqual(a, b);
}

} // end ptr_package
