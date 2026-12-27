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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using reflect = reflect_package;

partial class conversion_package {

public static (reflect.Value, error) EnforcePtr(any obj) {
    var v = reflect.ValueOf(obj);
    if (v.Kind() != reflect.Pointer) {
        if (v.Kind() == reflect.Invalid) {
            return (new reflect.Value(), fmt.Errorf("expected pointer, but got invalid kind"u8));
        }
        return (new reflect.Value(), fmt.Errorf("expected pointer, but got %v type"u8, v.Type()));
    }
    if (v.IsNil()) {
        return (new reflect.Value(), fmt.Errorf("expected pointer, but got nil"u8));
    }
    return (v.Elem(), default);
}

} // end conversion_package
