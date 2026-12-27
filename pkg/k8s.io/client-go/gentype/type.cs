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
using fmt = fmt_package;
using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using apply = global::go.k8s.io.client_go.util.apply_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.util;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class gentype_package {

public partial interface objectWithMeta :
    runtime.Object,
    metav1.Object
{
}

public partial interface namedObject {
    ж<@string> GetName();
}

partial struct Client<T, TΔobjectWithMeta>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    internal @string resource;
    internal Δrest.Interface client;
    internal @string @namespace;
    internal Func<T> newObject;
    internal runtime.ParameterCodec parameterCodec;
    internal bool prefersProtobuf;
}

partial struct ClientWithList<T, L, TΔobjectWithMeta, LΔObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
{
    /*embed*/ public ж<Client<T, TΔobjectWithMeta>> Client;
    /*embed*/ internal alsoLister<T, L, TΔobjectWithMeta, LΔObject> alsoLister;
}

partial struct ClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    /*embed*/ public ж<Client<T, TΔobjectWithMeta>> Client;
    /*embed*/ internal alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> alsoApplier;
}

partial struct ClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    /*embed*/ public ж<Client<T, TΔobjectWithMeta>> Client;
    /*embed*/ internal alsoLister<T, L, TΔobjectWithMeta, LΔObject> alsoLister;
    /*embed*/ internal alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> alsoApplier;
}

partial struct alsoLister<T, L, TΔobjectWithMeta, LΔObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
{
    internal ж<Client<T, TΔobjectWithMeta>> client;
    internal Func<L> newList;
}

partial struct alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject>
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    internal ж<Client<T, TΔobjectWithMeta>> client;
}

[GoTypeArgs("T")] public delegate void Option<T, TΔobjectWithMeta>(ж<Client<T, TΔobjectWithMeta>> _)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
;

public static Option<T, TΔobjectWithMeta> PrefersProtobuf<T, TΔobjectWithMeta>()
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    return [GoFunc("PrefersProtobuf[...].func1")] (ж<Client<T, TΔobjectWithMeta>> c) => {
        c.prefersProtobuf = true;
    };
}

public static ж<Client<T, TΔobjectWithMeta>> NewClient<T, TΔobjectWithMeta>(@string resource, Δrest.Interface client, runtime.ParameterCodec parameterCodec, @string @namespace, Func<T> emptyObjectCreator, params variadic<Option<T, TΔobjectWithMeta>> optionsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    var options = optionsʗp.sslice();

    var c = Ꮡ(new Client<T, TΔobjectWithMeta>(
        resource: resource,
        client: client,
        parameterCodec: parameterCodec,
        @namespace: @namespace,
        newObject: emptyObjectCreator
    ));
    foreach (var (_, option) in range(options)) {
        option(c);
    }
    return c;
}

public static ж<ClientWithList<T, L, TΔobjectWithMeta, LΔObject>> NewClientWithList<T, L, TΔobjectWithMeta, LΔObject>(@string resource, Δrest.Interface client, runtime.ParameterCodec parameterCodec, @string @namespace, Func<T> emptyObjectCreator, Func<L> emptyListCreator, params variadic<Option<T, TΔobjectWithMeta>> optionsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
{
    var options = optionsʗp;

    var typeClient = NewClient<T, TΔobjectWithMeta>(resource, client, parameterCodec, @namespace, emptyObjectCreator, options.ꓸꓸꓸ);
    return Ꮡ(new ClientWithList<T, L, TΔobjectWithMeta, LΔObject>(
        typeClient,
        new alsoLister<T, L, TΔobjectWithMeta, LΔObject>(typeClient, emptyListCreator)
    ));
}

public static ж<ClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>> NewClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>(@string resource, Δrest.Interface client, runtime.ParameterCodec parameterCodec, @string @namespace, Func<T> emptyObjectCreator, params variadic<Option<T, TΔobjectWithMeta>> optionsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    var options = optionsʗp;

    var typeClient = NewClient<T, TΔobjectWithMeta>(resource, client, parameterCodec, @namespace, emptyObjectCreator, options.ꓸꓸꓸ);
    return Ꮡ(new ClientWithApply<T, C, TΔobjectWithMeta, CΔnamedObject>(
        typeClient,
        new alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject>(typeClient)
    ));
}

public static ж<ClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>> NewClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>(@string resource, Δrest.Interface client, runtime.ParameterCodec parameterCodec, @string @namespace, Func<T> emptyObjectCreator, Func<L> emptyListCreator, params variadic<Option<T, TΔobjectWithMeta>> optionsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    var options = optionsʗp;

    var typeClient = NewClient<T, TΔobjectWithMeta>(resource, client, parameterCodec, @namespace, emptyObjectCreator, options.ꓸꓸꓸ);
    return Ꮡ(new ClientWithListAndApply<T, L, C, TΔobjectWithMeta, LΔObject, CΔnamedObject>(
        typeClient,
        new alsoLister<T, L, TΔobjectWithMeta, LΔObject>(typeClient, emptyListCreator),
        new alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject>(typeClient)
    ));
}

internal static Δrest.Interface GetClient⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    return c.client;
}

internal static @string GetNamespace⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    return c.@namespace;
}

internal static partial (T, error) Get⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, @string name, metav1.GetOptions optionsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    ref var options = ref heap(optionsʗp, out var Ꮡoptions);

    var result = c.newObject();
    var err = c.client.Get().UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).Name(name).VersionedParams(new metav1.GetOptionsжObject(Ꮡoptions), c.parameterCodec).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

internal static partial (L, error) List⁔<T, L, TΔobjectWithMeta, LΔObject>(/*this*/ ref alsoLister<T, L, TΔobjectWithMeta, LΔObject> l, context.Context ctx, metav1.ListOptions optsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
{
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var list = l.newList();
    time.Duration timeout = default;
    if (opts.TimeoutSeconds != nil) {
        timeout = ((time.Duration)(opts.TimeoutSeconds.Value)) * time.Second;
    }
    var err = l.client.client.Get().UseProtobufAsDefaultIfPreferred(l.client.prefersProtobuf).NamespaceIfScoped(l.client.@namespace, l.client.@namespace != ""u8).Resource(l.client.resource).VersionedParams(new metav1.ListOptionsжObject(Ꮡopts), l.client.parameterCodec).Timeout(timeout).Do(ctx).Into(((any)(list.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (list, err);
}

internal static partial (watch.Interface, error) Watch⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, metav1.ListOptions optsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    time.Duration timeout = default;
    if (opts.TimeoutSeconds != nil) {
        timeout = ((time.Duration)(opts.TimeoutSeconds.Value)) * time.Second;
    }
    opts.Watch = true;
    return c.client.Get().UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).VersionedParams(new metav1.ListOptionsжObject(Ꮡopts), c.parameterCodec).Timeout(timeout).Watch(ctx);
}

internal static partial (T, error) Create⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, T obj, metav1.CreateOptions optsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    obj = obj.ΔCopy();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var result = c.newObject();
    var err = c.client.Post().UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).VersionedParams(new metav1.CreateOptionsжObject(Ꮡopts), c.parameterCodec).Body((obj).OrTypedNilOf()).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

internal static partial (T, error) Update⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, T obj, metav1.UpdateOptions optsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    obj = obj.ΔCopy();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var result = c.newObject();
    var err = c.client.Put().UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).Name(TΔobjectWithMeta.GetName(obj)).VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), c.parameterCodec).Body((obj).OrTypedNilOf()).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

internal static partial (T, error) UpdateStatus⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, T obj, metav1.UpdateOptions optsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    obj = obj.ΔCopy();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var result = c.newObject();
    var err = c.client.Put().UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).Name(TΔobjectWithMeta.GetName(obj)).SubResource("status").VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), c.parameterCodec).Body((obj).OrTypedNilOf()).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

internal static partial error Delete⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, @string name, metav1.DeleteOptions optsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    return c.client.Delete().UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).Name(name).Body(Ꮡopts).Do(ctx).Error();
}

internal static partial error DeleteCollection⁔<T, L, TΔobjectWithMeta, LΔObject>(/*this*/ ref alsoLister<T, L, TΔobjectWithMeta, LΔObject> l, context.Context ctx, metav1.DeleteOptions optsʗp, metav1.ListOptions listOptsʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where LΔObject : struct, runtimeꓸObjectΔshape<L>
{
    ref var opts = ref heap(optsʗp, out var Ꮡopts);
    ref var listOpts = ref heap(listOptsʗp, out var ᏑlistOpts);

    time.Duration timeout = default;
    if (listOpts.TimeoutSeconds != nil) {
        timeout = ((time.Duration)(listOpts.TimeoutSeconds.Value)) * time.Second;
    }
    return l.client.client.Delete().UseProtobufAsDefaultIfPreferred(l.client.prefersProtobuf).NamespaceIfScoped(l.client.@namespace, l.client.@namespace != ""u8).Resource(l.client.resource).VersionedParams(new metav1.ListOptionsжObject(ᏑlistOpts), l.client.parameterCodec).Timeout(timeout).Body(Ꮡopts).Do(ctx).Error();
}

internal static partial (T, error) Patch⁔<T, TΔobjectWithMeta>(/*this*/ ref Client<T, TΔobjectWithMeta> c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
{
    var subresources = subresourcesʗp;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var result = c.newObject();
    var err = c.client.Patch(pt).UseProtobufAsDefaultIfPreferred(c.prefersProtobuf).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(c.resource).Name(name).SubResource(subresources.ꓸꓸꓸ).VersionedParams(new metav1.PatchOptionsжObject(Ꮡopts), c.parameterCodec).Body(data).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

internal static partial (T, error) Apply⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(/*this*/ ref alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C obj, metav1.ApplyOptions opts)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    obj = obj.ΔCopy();

    var result = a.client.newObject();
    if (AreEqual(obj, @new<C>().ValueSlot)) {
        var evalᴛ1 = fmt.Errorf("object provided to Apply must not be nil"u8);
        return (@new<T>().ValueSlot, evalᴛ1);
    }
    ref var patchOpts = ref heap<metav1.PatchOptions>(opts.ToPatchOptions(), out var ᏑpatchOpts);
    if (CΔnamedObject.GetName(obj) == nil) {
        var evalᴛ2 = fmt.Errorf("obj.Name must be provided to Apply"u8);
        return (@new<T>().ValueSlot, evalᴛ2);
    }

    var (request, err) = apply.NewRequest(a.client.client, (obj.ΔCopy()).OrTypedNilOf());
    if (err != nil) {
        return (@new<T>().ValueSlot, err);
    }

    err = request.UseProtobufAsDefaultIfPreferred(a.client.prefersProtobuf).NamespaceIfScoped(a.client.@namespace, a.client.@namespace != ""u8).Resource(a.client.resource).Name(CΔnamedObject.GetName(obj).Value).VersionedParams(new metav1.PatchOptionsжObject(ᏑpatchOpts), a.client.parameterCodec).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

internal static partial (T, error) ApplyStatus⁔<T, C, TΔobjectWithMeta, CΔnamedObject>(/*this*/ ref alsoApplier<T, C, TΔobjectWithMeta, CΔnamedObject> a, context.Context ctx, C obj, metav1.ApplyOptions opts)
    where TΔobjectWithMeta : struct, objectWithMetaΔshape<T>
    where CΔnamedObject : struct, namedObjectΔshape<C>
{
    obj = obj.ΔCopy();

    if (AreEqual(obj, @new<C>().ValueSlot)) {
        var evalᴛ1 = fmt.Errorf("object provided to Apply must not be nil"u8);
        return (@new<T>().ValueSlot, evalᴛ1);
    }
    ref var patchOpts = ref heap<metav1.PatchOptions>(opts.ToPatchOptions(), out var ᏑpatchOpts);

    if (CΔnamedObject.GetName(obj) == nil) {
        var evalᴛ2 = fmt.Errorf("obj.Name must be provided to Apply"u8);
        return (@new<T>().ValueSlot, evalᴛ2);
    }

    var (request, err) = apply.NewRequest(a.client.client, (obj.ΔCopy()).OrTypedNilOf());
    if (err != nil) {
        return (@new<T>().ValueSlot, err);
    }

    var result = a.client.newObject();
    err = request.UseProtobufAsDefaultIfPreferred(a.client.prefersProtobuf).NamespaceIfScoped(a.client.@namespace, a.client.@namespace != ""u8).Resource(a.client.resource).Name(CΔnamedObject.GetName(obj).Value).SubResource("status").VersionedParams(new metav1.PatchOptionsжObject(ᏑpatchOpts), a.client.parameterCodec).Do(ctx).Into(((any)(result.ΔCopy()).OrTypedNilOf())?._<runtime.Object>());
    return (result, err);
}

} // end gentype_package
