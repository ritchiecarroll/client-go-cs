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

namespace go.k8s.io.apimachinery.pkg.api;

partial class safe_package {

public static partial R Field<V, R>(ж<V> value, Func<ж<V>, R> fn) {
    if (value == nil) {
        R zero = builtin.GoZero<R>();
        return zero;
    }
    var o = fn(value);
    return o;
}

public static T Cast<T>(any value) {
    var (result, _) = value._<T>(ᐧ, []);
    return result.ΔCopy();
}

public static partial ж<T> Value<T>(ж<T> value, Func<ж<T>> fn) {
    if (value != nil) {
        return value;
    }
    return fn();
}

} // end safe_package
