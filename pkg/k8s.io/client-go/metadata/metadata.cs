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
using json = encoding.json_package;
using fmt = fmt_package;
using http = net.http_package;
using time = time_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using metainternalversionscheme = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion.scheme_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using encoding;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using net;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class metadata_package {

internal static ж<runtime.Scheme> deleteScheme = runtime.NewScheme();
internal static ж<runtime.Scheme> parameterScheme = runtime.NewScheme();
internal static serializer.CodecFactory deleteOptionsCodec = serializer.NewCodecFactory(deleteScheme);
internal static runtime.ParameterCodec dynamicParameterCodec = runtime.NewParameterCodec(parameterScheme);

internal static schema.GroupVersion versionV1 = new schema.GroupVersion(Version: "v1");

internal static void init() {
    metav1.AddToGroupVersion(parameterScheme, versionV1);
    metav1.AddToGroupVersion(deleteScheme, versionV1);
}

partial struct Client {
    internal ж<Δrest.RESTClient> client;
}

internal static Interface _ᴛ1ʗ = new ClientжInterface(Ꮡ(new Client()));

public static ж<Δrest.Config> ConfigFor(ж<Δrest.Config> inConfig) {
    var config = Δrest.CopyConfig(inConfig);
    config.AcceptContentTypes = "application/vnd.kubernetes.protobuf,application/json";
    config.ContentType = "application/vnd.kubernetes.protobuf";
    config.NegotiatedSerializer = metainternalversionscheme.Codecs.WithoutConversion();
    if (config.UserAgent == ""u8) {
        config.UserAgent = Δrest.DefaultKubernetesUserAgent();
    }
    return config;
}

public static Interface NewForConfigOrDie(ж<Δrest.Config> c) {
    var (ret, err) = NewForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return ret;
}

public static (Interface, error) NewForConfig(ж<Δrest.Config> inConfig) {
    var config = ConfigFor(inConfig);

    var (httpClient, err) = Δrest.HTTPClientFor(config);
    if (err != nil) {
        return (default, err);
    }
    return NewForConfigAndClient(config, httpClient);
}

public static (Interface, error) NewForConfigAndClient(ж<Δrest.Config> inConfig, ж<http.Client> h) {
    var config = ConfigFor(inConfig);
    config.GroupVersion = Ꮡ(new schema.GroupVersion());
    config.APIPath = "/this-value-should-never-be-sent";

    var (restClient, err) = Δrest.RESTClientForConfigAndClient(config, h);
    if (err != nil) {
        return (default, err);
    }

    return (new ClientжInterface(Ꮡ(new Client(client: restClient))), default);
}

partial struct client {
    internal ж<Client> Δclient;
    internal @string @namespace;
    internal schema.GroupVersionResource resource;
}

internal static Getter Resource⁔(/*this*/ ж<Client> Ꮡc, schema.GroupVersionResource resource) {
    return new clientжGetter(Ꮡ(new client(Δclient: Ꮡc, resource: resource)));
}

internal static ResourceInterface Namespace⁔(/*this*/ ref client c, @string ns) {
    ref var ret = ref heap<client>(c, out var Ꮡret);
    ret.@namespace = ns;
    return new clientжResourceInterface(Ꮡret);
}

internal static error Delete⁔(/*this*/ ref client c, context.Context ctx, @string name, metav1.DeleteOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    if (len(name) == 0) {
        return fmt.Errorf("name is required"u8);
    }
    var (deleteOptionsByte, err) = runtime.Encode(deleteOptionsCodec.LegacyCodec(new schema.GroupVersion(Version: "v1")), new metav1.DeleteOptionsжObject(Ꮡopts));
    if (err != nil) {
        return err;
    }

    var result = c.Δclient.client.Delete().AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).SetHeader("Content-Type", runtime.ContentTypeJSON).Body(deleteOptionsByte).Do(ctx);
    return result.Error();
}

internal static error DeleteCollection⁔(/*this*/ ref client c, context.Context ctx, metav1.DeleteOptions optsʗp, metav1.ListOptions listOptionsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);
    ref var listOptions = ref heap(listOptionsʗp, out var ᏑlistOptions);

    var (deleteOptionsByte, err) = runtime.Encode(deleteOptionsCodec.LegacyCodec(new schema.GroupVersion(Version: "v1")), new metav1.DeleteOptionsжObject(Ꮡopts));
    if (err != nil) {
        return err;
    }

    var result = c.Δclient.client.Delete().AbsPath(c.makeURLSegments("").ꓸꓸꓸ).SetHeader("Content-Type", runtime.ContentTypeJSON).Body(deleteOptionsByte).SpecificallyVersionedParams(new metav1.ListOptionsжObject(ᏑlistOptions), dynamicParameterCodec, versionV1).Do(ctx);
    return result.Error();
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static (ж<metav1.PartialObjectMetadata>, error) Get⁔(/*this*/ ref client c, context.Context ctx, @string name, metav1.GetOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    var result = c.Δclient.client.Get().AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).SetHeader("Accept", "application/vnd.kubernetes.protobuf;as=PartialObjectMetadata;g=meta.k8s.io;v=v1,application/json;as=PartialObjectMetadata;g=meta.k8s.io;v=v1,application/json").SpecificallyVersionedParams(new metav1.GetOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx);
    var errΔ1 = result.Error(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (obj, err) = result.Get();
    if (runtime.IsNotRegisteredError(err)) {
        klog.FromContext(ctx).V(5).Info("Could not retrieve PartialObjectMetadata", errˢ, err);
        var (rawBytes, errΔ2) = result.Raw();
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        ref var partialΔ1 = ref heap(new metav1.PartialObjectMetadata(), out var ᏑpartialΔ1);
        var errΔ3 = json.Unmarshal(rawBytes, ᏑpartialΔ1); if (errΔ3 != nil) {
            return (default, fmt.Errorf("unable to decode returned object as PartialObjectMetadata: %v"u8, errΔ3));
        }
        if (!isLikelyObjectMetadata(ᏑpartialΔ1)) {
            return (default, fmt.Errorf("object does not appear to match the ObjectMeta schema: %#v"u8, partialΔ1));
        }
        partialΔ1.TypeMeta = new metav1.TypeMeta();
        return (ᏑpartialΔ1, default);
    }
    if (err != nil) {
        return (default, err);
    }
    var (partial, ok) = obj._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected object, expected PartialObjectMetadata but got %T"u8, obj));
    }
    return (partial, default);
}

internal static (ж<metav1.PartialObjectMetadataList>, error) List⁔(/*this*/ ref client c, context.Context ctx, metav1.ListOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var result = c.Δclient.client.Get().AbsPath(c.makeURLSegments("").ꓸꓸꓸ).SetHeader("Accept", "application/vnd.kubernetes.protobuf;as=PartialObjectMetadataList;g=meta.k8s.io;v=v1,application/json;as=PartialObjectMetadataList;g=meta.k8s.io;v=v1,application/json").SpecificallyVersionedParams(new metav1.ListOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx);
    var errΔ1 = result.Error(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (obj, err) = result.Get();
    if (runtime.IsNotRegisteredError(err)) {
        klog.FromContext(ctx).V(5).Info("Could not retrieve PartialObjectMetadataList", errˢ, err);
        var (rawBytes, errΔ2) = result.Raw();
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        ref var partialΔ1 = ref heap(new metav1.PartialObjectMetadataList(), out var ᏑpartialΔ1);
        var errΔ3 = json.Unmarshal(rawBytes, ᏑpartialΔ1); if (errΔ3 != nil) {
            return (default, fmt.Errorf("unable to decode returned object as PartialObjectMetadataList: %v"u8, errΔ3));
        }
        partialΔ1.TypeMeta = new metav1.TypeMeta();
        return (ᏑpartialΔ1, default);
    }
    if (err != nil) {
        return (default, err);
    }
    var (partial, ok) = obj._<ж<metav1.PartialObjectMetadataList>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected object, expected PartialObjectMetadata but got %T"u8, obj));
    }
    return (partial, default);
}

internal static (watch.Interface, error) Watch⁔(/*this*/ ref client c, context.Context ctx, metav1.ListOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    time.Duration timeout = default;
    if (opts.TimeoutSeconds != nil) {
        timeout = ((time.Duration)(opts.TimeoutSeconds.Value)) * time.Second;
    }
    opts.Watch = true;
    return c.Δclient.client.Get().AbsPath(c.makeURLSegments("").ꓸꓸꓸ).SetHeader("Accept", "application/vnd.kubernetes.protobuf;as=PartialObjectMetadata;g=meta.k8s.io;v=v1,application/json;as=PartialObjectMetadata;g=meta.k8s.io;v=v1,application/json").SpecificallyVersionedParams(new metav1.ListOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Timeout(timeout).Watch(ctx);
}

internal static (ж<metav1.PartialObjectMetadata>, error) Patch⁔(/*this*/ ref client c, context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp, params ꓸꓸꓸstring subresourcesʗp) {
    var subresources = subresourcesʗp.sslice();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    if (len(name) == 0) {
        return (default, fmt.Errorf("name is required"u8));
    }
    var result = c.Δclient.client.Patch(pt).AbsPath(appendꓸꓸꓸ(c.makeURLSegments(name), subresources).ꓸꓸꓸ).Body(data).SetHeader("Accept", "application/vnd.kubernetes.protobuf;as=PartialObjectMetadata;g=meta.k8s.io;v=v1,application/json;as=PartialObjectMetadata;g=meta.k8s.io;v=v1,application/json").SpecificallyVersionedParams(new metav1.PatchOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx);
    var errΔ1 = result.Error(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (obj, err) = result.Get();
    if (runtime.IsNotRegisteredError(err)) {
        var (rawBytes, errΔ2) = result.Raw();
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        ref var partialΔ1 = ref heap(new metav1.PartialObjectMetadata(), out var ᏑpartialΔ1);
        var errΔ3 = json.Unmarshal(rawBytes, ᏑpartialΔ1); if (errΔ3 != nil) {
            return (default, fmt.Errorf("unable to decode returned object as PartialObjectMetadata: %v"u8, errΔ3));
        }
        if (!isLikelyObjectMetadata(ᏑpartialΔ1)) {
            return (default, fmt.Errorf("object does not appear to match the ObjectMeta schema"u8));
        }
        partialΔ1.TypeMeta = new metav1.TypeMeta();
        return (ᏑpartialΔ1, default);
    }
    if (err != nil) {
        return (default, err);
    }
    var (partial, ok) = obj._<ж<metav1.PartialObjectMetadata>>(ᐧ);
    if (!ok) {
        return (default, fmt.Errorf("unexpected object, expected PartialObjectMetadata but got %T"u8, obj));
    }
    return (partial, default);
}

internal static slice<@string> makeURLSegments⁔(/*this*/ ref client c, @string name) {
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

internal static bool isLikelyObjectMetadata(ж<metav1.PartialObjectMetadata> Ꮡmeta) {
    ref var meta = ref Ꮡmeta.DerefOrNull();

    return len(meta.UID) > 0 || !Ꮡmeta.of(metav1.PartialObjectMetadata.ᏑCreationTimestamp).IsZero() || len(meta.Name) > 0 || len(meta.GenerateName) > 0;
}

} // end metadata_package
