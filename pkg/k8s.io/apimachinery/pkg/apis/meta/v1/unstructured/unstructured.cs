/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1;

using bytes = bytes_package;
using errors = errors_package;
using fmt = fmt_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using io = io_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class unstructured_package {

partial struct Unstructured {
    public map<@string, any> Object;
}

internal static metav1.Object _ᴛ1ʗ = new Unstructuredжv1_Object(Ꮡ(new Unstructured()));
internal static runtime.Unstructured _ᴛ2ʗ = new UnstructuredжUnstructured(Ꮡ(new Unstructured()));
internal static metav1.ListInterface _ᴛ3ʗ = new UnstructuredжListInterface(Ꮡ(new Unstructured()));

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<Unstructured> Ꮡobj) { return new UnstructuredжObjectKind(Ꮡobj); }

internal static bool IsList⁔(/*this*/ ref Unstructured obj) {
    var (field, ok) = obj.Object["items", ꟷ];
    if (!ok) {
        return false;
    }
    (_, ok) = field._<slice<any>>(ᐧ);
    return ok;
}
internal static (ж<UnstructuredList>, error) ToList⁔(/*this*/ ref Unstructured obj) {
    if (!obj.IsList()) {
        return (Ꮡ(new UnstructuredList(Object: obj.Object)), default);
    }

    var ret = Ꮡ(new UnstructuredList());
    ret.Object = obj.Object;

    var retʗ1 = ret;
    var err = obj.EachListItem([GoFunc("(*Unstructured).ToList.func1")] (runtime.Object item) => {
        var castItem = item._<ж<Unstructured>>();
        retʗ1.Items = append(retʗ1.Items, castItem.Value);
        return default;
    });
    if (err != nil) {
        return (default, err);
    }

    return (ret, default);
}

internal static error EachListItem⁔(/*this*/ ref Unstructured obj, Func<runtime.Object, error> fn) {
    var (field, ok) = obj.Object["items", ꟷ];
    if (!ok) {
        return errors.New("content is not a list");
    }
    (var items, ok) = field._<slice<any>>(ᐧ);
    if (!ok) {
        return fmt.Errorf("content is not a list: %T"u8, field);
    }
    foreach (var (_, item) in range(items)) {
        var (child, okΔ1) = item._<map<@string, any>>(ᐧ);
        if (!okΔ1) {
            return fmt.Errorf("items member is not an object: %T"u8, child);
        }
        var err = fn(new Unstructuredжruntime_Object(Ꮡ(new Unstructured(Object: child)))); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error EachListItemWithAlloc⁔(/*this*/ ref Unstructured obj, Func<runtime.Object, error> fn) {
    return obj.EachListItem(fn);
}

internal static map<@string, any> UnstructuredContent⁔(/*this*/ ref Unstructured obj) {
    if (obj.Object == nil) {
        return new map<@string, any>();
    }
    return obj.Object;
}

internal static void SetUnstructuredContent⁔(/*this*/ ref Unstructured obj, map<@string, any> content) {
    obj.Object = content;
}

internal static partial (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<Unstructured> Ꮡu) {
    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    var err = UnstructuredJSONScheme.Encode(new Unstructuredжruntime_Object(Ꮡu), new bytes_BufferжWriter(Ꮡbuf));
    return (buf.Bytes(), err);
}

internal static partial error UnmarshalJSON⁔(/*this*/ ж<Unstructured> Ꮡu, slice<byte> b) {
    var (_, _, err) = UnstructuredJSONScheme.Decode(b, nil, new Unstructuredжruntime_Object(Ꮡu));
    return err;
}

internal static partial runtime.Unstructured NewEmptyInstance⁔(/*this*/ ж<Unstructured> Ꮡin) {
    var @out = @new<Unstructured>();
    if (Ꮡin != nil) {
        @out.GetObjectKind().SetGroupVersionKind(Ꮡin.GetObjectKind().GroupVersionKind());
    }
    return new UnstructuredжUnstructured(@out);
}

internal static ж<Unstructured> DeepCopy⁔(/*this*/ ж<Unstructured> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Unstructured>();
    @out.Value = @in;
    @out.Object = runtime.DeepCopyJSON(@in.Object);
    return @out;
}

internal static void setNestedField⁔(/*this*/ ref Unstructured u, any value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    if (u.Object == nil) {
        u.Object = new map<@string, any>();
    }
    SetNestedField(u.Object, value, fields.ꓸꓸꓸ);
}

internal static void setNestedStringSlice⁔(/*this*/ ref Unstructured u, slice<@string> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    if (u.Object == nil) {
        u.Object = new map<@string, any>();
    }
    SetNestedStringSlice(u.Object, value, fields.ꓸꓸꓸ);
}

internal static void setNestedSlice⁔(/*this*/ ref Unstructured u, slice<any> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    if (u.Object == nil) {
        u.Object = new map<@string, any>();
    }
    SetNestedSlice(u.Object, value, fields.ꓸꓸꓸ);
}

internal static void setNestedMap⁔(/*this*/ ref Unstructured u, map<@string, @string> value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    if (u.Object == nil) {
        u.Object = new map<@string, any>();
    }
    SetNestedStringMap(u.Object, value, fields.ꓸꓸꓸ);
}

internal static slice<metav1.OwnerReference> GetOwnerReferences⁔(/*this*/ ref Unstructured u) {
    var (field, found, err) = NestedFieldNoCopy(u.Object, "metadata", "ownerReferences");
    if (!found || err != nil) {
        return default;
    }
    var (original, ok) = field._<slice<any>>(ᐧ);
    if (!ok) {
        return default;
    }
    var ret = new slice<metav1.OwnerReference>(0, len(original));
    foreach (var (_, obj) in range(original)) {
        var (o, okΔ1) = obj._<map<@string, any>>(ᐧ);
        if (!okΔ1) {
            return default;
        }
        ret = append(ret, extractOwnerReference(o));
    }
    return ret;
}

internal static void SetOwnerReferences⁔(/*this*/ ref Unstructured u, slice<metav1.OwnerReference> references) {
    if (references == nil) {
        RemoveNestedField(u.Object, "metadata", "ownerReferences");
        return;
    }

    var newReferences = new slice<any>(0, len(references));
    foreach (var (_, vᴛ1) in range(references)) {
        ref var reference = ref heap(new metav1.OwnerReference(), out var Ꮡreference);
        reference = vᴛ1;

        var (@out, err) = runtime.DefaultUnstructuredConverter.ToUnstructured(Ꮡreference);
        if (err != nil) {
            utilruntime.HandleError(fmt.Errorf("unable to convert Owner Reference: %v"u8, err));
            continue;
        }
        newReferences = append(newReferences, (any)(@out));
    }
    u.setNestedField(newReferences, "metadata", "ownerReferences");
}

internal static @string GetAPIVersion⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "apiVersion");
}

internal static void SetAPIVersion⁔(/*this*/ ref Unstructured u, @string version) {
    u.setNestedField(version, "apiVersion");
}

internal static @string GetKind⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "kind");
}

internal static void SetKind⁔(/*this*/ ref Unstructured u, @string kind) {
    u.setNestedField(kind, "kind");
}

internal static @string GetNamespace⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "metadata", "namespace");
}

internal static void SetNamespace⁔(/*this*/ ref Unstructured u, @string @namespace) {
    if (len(@namespace) == 0) {
        RemoveNestedField(u.Object, "metadata", "namespace");
        return;
    }
    u.setNestedField(@namespace, "metadata", "namespace");
}

internal static @string GetName⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "metadata", "name");
}

internal static void SetName⁔(/*this*/ ref Unstructured u, @string name) {
    if (len(name) == 0) {
        RemoveNestedField(u.Object, "metadata", "name");
        return;
    }
    u.setNestedField(name, "metadata", "name");
}

internal static @string GetGenerateName⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "metadata", "generateName");
}

internal static void SetGenerateName⁔(/*this*/ ref Unstructured u, @string generateName) {
    if (len(generateName) == 0) {
        RemoveNestedField(u.Object, "metadata", "generateName");
        return;
    }
    u.setNestedField(generateName, "metadata", "generateName");
}

internal static types.UID GetUID⁔(/*this*/ ref Unstructured u) {
    return (types.UID)getNestedString(u.Object, "metadata", "uid");
}

internal static void SetUID⁔(/*this*/ ref Unstructured u, types.UID uid) {
    if (len((@string)uid) == 0) {
        RemoveNestedField(u.Object, "metadata", "uid");
        return;
    }
    u.setNestedField((@string)uid, "metadata", "uid");
}

internal static @string GetResourceVersion⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "metadata", "resourceVersion");
}

internal static void SetResourceVersion⁔(/*this*/ ref Unstructured u, @string resourceVersion) {
    if (len(resourceVersion) == 0) {
        RemoveNestedField(u.Object, "metadata", "resourceVersion");
        return;
    }
    u.setNestedField(resourceVersion, "metadata", "resourceVersion");
}

internal static int64 GetGeneration⁔(/*this*/ ref Unstructured u) {
    var (val, found, err) = NestedInt64(u.Object, "metadata", "generation");
    if (!found || err != nil) {
        return 0;
    }
    return val;
}

internal static void SetGeneration⁔(/*this*/ ref Unstructured u, int64 generation) {
    if (generation == 0) {
        RemoveNestedField(u.Object, "metadata", "generation");
        return;
    }
    u.setNestedField(generation, "metadata", "generation");
}

internal static @string GetSelfLink⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "metadata", "selfLink");
}

internal static void SetSelfLink⁔(/*this*/ ref Unstructured u, @string selfLink) {
    if (len(selfLink) == 0) {
        RemoveNestedField(u.Object, "metadata", "selfLink");
        return;
    }
    u.setNestedField(selfLink, "metadata", "selfLink");
}

internal static @string GetContinue⁔(/*this*/ ref Unstructured u) {
    return getNestedString(u.Object, "metadata", "continue");
}

internal static void SetContinue⁔(/*this*/ ref Unstructured u, @string c) {
    if (len(c) == 0) {
        RemoveNestedField(u.Object, "metadata", "continue");
        return;
    }
    u.setNestedField(c, "metadata", "continue");
}

internal static ж<int64> GetRemainingItemCount⁔(/*this*/ ref Unstructured u) {
    return getNestedInt64Pointer(u.Object, "metadata", "remainingItemCount");
}

internal static void SetRemainingItemCount⁔(/*this*/ ref Unstructured u, ж<int64> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        RemoveNestedField(u.Object, "metadata", "remainingItemCount");
    } else {
        u.setNestedField(c, "metadata", "remainingItemCount");
    }
}

internal static metav1.Time GetCreationTimestamp⁔(/*this*/ ref Unstructured u) {
    metav1.Time timestamp = new(nil);
    timestamp.UnmarshalQueryParameter(getNestedString(u.Object, "metadata", "creationTimestamp"));
    return timestamp;
}

internal static void SetCreationTimestamp⁔(/*this*/ ref Unstructured u, metav1.Time timestamp) {
    var (ts, _) = timestamp.MarshalQueryParameter();
    if (len(ts) == 0 || timestamp.ΔTime.IsZero()) {
        RemoveNestedField(u.Object, "metadata", "creationTimestamp");
        return;
    }
    u.setNestedField(ts, "metadata", "creationTimestamp");
}

internal static ж<metav1.Time> GetDeletionTimestamp⁔(/*this*/ ref Unstructured u) {
    ref var timestamp = ref heap(new metav1.Time(), out var Ꮡtimestamp);
    timestamp.UnmarshalQueryParameter(getNestedString(u.Object, "metadata", "deletionTimestamp"));
    if (Ꮡtimestamp.IsZero()) {
        return default;
    }
    return Ꮡtimestamp;
}

internal static void SetDeletionTimestamp⁔(/*this*/ ref Unstructured u, ж<metav1.Time> timestamp) {
    if (timestamp == nil) {
        RemoveNestedField(u.Object, "metadata", "deletionTimestamp");
        return;
    }
    var (ts, _) = timestamp.MarshalQueryParameter();
    u.setNestedField(ts, "metadata", "deletionTimestamp");
}

internal static ж<int64> GetDeletionGracePeriodSeconds⁔(/*this*/ ref Unstructured u) {
    ref var val = ref heap<int64>(out var Ꮡval);
    (val, var found, var err) = NestedInt64(u.Object, "metadata", "deletionGracePeriodSeconds");
    if (!found || err != nil) {
        return default;
    }
    return Ꮡval;
}

internal static void SetDeletionGracePeriodSeconds⁔(/*this*/ ref Unstructured u, ж<int64> ᏑdeletionGracePeriodSeconds) {
    ref var deletionGracePeriodSeconds = ref ᏑdeletionGracePeriodSeconds.DerefOrNull();

    if (ᏑdeletionGracePeriodSeconds == nil) {
        RemoveNestedField(u.Object, "metadata", "deletionGracePeriodSeconds");
        return;
    }
    u.setNestedField(deletionGracePeriodSeconds, "metadata", "deletionGracePeriodSeconds");
}

internal static map<@string, @string> GetLabels⁔(/*this*/ ref Unstructured u) {
    var (m, _, _) = NestedNullCoercingStringMap(u.Object, "metadata", "labels");
    return m;
}

internal static void SetLabels⁔(/*this*/ ref Unstructured u, map<@string, @string> labels) {
    if (labels == nil) {
        RemoveNestedField(u.Object, "metadata", "labels");
        return;
    }
    u.setNestedMap(labels, "metadata", "labels");
}

internal static map<@string, @string> GetAnnotations⁔(/*this*/ ref Unstructured u) {
    var (m, _, _) = NestedNullCoercingStringMap(u.Object, "metadata", "annotations");
    return m;
}

internal static void SetAnnotations⁔(/*this*/ ref Unstructured u, map<@string, @string> annotations) {
    if (annotations == nil) {
        RemoveNestedField(u.Object, "metadata", "annotations");
        return;
    }
    u.setNestedMap(annotations, "metadata", "annotations");
}

internal static void SetGroupVersionKind⁔(/*this*/ ref Unstructured u, schema.GroupVersionKind gvk) {
    u.SetAPIVersion(gvk.GroupVersion().String());
    u.SetKind(gvk.Kind);
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref Unstructured u) {
    var (gv, err) = schema.ParseGroupVersion(u.GetAPIVersion());
    if (err != nil) {
        return new schema.GroupVersionKind();
    }
    var gvk = gv.WithKind(u.GetKind());
    return gvk;
}

internal static slice<@string> GetFinalizers⁔(/*this*/ ref Unstructured u) {
    var (val, _, _) = NestedStringSlice(u.Object, "metadata", "finalizers");
    return val;
}

internal static void SetFinalizers⁔(/*this*/ ref Unstructured u, slice<@string> finalizers) {
    if (finalizers == nil) {
        RemoveNestedField(u.Object, "metadata", "finalizers");
        return;
    }
    u.setNestedStringSlice(finalizers, "metadata", "finalizers");
}

internal static slice<metav1.ManagedFieldsEntry> GetManagedFields⁔(/*this*/ ref Unstructured u) {
    var (v, found, err) = NestedFieldNoCopy(u.Object, "metadata", "managedFields");
    if (!found || err != nil) {
        return default;
    }
    var (items, ok) = v._<slice<any>>(ᐧ);
    if (!ok) {
        return default;
    }
    var managedFields = slice<metav1.ManagedFieldsEntry>([]);
    foreach (var (_, item) in range(items)) {
        var (m, okΔ1) = item._<map<@string, any>>(ᐧ);
        if (!okΔ1) {
            utilruntime.HandleError(fmt.Errorf("unable to retrieve managedFields for object, item %v is not a map"u8, item));
            return default;
        }
        ref var @out = ref heap<metav1.ManagedFieldsEntry>(new metav1.ManagedFieldsEntry(), out var Ꮡout);
        var errΔ1 = runtime.DefaultUnstructuredConverter.FromUnstructured(m, Ꮡout); if (errΔ1 != nil) {
            utilruntime.HandleError(fmt.Errorf("unable to retrieve managedFields for object: %v"u8, errΔ1));
            return default;
        }
        managedFields = append(managedFields, @out);
    }
    return managedFields;
}

internal static void SetManagedFields⁔(/*this*/ ref Unstructured u, slice<metav1.ManagedFieldsEntry> managedFields) {
    if (managedFields == nil) {
        RemoveNestedField(u.Object, "metadata", "managedFields");
        return;
    }
    var items = slice<any>([]);
    foreach (var (_, vᴛ1) in range(managedFields)) {
        ref var managedFieldsEntry = ref heap(new metav1.ManagedFieldsEntry(), out var ᏑmanagedFieldsEntry);
        managedFieldsEntry = vᴛ1;

        var (@out, err) = runtime.DefaultUnstructuredConverter.ToUnstructured(ᏑmanagedFieldsEntry);
        if (err != nil) {
            utilruntime.HandleError(fmt.Errorf("unable to set managedFields for object: %v"u8, err));
            return;
        }
        items = append(items, (any)(@out));
    }
    u.setNestedSlice(items, "metadata", "managedFields");
}

} // end unstructured_package
