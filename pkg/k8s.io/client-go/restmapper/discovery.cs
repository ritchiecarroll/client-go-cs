/*
Copyright 2016 The Kubernetes Authors.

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
using strings = strings_package;
using sync = sync_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class restmapper_package {

partial struct APIGroupResources {
    public metav1.APIGroup Group;
    public map<@string, slice<metav1.APIResource>> VersionedResources;
}

public static meta.RESTMapper NewDiscoveryRESTMapper(slice<ж<APIGroupResources>> groupResources) {
    var (mappers, resourcePriority, kindPriority) = newDiscoveryRESTMapper(groupResources);
    var multiMapper = new meta.MultiRESTMapper(len(mappers));
    foreach (var (i, m) in range(mappers)) {
        multiMapper[i] = new meta.DefaultRESTMapperжRESTMapper(m);
    }
    return new meta.PriorityRESTMapperжRESTMapper(Ꮡ(new meta.PriorityRESTMapper(
        Delegate: new meta_MultiRESTMapperᴠRESTMapper(multiMapper),
        ResourcePriority: resourcePriority,
        KindPriority: kindPriority
    )));
}

public static meta.RESTMapperWithContext NewDiscoveryRESTMapperWithContext(slice<ж<APIGroupResources>> groupResources) {
    var (mappers, resourcePriority, kindPriority) = newDiscoveryRESTMapper(groupResources);
    var multiMapper = new meta.MultiRESTMapperWithContext(len(mappers));
    foreach (var (i, m) in range(mappers)) {
        multiMapper[i] = new meta.DefaultRESTMapperжRESTMapperWithContext(m);
    }
    return new meta.PriorityRESTMapperWithContextжRESTMapperWithContext(Ꮡ(new meta.PriorityRESTMapperWithContext(
        Delegate: new meta_MultiRESTMapperWithContextᴠRESTMapperWithContext(multiMapper),
        ResourcePriority: resourcePriority,
        KindPriority: kindPriority
    )));
}

internal static (slice<ж<meta.DefaultRESTMapper>>, slice<schema.GroupVersionResource>, slice<schema.GroupVersionKind>) newDiscoveryRESTMapper(slice<ж<APIGroupResources>> groupResources) {
    slice<ж<meta.DefaultRESTMapper>> unionMapper = default;

    slice<@string> groupPriority = default;
    var resourcePriority = slice<schema.GroupVersionResource>([new(Group: "", Version: "v1", Resource: meta.AnyResource)]);
    var kindPriority = slice<schema.GroupVersionKind>([new(Group: "", Version: "v1", Kind: meta.AnyKind)]);

    foreach (var (_, group) in range(groupResources)) {
        groupPriority = append(groupPriority, group.Group.Name);

        if (len(group.Group.PreferredVersion.Version) != 0) {
            @string preferred = group.Group.PreferredVersion.Version;
            var (_, ok) = group.VersionedResources[preferred, ꟷ]; if (ok) {
                resourcePriority = append(resourcePriority, new schema.GroupVersionResource(
                    Group: group.Group.Name,
                    Version: group.Group.PreferredVersion.Version,
                    Resource: meta.AnyResource
                ));

                kindPriority = append(kindPriority, new schema.GroupVersionKind(
                    Group: group.Group.Name,
                    Version: group.Group.PreferredVersion.Version,
                    Kind: meta.AnyKind
                ));
            }
        }

        foreach (var (_, discoveryVersion) in range(group.Group.Versions)) {
            var (resources, ok) = group.VersionedResources[discoveryVersion.Version, ꟷ];
            if (!ok) {
                continue;
            }

            if (discoveryVersion.Version != group.Group.PreferredVersion.Version) {
                resourcePriority = append(resourcePriority, new schema.GroupVersionResource(
                    Group: group.Group.Name,
                    Version: discoveryVersion.Version,
                    Resource: meta.AnyResource
                ));

                kindPriority = append(kindPriority, new schema.GroupVersionKind(
                    Group: group.Group.Name,
                    Version: discoveryVersion.Version,
                    Kind: meta.AnyKind
                ));
            }

            var gv = new schema.GroupVersion(Group: group.Group.Name, Version: discoveryVersion.Version);
            var versionMapper = meta.NewDefaultRESTMapper([gv]);

            foreach (var (_, resource) in range(resources)) {
                var scope = meta.RESTScopeNamespace;
                if (!resource.Namespaced) {
                    scope = meta.RESTScopeRoot;
                }

                if (strings.Contains(resource.Name, "/")) {
                    continue;
                }

                var plural = gv.WithResource(resource.Name);
                var singular = gv.WithResource(resource.SingularName);
                if (len(resource.SingularName) == 0) {
                    (_, singular) = meta.UnsafeGuessKindToResource(gv.WithKind(resource.Kind));
                }

                versionMapper.AddSpecific(gv.WithKind(strings.ToLower(resource.Kind)), plural, singular, new meta_restScopeжRESTScope(scope));
                versionMapper.AddSpecific(gv.WithKind(resource.Kind), plural, singular, new meta_restScopeжRESTScope(scope));
                versionMapper.Add(gv.WithKind(resource.Kind + "List"u8), new meta_restScopeжRESTScope(scope));
            }
            versionMapper.Add(gv.WithKind("List"), new meta_restScopeжRESTScope(meta.RESTScopeRoot));
            unionMapper = append(unionMapper, versionMapper);
        }
    }

    foreach (var (_, group) in range(groupPriority)) {
        resourcePriority = append(resourcePriority, new schema.GroupVersionResource(
            Group: group,
            Version: meta.AnyVersion,
            Resource: meta.AnyResource
        ));
        kindPriority = append(kindPriority, new schema.GroupVersionKind(
            Group: group,
            Version: meta.AnyVersion,
            Kind: meta.AnyKind
        ));
    }

    return (unionMapper, resourcePriority, kindPriority);
}

public static (slice<ж<APIGroupResources>>, error) GetAPIGroupResources(discovery.DiscoveryInterface cl) {
    return GetAPIGroupResourcesWithContext(context.Background(), discovery.ToDiscoveryInterfaceWithContext(cl));
}

public static (slice<ж<APIGroupResources>>, error) GetAPIGroupResourcesWithContext(context.Context ctx, discovery.DiscoveryInterfaceWithContext cl) {
    var (gs, rs, err) = cl.ServerGroupsAndResourcesWithContext(ctx);
    if (rs == nil || gs == nil) {
        return (default, err);
    }
    var rsm = new map<@string, ж<metav1.APIResourceList>>{};
    foreach (var (_, r) in range(rs)) {
        rsm[r.GroupVersion] = r;
    }

    slice<ж<APIGroupResources>> result = default;
    foreach (var (_, group) in range(gs)) {
        var groupResources = Ꮡ(new APIGroupResources(
            Group: group.Value,
            VersionedResources: new map<@string, slice<metav1.APIResource>>()
        ));
        foreach (var (_, version) in range(group.Versions)) {
            var (resources, ok) = rsm[version.GroupVersion, ꟷ];
            if (!ok) {
                continue;
            }
            groupResources.VersionedResources[version.Version] = resources.APIResources;
        }
        result = append(result, groupResources);
    }
    return (result, default);
}

partial struct DeferredDiscoveryRESTMapper {
    internal sync.Mutex initMu;
    internal meta.RESTMapperWithContext @delegate;
    internal discovery.CachedDiscoveryInterfaceWithContext cl;
}

internal static meta.ResettableRESTMapper _ᴛ5ʗ = new DeferredDiscoveryRESTMapperжResettableRESTMapper(Ꮡ(new DeferredDiscoveryRESTMapper()));
internal static meta.ResettableRESTMapperWithContext _ᴛ6ʗ = new DeferredDiscoveryRESTMapperжResettableRESTMapperWithContext(Ꮡ(new DeferredDiscoveryRESTMapper()));
internal static fmt.Stringer _ᴛ7ʗ = new DeferredDiscoveryRESTMapperжStringer(Ꮡ(new DeferredDiscoveryRESTMapper()));

public static ж<DeferredDiscoveryRESTMapper> NewDeferredDiscoveryRESTMapper(discovery.CachedDiscoveryInterface cl) {
    return Ꮡ(new DeferredDiscoveryRESTMapper(
        cl: discovery.ToCachedDiscoveryInterfaceWithContext(cl)
    ));
}

public static ж<DeferredDiscoveryRESTMapper> NewDeferredDiscoveryRESTMapperWithContext(discovery.CachedDiscoveryInterfaceWithContext cl) {
    return Ꮡ(new DeferredDiscoveryRESTMapper(
        cl: cl
    ));
}

internal static (meta.RESTMapperWithContext, error) getDelegate⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    d.initMu.Lock();
    /* defer d.initMu.Unlock() */ ᒐd1 = true;

    if (d.@delegate != nil) {
        return (d.@delegate, default);
    }

    var (groupResources, err) = GetAPIGroupResourcesWithContext(ctx, d.cl);
    if (err != nil) {
        return (default, err);
    }

    d.@delegate = NewDiscoveryRESTMapperWithContext(groupResources);
    return (d.@delegate, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.DerefOrNull().initMu.Unlock(); ᒐ.Run(); } }

internal static void Reset⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd) {
    Ꮡd.ResetWithContext(context.Background());
}

internal static void ResetWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    klog.FromContext(ctx).V(5).Info("Invalidating discovery information");

    d.initMu.Lock();
    /* defer d.initMu.Unlock() */ ᒐd1 = true;

    d.cl.InvalidateWithContext(ctx);
    d.@delegate = default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡd.DerefOrNull().initMu.Unlock(); ᒐ.Run(); } }

internal static partial (schema.GroupVersionKind gvk, error err) KindFor⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource resource) {
    return Ꮡd.KindForWithContext(context.Background(), resource);
}

internal static partial (schema.GroupVersionKind gvk, error err) KindForWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource resource) {
    schema.GroupVersionKind gvk = default;
    error err = default;
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (new schema.GroupVersionKind(), err);
    }
    (gvk, err) = del.KindForWithContext(ctx, resource);
    if (err != nil && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (gvk, err) = Ꮡd.KindForWithContext(ctx, resource);
    }
    return (gvk, err);
}

internal static partial (slice<schema.GroupVersionKind> gvks, error err) KindsFor⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource resource) {
    return Ꮡd.KindsForWithContext(context.Background(), resource);
}

internal static partial (slice<schema.GroupVersionKind> gvks, error err) KindsForWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource resource) {
    slice<schema.GroupVersionKind> gvks = default;
    error err = default;
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (default, err);
    }
    (gvks, err) = del.KindsForWithContext(ctx, resource);
    if (len(gvks) == 0 && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (gvks, err) = Ꮡd.KindsForWithContext(ctx, resource);
    }
    return (gvks, err);
}

internal static partial (schema.GroupVersionResource gvr, error err) ResourceFor⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource input) {
    return Ꮡd.ResourceForWithContext(context.Background(), input);
}

internal static partial (schema.GroupVersionResource gvr, error err) ResourceForWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource input) {
    schema.GroupVersionResource gvr = default;
    error err = default;
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (new schema.GroupVersionResource(), err);
    }
    (gvr, err) = del.ResourceForWithContext(ctx, input);
    if (err != nil && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (gvr, err) = Ꮡd.ResourceForWithContext(ctx, input);
    }
    return (gvr, err);
}

internal static partial (slice<schema.GroupVersionResource> gvrs, error err) ResourcesFor⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupVersionResource input) {
    return Ꮡd.ResourcesForWithContext(context.Background(), input);
}

internal static partial (slice<schema.GroupVersionResource> gvrs, error err) ResourcesForWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupVersionResource input) {
    slice<schema.GroupVersionResource> gvrs = default;
    error err = default;
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (default, err);
    }
    (gvrs, err) = del.ResourcesForWithContext(ctx, input);
    if (len(gvrs) == 0 && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (gvrs, err) = Ꮡd.ResourcesForWithContext(ctx, input);
    }
    return (gvrs, err);
}

internal static partial (ж<meta.RESTMapping> m, error err) RESTMapping⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return Ꮡd.RESTMappingWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static partial (ж<meta.RESTMapping> m, error err) RESTMappingWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    ж<meta.RESTMapping> m = default;
    error err = default;
    var versions = versionsʗp.slice();
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (default, err);
    }
    (m, err) = del.RESTMappingWithContext(ctx, gk, versions.ꓸꓸꓸ);
    if (err != nil && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (m, err) = Ꮡd.RESTMappingWithContext(ctx, gk, versions.ꓸꓸꓸ);
    }
    return (m, err);
}

internal static partial (slice<ж<meta.RESTMapping>> ms, error err) RESTMappings⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return Ꮡd.RESTMappingsWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static partial (slice<ж<meta.RESTMapping>> ms, error err) RESTMappingsWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    slice<ж<meta.RESTMapping>> ms = default;
    error err = default;
    var versions = versionsʗp.slice();
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (default, err);
    }
    (ms, err) = del.RESTMappingsWithContext(ctx, gk, versions.ꓸꓸꓸ);
    if (len(ms) == 0 && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (ms, err) = Ꮡd.RESTMappingsWithContext(ctx, gk, versions.ꓸꓸꓸ);
    }
    return (ms, err);
}

internal static partial (@string singular, error err) ResourceSingularizer⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, @string resource) {
    return Ꮡd.ResourceSingularizerWithContext(context.Background(), resource);
}

internal static partial (@string singular, error err) ResourceSingularizerWithContext⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd, context.Context ctx, @string resource) {
    @string singular = default;
    error err = default;
    ref var d = ref Ꮡd.DerefOrNull();

    (var del, err) = Ꮡd.getDelegate(ctx);
    if (err != nil) {
        return (resource, err);
    }
    (singular, err) = del.ResourceSingularizerWithContext(ctx, resource);
    if (err != nil && !d.cl.FreshWithContext(ctx)) {
        Ꮡd.ResetWithContext(ctx);
        (singular, err) = Ꮡd.ResourceSingularizerWithContext(ctx, resource);
    }
    return (singular, err);
}

internal static @string String⁔(/*this*/ ж<DeferredDiscoveryRESTMapper> Ꮡd) {
    var (del, err) = Ꮡd.getDelegate(context.Background());
    if (err != nil) {
        return fmt.Sprintf("DeferredDiscoveryRESTMapper{%v}"u8, err);
    }
    return fmt.Sprintf("DeferredDiscoveryRESTMapper{\n\t%v\n}"u8, del);
}

} // end restmapper_package
