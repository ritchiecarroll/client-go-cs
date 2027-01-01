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

namespace go.k8s.io.client_go;

using context = context_package;
using json = encoding.json_package;
using fmt = fmt_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using testing = global::go.k8s.io.client_go.testing_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class gentype_package {

partial struct FakeClient<T> {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
    internal @string ns;
    internal schema.GroupVersionResource resource;
    internal schema.GroupVersionKind kind;
    internal Func<T> newObject;
}

partial struct FakeClientWithList<T, L> {
    /*embed*/ public ж<FakeClient<T>> FakeClient;
    /*embed*/ internal alsoFakeLister<T, L> alsoFakeLister;
}

partial struct FakeClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    /*embed*/ public ж<FakeClient<T>> FakeClient;
    /*embed*/ internal alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> alsoFakeApplier;
}

partial struct FakeClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    /*embed*/ public ж<FakeClient<T>> FakeClient;
    /*embed*/ internal alsoFakeLister<T, L> alsoFakeLister;
    /*embed*/ internal alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> alsoFakeApplier;
}

partial struct alsoFakeLister<T, L> {
    internal ж<FakeClient<T>> client;
    internal Func<L> newList;
    internal Action<L, L> copyListMeta;
    internal Func<L, slice<T>> getItems;
    internal Action<L, slice<T>> setItems;
}

partial struct alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    internal ж<FakeClient<T>> client;
}

public static ж<FakeClient<T>> NewFakeClient<T, TΔobjectWithMeta>(ж<testing.Fake> fake, @string @namespace, schema.GroupVersionResource resource, schema.GroupVersionKind kind, Func<T> emptyObjectCreator)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    return Ꮡ(new FakeClient<T>(fake, @namespace, resource, kind, emptyObjectCreator));
}

public static ж<FakeClientWithList<T, L>> NewFakeClientWithList<T, L, TΔobjectWithMeta, LΔObject>(ж<testing.Fake> fake, @string @namespace, schema.GroupVersionResource resource, schema.GroupVersionKind kind, Func<T> emptyObjectCreator, Func<L> emptyListCreator, Action<L, L> listMetaCopier, Func<L, slice<T>> itemGetter, Action<L, slice<T>> itemSetter)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
{
    var fakeClient = NewFakeClient<T, TΔobjectWithMeta>(fake, @namespace, resource, kind, emptyObjectCreator);
    return Ꮡ(new FakeClientWithList<T, L>(
        fakeClient,
        new alsoFakeLister<T, L>(fakeClient, emptyListCreator, listMetaCopier, itemGetter, itemSetter)
    ));
}

public static ж<FakeClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>> NewFakeClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>(ж<testing.Fake> fake, @string @namespace, schema.GroupVersionResource resource, schema.GroupVersionKind kind, Func<T> emptyObjectCreator)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    var fakeClient = NewFakeClient<T, TΔobjectWithMeta>(fake, @namespace, resource, kind, emptyObjectCreator);
    return Ꮡ(new FakeClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>(
        fakeClient,
        new alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject>(fakeClient)
    ));
}

public static ж<FakeClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>> NewFakeClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>(ж<testing.Fake> fake, @string @namespace, schema.GroupVersionResource resource, schema.GroupVersionKind kind, Func<T> emptyObjectCreator, Func<L> emptyListCreator, Action<L, L> listMetaCopier, Func<L, slice<T>> itemGetter, Action<L, slice<T>> itemSetter)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    var fakeClient = NewFakeClient<T, TΔobjectWithMeta>(fake, @namespace, resource, kind, emptyObjectCreator);
    return Ꮡ(new FakeClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>(
        fakeClient,
        new alsoFakeLister<T, L>(fakeClient, emptyListCreator, listMetaCopier, itemGetter, itemSetter),
        new alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject>(fakeClient)
    ));
}

internal static partial (T, error) Get⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, @string name, metav1.GetOptions options) {
    var emptyResult = c.newObject();

    var evalᴛ1 = testing.NewGetActionWithOptions(c.resource, c.ns, name, options);
    var (obj, err) = c.Fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ1), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

public static slice<ж<T>> ToPointerSlice<T>(slice<T> src) {
    if (src == nil) {
        return default;
    }
    var result = new slice<ж<T>>(len(src));
    foreach (var i in range(len(src))) {
        result[i] = Ꮡ(src, i);
    }
    return result;
}

public static slice<T> FromPointerSlice<T>(slice<ж<T>> src) {
    if (src == nil) {
        return default;
    }
    var result = new slice<T>(len(src));
    foreach (var i in range(len(src))) {
        assign(ref result[i], src[i].ValueSlot);
    }
    return result;
}

internal static (L result, error err) List⁔<T, L>(/*this*/ ref alsoFakeLister<T, L> l, context.Context ctx, metav1.ListOptions opts) {
    error err = default;

    var emptyResult = l.newList();
    var evalᴛ1 = testing.NewListActionWithOptions(l.client.resource, l.client.kind, l.client.ns, opts);
    (var obj, err) = l.client.Fake.Invokes(new testing_ListActionImplᴠAction(evalᴛ1), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    if (obj == nil) {
        return (emptyResult, err);
    }

    var (label, _, _) = testing.ExtractFromListOptions(opts);
    if (label == nil) {
        return (obj._<L>(), default);
    }
    var list = l.newList();
    l.copyListMeta(list, obj._<L>());
    slice<T> items = default;
    foreach (var (_, vᴛ1) in range(l.getItems(obj._<L>()))) {
        var item = vᴛ1.ΔCopy();

        var (itemMeta, errΔ1) = meta.Accessor((item.ΔCopy()).OrTypedNilOf());
        if (errΔ1 != nil) {
            continue;
        }
        if (label.Matches((labels.Set)itemMeta.GetLabels())) {
            items = append(items, item.ΔCopy());
        }
    }
    l.setItems(list, items);
    return (list, err);
}

internal static (watch.Interface, error) Watch⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, metav1.ListOptions opts) {
    opts.Watch = true;
    var evalᴛ1 = testing.NewWatchActionWithOptions(c.resource, c.ns, opts);
    return c.Fake.InvokesWatch(new testing_WatchActionImplᴠAction(evalᴛ1));
}

internal static partial (T result, error err) Create⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, T resource, metav1.CreateOptions opts) {
    error err = default;
    resource = resource.ΔCopy();

    var emptyResult = c.newObject();
    var evalᴛ1 = testing.NewCreateActionWithOptions(c.resource, c.ns, ((any)(resource).OrTypedNilOf())?._<runtime.Object>(), opts);
    (var obj, err) = c.Fake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ1), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

internal static partial (T result, error err) Update⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, T resource, metav1.UpdateOptions opts) {
    error err = default;
    resource = resource.ΔCopy();

    var emptyResult = c.newObject();
    var evalᴛ1 = testing.NewUpdateActionWithOptions(c.resource, c.ns, ((any)(resource).OrTypedNilOf())?._<runtime.Object>(), opts);
    (var obj, err) = c.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ1), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

internal static partial (T result, error err) UpdateStatus⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, T resource, metav1.UpdateOptions opts) {
    error err = default;
    resource = resource.ΔCopy();

    var emptyResult = c.newObject();
    var evalᴛ1 = testing.NewUpdateSubresourceActionWithOptions(c.resource, "status", c.ns, ((any)(resource).OrTypedNilOf())?._<runtime.Object>(), opts);
    (var obj, err) = c.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ1), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

internal static partial error Delete⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, @string name, metav1.DeleteOptions opts) {
    var evalᴛ1 = testing.NewDeleteActionWithOptions(c.resource, c.ns, name, opts);
    var evalᴛ2 = c.newObject();
    var (_, err) = c.Fake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ1), ((any)(evalᴛ2).OrTypedNilOf())?._<runtime.Object>());
    return err;
}

internal static partial error DeleteCollection⁔<T, L>(/*this*/ ref alsoFakeLister<T, L> l, context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts) {
    var evalᴛ1 = testing.NewDeleteCollectionActionWithOptions(l.client.resource, l.client.ns, opts, listOpts);
    var evalᴛ2 = l.newList();
    var (_, err) = l.client.Fake.Invokes(new testing_DeleteCollectionActionImplᴠAction(evalᴛ1), ((any)(evalᴛ2).OrTypedNilOf())?._<runtime.Object>());
    return err;
}

internal static partial (T result, error err) Patch⁔<T>(/*this*/ ref FakeClient<T> c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    error err = default;
    var subresources = subresourcesʗp;

    var emptyResult = c.newObject();
    var evalᴛ1 = testing.NewPatchSubresourceActionWithOptions(c.resource, c.ns, name, pt, data, opts, subresources.ꓸꓸꓸ);
    (var obj, err) = c.Fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ1), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

internal static partial (T result, error err) Apply⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(/*this*/ ref alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C configuration, metav1.ApplyOptions opts)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    error err = default;
    configuration = configuration.ΔCopy();

    if (AreEqual(configuration, @new<C>().ValueSlot)) {
        var evalᴛ1 = fmt.Errorf("configuration provided to Apply must not be nil"u8);
        return (@new<T>().ValueSlot, evalᴛ1);
    }
    (var data, err) = json.Marshal((configuration.ΔCopy()).OrTypedNilOf());
    if (err != nil) {
        return (@new<T>().ValueSlot, err);
    }
    var name = CΔnamedObject.GetName(configuration);
    if (name == nil) {
        var evalᴛ2 = fmt.Errorf("configuration.Name must be provided to Apply"u8);
        return (@new<T>().ValueSlot, evalᴛ2);
    }
    var emptyResult = a.client.newObject();
    var evalᴛ3 = opts.ToPatchOptions();
    var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(a.client.resource, a.client.ns, name.Value, types.ApplyPatchType, data, evalᴛ3);
    (var obj, err) = a.client.Fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

internal static partial (T result, error err) ApplyStatus⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(/*this*/ ref alsoFakeApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C configuration, metav1.ApplyOptions opts)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    error err = default;
    configuration = configuration.ΔCopy();

    if (AreEqual(configuration, @new<C>().ValueSlot)) {
        var evalᴛ1 = fmt.Errorf("configuration provided to Apply must not be nil"u8);
        return (@new<T>().ValueSlot, evalᴛ1);
    }
    (var data, err) = json.Marshal((configuration.ΔCopy()).OrTypedNilOf());
    if (err != nil) {
        return (@new<T>().ValueSlot, err);
    }
    var name = CΔnamedObject.GetName(configuration);
    if (name == nil) {
        var evalᴛ2 = fmt.Errorf("configuration.Name must be provided to Apply"u8);
        return (@new<T>().ValueSlot, evalᴛ2);
    }
    var emptyResult = a.client.newObject();
    var evalᴛ3 = opts.ToPatchOptions();
    var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(a.client.resource, a.client.ns, name.Value, types.ApplyPatchType, data, evalᴛ3, "status");
    (var obj, err) = a.client.Fake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), ((any)(emptyResult.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<T>(), err);
}

internal static @string Namespace⁔<T>(/*this*/ ref FakeClient<T> c) {
    return c.ns;
}

internal static schema.GroupVersionKind Kind⁔<T>(/*this*/ ref FakeClient<T> c) {
    return c.kind;
}

internal static schema.GroupVersionResource Resource⁔<T>(/*this*/ ref FakeClient<T> c) {
    return c.resource;
}

} // end gentype_package
