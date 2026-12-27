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

namespace go.k8s.io.client_go.dynamic;

using context = context_package;
using fmt = fmt_package;
using strings = strings_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using dynamic = global::go.k8s.io.client_go.dynamic_package;
using testing = global::go.k8s.io.client_go.testing_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using reflect = reflect_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸruntimeꓸObject = variadic<global::go.k8s.io.apimachinery.pkg.runtime_package.Object>;
using ꓸꓸꓸstring = variadic<@string>;

partial class fake_package {

public static ж<FakeDynamicClient> NewSimpleDynamicClient(ж<runtime.Scheme> Ꮡscheme, params ꓸꓸꓸruntimeꓸObject objectsʗp) {
    var objects = objectsʗp.slice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var unstructuredScheme = runtime.NewScheme();
    foreach (var (gvk, _) in scheme.AllKnownTypes()) {
        if (unstructuredScheme.Recognizes(gvk)) {
            continue;
        }
        if (strings.HasSuffix(gvk.Kind, "List")) {
            unstructuredScheme.AddKnownTypeWithName(gvk, new unstructured.UnstructuredListжObject(Ꮡ(new unstructured.UnstructuredList())));
            continue;
        }
        unstructuredScheme.AddKnownTypeWithName(gvk, new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured())));
    }

    (objects, var err) = convertObjectsToUnstructured(Ꮡscheme, objects);
    if (err != nil) {
        throw panic(err);
    }

    foreach (var (_, obj) in range(objects)) {
        var gvk = obj.GetObjectKind().GroupVersionKind();
        if (!unstructuredScheme.Recognizes(gvk)) {
            unstructuredScheme.AddKnownTypeWithName(gvk, new unstructured.Unstructuredжruntime_Object(Ꮡ(new unstructured.Unstructured())));
        }
        gvk.Kind += "List"u8;
        if (!unstructuredScheme.Recognizes(gvk)) {
            unstructuredScheme.AddKnownTypeWithName(gvk, new unstructured.UnstructuredListжObject(Ꮡ(new unstructured.UnstructuredList())));
        }
    }

    return NewSimpleDynamicClientWithCustomListKinds(unstructuredScheme, default, objects.ꓸꓸꓸ);
}

public static ж<FakeDynamicClient> NewSimpleDynamicClientWithCustomListKinds(ж<runtime.Scheme> Ꮡscheme, map<schema.GroupVersionResource, @string> gvrToListKind, params ꓸꓸꓸruntimeꓸObject objectsʗp) {
    var objects = objectsʗp.sslice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var completeGVRToListKind = new map<schema.GroupVersionResource, @string>{};
    foreach (var (listGVK, _) in scheme.AllKnownTypes()) {
        if (!strings.HasSuffix(listGVK.Kind, "List")) {
            continue;
        }
        var nonListGVK = listGVK.GroupVersion().WithKind(listGVK.Kind.slice(0, len(listGVK.Kind) - 4));
        var (plural, _) = meta.UnsafeGuessKindToResource(nonListGVK);
        completeGVRToListKind[plural] = listGVK.Kind;
    }

    foreach (var (gvr, listKind) in gvrToListKind) {
        if (!strings.HasSuffix(listKind, "List")) {
            throw panic("coding error, listGVK must end in List or this fake client doesn't work right");
        }
        var listGVK = gvr.GroupVersion().WithKind(listKind);

        var (_, err) = scheme.New(listGVK); if (err == nil) {
            completeGVRToListKind[gvr] = listKind;
            continue;
        }

        scheme.AddKnownTypeWithName(listGVK, new unstructured.UnstructuredListжObject(Ꮡ(new unstructured.UnstructuredList())));
        completeGVRToListKind[gvr] = listKind;
    }

    var codecs = serializer.NewCodecFactory(Ꮡscheme);
    var o = testing.NewObjectTracker(new runtime_SchemeжObjectScheme(Ꮡscheme), codecs.UniversalDecoder());
    foreach (var (_, obj) in range(objects)) {
        var err = o.Add(obj); if (err != nil) {
            throw panic(err);
        }
    }

    var cs = Ꮡ(new FakeDynamicClient(scheme: Ꮡscheme, gvrToListKind: completeGVRToListKind, tracker: o));
    cs.of(FakeDynamicClient.ᏑFake).AddReactor("*", "*", testing.ObjectReaction(o));
    var oʗ1 = o;
    cs.of(FakeDynamicClient.ᏑFake).AddWatchReactor("*", [GoFunc("NewSimpleDynamicClientWithCustomListKinds.func1")] (testing.Action action) => {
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

partial struct FakeDynamicClient {
    /*embed*/ public global::go.k8s.io.client_go.testing_package.Fake Fake;
    internal ж<runtime.Scheme> scheme;
    internal map<schema.GroupVersionResource, @string> gvrToListKind;
    internal testing.ObjectTracker tracker;
}

partial struct dynamicResourceClient {
    internal ж<FakeDynamicClient> client;
    internal @string @namespace;
    internal schema.GroupVersionResource resource;
    internal @string listKind;
}

internal static dynamic.Interface _ᴛ1ʗ = new FakeDynamicClientжInterface(Ꮡ(new FakeDynamicClient()));
internal static testing.FakeClient _ᴛ2ʗ = new FakeDynamicClientжFakeClient(Ꮡ(new FakeDynamicClient()));

internal static testing.ObjectTracker Tracker⁔(/*this*/ ref FakeDynamicClient c) {
    return c.tracker;
}

internal static dynamic.NamespaceableResourceInterface Resource⁔(/*this*/ ж<FakeDynamicClient> Ꮡc, schema.GroupVersionResource resource) {
    ref var c = ref Ꮡc.DerefOrNull();

    return new dynamicResourceClientжNamespaceableResourceInterface(Ꮡ(new dynamicResourceClient(client: Ꮡc, resource: resource, listKind: c.gvrToListKind[resource])));
}

internal static bool IsWatchListSemanticsUnSupported⁔(/*this*/ ref FakeDynamicClient c) {
    return true;
}

internal static dynamic.ResourceInterface Namespace⁔(/*this*/ ref dynamicResourceClient c, @string ns) {
    ref var ret = ref heap<dynamicResourceClient>(c, out var Ꮡret);
    ret.@namespace = ns;
    return new dynamicResourceClientжResourceInterface(Ꮡret);
}

internal static (ж<unstructured.Unstructured>, error) Create⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> obj, metav1.CreateOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootCreateActionWithOptions(c.resource, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ1), new unstructured.Unstructuredжruntime_Object(obj));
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
        var evalᴛ3 = testing.NewRootCreateSubresourceActionWithOptions(c.resource, name, evalᴛ2, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ3), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewCreateActionWithOptions(c.resource, c.@namespace, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ4), new unstructured.Unstructuredжruntime_Object(obj));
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
        var evalᴛ6 = testing.NewCreateSubresourceActionWithOptions(c.resource, name, evalᴛ5, c.@namespace, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ6), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }

    var ret = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(uncastRet, ret.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    return (ret, err);
}

internal static (ж<unstructured.Unstructured>, error) Update⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> obj, metav1.UpdateOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootUpdateActionWithOptions(c.resource, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ1), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootUpdateSubresourceActionWithOptions(c.resource, evalᴛ2, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewUpdateActionWithOptions(c.resource, c.@namespace, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ4), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewUpdateSubresourceActionWithOptions(c.resource, evalᴛ5, c.@namespace, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ6), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }

    var ret = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(uncastRet, ret.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    return (ret, err);
}

internal static (ж<unstructured.Unstructured>, error) UpdateStatus⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> obj, metav1.UpdateOptions opts) {
    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var evalᴛ1 = testing.NewRootUpdateSubresourceActionWithOptions(c.resource, "status", new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ1), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }
    case {} when len(c.@namespace) is > 0: {
        var evalᴛ2 = testing.NewUpdateSubresourceActionWithOptions(c.resource, "status", c.@namespace, new unstructured.Unstructuredжruntime_Object(obj), opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ2), new unstructured.Unstructuredжruntime_Object(obj));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }

    var ret = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(uncastRet, ret.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    return (ret, err);
}

internal static error Delete⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, metav1.DeleteOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootDeleteActionWithOptions(c.resource, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic delete fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootDeleteSubresourceActionWithOptions(c.resource, evalᴛ2, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic delete fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewDeleteActionWithOptions(c.resource, c.@namespace, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic delete fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewDeleteSubresourceActionWithOptions(c.resource, evalᴛ5, c.@namespace, name, opts);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteActionImplᴠAction(evalᴛ6), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic delete fail"))));
        break;
    }}

    return err;
}

internal static error DeleteCollection⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOptions) {
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var action = testing.NewRootDeleteCollectionActionWithOptions(c.resource, opts, listOptions);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteCollectionActionImplᴠAction(action), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic deletecollection fail"))));
        break;
    }
    case {} when len(c.@namespace) is > 0: {
        var action = testing.NewDeleteCollectionActionWithOptions(c.resource, c.@namespace, opts, listOptions);
        (_, err) = c.client.ᏑFake.Invokes(new testing_DeleteCollectionActionImplᴠAction(action), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic deletecollection fail"))));
        break;
    }}

    return err;
}

internal static (ж<unstructured.Unstructured>, error) Get⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, metav1.GetOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootGetActionWithOptions(c.resource, name, opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic get fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = strings.Join(subresources, "/");
        var evalᴛ3 = testing.NewRootGetSubresourceActionWithOptions(c.resource, evalᴛ2, name, opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic get fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ4 = testing.NewGetActionWithOptions(c.resource, c.@namespace, name, opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic get fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ5 = strings.Join(subresources, "/");
        var evalᴛ6 = testing.NewGetSubresourceActionWithOptions(c.resource, c.@namespace, evalᴛ5, name, opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_GetActionImplᴠAction(evalᴛ6), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic get fail"))));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }

    var ret = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(uncastRet, ret.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    return (ret, err);
}

internal static (ж<unstructured.UnstructuredList>, error) List⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions opts) {
    if (len(c.listKind) == 0) {
        throw panic(fmt.Sprintf("coding error: you must register resource to list kind for every resource you're going to LIST when creating the client.  See NewSimpleDynamicClientWithCustomListKinds or register the list into the scheme: %v out of %v"u8, c.resource, c.client.gvrToListKind));
    }
    var listGVK = c.resource.GroupVersion().WithKind(c.listKind);
    var listForFakeClientGVK = c.resource.GroupVersion().WithKind(c.listKind.slice(0, len(c.listKind) - 4));

    runtime.Object obj = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var evalᴛ1 = testing.NewRootListActionWithOptions(c.resource, listForFakeClientGVK, opts);
        (obj, err) = c.client.ᏑFake.Invokes(new testing_ListActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic list fail"))));
        break;
    }
    case {} when len(c.@namespace) is > 0: {
        var evalᴛ2 = testing.NewListActionWithOptions(c.resource, listForFakeClientGVK, c.@namespace, opts);
        (obj, err) = c.client.ᏑFake.Invokes(new testing_ListActionImplᴠAction(evalᴛ2), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic list fail"))));
        break;
    }}

    if (obj == nil) {
        return (default, err);
    }

    var (label, _, _) = testing.ExtractFromListOptions(opts);
    if (label == nil) {
        label = labels.Everything();
    }

    var retUnstructured = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(obj, retUnstructured.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    (var entireList, err) = retUnstructured.ToList();
    if (err != nil) {
        return (default, err);
    }

    var list = Ꮡ(new unstructured.UnstructuredList());
    list.SetRemainingItemCount(entireList.GetRemainingItemCount());
    list.SetResourceVersion(entireList.GetResourceVersion());
    list.SetContinue(entireList.GetContinue());
    list.GetObjectKind().SetGroupVersionKind(listGVK);
    foreach (var i in range(len(entireList.Items))) {
        var item = Ꮡ(entireList.Items, i);
        var (metadata, errΔ2) = meta.Accessor(item.OrTypedNil());
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        if (label.Matches((labels.Set)metadata.GetLabels())) {
            list.Items = append(list.Items, item.Value);
        }
    }
    return (list, default);
}

internal static (watch.Interface, error) Watch⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions opts) {
    opts.Watch = true;
    switch (ᐧ) {
    case {} when len(c.@namespace) is 0: {
        var evalᴛ1 = testing.NewRootWatchActionWithOptions(c.resource, opts);
        return c.client.ᏑFake.InvokesWatch(new testing_WatchActionImplᴠAction(evalᴛ1));
    }
    case {} when len(c.@namespace) is > 0: {
        var evalᴛ2 = testing.NewWatchActionWithOptions(c.resource, c.@namespace, opts);
        return c.client.ᏑFake.InvokesWatch(new testing_WatchActionImplᴠAction(evalᴛ2));
    }}

    throw panic("math broke");
}

internal static (ж<unstructured.Unstructured>, error) Patch⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();

    runtime.Object uncastRet = default;
    error err = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootPatchActionWithOptions(c.resource, name, pt, data, opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = testing.NewRootPatchSubresourceActionWithOptions(c.resource, name, pt, data, opts, subresources.ꓸꓸꓸ);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ2), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ3 = testing.NewPatchActionWithOptions(c.resource, c.@namespace, name, pt, data, opts);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(c.resource, c.@namespace, name, pt, data, opts, subresources.ꓸꓸꓸ);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }

    var ret = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(uncastRet, ret.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    return (ret, err);
}

internal static (ж<unstructured.Unstructured>, error) Apply⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> obj, metav1.ApplyOptions optionsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.slice();
    ref var options = ref heap(optionsʗp, out var Ꮡoptions);

    var (outBytes, err) = runtime.Encode(unstructured.UnstructuredJSONScheme, new unstructured.Unstructuredжruntime_Object(obj));
    if (err != nil) {
        return (default, err);
    }
    var patchOptions = new metav1.PatchOptions(
        Force: Ꮡoptions.ᏑForce,
        DryRun: options.DryRun,
        FieldManager: options.FieldManager
    );
    runtime.Object uncastRet = default;
    switch (ᐧ) {
    case {} when len(c.@namespace) == 0 && len(subresources) == 0: {
        var evalᴛ1 = testing.NewRootPatchActionWithOptions(c.resource, name, types.ApplyPatchType, outBytes, patchOptions);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ1), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }
    case {} when len(c.@namespace) == 0 && len(subresources) > 0: {
        var evalᴛ2 = testing.NewRootPatchSubresourceActionWithOptions(c.resource, name, types.ApplyPatchType, outBytes, patchOptions, subresources.ꓸꓸꓸ);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ2), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) == 0: {
        var evalᴛ3 = testing.NewPatchActionWithOptions(c.resource, c.@namespace, name, types.ApplyPatchType, outBytes, patchOptions);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ3), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }
    case {} when len(c.@namespace) > 0 && len(subresources) > 0: {
        var evalᴛ4 = testing.NewPatchSubresourceActionWithOptions(c.resource, c.@namespace, name, types.ApplyPatchType, outBytes, patchOptions, subresources.ꓸꓸꓸ);
        (uncastRet, err) = c.client.ᏑFake.Invokes(new testing_PatchActionImplᴠAction(evalᴛ4), new metav1.StatusжObject(Ꮡ(new metav1.Status(ΔStatus: "dynamic patch fail"))));
        break;
    }}

    if (err != nil) {
        return (default, err);
    }
    if (uncastRet == nil) {
        return (default, err);
    }

    var ret = Ꮡ(new unstructured.Unstructured());
    var errΔ1 = c.client.scheme.Convert(uncastRet, ret.OrTypedNil(), default); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    return (ret, default);
}

internal static (ж<unstructured.Unstructured>, error) ApplyStatus⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> obj, metav1.ApplyOptions options) {
    return c.Apply(ctx, name, obj, options, "status");
}

internal static (slice<runtime.Object>, error) convertObjectsToUnstructured(ж<runtime.Scheme> s, slice<runtime.Object> objs) {
    var ul = new slice<runtime.Object>(0, len(objs));

    foreach (var (_, obj) in range(objs)) {
        var (u, err) = convertToUnstructured(s, obj);
        if (err != nil) {
            return (default, err);
        }

        ul = append(ul, u);
    }
    return (ul, default);
}

internal static (runtime.Object, error) convertToUnstructured(ж<runtime.Scheme> Ꮡs, runtime.Object obj) {
    ref var s = ref Ꮡs.DerefOrNull();

    error err = default;
    ref var u = ref heap(new unstructured.Unstructured(), out var Ꮡu);

    (u.Object, err) = runtime.DefaultUnstructuredConverter.ToUnstructured(obj);
    if (err != nil) {
        return (default, fmt.Errorf("failed to convert to unstructured: %w"u8, err));
    }

    var gvk = u.GroupVersionKind();
    if (gvk.Group == ""u8 || gvk.Kind == ""u8) {
        var (gvks, _, errΔ1) = s.ObjectKinds(obj);
        if (errΔ1 != nil) {
            return (default, fmt.Errorf("failed to convert to unstructured - unable to get GVK %w"u8, errΔ1));
        }
        var (apiv, k) = gvks[0].ToAPIVersionAndKind();
        u.SetAPIVersion(apiv);
        u.SetKind(k);
    }
    return (new unstructured.Unstructuredжruntime_Object(Ꮡu), default);
}

} // end fake_package
