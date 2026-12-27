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

using fmt = fmt_package;
using strings = strings_package;
using sync = sync_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using scalescheme = global::go.k8s.io.client_go.scale.scheme_package;
using scaleappsint = global::go.k8s.io.client_go.scale.scheme.appsint_package;
using scaleappsv1beta1 = global::go.k8s.io.client_go.scale.scheme.appsv1beta1_package;
using scaleappsv1beta2 = global::go.k8s.io.client_go.scale.scheme.appsv1beta2_package;
using scaleautoscaling = global::go.k8s.io.client_go.scale.scheme.autoscalingv1_package;
using scaleextint = global::go.k8s.io.client_go.scale.scheme.extensionsint_package;
using scaleext = global::go.k8s.io.client_go.scale.scheme.extensionsv1beta1_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class scale_package {

partial interface PreferredResourceMapper {
    (schema.GroupVersionResource preferredResource, error err) ResourceFor(schema.GroupVersionResource resource);
}

internal static PreferredResourceMapper _ᴛ1ʗ = meta_RESTMapperᴠPreferredResourceMapper.ᐧFrom(((meta.RESTMapper)default));

partial interface ScaleKindResolver {
    (schema.GroupVersionKind scaleVersion, error err) ScaleForResource(schema.GroupVersionResource resource);
}

partial struct discoveryScaleResolver {
    internal discovery.ServerResourcesInterface discoveryClient;
}

internal static (schema.GroupVersionKind scaleVersion, error err) ScaleForResource⁔(/*this*/ ref discoveryScaleResolver r, schema.GroupVersionResource inputRes) {
    error err = default;

    var evalᴛ1 = inputRes.GroupVersion();
    var evalᴛ2 = evalᴛ1.String();
    (var groupVerResources, err) = r.discoveryClient.ServerResourcesForGroupVersion(evalᴛ2);
    if (err != nil) {
        return (new schema.GroupVersionKind(), fmt.Errorf("unable to fetch discovery information for %s: %v"u8, inputRes.String(), err));
    }

    foreach (var (_, resource) in range(groupVerResources.APIResources)) {
        var resourceParts = strings.SplitN(resource.Name, "/", 2);
        if (len(resourceParts) != 2 || resourceParts[0] != inputRes.Resource || resourceParts[1] != "scale") {
            continue;
        }

        var scaleGV = inputRes.GroupVersion();
        if (resource.Group != ""u8 && resource.Version != ""u8) {
            scaleGV = new schema.GroupVersion(
                Group: resource.Group,
                Version: resource.Version
            );
        }

        return (scaleGV.WithKind(resource.Kind), default);
    }

    return (new schema.GroupVersionKind(), fmt.Errorf("could not find scale subresource for %s in discovery information"u8, inputRes.String()));
}

partial struct cachedScaleKindResolver {
    internal ScaleKindResolver @base;
    internal map<schema.GroupVersionResource, schema.GroupVersionKind> cache;
    internal sync.RWMutex mu;
}

internal static (schema.GroupVersionKind, error) ScaleForResource⁔(/*this*/ ж<cachedScaleKindResolver> Ꮡr, schema.GroupVersionResource resource) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡmu.RLock();
    var (gvk, isCached) = r.cache[resource, ꟷ];
    Ꮡr.Ꮡmu.RUnlock();
    if (isCached) {
        return (gvk, default);
    }

    (gvk, var err) = r.@base.ScaleForResource(resource);
    if (err != nil) {
        return (new schema.GroupVersionKind(), err);
    }

    Ꮡr.Ꮡmu.Lock();
    /* defer r.mu.Unlock() */ ᒐd1 = true;
    r.cache[resource] = gvk;

    return (gvk, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.Ꮡmu.Unlock(); ᒐ.Run(); } }

public static ScaleKindResolver NewDiscoveryScaleKindResolver(discovery.ServerResourcesInterface client) {
    var @base = Ꮡ(new discoveryScaleResolver(
        discoveryClient: client
    ));

    return new cachedScaleKindResolverжScaleKindResolver(Ꮡ(new cachedScaleKindResolver(
        @base: new discoveryScaleResolverжScaleKindResolver(@base),
        cache: new map<schema.GroupVersionResource, schema.GroupVersionKind>()
    )));
}

partial struct ScaleConverter {
    internal ж<runtime.Scheme> scheme;
    internal serializer.CodecFactory codecs;
    internal runtime.GroupVersioner internalVersioner;
}

public static partial ж<ScaleConverter> NewScaleConverter() {
    var scheme = runtime.NewScheme();
    utilruntime.Must(scaleautoscaling.AddToScheme(scheme));
    utilruntime.Must(scalescheme.AddToScheme(scheme));
    utilruntime.Must(scaleext.AddToScheme(scheme));
    utilruntime.Must(scaleextint.AddToScheme(scheme));
    utilruntime.Must(scaleappsint.AddToScheme(scheme));
    utilruntime.Must(scaleappsv1beta1.AddToScheme(scheme));
    utilruntime.Must(scaleappsv1beta2.AddToScheme(scheme));

    return Ꮡ(new ScaleConverter(
        scheme: scheme,
        codecs: serializer.NewCodecFactory(scheme),
        internalVersioner: runtime.NewMultiGroupVersioner(
            scalescheme.SchemeGroupVersion,
            new schema.GroupKind(Group: scaleext.GroupName, Kind: "Scale"),
            new schema.GroupKind(Group: scaleautoscaling.GroupName, Kind: "Scale"),
            new schema.GroupKind(Group: scaleappsv1beta1.GroupName, Kind: "Scale"),
            new schema.GroupKind(Group: scaleappsv1beta2.GroupName, Kind: "Scale"))
    ));
}

internal static ж<runtime.Scheme> Scheme⁔(/*this*/ ref ScaleConverter c) {
    return c.scheme;
}

internal static serializer.CodecFactory Codecs⁔(/*this*/ ref ScaleConverter c) {
    return c.codecs;
}

internal static slice<schema.GroupVersion> ScaleVersions⁔(/*this*/ ref ScaleConverter c) {
    return [
        scaleautoscaling.SchemeGroupVersion,
        scalescheme.SchemeGroupVersion,
        scaleext.SchemeGroupVersion,
        scaleextint.SchemeGroupVersion,
        scaleappsint.SchemeGroupVersion,
        scaleappsv1beta1.SchemeGroupVersion,
        scaleappsv1beta2.SchemeGroupVersion
    ];
}

internal static (runtime.Object, error) ConvertToVersion⁔(/*this*/ ref ScaleConverter c, runtime.Object @in, schema.GroupVersion outVersion) {
    var (scaleInt, err) = c.scheme.ConvertToVersion(@in, c.internalVersioner);
    if (err != nil) {
        return (default, err);
    }

    return c.scheme.ConvertToVersion(scaleInt, new schema_GroupVersionᴠGroupVersioner(outVersion));
}

} // end scale_package
