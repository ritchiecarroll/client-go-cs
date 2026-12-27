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

namespace go.k8s.io.client_go.metadata;

using context = context_package;
using fmt = fmt_package;
using strings = strings_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using metadata = global::go.k8s.io.client_go.metadata_package;
using testing = global::go.k8s.io.client_go.testing_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸruntimeꓸObject = variadic<global::go.k8s.io.apimachinery.pkg.runtime_package.Object>;
using ꓸꓸꓸstring = variadic<@string>;

partial class fake_package {

partial interface MetadataClient :
    metadata.Getter
{
    (ж<metav1.PartialObjectMetadata>, error) CreateFake(ж<metav1.PartialObjectMetadata> obj, metav1.CreateOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<metav1.PartialObjectMetadata>, error) UpdateFake(ж<metav1.PartialObjectMetadata> obj, metav1.UpdateOptions opts, params ꓸꓸꓸstring subresourcesʗp);
}

public static ж<runtime.Scheme> NewTestScheme() {
    return runtime.NewScheme();
}

public static ж<FakeMetadataClient> NewSimpleMetadataClient(ж<runtime.Scheme> Ꮡscheme, params ꓸꓸꓸruntimeꓸObject objectsʗp) {
    var objects = objectsʗp.sslice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var gvkFakeList = new schema.GroupVersionKind(Group: "fake-metadata-client-group", Version: "v1", Kind: "List");
    if (!scheme.Recognizes(gvkFakeList)) {
        scheme.AddKnownTypeWithName(gvkFakeList, new metav1.ListжObject(Ꮡ(new metav1.List())));
    }

    var codecs = serializer.NewCodecFactory(Ꮡscheme);
    var o = testing.NewObjectTracker(new runtime_SchemeжObjectScheme(Ꮡscheme), codecs.UniversalDeserializer());
    foreach (var (_, obj) in range(objects)) {
        var err = o.Add(obj); if (err != nil) {
            throw panic(err);
        }
    }

    var cs = Ꮡ(new FakeMetadataClient(scheme: Ꮡscheme, tracker: o));
    cs.of(FakeMetadataClient.ᏑFake).AddReactor("*", "*", testing.ObjectReaction(o));
    var oʗ1 = o;
    cs.of(FakeMetadataClient.ᏑFake).AddWatchReactor("*", [GoFunc("NewSimpleMetadataClient.func1")] (testing.Action action) => {
        error err = default;
        metav1.ListOptions opts = new(nil);
        var (watchAction, ok) = action._<testing.WatchActionImpl>(ᐧ); if (ok) {
            opts = watchAction.ListOptions;
        }
        var gvr = action.GetResource();
        @string ns = action.GetNamespace();
        (var watchΔ1, err) = oʗ1.Watch(gvr, ns, opts);
        if (err != nil) {
            return (false, default, err);
        }
        return (true, watchΔ1, default);
    });

    return cs;
}

partial struct FakeMetadataClient {
    /*embed*/ public global::go.k8s.io.client_go.testing_package.Fake Fake;
    internal ж<runtime.Scheme> scheme;
    internal testing.ObjectTracker tracker;
}

partial struct metadataResourceClient {
    internal ж<FakeMetadataClient> client;
    internal @string @namespace;
    internal schema.GroupVersionResource resource;
}

internal static metadata.Interface _ᴛ1ʗ = new FakeMetadataClientжInterface(Ꮡ(new FakeMetadataClient()));
internal static testing.FakeClient _ᴛ2ʗ = new FakeMetadataClientжFakeClient(Ꮡ(new FakeMetadataClient()));

internal static testing.ObjectTracker Tracker⁔(/*this*/ ref FakeMetadataClient c) {
    return c.tracker;
}

internal static metadata.Getter Resource⁔(/*this*/ ж<FakeMetadataClient> Ꮡc, schema.GroupVersionResource resource) {
    return new metadataResourceClientжGetter(Ꮡ(new metadataResourceClient(client: Ꮡc, resource: resource)));
}

internal static bool IsWatchListSemanticsUnSupported⁔(/*this*/ ref FakeMetadataClient c) {
    return true;
}

internal static metadata.ResourceInterface Namespace⁔(/*this*/ ref metadataResourceClient c, @string ns) {
    ref var ret = ref heap<metadataResourceClient>(c, out var Ꮡret);
    ret.@namespace = ns;
    return new metadataResourceClientжResourceInterface(Ꮡret);
}

internal static (ж<metav1.PartialObjectMetadata>, error) CreateFake⁔(/*this*/ ref metadataResourceClient c, ж<metav1.PartialObjectMetadata> obj, metav1.CreateOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootCreateAction(c.resource, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ1), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        metav1.Object accessor = default;
        (accessor, err) = meta.Accessor(obj.OrTypedNil());
        if (err != nil) {
            return (default, err);
        }
        @string name = accessor.GetName();
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootCreateSubresourceAction(c.resource, name, evalᴛ2, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ3), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewCreateAction(c.resource, c.@namespace, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ4), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        metav1.Object accessor = default;
        (accessor, err) = meta.Accessor(obj.OrTypedNil());
        if (err != nil) {
            return (default, err);
        }
        @string name = accessor.GetName();
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewCreateSubresourceAction(c.resource, name, evalᴛ5, c.@namespace, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ6), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }
    var (ret, ok) = uncastRet._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected return value type %T"u8, uncastRet));
    }
    return (ret, err);
}

internal static (ж<metav1.PartialObjectMetadata>, error) UpdateFake⁔(/*this*/ ref metadataResourceClient c, ж<metav1.PartialObjectMetadata> obj, metav1.UpdateOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootUpdateAction(c.resource, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ1), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootUpdateSubresourceAction(c.resource, evalᴛ2, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewUpdateAction(c.resource, c.@namespace, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ4), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewUpdateSubresourceAction(c.resource, evalᴛ5, c.@namespace, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ6), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }
    var (ret, ok) = uncastRet._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected return value type %T"u8, uncastRet));
    }
    return (ret, err);
}

internal static (ж<metav1.PartialObjectMetadata>, error) UpdateStatus⁔(/*this*/ ref metadataResourceClient c, ж<metav1.PartialObjectMetadata> obj, metav1.UpdateOptions opts) {
    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var evalᴛ1 = testing.NewRootUpdateSubresourceAction(c.resource, "status", new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ1), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }
    case {} when len(c.@namespace) is > 0: {
        var evalᴛ2 = testing.NewUpdateSubresourceAction(c.resource, "status", c.@namespace, new metav1.PartialObjectMetadataжObject(obj));
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ2), new metav1.PartialObjectMetadataжObject(obj));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }
    var (ret, ok) = uncastRet._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected return value type %T"u8, uncastRet));
    }
    return (ret, err);
}

internal static error Delete⁔(/*this*/ ref metadataResourceClient c, context.Context ctx, @string name, metav1.DeleteOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootDeleteActionWithOptions(c.resource, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata delete fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootDeleteSubresourceActionWithOptions(c.resource, evalᴛ2, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata delete fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewDeleteActionWithOptions(c.resource, c.@namespace, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata delete fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewDeleteSubresourceActionWithOptions(c.resource, evalᴛ5, c.@namespace, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ6), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata delete fail"))));
        break;
    }}

    return err;
}

internal static error DeleteCollection⁔(/*this*/ ref metadataResourceClient c, context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOptions) {
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var action = testing.NewRootDeleteCollectionAction(c.resource, listOptions);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteCollectionActionImplᴠAction(action), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata deletecollection fail"))));
        break;
    }
    case {} when len(c.@namespace) is > 0: {
        var action = testing.NewDeleteCollectionAction(c.resource, c.@namespace, listOptions);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteCollectionActionImplᴠAction(action), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata deletecollection fail"))));
        break;
    }}

    return err;
}

internal static (ж<metav1.PartialObjectMetadata>, error) Get⁔(/*this*/ ref metadataResourceClient c, context.Context ctx, @string name, metav1.GetOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootGetAction(c.resource, name);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata get fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootGetSubresourceAction(c.resource, evalᴛ2, name);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata get fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewGetAction(c.resource, c.@namespace, name);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata get fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewGetSubresourceAction(c.resource, c.@namespace, evalᴛ5, name);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ6), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata get fail"))));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }
    var (ret, ok) = uncastRet._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected return value type %T"u8, uncastRet));
    }
    return (ret, err);
}

internal static (ж<metav1.PartialObjectMetadataList>, error) List⁔(/*this*/ ref metadataResourceClient c, context.Context ctx, metav1.ListOptions opts) {
    runtime.Object obj = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var evalᴛ1 = testing.NewRootListAction(c.resource, new schema.GroupVersionKind(Group: "fake-metadata-client-group", Version: "v1", Kind: ""), opts);
        (obj, err) = c.client.ᏑFake.Invokes(new testing_ListActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata list fail"))));
        break;
    }
    case {} when len(c.@namespace) is > 0: {
        var evalᴛ2 = testing.NewListAction(c.resource, new schema.GroupVersionKind(Group: "fake-metadata-client-group", Version: "v1", Kind: ""), c.@namespace, opts);
        (obj, err) = c.client.ᏑFake.Invokes(new testing_ListActionImplᴠAction(evalᴛ2), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata list fail"))));
        break;
    }}

    if (obj == nil) {
        return (default, err);
    }

    var (label, _, _) = testing.ExtractFromListOptions(opts);
    if (label == nil) {
        label = labels.Everything();
    }

    var (inputList, ok) = obj._<ж<metav1.List>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("incoming object is incorrect type %T"u8, obj));
    }

    var list = Ꮡ(new metav1.PartialObjectMetadataList(
        ListMeta: inputList.ListMeta
    ));
    foreach (var i in range(len(inputList.Items))) {
        var (item, okΔ1) = inputList.Items[i].Object._<ж<metav1.PartialObjectMetadata>>(ᐧ);
        if (!okΔ1) {
            return (default, fmt.Errorf("item %d in list %T is %T"u8, i, inputList.OrTypedNil(), inputList.Items[i].Object));
        }
        var (metadata, errΔ1) = meta.Accessor(item.OrTypedNil());
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        if (label.Matches((labels.Set)metadata.GetLabels())) {
            list.Items = append(list.Items, item.Value);
        }
    }
    return (list, default);
}

internal static (watch.Interface, error) Watch⁔(/*this*/ ref metadataResourceClient c, context.Context ctx, metav1.ListOptions opts) {
    opts.Watch = true;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var evalᴛ1 = testing.NewRootWatchAction(c.resource, opts);
        return c.client.ᏑFake.InvokesWatch(new testing_WatchActionImplᴠAction(evalᴛ1));
    }
    case {} when len(c.@namespace) is > 0: {
        var evalᴛ2 = testing.NewWatchAction(c.resource, c.@namespace, opts);
        return c.client.ᏑFake.InvokesWatch(new testing_WatchActionImplᴠAction(evalᴛ2));
    }}

    throw panic("math broke");
}

internal static (ж<metav1.PartialObjectMetadata>, error) Patch⁔(/*this*/ ref metadataResourceClient c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootPatchAction(c.resource, name, pt, data);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata patch fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = testing.NewRootPatchSubresourceAction(c.resource, name, pt, data, subresources.ꓸꓸꓸ);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ2), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata patch fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ3 = testing.NewPatchAction(c.resource, c.@namespace, name, pt, data);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata patch fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ4 = testing.NewPatchSubresourceAction(c.resource, c.@namespace, name, pt, data, subresources.ꓸꓸꓸ);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "metadata patch fail"))));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }
    var (ret, ok) = uncastRet._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected return value type %T"u8, uncastRet));
    }
    return (ret, err);
}

} // end fake_package
