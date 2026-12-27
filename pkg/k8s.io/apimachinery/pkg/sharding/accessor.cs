/*
Copyright The Kubernetes Authors.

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
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class sharding_package {

public static (@string, error) ResolveFieldValue(Δruntime.Object obj, @string fieldPath) {
    var (accessor, err) = meta.Accessor(obj);
    if (err != nil) {
        return ("", fmt.Errorf("failed to access object metadata: %w"u8, err));
    }

    switch (ᐧ) {
    case {} when fieldPath == "object.metadata.uid"u8: {
        return ((@string)accessor.GetUID(), default);
    }
    case {} when fieldPath == "object.metadata.namespace"u8: {
        return (accessor.GetNamespace(), default);
    }
    default: {
        return ("", fmt.Errorf("unsupported field path: %q"u8, fieldPath));
    }}

}

} // end sharding_package
