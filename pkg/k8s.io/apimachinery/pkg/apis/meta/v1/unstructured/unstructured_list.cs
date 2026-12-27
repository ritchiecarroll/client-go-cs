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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using io = io_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class unstructured_package {

internal static runtime.Unstructured _ᴛ4ʗ = new UnstructuredListжUnstructured(Ꮡ(new UnstructuredList()));
internal static metav1.ListInterface _ᴛ5ʗ = new UnstructuredListжListInterface(Ꮡ(new UnstructuredList()));

partial struct UnstructuredList {
    public map<@string, any> Object;
    public slice<Unstructured> Items; /*`json:"items"`*/
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<UnstructuredList> Ꮡu) { return new UnstructuredListжObjectKind(Ꮡu); }

internal static bool IsList⁔(/*this*/ ref UnstructuredList u) { return true; }

internal static error EachListItem⁔(/*this*/ ref UnstructuredList u, Func<runtime.Object, error> fn) {
    foreach (var i in range(len(u.Items))) {
        var err = fn(new Unstructuredжruntime_Object(Ꮡ(u.Items, i))); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static error EachListItemWithAlloc⁔(/*this*/ ref UnstructuredList u, Func<runtime.Object, error> fn) {
    foreach (var i in range(len(u.Items))) {
        var err = fn(new Unstructuredжruntime_Object(Ꮡ(new Unstructured(Object: u.Items[i].Object)))); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static runtime.Unstructured NewEmptyInstance⁔(/*this*/ ж<UnstructuredList> Ꮡu) {
    ref var u = ref Ꮡu.DerefOrNull();

    var @out = @new<UnstructuredList>();
    if (Ꮡu != nil) {
        @out.SetGroupVersionKind(u.GroupVersionKind());
    }
    return new UnstructuredListжUnstructured(@out);
}

internal static map<@string, any> UnstructuredContent⁔(/*this*/ ref UnstructuredList u) {
    var @out = new map<@string, any>(len(u.Object) + 1);

    foreach (var (k, v) in u.Object) {
        @out[k] = v;
    }

    var items = new slice<any>(len(u.Items));
    foreach (var (i, vᴛ1) in range(u.Items)) {
        var item = vᴛ1;

        items[i] = item.UnstructuredContent();
    }
    @out["items"] = items;
    return @out;
}

internal static void SetUnstructuredContent⁔(/*this*/ ref UnstructuredList obj, map<@string, any> content) {
    obj.Object = content;
    if (content == nil) {
        obj.Items = default;
        return;
    }
    var (items, ok) = obj.Object["items"]._<slice<any>>(ᐧ);
    if (!ok || items == nil) {
        items = [];
    }
    var unstructuredItems = new slice<Unstructured>(0, len(items));
    var newItems = new slice<any>(0, len(items));
    foreach (var (_, item) in range(items)) {
        var (o, okΔ1) = item._<map<@string, any>>(ᐧ);
        if (!okΔ1) {
            continue;
        }
        unstructuredItems = append(unstructuredItems, new Unstructured(Object: o));
        newItems = append(newItems, (any)(o));
    }
    obj.Items = unstructuredItems;
    obj.Object["items"] = newItems;
}

internal static ж<UnstructuredList> DeepCopy⁔(/*this*/ ж<UnstructuredList> Ꮡu) {
    ref var u = ref Ꮡu.DerefOrNull();

    if (Ꮡu == nil) {
        return default;
    }
    var @out = @new<UnstructuredList>();
    @out.Value = u;
    @out.Object = runtime.DeepCopyJSON(u.Object);
    @out.Items = new slice<Unstructured>(len(u.Items));
    foreach (var i in range(len(u.Items))) {
        Ꮡ(u.Items, i).DeepCopyInto(Ꮡ(@out.Items, i));
    }
    return @out;
}

internal static partial (slice<byte>, error) MarshalJSON⁔(/*this*/ ж<UnstructuredList> Ꮡu) {
    ref var buf = ref heap(new bytes.Buffer(), out var Ꮡbuf);
    var err = UnstructuredJSONScheme.Encode(new UnstructuredListжObject(Ꮡu), new bytes_BufferжWriter(Ꮡbuf));
    return (buf.Bytes(), err);
}

internal static partial error UnmarshalJSON⁔(/*this*/ ж<UnstructuredList> Ꮡu, slice<byte> b) {
    var (_, _, err) = UnstructuredJSONScheme.Decode(b, nil, new UnstructuredListжObject(Ꮡu));
    return err;
}

internal static @string GetAPIVersion⁔(/*this*/ ref UnstructuredList u) {
    return getNestedString(u.Object, "apiVersion");
}

internal static void SetAPIVersion⁔(/*this*/ ref UnstructuredList u, @string version) {
    u.setNestedField(version, "apiVersion");
}

internal static @string GetKind⁔(/*this*/ ref UnstructuredList u) {
    return getNestedString(u.Object, "kind");
}

internal static void SetKind⁔(/*this*/ ref UnstructuredList u, @string kind) {
    u.setNestedField(kind, "kind");
}

internal static @string GetResourceVersion⁔(/*this*/ ref UnstructuredList u) {
    return getNestedString(u.Object, "metadata", "resourceVersion");
}

internal static void SetResourceVersion⁔(/*this*/ ref UnstructuredList u, @string version) {
    u.setNestedField(version, "metadata", "resourceVersion");
}

internal static @string GetSelfLink⁔(/*this*/ ref UnstructuredList u) {
    return getNestedString(u.Object, "metadata", "selfLink");
}

internal static void SetSelfLink⁔(/*this*/ ref UnstructuredList u, @string selfLink) {
    u.setNestedField(selfLink, "metadata", "selfLink");
}

internal static @string GetContinue⁔(/*this*/ ref UnstructuredList u) {
    return getNestedString(u.Object, "metadata", "continue");
}

internal static void SetContinue⁔(/*this*/ ref UnstructuredList u, @string c) {
    u.setNestedField(c, "metadata", "continue");
}

internal static ж<int64> GetRemainingItemCount⁔(/*this*/ ref UnstructuredList u) {
    return getNestedInt64Pointer(u.Object, "metadata", "remainingItemCount");
}

internal static void SetRemainingItemCount⁔(/*this*/ ref UnstructuredList u, ж<int64> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        RemoveNestedField(u.Object, "metadata", "remainingItemCount");
    } else {
        u.setNestedField(c, "metadata", "remainingItemCount");
    }
}

internal static void SetGroupVersionKind⁔(/*this*/ ref UnstructuredList u, schema.GroupVersionKind gvk) {
    u.SetAPIVersion(gvk.GroupVersion().String());
    u.SetKind(gvk.Kind);
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref UnstructuredList u) {
    var (gv, err) = schema.ParseGroupVersion(u.GetAPIVersion());
    if (err != nil) {
        return new schema.GroupVersionKind();
    }
    var gvk = gv.WithKind(u.GetKind());
    return gvk;
}

internal static void setNestedField⁔(/*this*/ ref UnstructuredList u, any value, params ꓸꓸꓸstring fieldsʗp) {
    var fields = fieldsʗp;

    if (u.Object == nil) {
        u.Object = new map<@string, any>();
    }
    SetNestedField(u.Object, value, fields.ꓸꓸꓸ);
}

} // end unstructured_package
