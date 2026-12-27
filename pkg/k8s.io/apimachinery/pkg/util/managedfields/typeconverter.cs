/*
Copyright 2018 The Kubernetes Authors.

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

global using TypeConverter = go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.TypeConverter;

namespace go.k8s.io.apimachinery.pkg.util;

using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util.managedfields;
using global::go.k8s.io.kube_openapi.pkg.validation;
using sigs.k8s.io.structured_merge_diff.v6;

partial class managedfields_package {

public static TypeConverter NewDeducedTypeConverter() {
    return @internal.NewDeducedTypeConverter();
}

public static (TypeConverter, error) NewTypeConverter(map<@string, ж<spec.Schema>> openapiSpec, bool preserveUnknownFields) {
    return @internal.NewTypeConverter(openapiSpec, preserveUnknownFields);
}

public static TypeConverter NewSchemeTypeConverter(ж<runtime.Scheme> scheme, ж<typed.Parser> parser) {
    return @internal.NewSchemeTypeConverter(scheme, parser);
}

} // end managedfields_package
