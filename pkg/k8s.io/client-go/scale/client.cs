/*
Copyright 2017 The Kubernetes Authors.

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
using autoscaling = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using dynamic = global::go.k8s.io.client_go.dynamic_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using Δrest = global::go.k8s.io.client_go.rest_package;

partial class scale_package {

internal static ж<ScaleConverter> scaleConverter = NewScaleConverter();
internal static serializer.CodecFactory codecs = serializer.NewCodecFactory(scaleConverter.Scheme());
internal static ж<runtime.Scheme> parameterScheme = runtime.NewScheme();
internal static runtime.ParameterCodec dynamicParameterCodec = runtime.NewParameterCodec(parameterScheme);

internal static schema.GroupVersion versionV1 = new schema.GroupVersion(Version: "v1");

internal static void init() {
    metav1.AddToGroupVersion(parameterScheme, versionV1);
}

partial struct scaleClient {
    internal PreferredResourceMapper mapper;
    internal dynamic.APIPathResolverFunc apiPathResolverFunc;
    internal ScaleKindResolver scaleKindResolver;
    internal restclient.Interface clientBase;
}

public static (ScalesGetter, error) NewForConfig(ж<restclient.Config> Ꮡcfg, PreferredResourceMapper mapper, dynamic.APIPathResolverFunc resolver, ScaleKindResolver scaleKindResolver) {
    ref var cfg = ref Ꮡcfg.DerefOrNull();

    cfg.GroupVersion = Ꮡ(new schema.GroupVersion());

    cfg.NegotiatedSerializer = codecs.WithoutConversion();
    if (len(cfg.UserAgent) == 0) {
        cfg.UserAgent = restclient.DefaultKubernetesUserAgent();
    }

    var (client, err) = restclient.RESTClientFor(Ꮡcfg);
    if (err != nil) {
        return (default, err);
    }

    return (New(new restclient.RESTClientжInterface(client), mapper, resolver, scaleKindResolver), default);
}

public static ScalesGetter New(restclient.Interface baseClient, PreferredResourceMapper mapper, dynamic.APIPathResolverFunc resolver, ScaleKindResolver scaleKindResolver) {
    return new scaleClientжScalesGetter(Ꮡ(new scaleClient(
        mapper: mapper,

        apiPathResolverFunc: resolver,
        scaleKindResolver: scaleKindResolver,
        clientBase: baseClient
    )));
}

internal static partial @string apiPathFor⁔(/*this*/ ref scaleClient c, schema.GroupVersion groupVer) {
    @string apiPath = c.apiPathResolverFunc(groupVer.WithKind(""));
    if (apiPath == ""u8) {
        apiPath = "/api";
    }

    return restclient.DefaultVersionedAPIPath(apiPath, groupVer);
}

internal static partial (@string, schema.GroupVersionResource, error) pathAndVersionFor⁔(/*this*/ ref scaleClient c, schema.GroupResource resource) {
    var evalᴛ1 = resource.WithVersion("");
    var (gvr, err) = c.mapper.ResourceFor(evalᴛ1);
    if (err != nil) {
        return ("", gvr, fmt.Errorf("unable to get full preferred group-version-resource for %s: %v"u8, resource.String(), err));
    }

    var groupVer = gvr.GroupVersion();

    return (c.apiPathFor(groupVer), gvr, default);
}

partial struct namespacedScaleClient {
    internal ж<scaleClient> client;
    internal @string @namespace;
}

internal static (ж<autoscaling.Scale>, error) convertToScale(ж<restclient.Result> result) {
    var (scaleBytes, err) = result.Raw();
    if (err != nil) {
        return (default, err);
    }
    var evalᴛ1 = scaleConverter.ScaleVersions();
    var decoder = scaleConverter.codecs.UniversalDecoder(evalᴛ1.ꓸꓸꓸ);
    (var rawScaleObj, err) = runtime.Decode(decoder, scaleBytes);
    if (err != nil) {
        return (default, err);
    }

    (var scaleObj, err) = scaleConverter.ConvertToVersion(rawScaleObj, autoscaling.SchemeGroupVersion);
    if (err != nil) {
        return (default, fmt.Errorf("received an object from a /scale endpoint which was not convertible to autoscaling Scale: %v"u8, err));
    }

    return (scaleObj._<ж<autoscaling.Scale>>(), default);
}

internal static ScaleInterface Scales⁔(/*this*/ ж<scaleClient> Ꮡc, @string @namespace) {
    return new namespacedScaleClientжScaleInterface(Ꮡ(new namespacedScaleClient(
        client: Ꮡc,
        @namespace: @namespace
    )));
}

internal static partial (ж<autoscaling.Scale>, error) Get⁔(/*this*/ ref namespacedScaleClient c, context.Context ctx, schema.GroupResource resource, @string name, metav1.GetOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var (path, gvr, err) = c.client.pathAndVersionFor(resource);
    if (err != nil) {
        return (default, fmt.Errorf("unable to get client for %s: %v"u8, resource.String(), err));
    }

    ref var result = ref heap<restclient.Result>(c.client.clientBase.Get().AbsPath(path).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(gvr.Resource).Name(name).SubResource("scale").SpecificallyVersionedParams(new metav1.GetOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Do(ctx), out var Ꮡresult);
    var errΔ1 = result.Error(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    return convertToScale(Ꮡresult);
}

internal static partial (ж<autoscaling.Scale>, error) Update⁔(/*this*/ ref namespacedScaleClient c, context.Context ctx, schema.GroupResource resource, ж<autoscaling.Scale> Ꮡscale, metav1.UpdateOptions optsʗp) {
    ref var scale = ref Ꮡscale.DerefOrNull();
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var (path, gvr, err) = c.client.pathAndVersionFor(resource);
    if (err != nil) {
        return (default, fmt.Errorf("unable to get client for %s: %v"u8, resource.String(), err));
    }

    (var desiredGVK, err) = c.client.scaleKindResolver.ScaleForResource(gvr);
    if (err != nil) {
        return (default, fmt.Errorf("could not find proper group-version for scale subresource of %s: %v"u8, gvr.String(), err));
    }

    var evalᴛ1 = desiredGVK.GroupVersion();
    (var scaleUpdate, err) = scaleConverter.ConvertToVersion(new autoscaling.ScaleжObject(Ꮡscale), evalᴛ1);
    if (err != nil) {
        return (default, fmt.Errorf("could not convert scale update to external Scale: %v"u8, err));
    }
    var evalᴛ2 = desiredGVK.GroupVersion();
    var encoder = scaleConverter.codecs.LegacyCodec(evalᴛ2);
    (var scaleUpdateBytes, err) = runtime.Encode(encoder, scaleUpdate);
    if (err != nil) {
        return (default, fmt.Errorf("could not encode scale update to external Scale: %v"u8, err));
    }

    ref var result = ref heap<restclient.Result>(c.client.clientBase.Put().AbsPath(path).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(gvr.Resource).Name(scale.Name).SubResource("scale").SpecificallyVersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Body(scaleUpdateBytes).Do(ctx), out var Ꮡresult);
    var errΔ1 = result.Error(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    return convertToScale(Ꮡresult);
}

internal static partial (ж<autoscaling.Scale>, error) Patch⁔(/*this*/ ref namespacedScaleClient c, context.Context ctx, schema.GroupVersionResource gvr, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions optsʗp) {
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    var groupVersion = gvr.GroupVersion();
    ref var result = ref heap<restclient.Result>(c.client.clientBase.Patch(pt).AbsPath(c.client.apiPathFor(groupVersion)).NamespaceIfScoped(c.@namespace, c.@namespace != ""u8).Resource(gvr.Resource).Name(name).SubResource("scale").SpecificallyVersionedParams(new metav1.PatchOptionsжObject(Ꮡopts), dynamicParameterCodec, versionV1).Body(data).Do(ctx), out var Ꮡresult);
    var err = result.Error(); if (err != nil) {
        return (default, err);
    }

    return convertToScale(Ꮡresult);
}

} // end scale_package
