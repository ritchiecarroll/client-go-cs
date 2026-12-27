/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1_package {

partial interface ObjectMetaAccessor {
    Object GetObjectMeta();
}

partial interface Object {
    @string GetNamespace();
    void SetNamespace(@string @namespace);
    @string GetName();
    void SetName(@string name);
    @string GetGenerateName();
    void SetGenerateName(@string name);
    types.UID GetUID();
    void SetUID(types.UID uid);
    @string GetResourceVersion();
    void SetResourceVersion(@string version);
    int64 GetGeneration();
    void SetGeneration(int64 generation);
    @string GetSelfLink();
    void SetSelfLink(@string selfLink);
    Time GetCreationTimestamp();
    void SetCreationTimestamp(Time timestamp);
    ж<Time> GetDeletionTimestamp();
    void SetDeletionTimestamp(ж<Time> timestamp);
    ж<int64> GetDeletionGracePeriodSeconds();
    void SetDeletionGracePeriodSeconds(ж<int64> _);
    map<@string, @string> GetLabels();
    void SetLabels(map<@string, @string> labels);
    map<@string, @string> GetAnnotations();
    void SetAnnotations(map<@string, @string> annotations);
    slice<@string> GetFinalizers();
    void SetFinalizers(slice<@string> finalizers);
    slice<OwnerReference> GetOwnerReferences();
    void SetOwnerReferences(slice<OwnerReference> _);
    slice<ManagedFieldsEntry> GetManagedFields();
    void SetManagedFields(slice<ManagedFieldsEntry> managedFields);
}

partial interface ListMetaAccessor {
    ListInterface GetListMeta();
}

partial interface Common {
    @string GetResourceVersion();
    void SetResourceVersion(@string version);
    @string GetSelfLink();
    void SetSelfLink(@string selfLink);
}

partial interface ListInterface {
    @string GetResourceVersion();
    void SetResourceVersion(@string version);
    @string GetSelfLink();
    void SetSelfLink(@string selfLink);
    @string GetContinue();
    void SetContinue(@string c);
    ж<int64> GetRemainingItemCount();
    void SetRemainingItemCount(ж<int64> c);
}

partial interface ShardedListInterface {
    ж<ShardInfo> GetShardInfo();
    void SetShardInfo(ж<ShardInfo> _);
}

partial interface Type {
    @string GetAPIVersion();
    void SetAPIVersion(@string version);
    @string GetKind();
    void SetKind(@string kind);
}

internal static ListInterface _ᴛ3ʗ = new ListMetaжListInterface(Ꮡ(new ListMeta()));

internal static @string GetResourceVersion⁔(/*this*/ ref ListMeta meta) { return meta.ResourceVersion; }
internal static void SetResourceVersion⁔(/*this*/ ref ListMeta meta, @string version) { meta.ResourceVersion = version; }
internal static @string GetSelfLink⁔(/*this*/ ref ListMeta meta) { return meta.SelfLink; }
internal static void SetSelfLink⁔(/*this*/ ref ListMeta meta, @string selfLink) { meta.SelfLink = selfLink; }
internal static @string GetContinue⁔(/*this*/ ref ListMeta meta) { return meta.Continue; }
internal static void SetContinue⁔(/*this*/ ref ListMeta meta, @string c) { meta.Continue = c; }
internal static ж<int64> GetRemainingItemCount⁔(/*this*/ ref ListMeta meta) { return meta.RemainingItemCount; }
internal static void SetRemainingItemCount⁔(/*this*/ ref ListMeta meta, ж<int64> c) { meta.RemainingItemCount = c; }
internal static ж<ShardInfo> GetShardInfo⁔(/*this*/ ref ListMeta meta) { return meta.ShardInfo; }
internal static void SetShardInfo⁔(/*this*/ ref ListMeta meta, ж<ShardInfo> s) { meta.ShardInfo = s; }

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<TypeMeta> Ꮡobj) { return new TypeMetaжObjectKind(Ꮡobj); }

internal static void SetGroupVersionKind⁔(/*this*/ ref TypeMeta obj, schema.GroupVersionKind gvk) {
    (obj.APIVersion, obj.Kind) = gvk.ToAPIVersionAndKind();
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref TypeMeta obj) {
    return schema.FromAPIVersionAndKind(obj.APIVersion, obj.Kind);
}

internal static ListInterface GetListMeta⁔(/*this*/ ж<ListMeta> Ꮡobj) { return new ListMetaжListInterface(Ꮡobj); }

internal static Object GetObjectMeta⁔(/*this*/ ж<ObjectMeta> Ꮡobj) { return new ObjectMetaжObject(Ꮡobj); }

internal static @string GetNamespace⁔(/*this*/ ref ObjectMeta meta) { return meta.Namespace; }
internal static void SetNamespace⁔(/*this*/ ref ObjectMeta meta, @string @namespace) { meta.Namespace = @namespace; }
internal static @string GetName⁔(/*this*/ ref ObjectMeta meta) { return meta.Name; }
internal static void SetName⁔(/*this*/ ref ObjectMeta meta, @string name) { meta.Name = name; }
internal static @string GetGenerateName⁔(/*this*/ ref ObjectMeta meta) { return meta.GenerateName; }
internal static void SetGenerateName⁔(/*this*/ ref ObjectMeta meta, @string generateName) { meta.GenerateName = generateName; }
internal static types.UID GetUID⁔(/*this*/ ref ObjectMeta meta) { return meta.UID; }
internal static void SetUID⁔(/*this*/ ref ObjectMeta meta, types.UID uid) { meta.UID = uid; }
internal static @string GetResourceVersion⁔(/*this*/ ref ObjectMeta meta) { return meta.ResourceVersion; }
internal static void SetResourceVersion⁔(/*this*/ ref ObjectMeta meta, @string version) { meta.ResourceVersion = version; }
internal static int64 GetGeneration⁔(/*this*/ ref ObjectMeta meta) { return meta.Generation; }
internal static void SetGeneration⁔(/*this*/ ref ObjectMeta meta, int64 generation) { meta.Generation = generation; }
internal static @string GetSelfLink⁔(/*this*/ ref ObjectMeta meta) { return meta.SelfLink; }
internal static void SetSelfLink⁔(/*this*/ ref ObjectMeta meta, @string selfLink) { meta.SelfLink = selfLink; }
internal static Time GetCreationTimestamp⁔(/*this*/ ref ObjectMeta meta) { return meta.CreationTimestamp; }
internal static void SetCreationTimestamp⁔(/*this*/ ref ObjectMeta meta, Time creationTimestamp) {
    meta.CreationTimestamp = creationTimestamp;
}
internal static ж<Time> GetDeletionTimestamp⁔(/*this*/ ref ObjectMeta meta) { return meta.DeletionTimestamp; }
internal static void SetDeletionTimestamp⁔(/*this*/ ref ObjectMeta meta, ж<Time> deletionTimestamp) {
    meta.DeletionTimestamp = deletionTimestamp;
}
internal static ж<int64> GetDeletionGracePeriodSeconds⁔(/*this*/ ref ObjectMeta meta) {
    return meta.DeletionGracePeriodSeconds;
}
internal static void SetDeletionGracePeriodSeconds⁔(/*this*/ ref ObjectMeta meta, ж<int64> deletionGracePeriodSeconds) {
    meta.DeletionGracePeriodSeconds = deletionGracePeriodSeconds;
}
internal static map<@string, @string> GetLabels⁔(/*this*/ ref ObjectMeta meta) { return meta.Labels; }
internal static void SetLabels⁔(/*this*/ ref ObjectMeta meta, map<@string, @string> labels) { meta.Labels = labels; }
internal static map<@string, @string> GetAnnotations⁔(/*this*/ ref ObjectMeta meta) { return meta.Annotations; }
internal static void SetAnnotations⁔(/*this*/ ref ObjectMeta meta, map<@string, @string> annotations) { meta.Annotations = annotations; }
internal static slice<@string> GetFinalizers⁔(/*this*/ ref ObjectMeta meta) { return meta.Finalizers; }
internal static void SetFinalizers⁔(/*this*/ ref ObjectMeta meta, slice<@string> finalizers) { meta.Finalizers = finalizers; }
internal static slice<OwnerReference> GetOwnerReferences⁔(/*this*/ ref ObjectMeta meta) { return meta.OwnerReferences; }
internal static void SetOwnerReferences⁔(/*this*/ ref ObjectMeta meta, slice<OwnerReference> references) {
    meta.OwnerReferences = references;
}
internal static slice<ManagedFieldsEntry> GetManagedFields⁔(/*this*/ ref ObjectMeta meta) { return meta.ManagedFields; }
internal static void SetManagedFields⁔(/*this*/ ref ObjectMeta meta, slice<ManagedFieldsEntry> managedFields) {
    meta.ManagedFields = managedFields;
}

} // end v1_package
