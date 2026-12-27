/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using fmt = fmt_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sigs.k8s.io.structured_merge_diff.v6;
using value = sigs.k8s.io.structured_merge_diff.v6.value_package;
using ꓸꓸꓸtypedꓸValidationOptions = variadic<sigs.k8s.io.structured_merge_diff.v6.typed_package.ValidationOptions>;

partial class internal_package {

partial struct schemeTypeConverter {
    internal ж<runtime.Scheme> scheme;
    internal ж<typed.Parser> parser;
}

internal static TypeConverter _ᴛ7ʗ = new schemeTypeConverterжTypeConverter(Ꮡ(new schemeTypeConverter()));

public static TypeConverter NewSchemeTypeConverter(ж<runtime.Scheme> scheme, ж<typed.Parser> parser) {
    return new schemeTypeConverterжTypeConverter(Ꮡ(new schemeTypeConverter(scheme: scheme, parser: parser)));
}

internal static (ж<typed.TypedValue>, error) ObjectToTyped⁔(/*this*/ schemeTypeConverter tc, runtime.Object obj, params ꓸꓸꓸtypedꓸValidationOptions optsʗp) {
    var opts = optsʗp.slice();

    var gvk = obj.GetObjectKind().GroupVersionKind();
    var (name, err) = tc.scheme.ToOpenAPIDefinitionName(gvk);
    if (err != nil) {
        return (default, err);
    }
    var t = tc.parser.Type(name);
    switch (obj.type()) {
    case ж<unstructured.Unstructured> o: {
        return t.FromUnstructured(o.UnstructuredContent(), opts.ꓸꓸꓸ);
    }
    default: {
        var o = obj;
        return t.FromStructured(obj, opts.ꓸꓸꓸ);
    }}
}

internal static (runtime.Object, error) TypedToObject⁔(/*this*/ schemeTypeConverter tc, ж<typed.TypedValue> value) {
    var vu = value.AsValue().Unstructured();
    switch (vu.type()) {
    case map<@string, any> o: {
        return (new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured(Object: o))), default);
    }
    default: {
        var o = vu;
        return (default, fmt.Errorf("failed to convert value to unstructured for type %T"u8, vu));
    }}
}

} // end internal_package
