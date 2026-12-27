/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using fmt = fmt_package;
using sort = sort_package;
using strings = strings_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class meta_package {

public partial struct restScope {
    internal RESTScopeName name;
}

internal static RESTScopeName Name⁔(/*this*/ ref restScope r) {
    return r.name;
}

public static ж<restScope> RESTScopeNamespace;
internal static void initᴛRESTScopeNamespace() { RESTScopeNamespace = Ꮡ(new restScope(
    name: RESTScopeNameNamespace
)); }

public static ж<restScope> RESTScopeRoot;
internal static void initᴛRESTScopeRoot() { RESTScopeRoot = Ꮡ(new restScope(
    name: RESTScopeNameRoot
)); }

partial struct DefaultRESTMapper {
    internal slice<schema.GroupVersion> defaultGroupVersions;
    internal map<schema.GroupVersionResource, schema.GroupVersionKind> resourceToKind;
    internal map<schema.GroupVersionKind, schema.GroupVersionResource> kindToPluralResource;
    internal map<schema.GroupVersionKind, RESTScope> kindToScope;
    internal map<schema.GroupVersionResource, schema.GroupVersionResource> singularToPlural;
    internal map<schema.GroupVersionResource, schema.GroupVersionResource> pluralToSingular;
}

internal static @string String⁔(/*this*/ ж<DefaultRESTMapper> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (Ꮡm == nil) {
        return "<nil>";
    }
    return fmt.Sprintf("DefaultRESTMapper{kindToPluralResource=%v}"u8, m.kindToPluralResource);
}

internal static RESTMapper _ᴛ10ʗ = new DefaultRESTMapperжRESTMapper(Ꮡ(new DefaultRESTMapper()));
internal static RESTMapperWithContext _ᴛ11ʗ = new DefaultRESTMapperжRESTMapperWithContext(Ꮡ(new DefaultRESTMapper()));
internal static fmt.Stringer _ᴛ12ʗ = new DefaultRESTMapperжStringer(Ꮡ(new DefaultRESTMapper()));

public static ж<DefaultRESTMapper> NewDefaultRESTMapper(slice<schema.GroupVersion> defaultGroupVersions) {
    var resourceToKind = new map<schema.GroupVersionResource, schema.GroupVersionKind>();
    var kindToPluralResource = new map<schema.GroupVersionKind, schema.GroupVersionResource>();
    var kindToScope = new map<schema.GroupVersionKind, RESTScope>();
    var singularToPlural = new map<schema.GroupVersionResource, schema.GroupVersionResource>();
    var pluralToSingular = new map<schema.GroupVersionResource, schema.GroupVersionResource>();

    return Ꮡ(new DefaultRESTMapper(
        resourceToKind: resourceToKind,
        kindToPluralResource: kindToPluralResource,
        kindToScope: kindToScope,
        defaultGroupVersions: defaultGroupVersions,
        singularToPlural: singularToPlural,
        pluralToSingular: pluralToSingular
    ));
}

internal static void Add⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupVersionKind kind, RESTScope scope) {
    var (plural, singular) = UnsafeGuessKindToResource(kind);
    m.AddSpecific(kind, plural, singular, scope);
}

internal static void AddSpecific⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupVersionKind kind, schema.GroupVersionResource plural, schema.GroupVersionResource singular, RESTScope scope) {
    m.singularToPlural[singular] = plural;
    m.pluralToSingular[plural] = singular;

    m.resourceToKind[singular] = kind;
    m.resourceToKind[plural] = kind;

    m.kindToPluralResource[kind] = plural;
    m.kindToScope[kind] = scope;
}

internal static slice<@string> unpluralizedSuffixes = [
    "endpoints"
];

public static (schema.GroupVersionResource, schema.GroupVersionResource) UnsafeGuessKindToResource(schema.GroupVersionKind kind) {
    @string kindName = kind.Kind;
    if (len(kindName) == 0) {
        return (new schema.GroupVersionResource(), new schema.GroupVersionResource());
    }
    @string singularName = strings.ToLower(kindName);
    var singular = kind.GroupVersion().WithResource(singularName);

    foreach (var (_, skip) in range(unpluralizedSuffixes)) {
        if (strings.HasSuffix(singularName, skip)) {
            return (singular, singular);
        }
    }

    var exprᴛ1 = ((@string)singularName[len(singularName) - 1]);
    switch (ᐧ) {
    case {} when exprᴛ1 == "s"u8: {
        return (kind.GroupVersion().WithResource(singularName + "es"u8), singular);
    }
    case {} when exprᴛ1 == "y"u8: {
        return (kind.GroupVersion().WithResource(strings.TrimSuffix(singularName, "y") + "ies"u8), singular);
    }}

    return (kind.GroupVersion().WithResource(singularName + "s"u8), singular);
}

internal static (@string, error) ResourceSingularizer⁔(/*this*/ ref DefaultRESTMapper m, @string resourceType) {
    var partialResource = new schema.GroupVersionResource(Resource: resourceType);
    var (resources, err) = m.ResourcesFor(partialResource);
    if (err != nil) {
        return (resourceType, err);
    }

    var singular = new schema.GroupVersionResource();
    foreach (var (_, curr) in range(resources)) {
        var (currSingular, ok) = m.pluralToSingular[curr, ꟷ];
        if (!ok) {
            continue;
        }
        if (singular.Empty()) {
            singular = currSingular;
            continue;
        }

        if (currSingular.Resource != singular.Resource) {
            return (resourceType, fmt.Errorf("multiple possible singular resources (%v) found for %v"u8, resources, resourceType));
        }
    }

    if (singular.Empty()) {
        return (resourceType, fmt.Errorf("no singular of resource %v has been defined"u8, resourceType));
    }

    return (singular.Resource, default);
}

internal static (@string, error) ResourceSingularizerWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, @string resourceType) {
    return m.ResourceSingularizer(resourceType);
}

internal static schema.GroupVersionResource coerceResourceForMatching(schema.GroupVersionResource resource) {
    resource.Resource = strings.ToLower(resource.Resource);
    if (resource.Version == runtime.APIVersionInternal) {
        resource.Version = "";
    }

    return resource;
}

internal static (slice<schema.GroupVersionResource>, error) ResourcesFor⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupVersionResource input) {
    ref var resource = ref heap<schema.GroupVersionResource>(coerceResourceForMatching(input), out var Ꮡresource);

    var hasResource = len(resource.Resource) > 0;
    var hasGroup = len(resource.Group) > 0;
    var hasVersion = len(resource.Version) > 0;

    if (!hasResource) {
        return (default, fmt.Errorf("a resource must be present, got: %v"u8, resource));
    }

    var ret = slice<schema.GroupVersionResource>([]);
    switch (ᐧ) {
    case {} when hasGroup && hasVersion: {
        foreach (var (plural, singular) in m.pluralToSingular) {
            if (singular == resource) {
                ret = append(ret, plural);
                break;
            }
            if (plural == resource) {
                ret = append(ret, plural);
                break;
            }
        }
        break;
    }
    case {} when hasGroup: {
        var foundExactMatch = false;
        var requestedGroupResource = resource.GroupResource();
        foreach (var (plural, singular) in m.pluralToSingular) {
            if (singular.GroupResource() == requestedGroupResource) {
                foundExactMatch = true;
                ret = append(ret, plural);
            }
            if (plural.GroupResource() == requestedGroupResource) {
                foundExactMatch = true;
                ret = append(ret, plural);
            }
        }

        if (!foundExactMatch) {
            foreach (var (plural, singular) in m.pluralToSingular) {
                if (!strings.HasPrefix(plural.Group, requestedGroupResource.Group)) {
                    continue;
                }
                if (singular.Resource == requestedGroupResource.Resource) {
                    ret = append(ret, plural);
                }
                if (plural.Resource == requestedGroupResource.Resource) {
                    ret = append(ret, plural);
                }
            }
        }
        break;
    }
    case {} when hasVersion: {
        foreach (var (plural, singular) in m.pluralToSingular) {
            if (singular.Version == resource.Version && singular.Resource == resource.Resource) {
                ret = append(ret, plural);
            }
            if (plural.Version == resource.Version && plural.Resource == resource.Resource) {
                ret = append(ret, plural);
            }
        }
        break;
    }
    default: {
        foreach (var (plural, singular) in m.pluralToSingular) {
            if (singular.Resource == resource.Resource) {
                ret = append(ret, plural);
            }
            if (plural.Resource == resource.Resource) {
                ret = append(ret, plural);
            }
        }
        break;
    }}

    if (len(ret) == 0) {
        return (default, new NoResourceMatchErrorжerror(Ꮡ(new NoResourceMatchError(PartialResource: resource))));
    }

    sort.Sort(new resourceByPreferredGroupVersion(ret, m.defaultGroupVersions));
    return (ret, default);
}

internal static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource input) {
    return m.ResourcesFor(input);
}

internal static (schema.GroupVersionResource, error) ResourceFor⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupVersionResource resource) {
    var (resources, err) = m.ResourcesFor(resource);
    if (err != nil) {
        return (new schema.GroupVersionResource(), err);
    }
    if (len(resources) == 1) {
        return (resources[0], default);
    }

    return (new schema.GroupVersionResource(), new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError(PartialResource: resource, MatchingResources: resources))));
}

internal static (schema.GroupVersionResource, error) ResourceForWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource resource) {
    return m.ResourceFor(resource);
}

internal static (slice<schema.GroupVersionKind>, error) KindsFor⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupVersionResource input) {
    var resource = coerceResourceForMatching(input);

    var hasResource = len(resource.Resource) > 0;
    var hasGroup = len(resource.Group) > 0;
    var hasVersion = len(resource.Version) > 0;

    if (!hasResource) {
        return (default, fmt.Errorf("a resource must be present, got: %v"u8, resource));
    }

    var ret = slice<schema.GroupVersionKind>([]);
    switch (ᐧ) {
    case {} when hasGroup && hasVersion: {
        var (kind, exists) = m.resourceToKind[resource, ꟷ];
        if (exists) {
            ret = append(ret, kind);
        }
        break;
    }
    case {} when hasGroup: {
        var foundExactMatch = false;
        var requestedGroupResource = resource.GroupResource();
        foreach (var (currResource, currKind) in m.resourceToKind) {
            if (currResource.GroupResource() == requestedGroupResource) {
                foundExactMatch = true;
                ret = append(ret, currKind);
            }
        }

        if (!foundExactMatch) {
            foreach (var (currResource, currKind) in m.resourceToKind) {
                if (!strings.HasPrefix(currResource.Group, requestedGroupResource.Group)) {
                    continue;
                }
                if (currResource.Resource == requestedGroupResource.Resource) {
                    ret = append(ret, currKind);
                }
            }
        }
        break;
    }
    case {} when hasVersion: {
        foreach (var (currResource, currKind) in m.resourceToKind) {
            if (currResource.Version == resource.Version && currResource.Resource == resource.Resource) {
                ret = append(ret, currKind);
            }
        }
        break;
    }
    default: {
        foreach (var (currResource, currKind) in m.resourceToKind) {
            if (currResource.Resource == resource.Resource) {
                ret = append(ret, currKind);
            }
        }
        break;
    }}

    if (len(ret) == 0) {
        return (default, new NoResourceMatchErrorжerror(Ꮡ(new NoResourceMatchError(PartialResource: input))));
    }

    sort.Sort(new kindByPreferredGroupVersion(ret, m.defaultGroupVersions));
    return (ret, default);
}

internal static (slice<schema.GroupVersionKind>, error) KindsForWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource input) {
    return m.KindsFor(input);
}

internal static (schema.GroupVersionKind, error) KindFor⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupVersionResource resource) {
    var (kinds, err) = m.KindsFor(resource);
    if (err != nil) {
        return (new schema.GroupVersionKind(), err);
    }
    if (len(kinds) == 1) {
        return (kinds[0], default);
    }

    return (new schema.GroupVersionKind(), new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError(PartialResource: resource, MatchingKinds: kinds))));
}

internal static (schema.GroupVersionKind, error) KindForWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, schema.GroupVersionResource resource) {
    return m.KindFor(resource);
}

partial struct kindByPreferredGroupVersion {
    internal slice<schema.GroupVersionKind> list;
    internal slice<schema.GroupVersion> sortOrder;
}

internal static nint Len⁔(/*this*/ kindByPreferredGroupVersion o) { return len(o.list); }
internal static void Swap⁔(/*this*/ kindByPreferredGroupVersion o, nint i, nint j) { (o.list[i], o.list[j]) = (o.list[j], o.list[i]); }
internal static bool Less⁔(/*this*/ kindByPreferredGroupVersion o, nint i, nint j) {
    var lhs = o.list[i];
    var rhs = o.list[j];
    if (lhs == rhs) {
        return false;
    }

    if (lhs.GroupVersion() == rhs.GroupVersion()) {
        return lhs.Kind < rhs.Kind;
    }

    nint lhsIndex = -1;
    nint rhsIndex = -1;

    foreach (var iΔ1 in range(len(o.sortOrder))) {
        var evalᴛ1 = lhs.GroupVersion();
        if (o.sortOrder[iΔ1] == evalᴛ1) {
            lhsIndex = iΔ1;
        }
        var evalᴛ2 = rhs.GroupVersion();
        if (o.sortOrder[iΔ1] == evalᴛ2) {
            rhsIndex = iΔ1;
        }
    }

    if (rhsIndex == -1) {
        return true;
    }

    return lhsIndex < rhsIndex;
}

partial struct resourceByPreferredGroupVersion {
    internal slice<schema.GroupVersionResource> list;
    internal slice<schema.GroupVersion> sortOrder;
}

internal static nint Len⁔(/*this*/ resourceByPreferredGroupVersion o) { return len(o.list); }
internal static void Swap⁔(/*this*/ resourceByPreferredGroupVersion o, nint i, nint j) { (o.list[i], o.list[j]) = (o.list[j], o.list[i]); }
internal static bool Less⁔(/*this*/ resourceByPreferredGroupVersion o, nint i, nint j) {
    var lhs = o.list[i];
    var rhs = o.list[j];
    if (lhs == rhs) {
        return false;
    }

    if (lhs.GroupVersion() == rhs.GroupVersion()) {
        return lhs.Resource < rhs.Resource;
    }

    nint lhsIndex = -1;
    nint rhsIndex = -1;

    foreach (var iΔ1 in range(len(o.sortOrder))) {
        var evalᴛ1 = lhs.GroupVersion();
        if (o.sortOrder[iΔ1] == evalᴛ1) {
            lhsIndex = iΔ1;
        }
        var evalᴛ2 = rhs.GroupVersion();
        if (o.sortOrder[iΔ1] == evalᴛ2) {
            rhsIndex = iΔ1;
        }
    }

    if (rhsIndex == -1) {
        return true;
    }

    return lhsIndex < rhsIndex;
}

internal static (ж<RESTMapping>, error) RESTMapping⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp.slice();

    var (mappings, err) = m.RESTMappings(gk, versions.ꓸꓸꓸ);
    if (err != nil) {
        return (default, err);
    }
    if (len(mappings) == 0) {
        return (default, new NoKindMatchErrorжerror(Ꮡ(new NoKindMatchError(GroupKind: gk, SearchedVersions: versions))));
    }
    return (mappings[0], default);
}

internal static (ж<RESTMapping>, error) RESTMappingWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return m.RESTMapping(gk, versions.ꓸꓸꓸ);
}

internal static (slice<ж<RESTMapping>>, error) RESTMappings⁔(/*this*/ ref DefaultRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp.slice();

    var mappings = new slice<ж<RESTMapping>>(0);
    var potentialGVK = new slice<schema.GroupVersionKind>(0);
    var hadVersion = false;

    foreach (var (_, version) in range(versions)) {
        if (len(version) == 0 || version == runtime.APIVersionInternal) {
            continue;
        }
        var currGVK = gk.WithVersion(version);
        hadVersion = true;
        var (_, ok) = m.kindToPluralResource[currGVK, ꟷ]; if (ok) {
            potentialGVK = append(potentialGVK, currGVK);
            break;
        }
    }
    if (!hadVersion && len(potentialGVK) == 0) {
        foreach (var (_, gv) in range(m.defaultGroupVersions)) {
            if (gv.Group != gk.Group) {
                continue;
            }
            potentialGVK = append(potentialGVK, gk.WithVersion(gv.Version));
        }
    }

    if (len(potentialGVK) == 0) {
        return (default, new NoKindMatchErrorжerror(Ꮡ(new NoKindMatchError(GroupKind: gk, SearchedVersions: versions))));
    }

    foreach (var (_, vᴛ1) in range(potentialGVK)) {
        ref var gvk = ref heap(new schema.GroupVersionKind(), out var Ꮡgvk);
        gvk = vᴛ1;

        ref var res = ref heap<schema.GroupVersionResource>(out var Ꮡres);
        (res, var ok) = m.kindToPluralResource[gvk, ꟷ];
        if (!ok) {
            continue;
        }

        (var scope, ok) = m.kindToScope[gvk, ꟷ];
        if (!ok) {
            return (default, fmt.Errorf("the provided version %q and kind %q cannot be mapped to a supported scope"u8, gvk.GroupVersion(), gvk.Kind));
        }

        mappings = append(mappings, Ꮡ(new RESTMapping(
            Resource: res,
            GroupVersionKind: gvk,
            Scope: scope
        )));
    }

    if (len(mappings) == 0) {
        return (default, new NoResourceMatchErrorжerror(Ꮡ(new NoResourceMatchError(PartialResource: new schema.GroupVersionResource(Group: gk.Group, Resource: gk.Kind)))));
    }
    return (mappings, default);
}

internal static (slice<ж<RESTMapping>>, error) RESTMappingsWithContext⁔(/*this*/ ref DefaultRESTMapper m, context.Context _, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return m.RESTMappings(gk, versions.ꓸꓸꓸ);
}

public static partial void MaybeResetRESTMapper(RESTMapper mapper) {
    maybeReset(context.Background(), mapper);
}

public static partial void MaybeResetRESTMapperWithContext(context.Context ctx, RESTMapperWithContext mapper) {
    maybeReset(ctx, mapper);
}

internal static partial void maybeReset(context.Context ctx, any mapper) {
    {
        var (m, ok) = mapper._<ResettableRESTMapperWithContext>(ᐧ); if (ok) {
            m.ResetWithContext(ctx);
            return;
        }
    }
    {
        var (m, ok) = mapper._<ResettableRESTMapper>(ᐧ); if (ok) {
            m.Reset();
            return;
        }
    }
}

} // end meta_package
