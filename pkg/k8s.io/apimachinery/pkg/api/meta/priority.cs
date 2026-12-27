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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using fmt = fmt_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class meta_package {

public static readonly @string AnyGroup = "*"u8;
public static readonly @string AnyVersion = "*"u8;
public static readonly @string AnyResource = "*"u8;
public static readonly @string AnyKind = "*"u8;

internal static ResettableRESTMapper _ᴛ7ʗ = new PriorityRESTMapper();
internal static ResettableRESTMapperWithContext _ᴛ8ʗ = new PriorityRESTMapperWithContext();
internal static fmt.Stringer _ᴛ9ʗ = new PriorityRESTMapperWithContext();

partial struct PriorityRESTMapper {
    public RESTMapper Delegate;
    public slice<schema.GroupVersionResource> ResourcePriority;
    public slice<schema.GroupVersionKind> KindPriority;
}

internal static @string String⁔(/*this*/ PriorityRESTMapper m) {
    return fmt.Sprintf("PriorityRESTMapper{\n\t%v\n\t%v\n\t%v\n}"u8, m.ResourcePriority, m.KindPriority, m.Delegate);
}

partial struct PriorityRESTMapperWithContext {
    public RESTMapperWithContext Delegate;
    public slice<schema.GroupVersionResource> ResourcePriority;
    public slice<schema.GroupVersionKind> KindPriority;
}

internal static @string String⁔(/*this*/ PriorityRESTMapperWithContext m) {
    return fmt.Sprintf("PriorityRESTMapperWithContext{\n\t%v\n\t%v\n\t%v\n}"u8, m.ResourcePriority, m.KindPriority, m.Delegate);
}

public static PriorityRESTMapperWithContext ToPriorityRESTMapperWithContext(PriorityRESTMapper m) {
    return new PriorityRESTMapperWithContext(
        Delegate: ToRESTMapperWithContext(m.Delegate),
        ResourcePriority: m.ResourcePriority,
        KindPriority: m.KindPriority
    );
}

internal static (schema.GroupVersionResource, error) ResourceFor⁔(/*this*/ PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) {
    return ToPriorityRESTMapperWithContext(m).ResourceForWithContext(context.Background(), partiallySpecifiedResource);
}

internal static (schema.GroupVersionKind, error) KindFor⁔(/*this*/ PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) {
    return ToPriorityRESTMapperWithContext(m).KindForWithContext(context.Background(), partiallySpecifiedResource);
}

internal static (ж<RESTMapping> mapping, error err) RESTMapping⁔(/*this*/ PriorityRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return ToPriorityRESTMapperWithContext(m).RESTMappingWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static partial (slice<ж<RESTMapping>>, error) RESTMappings⁔(/*this*/ PriorityRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return m.Delegate.RESTMappings(gk, versions.ꓸꓸꓸ);
}

internal static partial (@string singular, error err) ResourceSingularizer⁔(/*this*/ PriorityRESTMapper m, @string resource) {
    return m.Delegate.ResourceSingularizer(resource);
}

internal static partial (slice<schema.GroupVersionResource>, error) ResourcesFor⁔(/*this*/ PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) {
    return m.Delegate.ResourcesFor(partiallySpecifiedResource);
}

internal static partial (slice<schema.GroupVersionKind> gvk, error err) KindsFor⁔(/*this*/ PriorityRESTMapper m, schema.GroupVersionResource partiallySpecifiedResource) {
    return m.Delegate.KindsFor(partiallySpecifiedResource);
}

internal static partial void Reset⁔(/*this*/ PriorityRESTMapper m) {
    MaybeResetRESTMapper(m.Delegate);
}

internal static (schema.GroupVersionResource, error) ResourceForWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) {
    var (originalGVRs, originalErr) = m.Delegate.ResourcesForWithContext(ctx, partiallySpecifiedResource);
    if (originalErr != nil && len(originalGVRs) == 0) {
        return (new schema.GroupVersionResource(), originalErr);
    }
    if (len(originalGVRs) == 1) {
        return (originalGVRs[0], originalErr);
    }

    var remainingGVRs = appendꓸꓸꓸ(slice<schema.GroupVersionResource>([]), originalGVRs);
    foreach (var (_, pattern) in range(m.ResourcePriority)) {
        var matchedGVRs = slice<schema.GroupVersionResource>([]);
        foreach (var (_, gvr) in range(remainingGVRs)) {
            if (resourceMatches(pattern, gvr)) {
                matchedGVRs = append(matchedGVRs, gvr);
            }
        }

        switch (len(matchedGVRs)) {
        case 0: {
            continue;
            break;
        }
        case 1: {
            return (matchedGVRs[0], originalErr);
        }
        default: {
            remainingGVRs = matchedGVRs;
            break;
        }}

    }

    return (new schema.GroupVersionResource(), new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError(PartialResource: partiallySpecifiedResource, MatchingResources: originalGVRs))));
}

internal static (schema.GroupVersionKind, error) KindForWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) {
    var (originalGVKs, originalErr) = m.Delegate.KindsForWithContext(ctx, partiallySpecifiedResource);
    if (originalErr != nil && len(originalGVKs) == 0) {
        return (new schema.GroupVersionKind(), originalErr);
    }
    if (len(originalGVKs) == 1) {
        return (originalGVKs[0], originalErr);
    }

    var remainingGVKs = appendꓸꓸꓸ(slice<schema.GroupVersionKind>([]), originalGVKs);
    foreach (var (_, pattern) in range(m.KindPriority)) {
        var matchedGVKs = slice<schema.GroupVersionKind>([]);
        foreach (var (_, gvr) in range(remainingGVKs)) {
            if (kindMatches(pattern, gvr)) {
                matchedGVKs = append(matchedGVKs, gvr);
            }
        }

        switch (len(matchedGVKs)) {
        case 0: {
            continue;
            break;
        }
        case 1: {
            return (matchedGVKs[0], originalErr);
        }
        default: {
            remainingGVKs = matchedGVKs;
            break;
        }}

    }

    return (new schema.GroupVersionKind(), new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError(PartialResource: partiallySpecifiedResource, MatchingKinds: originalGVKs))));
}

internal static bool resourceMatches(schema.GroupVersionResource pattern, schema.GroupVersionResource resource) {
    if (pattern.Group != AnyGroup && pattern.Group != resource.Group) {
        return false;
    }
    if (pattern.Version != AnyVersion && pattern.Version != resource.Version) {
        return false;
    }
    if (pattern.Resource != AnyResource && pattern.Resource != resource.Resource) {
        return false;
    }

    return true;
}

internal static bool kindMatches(schema.GroupVersionKind pattern, schema.GroupVersionKind kind) {
    if (pattern.Group != AnyGroup && pattern.Group != kind.Group) {
        return false;
    }
    if (pattern.Version != AnyVersion && pattern.Version != kind.Version) {
        return false;
    }
    if (pattern.Kind != AnyKind && pattern.Kind != kind.Kind) {
        return false;
    }

    return true;
}

internal static (ж<RESTMapping> mapping, error err) RESTMappingWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp.slice();

    var (mappings, originalErr) = m.Delegate.RESTMappingsWithContext(ctx, gk, versions.ꓸꓸꓸ);
    if (originalErr != nil && len(mappings) == 0) {
        return (default, originalErr);
    }

    var priorities = m.KindPriority;
    if (len(versions) > 0) {
        priorities = new slice<schema.GroupVersionKind>(0, len(m.KindPriority) + len(versions));
        foreach (var (_, version) in range(versions)) {
            var gv = new schema.GroupVersion(
                Version: version,
                Group: gk.Group
            );
            priorities = append(priorities, gv.WithKind(AnyKind));
        }
        priorities = appendꓸꓸꓸ(priorities, m.KindPriority);
    }

    var remaining = appendꓸꓸꓸ(slice<ж<RESTMapping>>([]), mappings);
    foreach (var (_, pattern) in range(priorities)) {
        slice<ж<RESTMapping>> matching = default;
        foreach (var (_, mΔ1) in range(remaining)) {
            if (kindMatches(pattern, mΔ1.GroupVersionKind)) {
                matching = append(matching, mΔ1);
            }
        }

        switch (len(matching)) {
        case 0: {
            continue;
            break;
        }
        case 1: {
            return (matching[0], originalErr);
        }
        default: {
            remaining = matching;
            break;
        }}

    }
    if (len(remaining) == 1) {
        return (remaining[0], originalErr);
    }

    slice<schema.GroupVersionKind> kinds = default;
    foreach (var (_, mΔ2) in range(mappings)) {
        kinds = append(kinds, mΔ2.GroupVersionKind);
    }
    return (default, new AmbiguousKindErrorжerror(Ꮡ(new AmbiguousKindError(PartialKind: gk.WithVersion(""), MatchingKinds: kinds))));
}

internal static partial (slice<ж<RESTMapping>>, error) RESTMappingsWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return m.Delegate.RESTMappingsWithContext(ctx, gk, versions.ꓸꓸꓸ);
}

internal static partial (@string singular, error err) ResourceSingularizerWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, @string resource) {
    return m.Delegate.ResourceSingularizerWithContext(ctx, resource);
}

internal static partial (slice<schema.GroupVersionResource>, error) ResourcesForWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) {
    return m.Delegate.ResourcesForWithContext(ctx, partiallySpecifiedResource);
}

internal static partial (slice<schema.GroupVersionKind> gvk, error err) KindsForWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource partiallySpecifiedResource) {
    return m.Delegate.KindsForWithContext(ctx, partiallySpecifiedResource);
}

internal static partial void ResetWithContext⁔(/*this*/ PriorityRESTMapperWithContext m, context.Context ctx) {
    MaybeResetRESTMapperWithContext(ctx, m.Delegate);
}

} // end meta_package
