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
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using @internal = global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package;
using fieldpath = sigs.k8s.io.structured_merge_diff.v6.fieldpath_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util.managedfields;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class managedfields_package {

internal static schema.GroupVersion scaleGroupVersion = new schema.GroupVersion(Group: "autoscaling", Version: "v1");
internal static fieldpath.Path replicasPathInScale = fieldpath.MakePathOrDie("spec", "replicas");

partial struct ResourcePathMappings /*map[@string, fieldpath.Path]*/;

partial struct ScaleHandler {
    internal slice<metav1.ManagedFieldsEntry> parentEntries;
    internal schema.GroupVersion groupVersion;
    internal ResourcePathMappings mappings;
}

public static ж<ScaleHandler> NewScaleHandler(slice<metav1.ManagedFieldsEntry> parentEntries, schema.GroupVersion groupVersion, ResourcePathMappings mappings) {
    return Ꮡ(new ScaleHandler(
        parentEntries: parentEntries,
        groupVersion: groupVersion,
        mappings: mappings
    ));
}

internal static (slice<metav1.ManagedFieldsEntry>, error) ToSubresource⁔(/*this*/ ref ScaleHandler h) {
    var (managed, err) = @internal.DecodeManagedFields(h.parentEntries);
    if (err != nil) {
        return (default, err);
    }

    var f = new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{});
    var t = new map<@string, ж<metav1.Time>>{};
    foreach (var (manager, versionedSet) in managed.Fields()) {
        var evalᴛ1 = versionedSet.APIVersion();
        var (path, ok) = h.mappings[((@string)evalᴛ1), ꟷ];
        if (!ok || path == nil) {
            continue;
        }

        if (versionedSet.Set().Has(path)) {
            var newVersionedSet = fieldpath.NewVersionedSet(
                fieldpath.NewSet(replicasPathInScale),
                (fieldpath.APIVersion)scaleGroupVersion.String(),
                versionedSet.Applied());

            f[manager] = newVersionedSet;
            t[manager] = managed.Times()[manager];
        }
    }

    return managedFieldsEntries(@internal.NewManaged(f, t));
}

internal static (slice<metav1.ManagedFieldsEntry>, error) ToParent⁔(/*this*/ ref ScaleHandler h, slice<metav1.ManagedFieldsEntry> scaleEntries) {
    var (decodedParentEntries, err) = @internal.DecodeManagedFields(h.parentEntries);
    if (err != nil) {
        return (default, err);
    }
    var parentFields = decodedParentEntries.Fields();

    (var decodedScaleEntries, err) = @internal.DecodeManagedFields(scaleEntries);
    if (err != nil) {
        return (default, err);
    }
    var scaleFields = decodedScaleEntries.Fields();

    var f = new fieldpath.ManagedFields(new map<@string, fieldpath.VersionedSet>{});
    var t = new map<@string, ж<metav1.Time>>{};

    foreach (var (manager, versionedSet) in parentFields) {
        var evalᴛ1 = versionedSet.APIVersion();
        var (path, ok) = h.mappings[((@string)evalᴛ1), ꟷ];
        if (!ok) {
            continue;
        }

        if (path == nil || !versionedSet.Set().Has(path)) {
            f[manager] = versionedSet;
            t[manager] = decodedParentEntries.Times()[manager];
            continue;
        }

        var (_, okΔ1) = scaleFields[manager, ꟷ]; if (!okΔ1) {
            var newSet = versionedSet.Set().Difference(fieldpath.NewSet(path));

            if (!newSet.Empty()) {
                var newVersionedSet = fieldpath.NewVersionedSet(
                    newSet,
                    versionedSet.APIVersion(),
                    versionedSet.Applied());
                f[manager] = newVersionedSet;
                t[manager] = decodedParentEntries.Times()[manager];
            }
        } else {
            f[manager] = versionedSet;
            t[manager] = decodedParentEntries.Times()[manager];
            delete(scaleFields, manager);
        }
    }

    foreach (var (manager, versionedSet) in scaleFields) {
        if (!versionedSet.Set().Has(replicasPathInScale)) {
            continue;
        }
        var evalᴛ2 = h.groupVersion.String();
        var newVersionedSet = fieldpath.NewVersionedSet(
            fieldpath.NewSet(h.mappings[evalᴛ2]),
            (fieldpath.APIVersion)h.groupVersion.String(),
            versionedSet.Applied());
        f[manager] = newVersionedSet;
        t[manager] = decodedParentEntries.Times()[manager];
    }

    return managedFieldsEntries(@internal.NewManaged(f, t));
}

internal static partial (slice<metav1.ManagedFieldsEntry>, error) managedFieldsEntries(@internal.ManagedInterface entries) {
    var obj = Ꮡ(new unstructured.Unstructured(Object: new map<@string, any>{}));
    var errΔ1 = @internal.EncodeObjectManagedFields(new unstructured.Unstructuredжruntime_Object(obj), entries); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (accessor, err) = meta.Accessor(obj.OrTypedNil());
    if (err != nil) {
        throw panic(fmt.Sprintf("couldn't get accessor: %v"u8, err));
    }
    return (accessor.GetManagedFields(), default);
}

} // end managedfields_package
