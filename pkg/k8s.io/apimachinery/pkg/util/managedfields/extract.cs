/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using io = io_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using value = sigs.k8s.io.structured_merge_diff.v6.value_package;

partial class managedfields_package {

public static partial error ExtractInto(runtime.Object @object, typed.ParseableType objectType, @string fieldManager, any applyConfiguration, @string subresource) {
    var (typedObj, err) = toTyped(@object, objectType);
    if (err != nil) {
        return fmt.Errorf("error converting obj to typed: %w"u8, err);
    }

    (var accessor, err) = meta.Accessor(@object);
    if (err != nil) {
        return fmt.Errorf("error accessing metadata: %w"u8, err);
    }
    var (fieldsEntry, ok) = findManagedFields(accessor, fieldManager, subresource);
    if (!ok) {
        return default;
    }
    var fieldset = Ꮡ(new fieldpath.Set());
    err = fieldset.FromJSON(fieldsEntry.FieldsV1.GetRawReader());
    if (err != nil) {
        return fmt.Errorf("error marshalling FieldsV1 to JSON: %w"u8, err);
    }

    var u = typedObj.ExtractItems(fieldset.Leaves()).AsValue().Unstructured();
    (var m, ok) = u._<map<@string, any>>(ᐧ);
    if (!ok) {
        return fmt.Errorf("unable to convert managed fields for %s to unstructured, expected map, got %T"u8, fieldManager, u);
    }

    var (_, okΔ1) = m["kind", ꟷ]; if (!okΔ1 && @object.GetObjectKind().GroupVersionKind().Kind != ""u8) {
        m["kind"] = @object.GetObjectKind().GroupVersionKind().Kind;
        m["apiVersion"] = @object.GetObjectKind().GroupVersionKind().GroupVersion().String();
    }
    var errΔ1 = runtime.DefaultUnstructuredConverter.FromUnstructured(m, applyConfiguration); if (errΔ1 != nil) {
        return fmt.Errorf("error extracting into obj from unstructured: %w"u8, errΔ1);
    }
    return default;
}

internal static (metav1.ManagedFieldsEntry, bool) findManagedFields(metav1.Object accessor, @string fieldManager, @string subresource) {
    var objManagedFields = accessor.GetManagedFields();
    foreach (var (_, mf) in range(objManagedFields)) {
        if (mf.Manager == fieldManager && mf.Operation == metav1.ManagedFieldsOperationApply && mf.Subresource == subresource) {
            return (mf, true);
        }
    }
    return (new metav1.ManagedFieldsEntry(), false);
}

internal static (ж<typed.TypedValue>, error) toTyped(runtime.Object obj, typed.ParseableType objectType) {
    switch (obj.type()) {
    case ж<unstructured.Unstructured> o: {
        return objectType.FromUnstructured(o.Object);
    }
    default: {
        var o = obj;
        return objectType.FromStructured(o);
    }}
}

} // end managedfields_package
