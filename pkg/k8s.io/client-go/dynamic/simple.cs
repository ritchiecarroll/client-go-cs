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

namespace go.k8s.io.client_go;

using context = context_package;
using fmt = fmt_package;
using http = net.http_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using features = global::go.k8s.io.client_go.features_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using apply = global::go.k8s.io.client_go.util.apply_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.util;
using net;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class dynamic_package {

partial struct DynamicClient {
    internal Δrest.Interface client;
}

internal static Interface _ᴛ1ʗ = new DynamicClientжInterface(Ꮡ(new DynamicClient()));

public static partial ж<Δrest.Config> ConfigFor(ж<Δrest.Config> inConfig) {
    var config = Δrest.CopyConfig(inConfig);

    config.ContentType = "application/json";
    config.AcceptContentTypes = "application/json";
    if (features.FeatureGates().Enabled(features.ClientsAllowCBOR)) {
        config.AcceptContentTypes = "application/json;q=0.9,application/cbor;q=1";
        if (features.FeatureGates().Enabled(features.ClientsPreferCBOR)) {
            config.ContentType = "application/cbor";
        }
    }

    config.NegotiatedSerializer = newBasicNegotiatedSerializer();
    if (config.UserAgent == ""u8) {
        config.UserAgent = Δrest.DefaultKubernetesUserAgent();
    }
    return config;
}

public static ж<DynamicClient> New(Δrest.Interface c) {
    return Ꮡ(new DynamicClient(client: c));
}

public static ж<DynamicClient> NewForConfigOrDie(ж<Δrest.Config> c) {
    var (ret, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return ret;
}

public static (ж<DynamicClient>, error) NewForConfig(ж<Δrest.Config> inConfig) {
    var config = ConfigFor(inConfig);

    var (httpClient, err) = Δrest.HTTPClientFor(config);
    if (err != nil) {
        return (default, err);
    }
    return NewForConfigAndClient(config, httpClient);
}

public static (ж<DynamicClient>, error) NewForConfigAndClient(ж<Δrest.Config> inConfig, ж<http.Client> h) {
    var config = ConfigFor(inConfig);
    config.GroupVersion = default;
    config.APIPath = "/if-you-see-this-search-for-the-break";

    var (restClient, err) = Δrest.UnversionedRESTClientForConfigAndClient(config, h);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡ(new DynamicClient(client: new Δrest.RESTClientжInterface(restClient))), default);
}

partial struct dynamicResourceClient {
    internal ж<DynamicClient> client;
    internal @string @namespace;
    internal schema.GroupVersionResource resource;
}

internal static NamespaceableResourceInterface Resource⁔(/*this*/ ж<DynamicClient> Ꮡc, schema.GroupVersionResource resource) {
    return new dynamicResourceClientжNamespaceableResourceInterface(Ꮡ(new dynamicResourceClient(client: Ꮡc, resource: resource)));
}

internal static ResourceInterface Namespace⁔(/*this*/ ref dynamicResourceClient c, @string ns) {
    ref var ret = ref heap<dynamicResourceClient>(c, out var Ꮡret);
    ret.@namespace = ns;
    return new dynamicResourceClientжResourceInterface(Ꮡret);
}

internal static partial (ж<unstructured.Unstructured>, error) Create⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> obj, metav1.CreateOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    @string name = "";
    if (len(subresources) > 0) {
        var (accessor, err) = meta.Accessor(obj.OrTypedNil());
        if (err != nil) {
            return (default, err);
        }
        name = accessor.GetName();
        if (len(name) == 0) {
            return (default, fmt.Errorf("name is required"u8));
        }
    }
    {
        var err = validateNamespaceWithOptionalName(c.@namespace, name); if (err != nil) {
            return (default, err);
        }
    }

    ref var @out = ref heap(new unstructured.Unstructured(), out var Ꮡout);
    {
        var err = c.client.client.Post().AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).Body(obj.OrTypedNil()).SpecificallyVersionedParams(new metav1.CreateOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.Unstructuredжruntime_Object(Ꮡout)); if (err != nil) {
            return (default, err);
        }
    }

    return (Ꮡout, default);
}

internal static partial (ж<unstructured.Unstructured>, error) Update⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> obj, metav1.UpdateOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var (accessor, err) = meta.Accessor(obj.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    @string name = accessor.GetName();
    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    var errΔ1 = validateNamespaceWithOptionalName(c.@namespace, name); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    ref var @out = ref heap(new unstructured.Unstructured(), out var Ꮡout);
    var errΔ2 = c.client.client.Put().AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).Body(obj.OrTypedNil()).SpecificallyVersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.Unstructuredжruntime_Object(Ꮡout)); if (errΔ2 != nil) {
        return (default, errΔ2);
    }

    return (Ꮡout, default);
}

internal static partial (ж<unstructured.Unstructured>, error) UpdateStatus⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, ж<unstructured.Unstructured> obj, metav1.UpdateOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var (accessor, err) = meta.Accessor(obj.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    @string name = accessor.GetName();
    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    var errΔ1 = validateNamespaceWithOptionalName(c.@namespace, name); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    ref var @out = ref heap(new unstructured.Unstructured(), out var Ꮡout);
    var errΔ2 = c.client.client.Put().AbsPath(append(c.makeURLSegments(name), (@string)"status").ꓸꓸꓸ).Body(obj.OrTypedNil()).SpecificallyVersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.Unstructuredжruntime_Object(Ꮡout)); if (errΔ2 != nil) {
        return (default, errΔ2);
    }

    return (Ꮡout, default);
}

internal static partial error Delete⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, metav1.DeleteOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    if (len(name) == 0) {
        return fmt.Errorf("name is required"u8);
    }
    var err = validateNamespaceWithOptionalName(c.@namespace, name); if (err != nil) {
        return err;
    }

    var result = c.client.client.Delete().AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).Body(Ꮡopts).Do(ctx);
    return result.Error();
}

internal static partial error DeleteCollection⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, metav1.DeleteOptions optsʗp, metav1.ListOptions listOptionsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);
    ref var listOptions = ref heap(listOptionsʗp, out var ᏑlistOptions);

    var err = validateNamespaceWithOptionalName(c.@namespace); if (err != nil) {
        return err;
    }

    var result = c.client.client.Delete().AbsPath(c.makeURLSegments("").ꓸꓸꓸ).Body(Ꮡopts).SpecificallyVersionedParams(new metav1.ListOptionsжObject(ᏑlistOptions), dynamicParameterCodec, versionV1).Do(ctx);
    return result.Error();
}

internal static partial (ж<unstructured.Unstructured>, error) Get⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, metav1.GetOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    {
        var err = validateNamespaceWithOptionalName(c.@namespace, name); if (err != nil) {
            return (default, err);
        }
    }
    ref var @out = ref heap(new unstructured.Unstructured(), out var Ꮡout);
    {
        var err = c.client.client.Get().AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).SpecificallyVersionedParams(new metav1.GetOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.Unstructuredжruntime_Object(Ꮡout)); if (err != nil) {
            return (default, err);
        }
    }
    return (Ꮡout, default);
}

internal static partial (ж<unstructured.UnstructuredList>, error) List⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    {
        var err = validateNamespaceWithOptionalName(c.@namespace); if (err != nil) {
            return (default, err);
        }
    }
    ref var @out = ref heap(new unstructured.UnstructuredList(), out var Ꮡout);
    {
        var err = c.client.client.Get().AbsPath(c.makeURLSegments("").ꓸꓸꓸ).SpecificallyVersionedParams(new metav1.ListOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.UnstructuredListжObject(Ꮡout)); if (err != nil) {
            return (default, err);
        }
    }
    return (Ꮡout, default);
}

internal static partial (watch.Interface, error) Watch⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, metav1.ListOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    opts.Watch = true;
    var err = validateNamespaceWithOptionalName(c.@namespace); if (err != nil) {
        return (default, err);
    }
    return c.client.client.Get().AbsPath(c.makeURLSegments("").ꓸꓸꓸ).SpecificallyVersionedParams(new metav1.ListOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Watch(ctx);
}

internal static partial (ж<unstructured.Unstructured>, error) Patch⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    {
        var err = validateNamespaceWithOptionalName(c.@namespace, name); if (err != nil) {
            return (default, err);
        }
    }
    ref var @out = ref heap(new unstructured.Unstructured(), out var Ꮡout);
    {
        var err = c.client.client.Patch(pt).AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).Body(data).SpecificallyVersionedParams(new metav1.PatchOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.Unstructuredжruntime_Object(Ꮡout)); if (err != nil) {
            return (default, err);
        }
    }
    return (Ꮡout, default);
}

internal static partial (ж<unstructured.Unstructured>, error) Apply⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> Ꮡobj, metav1.ApplyOptions opts, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var obj = ref Ꮡobj.DerefOrNull();

    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    var errΔ1 = validateNamespaceWithOptionalName(c.@namespace, name); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (accessor, err) = meta.Accessor(Ꮡobj.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    var managedFields = accessor.GetManagedFields();
    if (len(managedFields) > 0) {
        return (default, fmt.Errorf("""
cannot apply an object with managed fields already set.
		Use the client-go/applyconfigurations "UnstructructuredExtractor" to obtain the unstructured ApplyConfiguration for the given field manager that you can use/modify here to apply
"""u8.Raw()));
    }
    ref var patchOpts = ref heap<metav1.PatchOptions>(opts.ToPatchOptions(), out var ᏑpatchOpts);

    (var request, err) = apply.NewRequest(c.client.client, obj.Object);
    if (err != nil) {
        return (default, err);
    }

    ref var @out = ref heap(new unstructured.Unstructured(), out var Ꮡout);
    var errΔ2 = request.AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).SpecificallyVersionedParams(new metav1.PatchOptionsжObject(ᏑpatchOpts), dynamicParameterCodec, versionV1).Do(ctx).Into(new unstructured.Unstructuredжruntime_Object(Ꮡout)); if (errΔ2 != nil) {
        return (default, errΔ2);
    }
    return (Ꮡout, default);
}

internal static partial (ж<unstructured.Unstructured>, error) ApplyStatus⁔(/*this*/ ref dynamicResourceClient c, context.Context ctx, @string name, ж<unstructured.Unstructured> obj, metav1.ApplyOptions opts) {
    return c.Apply(ctx, name, obj, opts, "status");
}

internal static error validateNamespaceWithOptionalName(@string @namespace, params ꓸꓸꓸstring nameʗp) {
    var name = nameʗp.sslice();

    {
        var msgs = Δrest.IsValidPathSegmentName(@namespace); if (len(msgs) != 0) {
            return fmt.Errorf("invalid namespace %q: %v"u8, @namespace, msgs);
        }
    }
    if (len(name) > 1) {
        throw panic("Invalid number of names");
    } else if (len(name) == 1) {
        var msgs = Δrest.IsValidPathSegmentName(name[0]); if (len(msgs) != 0) {
            return fmt.Errorf("invalid resource name %q: %v"u8, name[0], msgs);
        }
    }
    return default;
}

internal static slice<@string> makeURLSegments⁔(/*this*/ ref dynamicResourceClient c, @string name) {
    var url = slice<@string>([]);
    if (len(c.resource.Group) == 0) {
        url = append(url, (@string)"api");
    } else {
        url = append(url, (@string)"apis", c.resource.Group);
    }
    url = append(url, c.resource.Version);

    if (len(c.@namespace) > 0) {
        url = append(url, (@string)"namespaces", c.@namespace);
    }
    url = append(url, c.resource.Resource);

    if (len(name) > 0) {
        url = append(url, name);
    }

    return url;
}

} // end dynamic_package
