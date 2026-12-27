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

namespace go.k8s.io.apimachinery.pkg.api;

using fmt = fmt_package;
using reflect = reflect_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class meta_package {

internal static error errNotList = fmt.Errorf("object does not implement the List interfaces"u8);

internal static error errNotCommon = fmt.Errorf("object does not implement the common interface for accessing the SelfLink"u8);

public static (metav1.Common, error) CommonAccessor(any obj) {
    switch (obj.type()) {
    case {} Δt when Δt._<List>(out var t): {
        return (v1_ListInterfaceᴠCommon.ᐧFrom(t), default);
    }
    case {} Δt when Δt._<ListMetaAccessor>(out var t): {
        {
            var m = t.GetListMeta(); if (m != nil) {
                return (v1_ListInterfaceᴠCommon.ᐧFrom(m), default);
            }
        }
        return (default, errNotCommon);
    }
    case {} Δt when Δt._<metav1.ListMetaAccessor>(out var t): {
        {
            var m = t.GetListMeta(); if (m != nil) {
                return (v1_ListInterfaceᴠCommon.ᐧFrom(m), default);
            }
        }
        return (default, errNotCommon);
    }
    case {} Δt when Δt._<metav1.Object>(out var t): {
        return (v1_ObjectᴠCommon.ᐧFrom(t), default);
    }
    case {} Δt when Δt._<metav1.ObjectMetaAccessor>(out var t): {
        {
            var m = t.GetObjectMeta(); if (m != nil) {
                return (v1_ObjectᴠCommon.ᐧFrom(m), default);
            }
        }
        return (default, errNotCommon);
    }
    default: {
        var t = obj;
        return (default, errNotCommon);
    }}
}

public static (List, error) ListAccessor(any obj) {
    switch (obj.type()) {
    case {} Δt when Δt._<List>(out var t): {
        return (t, default);
    }
    case {} Δt when Δt._<ListMetaAccessor>(out var t): {
        {
            var m = t.GetListMeta(); if (m != nil) {
                return (m, default);
            }
        }
        return (default, errNotList);
    }
    case {} Δt when Δt._<metav1.ListMetaAccessor>(out var t): {
        {
            var m = t.GetListMeta(); if (m != nil) {
                return (m, default);
            }
        }
        return (default, errNotList);
    }
    default: {
        var t = obj;
        return (default, errNotList);
    }}
}

internal static error errNotObject = fmt.Errorf("object does not implement the Object interfaces"u8);

public static (metav1.Object, error) Accessor(any obj) {
    switch (obj.type()) {
    case {} Δt when Δt._<metav1.Object>(out var t): {
        return (t, default);
    }
    case {} Δt when Δt._<metav1.ObjectMetaAccessor>(out var t): {
        var m = t.GetObjectMeta(); if (m != nil) {
            return (m, default);
        }
        return (default, errNotObject);
    }
    default: {
        var t = obj;
        return (default, errNotObject);
    }}
}

public static ж<metav1.PartialObjectMetadata> AsPartialObjectMetadata(metav1.Object m) {
    switch (m.type()) {
    case ж<metav1.ObjectMeta> t: {
        return Ꮡ(new metav1.PartialObjectMetadata(ObjectMeta: t.Value));
    }
    default: {
        var t = m;
        return Ꮡ(new metav1.PartialObjectMetadata(
            ObjectMeta: new metav1.ObjectMeta(
                Name: m.GetName(),
                GenerateName: m.GetGenerateName(),
                Namespace: m.GetNamespace(),
                SelfLink: m.GetSelfLink(),
                UID: m.GetUID(),
                ResourceVersion: m.GetResourceVersion(),
                Generation: m.GetGeneration(),
                CreationTimestamp: m.GetCreationTimestamp(),
                DeletionTimestamp: m.GetDeletionTimestamp(),
                DeletionGracePeriodSeconds: m.GetDeletionGracePeriodSeconds(),
                Labels: m.GetLabels(),
                Annotations: m.GetAnnotations(),
                OwnerReferences: m.GetOwnerReferences(),
                Finalizers: m.GetFinalizers(),
                ManagedFields: m.GetManagedFields()
            )
        ));
    }}
}

public static (Type, error) TypeAccessor(any obj) {
    var (typed, ok) = obj._<runtime.Object>(ᐧ); if (ok) {
        return (new objectAccessor(typed), default);
    }
    var (v, err) = conversion.EnforcePtr(obj);
    if (err != nil) {
        return (default, err);
    }
    var t = v.Type();
    if (v.Kind() != reflect.Struct) {
        return (default, fmt.Errorf("expected struct, but got %v: %v (%#v)"u8, v.Kind(), t, v.Interface()));
    }

    var typeMeta = v.FieldByName("TypeMeta");
    if (!typeMeta.IsValid()) {
        return (default, fmt.Errorf("struct %v lacks embedded TypeMeta type"u8, t));
    }
    var a = Ꮡ(new genericAccessor());
    var errΔ1 = extractFromTypeMeta(typeMeta, a); if (errΔ1 != nil) {
        return (default, fmt.Errorf("unable to find type fields on %#v: %v"u8, typeMeta, errΔ1));
    }
    return (new genericAccessorжType(a), default);
}

partial struct objectAccessor {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.Object Object;
}

internal static partial @string GetKind⁔(/*this*/ objectAccessor obj) {
    return obj.Object.GetObjectKind().GroupVersionKind().Kind;
}

internal static partial void SetKind⁔(/*this*/ objectAccessor obj, @string kind) {
    var gvk = obj.Object.GetObjectKind().GroupVersionKind();
    gvk.Kind = kind;
    obj.Object.GetObjectKind().SetGroupVersionKind(gvk);
}

internal static partial @string GetAPIVersion⁔(/*this*/ objectAccessor obj) {
    return obj.Object.GetObjectKind().GroupVersionKind().GroupVersion().String();
}

internal static partial void SetAPIVersion⁔(/*this*/ objectAccessor obj, @string version) {
    var gvk = obj.Object.GetObjectKind().GroupVersionKind();
    var (gv, err) = schema.ParseGroupVersion(version);
    if (err != nil) {
        gv = new schema.GroupVersion(Version: version);
    }
    (gvk.Group, gvk.Version) = (gv.Group, gv.Version);
    obj.Object.GetObjectKind().SetGroupVersionKind(gvk);
}

public static MetadataAccessor NewAccessor() {
    return new resourceAccessor();
}

partial struct resourceAccessor {
}

internal static (@string, error) Kind⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    return (new objectAccessor(obj).GetKind(), default);
}

internal static error SetKind⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string kind) {
    new objectAccessor(obj).SetKind(kind);
    return default;
}

internal static (@string, error) APIVersion⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    return (new objectAccessor(obj).GetAPIVersion(), default);
}

internal static error SetAPIVersion⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string version) {
    new objectAccessor(obj).SetAPIVersion(version);
    return default;
}

internal static partial (@string, error) Namespace⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return ("", err);
    }
    return (accessor.GetNamespace(), default);
}

internal static partial error SetNamespace⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string @namespace) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetNamespace(@namespace);
    return default;
}

internal static partial (@string, error) Name⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return ("", err);
    }
    return (accessor.GetName(), default);
}

internal static partial error SetName⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string name) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetName(name);
    return default;
}

internal static partial (@string, error) GenerateName⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return ("", err);
    }
    return (accessor.GetGenerateName(), default);
}

internal static partial error SetGenerateName⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string name) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetGenerateName(name);
    return default;
}

internal static partial (types.UID, error) UID⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return ((@string)"", err);
    }
    return (accessor.GetUID(), default);
}

internal static partial error SetUID⁔(/*this*/ resourceAccessor _, runtime.Object obj, types.UID uid) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetUID(uid);
    return default;
}

internal static partial (@string, error) SelfLink⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = CommonAccessor(obj);
    if (err != nil) {
        return ("", err);
    }
    return (accessor.GetSelfLink(), default);
}

internal static partial error SetSelfLink⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string selfLink) {
    var (accessor, err) = CommonAccessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetSelfLink(selfLink);
    return default;
}

internal static partial (map<@string, @string>, error) Labels⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return (default, err);
    }
    return (accessor.GetLabels(), default);
}

internal static partial error SetLabels⁔(/*this*/ resourceAccessor _, runtime.Object obj, map<@string, @string> labels) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetLabels(labels);
    return default;
}

internal static partial (map<@string, @string>, error) Annotations⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return (default, err);
    }
    return (accessor.GetAnnotations(), default);
}

internal static partial error SetAnnotations⁔(/*this*/ resourceAccessor _, runtime.Object obj, map<@string, @string> annotations) {
    var (accessor, err) = Accessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetAnnotations(annotations);
    return default;
}

internal static partial (@string, error) ResourceVersion⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = CommonAccessor(obj);
    if (err != nil) {
        return ("", err);
    }
    return (accessor.GetResourceVersion(), default);
}

internal static partial error SetResourceVersion⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string version) {
    var (accessor, err) = CommonAccessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetResourceVersion(version);
    return default;
}

internal static partial (@string, error) Continue⁔(/*this*/ resourceAccessor _, runtime.Object obj) {
    var (accessor, err) = ListAccessor(obj);
    if (err != nil) {
        return ("", err);
    }
    return (accessor.GetContinue(), default);
}

internal static partial error SetContinue⁔(/*this*/ resourceAccessor _, runtime.Object obj, @string version) {
    var (accessor, err) = ListAccessor(obj);
    if (err != nil) {
        return err;
    }
    accessor.SetContinue(version);
    return default;
}

internal static error extractFromOwnerReference(reflect.Value v, ж<metav1.OwnerReference> Ꮡo) {
    ref var o = ref Ꮡo.DerefOrNull();

    {
        var err = runtime.Field(v, "APIVersion", Ꮡo.ᏑAPIVersion); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.Field(v, "Kind", Ꮡo.ᏑKind); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.Field(v, "Name", Ꮡo.ᏑName); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.Field(v, "UID", Ꮡo.ᏑUID); if (err != nil) {
            return err;
        }
    }
    ref var controllerPtr = ref heap<ж<bool>>(out var ᏑcontrollerPtr);
    {
        var err = runtime.Field(v, "Controller", ᏑcontrollerPtr); if (err != nil) {
            return err;
        }
    }
    if (controllerPtr != nil) {
        ref var controller = ref heap<bool>(controllerPtr.Value, out var Ꮡcontroller);
        o.Controller = Ꮡcontroller;
    }
    ref var blockOwnerDeletionPtr = ref heap<ж<bool>>(out var ᏑblockOwnerDeletionPtr);
    {
        var err = runtime.Field(v, "BlockOwnerDeletion", ᏑblockOwnerDeletionPtr); if (err != nil) {
            return err;
        }
    }
    if (blockOwnerDeletionPtr != nil) {
        ref var block = ref heap<bool>(blockOwnerDeletionPtr.Value, out var Ꮡblock);
        o.BlockOwnerDeletion = Ꮡblock;
    }
    return default;
}

internal static error setOwnerReference(reflect.Value v, ref metav1.OwnerReference o) {
    {
        var err = runtime.SetField(o.APIVersion, v, "APIVersion"); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.SetField(o.Kind, v, "Kind"); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.SetField(o.Name, v, "Name"); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.SetField(o.UID, v, "UID"); if (err != nil) {
            return err;
        }
    }
    if (o.Controller != nil) {
        ref var controller = ref heap<bool>((o.Controller).Value, out var Ꮡcontroller);
        var err = runtime.SetField(Ꮡcontroller, v, "Controller"); if (err != nil) {
            return err;
        }
    }
    if (o.BlockOwnerDeletion != nil) {
        ref var block = ref heap<bool>((o.BlockOwnerDeletion).Value, out var Ꮡblock);
        var err = runtime.SetField(Ꮡblock, v, "BlockOwnerDeletion"); if (err != nil) {
            return err;
        }
    }
    return default;
}

partial struct genericAccessor {
    internal ж<@string> @namespace;
    internal ж<@string> name;
    internal ж<@string> generateName;
    internal ж<types.UID> uid;
    internal ж<@string> apiVersion;
    internal ж<@string> kind;
    internal ж<@string> resourceVersion;
    internal ж<@string> selfLink;
    internal ж<metav1.Time> creationTimestamp;
    internal ж<ж<metav1.Time>> deletionTimestamp;
    internal ж<map<@string, @string>> labels;
    internal ж<map<@string, @string>> annotations;
    internal reflect.Value ownerReferences;
    internal ж<slice<@string>> finalizers;
}

internal static @string GetNamespace⁔(/*this*/ genericAccessor a) {
    if (a.@namespace == nil) {
        return "";
    }
    return a.@namespace.Value;
}

internal static void SetNamespace⁔(/*this*/ genericAccessor a, @string @namespace) {
    if (a.@namespace == nil) {
        return;
    }
    a.@namespace.Value = @namespace;
}

internal static @string GetName⁔(/*this*/ genericAccessor a) {
    if (a.name == nil) {
        return "";
    }
    return a.name.Value;
}

internal static void SetName⁔(/*this*/ genericAccessor a, @string name) {
    if (a.name == nil) {
        return;
    }
    a.name.Value = name;
}

internal static @string GetGenerateName⁔(/*this*/ genericAccessor a) {
    if (a.generateName == nil) {
        return "";
    }
    return a.generateName.Value;
}

internal static void SetGenerateName⁔(/*this*/ genericAccessor a, @string generateName) {
    if (a.generateName == nil) {
        return;
    }
    a.generateName.Value = generateName;
}

internal static types.UID GetUID⁔(/*this*/ genericAccessor a) {
    if (a.uid == nil) {
        return (@string)""u8;
    }
    return a.uid.Value;
}

internal static void SetUID⁔(/*this*/ genericAccessor a, types.UID uid) {
    if (a.uid == nil) {
        return;
    }
    a.uid.Value = uid;
}

internal static @string GetAPIVersion⁔(/*this*/ genericAccessor a) {
    return a.apiVersion.Value;
}

internal static void SetAPIVersion⁔(/*this*/ genericAccessor a, @string version) {
    a.apiVersion.Value = version;
}

internal static @string GetKind⁔(/*this*/ genericAccessor a) {
    return a.kind.Value;
}

internal static void SetKind⁔(/*this*/ genericAccessor a, @string kind) {
    a.kind.Value = kind;
}

internal static @string GetResourceVersion⁔(/*this*/ genericAccessor a) {
    return a.resourceVersion.Value;
}

internal static void SetResourceVersion⁔(/*this*/ genericAccessor a, @string version) {
    a.resourceVersion.Value = version;
}

internal static @string GetSelfLink⁔(/*this*/ genericAccessor a) {
    return a.selfLink.Value;
}

internal static void SetSelfLink⁔(/*this*/ genericAccessor a, @string selfLink) {
    a.selfLink.Value = selfLink;
}

internal static metav1.Time GetCreationTimestamp⁔(/*this*/ genericAccessor a) {
    return a.creationTimestamp.Value;
}

internal static void SetCreationTimestamp⁔(/*this*/ genericAccessor a, metav1.Time timestamp) {
    a.creationTimestamp.Value = timestamp;
}

internal static ж<metav1.Time> GetDeletionTimestamp⁔(/*this*/ genericAccessor a) {
    return a.deletionTimestamp.ValueSlot;
}

internal static void SetDeletionTimestamp⁔(/*this*/ genericAccessor a, ж<metav1.Time> timestamp) {
    a.deletionTimestamp.ValueSlot = timestamp;
}

internal static map<@string, @string> GetLabels⁔(/*this*/ genericAccessor a) {
    if (a.labels == nil) {
        return default;
    }
    return a.labels.ValueSlot;
}

internal static void SetLabels⁔(/*this*/ genericAccessor a, map<@string, @string> labels) {
    a.labels.ValueSlot = labels;
}

internal static map<@string, @string> GetAnnotations⁔(/*this*/ genericAccessor a) {
    if (a.annotations == nil) {
        return default;
    }
    return a.annotations.ValueSlot;
}

internal static void SetAnnotations⁔(/*this*/ genericAccessor a, map<@string, @string> annotations) {
    if (a.annotations == nil) {
        ref var emptyAnnotations = ref heap<map<@string, @string>>(new map<@string, @string>(), out var ᏑemptyAnnotations);
        a.annotations = ᏑemptyAnnotations;
    }
    a.annotations.ValueSlot = annotations;
}

internal static slice<@string> GetFinalizers⁔(/*this*/ genericAccessor a) {
    if (a.finalizers == nil) {
        return default;
    }
    return a.finalizers.ValueSlot;
}

internal static void SetFinalizers⁔(/*this*/ genericAccessor a, slice<@string> finalizers) {
    a.finalizers.ValueSlot = finalizers;
}

internal static slice<metav1.OwnerReference> GetOwnerReferences⁔(/*this*/ genericAccessor a) {
    slice<metav1.OwnerReference> ret = default;
    var s = a.ownerReferences;
    if (s.Kind() != reflect.Pointer || s.Elem().Kind() != reflect.Slice) {
        klog.Errorf("expect %v to be a pointer to slice", s);
        return ret;
    }
    s = s.Elem();
    ret = new slice<metav1.OwnerReference>(s.Len(), s.Len() + 1);
    for (nint i = 0; i < s.Len(); i++) {
        var err = extractFromOwnerReference(s.Index(i), Ꮡ(ret, i)); if (err != nil) {
            klog.Errorf("extractFromOwnerReference failed: %v", err);
            return ret;
        }
    }
    return ret;
}

internal static void SetOwnerReferences⁔(/*this*/ genericAccessor a, slice<metav1.OwnerReference> references) {
    var s = a.ownerReferences;
    if (s.Kind() != reflect.Pointer || s.Elem().Kind() != reflect.Slice) {
        klog.Errorf("expect %v to be a pointer to slice", s);
    }
    s = s.Elem();
    var newReferences = reflect.MakeSlice(s.Type(), len(references), len(references));
    for (nint i = 0; i < len(references); i++) {
        var err = setOwnerReference(newReferences.Index(i), ref references[i]); if (err != nil) {
            klog.Errorf("setOwnerReference failed: %v", err);
            return;
        }
    }
    s.Set(newReferences);
}

internal static error extractFromTypeMeta(reflect.Value v, ж<genericAccessor> a) {
    {
        var err = runtime.FieldPtr(v, "APIVersion", a.ᏑapiVersion); if (err != nil) {
            return err;
        }
    }
    {
        var err = runtime.FieldPtr(v, "Kind", a.Ꮡkind); if (err != nil) {
            return err;
        }
    }
    return default;
}

} // end meta_package
