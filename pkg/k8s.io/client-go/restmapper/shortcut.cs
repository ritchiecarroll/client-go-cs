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
using klog = global::go.k8s.io.klog.v2.klog_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class restmapper_package {

partial struct shortcutExpander {
    public meta.RESTMapperWithContext RESTMapper;
    internal discovery.DiscoveryInterfaceWithContext discoveryClient;
    internal Action<@string> warningHandler;
}

internal static meta.ResettableRESTMapper _ᴛ8ʗ = new shortcutExpander();
internal static meta.ResettableRESTMapperWithContext _ᴛ9ʗ = new shortcutExpander();

public static meta.RESTMapper NewShortcutExpander(meta.RESTMapper @delegate, discovery.DiscoveryInterface client, Action<@string> warningHandler) {
    return newShortcutExpander(meta.ToRESTMapperWithContext(@delegate), discovery.ToDiscoveryInterfaceWithContext(client), warningHandler);
}

public static meta.RESTMapperWithContext NewShortcutExpanderWithContext(meta.RESTMapperWithContext @delegate, discovery.DiscoveryInterfaceWithContext client, Action<@string> warningHandler) {
    return newShortcutExpander(@delegate, client, warningHandler);
}

internal static shortcutExpander newShortcutExpander(meta.RESTMapperWithContext @delegate, discovery.DiscoveryInterfaceWithContext client, Action<@string> warningHandler) {
    return new shortcutExpander(RESTMapper: @delegate, discoveryClient: client, warningHandler: warningHandler);
}

internal static partial (schema.GroupVersionKind, error) KindFor⁔(/*this*/ shortcutExpander e, schema.GroupVersionResource resource) {
    return e.KindForWithContext(context.Background(), resource);
}

internal static partial (schema.GroupVersionKind, error) KindForWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) {
    var (gvk, err) = e.RESTMapper.KindForWithContext(ctx, e.expandResourceShortcut(ctx, resource));
    if (meta.IsNoMatchError(err)) {
        return e.RESTMapper.KindForWithContext(ctx, e.expandResourceShortcut(ctx, resource));
    }
    return (gvk, err);
}

internal static partial (slice<schema.GroupVersionKind>, error) KindsFor⁔(/*this*/ shortcutExpander e, schema.GroupVersionResource resource) {
    return e.KindsForWithContext(context.Background(), resource);
}

internal static partial (slice<schema.GroupVersionKind>, error) KindsForWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) {
    return e.RESTMapper.KindsForWithContext(ctx, e.expandResourceShortcut(ctx, resource));
}

internal static partial (slice<schema.GroupVersionResource>, error) ResourcesFor⁔(/*this*/ shortcutExpander e, schema.GroupVersionResource resource) {
    return e.ResourcesForWithContext(context.Background(), resource);
}

internal static partial (slice<schema.GroupVersionResource>, error) ResourcesForWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) {
    return e.RESTMapper.ResourcesForWithContext(ctx, e.expandResourceShortcut(ctx, resource));
}

internal static partial (schema.GroupVersionResource, error) ResourceFor⁔(/*this*/ shortcutExpander e, schema.GroupVersionResource resource) {
    return e.ResourceForWithContext(context.Background(), resource);
}

internal static partial (schema.GroupVersionResource, error) ResourceForWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) {
    return e.RESTMapper.ResourceForWithContext(ctx, e.expandResourceShortcut(ctx, resource));
}

internal static partial (@string, error) ResourceSingularizer⁔(/*this*/ shortcutExpander e, @string resource) {
    return e.ResourceSingularizerWithContext(context.Background(), resource);
}

internal static partial (@string, error) ResourceSingularizerWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, @string resource) {
    return e.RESTMapper.ResourceSingularizerWithContext(ctx, e.expandResourceShortcut(ctx, new schema.GroupVersionResource(Resource: resource)).Resource);
}

internal static partial (ж<meta.RESTMapping>, error) RESTMapping⁔(/*this*/ shortcutExpander e, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return e.RESTMappingWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static partial (ж<meta.RESTMapping>, error) RESTMappingWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return e.RESTMapper.RESTMappingWithContext(ctx, gk, versions.ꓸꓸꓸ);
}

internal static partial (slice<ж<meta.RESTMapping>>, error) RESTMappings⁔(/*this*/ shortcutExpander e, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return e.RESTMappingsWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static partial (slice<ж<meta.RESTMapping>>, error) RESTMappingsWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return e.RESTMapper.RESTMappingsWithContext(ctx, gk, versions.ꓸꓸꓸ);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;
internal static readonly object groupVersionˢ = (@string)"groupVersion"u8;

internal static (slice<ж<metav1.APIResourceList>>, slice<resourceShortcuts>, error) getShortcutMappings⁔(/*this*/ shortcutExpander e, context.Context ctx) {
    var res = slice<resourceShortcuts>([]);
    var (_, apiResList, err) = e.discoveryClient.ServerGroupsAndResourcesWithContext(ctx);
    if (err != nil) {
        klog.FromContext(ctx).V(1).Info("Error loading discovery information", errˢ, err);
    }
    foreach (var (_, apiResources) in range(apiResList)) {
        var (gv, errΔ1) = schema.ParseGroupVersion(apiResources.GroupVersion);
        if (errΔ1 != nil) {
            var evalᴛ1 = klog.FromContext(ctx);
            var evalᴛ2 = evalᴛ1.V(1);
            var evalᴛ3 = errΔ1.Error();
            evalᴛ2.Info("Unable to parse group/version", groupVersionˢ, apiResources.GroupVersion, errˢ, evalᴛ3);
            continue;
        }
        foreach (var (_, apiRes) in range(apiResources.APIResources)) {
            foreach (var (_, shortName) in range(apiRes.ShortNames)) {
                var rs = new resourceShortcuts(
                    ShortForm: new schema.GroupResource(Group: gv.Group, Resource: shortName),
                    LongForm: new schema.GroupResource(Group: gv.Group, Resource: apiRes.Name)
                );
                res = append(res, rs);
            }
        }
    }

    return (apiResList, res, default);
}

internal static schema.GroupVersionResource expandResourceShortcut⁔(/*this*/ shortcutExpander e, context.Context ctx, schema.GroupVersionResource resource) {
    var (allResources, shortcutResources, err) = e.getShortcutMappings(ctx); if (err == nil) {
        foreach (var (_, apiResources) in range(allResources)) {
            var (gv, errΔ1) = schema.ParseGroupVersion(apiResources.GroupVersion);
            if (errΔ1 != nil) {
                continue;
            }
            if (len(resource.Group) != 0 && resource.Group != gv.Group) {
                continue;
            }
            foreach (var (_, apiRes) in range(apiResources.APIResources)) {
                if (resource.Resource == apiRes.Name) {
                    return resource;
                }
                if (resource.Resource == apiRes.SingularName) {
                    return resource;
                }
            }
        }

        var found = false;
        schema.GroupVersionResource rsc = default;
        var warnedAmbiguousShortcut = new map<schema.GroupResource, bool>();
        foreach (var (_, item) in range(shortcutResources)) {
            if (len(resource.Group) != 0 && resource.Group != item.ShortForm.Group) {
                continue;
            }
            if (resource.Resource == item.ShortForm.Resource) {
                if (found) {
                    if (item.LongForm.Group == rsc.Group && item.LongForm.Resource == rsc.Resource) {
                        continue;
                    }
                    if (!warnedAmbiguousShortcut[item.LongForm]) {
                        if (e.warningHandler != nil) {
                            e.warningHandler(fmt.Sprintf("short name %q could also match lower priority resource %s"u8, resource.Resource, item.LongForm.String()));
                        }
                        warnedAmbiguousShortcut[item.LongForm] = true;
                    }
                    continue;
                }
                rsc.Resource = item.LongForm.Resource;
                rsc.Group = item.LongForm.Group;
                found = true;
            }
        }
        if (found) {
            return rsc;
        }

        if (len(resource.Group) == 0) {
            return resource;
        }
        foreach (var (_, item) in range(shortcutResources)) {
            if (!strings.HasPrefix(item.ShortForm.Group, resource.Group)) {
                continue;
            }
            if (resource.Resource == item.ShortForm.Resource) {
                resource.Resource = item.LongForm.Resource;
                resource.Group = item.LongForm.Group;
                return resource;
            }
        }
    }

    return resource;
}

internal static partial void Reset⁔(/*this*/ shortcutExpander e) {
    e.ResetWithContext(context.Background());
}

internal static partial void ResetWithContext⁔(/*this*/ shortcutExpander e, context.Context ctx) {
    meta.MaybeResetRESTMapperWithContext(ctx, e.RESTMapper);
}

partial struct resourceShortcuts {
    public schema.GroupResource ShortForm;
    public schema.GroupResource LongForm;
}

} // end restmapper_package
