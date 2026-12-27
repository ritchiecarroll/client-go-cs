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
using strings = strings_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using utilerrors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using errors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class meta_package {

internal static ResettableRESTMapper _ᴛ3ʗ = new MultiRESTMapper(new RESTMapper[]{}.slice());
internal static fmt.Stringer _ᴛ4ʗ = new MultiRESTMapper(new RESTMapper[]{}.slice());
internal static ResettableRESTMapperWithContext _ᴛ5ʗ = new MultiRESTMapperWithContext(new RESTMapperWithContext[]{}.slice());
internal static fmt.Stringer _ᴛ6ʗ = new MultiRESTMapperWithContext(new RESTMapperWithContext[]{}.slice());

partial struct MultiRESTMapper /*[]RESTMapper*/;

partial struct MultiRESTMapperWithContext /*[]RESTMapperWithContext*/;

internal static @string String⁔(/*this*/ MultiRESTMapper m) {
    return stringifyMapper<RESTMapper>("MultiRESTMapper", m);
}

internal static @string String⁔(/*this*/ MultiRESTMapperWithContext m) {
    return stringifyMapper<RESTMapperWithContext>("MultiRESTMapperWithContext", m);
}

internal static @string stringifyMapper<T>(@string typeName, slice<T> m) {
    var nested = new slice<@string>(0, len(m));
    foreach (var (_, vᴛ1) in range(m)) {
        var t = vᴛ1.ΔCopy();

        @string currString = fmt.Sprintf("%v"u8, (t).OrTypedNilOf());
        var splitStrings = strings.Split(currString, "\n");
        nested = append(nested, strings.Join(splitStrings, "\n\t"));
    }

    return fmt.Sprintf("%s{\n\t%s\n}"u8, typeName, strings.Join(nested, "\n\t"));
}

public static MultiRESTMapperWithContext ToMultiRESTMapperWithContext(MultiRESTMapper m) {
    if (m == nil) {
        return default;
    }
    var mc = new MultiRESTMapperWithContext(len(m));
    foreach (var (i, mΔ1) in range<RESTMapper>(m)) {
        mc[i] = ToRESTMapperWithContext(mΔ1);
    }
    return mc;
}

internal static (@string singular, error err) ResourceSingularizer⁔(/*this*/ MultiRESTMapper m, @string resource) {
    return ToMultiRESTMapperWithContext(m).ResourceSingularizerWithContext(context.Background(), resource);
}

internal static (slice<schema.GroupVersionResource>, error) ResourcesFor⁔(/*this*/ MultiRESTMapper m, schema.GroupVersionResource resource) {
    return ToMultiRESTMapperWithContext(m).ResourcesForWithContext(context.Background(), resource);
}

internal static (slice<schema.GroupVersionKind> gvk, error err) KindsFor⁔(/*this*/ MultiRESTMapper m, schema.GroupVersionResource resource) {
    return ToMultiRESTMapperWithContext(m).KindsForWithContext(context.Background(), resource);
}

internal static (schema.GroupVersionResource, error) ResourceFor⁔(/*this*/ MultiRESTMapper m, schema.GroupVersionResource resource) {
    return ToMultiRESTMapperWithContext(m).ResourceForWithContext(context.Background(), resource);
}

internal static (schema.GroupVersionKind, error) KindFor⁔(/*this*/ MultiRESTMapper m, schema.GroupVersionResource resource) {
    return ToMultiRESTMapperWithContext(m).KindForWithContext(context.Background(), resource);
}

internal static (ж<RESTMapping>, error) RESTMapping⁔(/*this*/ MultiRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return ToMultiRESTMapperWithContext(m).RESTMappingWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static (slice<ж<RESTMapping>>, error) RESTMappings⁔(/*this*/ MultiRESTMapper m, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;

    return ToMultiRESTMapperWithContext(m).RESTMappingsWithContext(context.Background(), gk, versions.ꓸꓸꓸ);
}

internal static void Reset⁔(/*this*/ MultiRESTMapper m) {
    foreach (var (_, t) in range<RESTMapper>(m)) {
        MaybeResetRESTMapper(t);
    }
}

internal static (@string singular, error err) ResourceSingularizerWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, @string resource) {
    @string singular = default;
    error err = default;

    foreach (var (_, t) in range<RESTMapperWithContext>(m)) {
        (singular, err) = t.ResourceSingularizerWithContext(ctx, resource);
        if (err == nil) {
            return (singular, err);
        }
    }
    return (singular, err);
}

internal static (slice<schema.GroupVersionResource>, error) ResourcesForWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) {
    var allGVRs = slice<schema.GroupVersionResource>([]);
    foreach (var (_, t) in range<RESTMapperWithContext>(m)) {
        var (gvrs, err) = t.ResourcesForWithContext(ctx, resource);
        if (IsNoMatchError(err)) {
            continue;
        }
        if (err != nil) {
            return (default, err);
        }

        foreach (var (_, curr) in range(gvrs)) {
            var found = false;
            foreach (var (_, existing) in range(allGVRs)) {
                if (curr == existing) {
                    found = true;
                    break;
                }
            }

            if (!found) {
                allGVRs = append(allGVRs, curr);
            }
        }
    }

    if (len(allGVRs) == 0) {
        return (default, new NoResourceMatchErrorжerror(Ꮡ(new NoResourceMatchError(PartialResource: resource))));
    }

    return (allGVRs, default);
}

internal static (slice<schema.GroupVersionKind> gvk, error err) KindsForWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) {
    var allGVKs = slice<schema.GroupVersionKind>([]);
    foreach (var (_, t) in range<RESTMapperWithContext>(m)) {
        var (gvks, errΔ1) = t.KindsForWithContext(ctx, resource);
        if (IsNoMatchError(errΔ1)) {
            continue;
        }
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }

        foreach (var (_, curr) in range(gvks)) {
            var found = false;
            foreach (var (_, existing) in range(allGVKs)) {
                if (curr == existing) {
                    found = true;
                    break;
                }
            }

            if (!found) {
                allGVKs = append(allGVKs, curr);
            }
        }
    }

    if (len(allGVKs) == 0) {
        return (default, new NoResourceMatchErrorжerror(Ꮡ(new NoResourceMatchError(PartialResource: resource))));
    }

    return (allGVKs, default);
}

internal static (schema.GroupVersionResource, error) ResourceForWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) {
    var (resources, err) = m.ResourcesForWithContext(ctx, resource);
    if (err != nil) {
        return (new schema.GroupVersionResource(), err);
    }
    if (len(resources) == 1) {
        return (resources[0], default);
    }

    return (new schema.GroupVersionResource(), new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError(PartialResource: resource, MatchingResources: resources))));
}

internal static (schema.GroupVersionKind, error) KindForWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, schema.GroupVersionResource resource) {
    var (kinds, err) = m.KindsForWithContext(ctx, resource);
    if (err != nil) {
        return (new schema.GroupVersionKind(), err);
    }
    if (len(kinds) == 1) {
        return (kinds[0], default);
    }

    return (new schema.GroupVersionKind(), new AmbiguousResourceErrorжerror(Ꮡ(new AmbiguousResourceError(PartialResource: resource, MatchingKinds: kinds))));
}

internal static (ж<RESTMapping>, error) RESTMappingWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp.slice();

    var allMappings = slice<ж<RESTMapping>>([]);
    var errors = slice<error>([]);

    foreach (var (_, t) in range<RESTMapperWithContext>(m)) {
        var (currMapping, err) = t.RESTMappingWithContext(ctx, gk, versions.ꓸꓸꓸ);
        if (IsNoMatchError(err)) {
            continue;
        }
        if (err != nil) {
            errors = append(errors, err);
            continue;
        }

        allMappings = append(allMappings, currMapping);
    }

    if (len(allMappings) == 1) {
        return (allMappings[0], default);
    }
    if (len(allMappings) > 1) {
        slice<schema.GroupVersionKind> kinds = default;
        foreach (var (_, mΔ1) in range(allMappings)) {
            kinds = append(kinds, mΔ1.GroupVersionKind);
        }
        return (default, new AmbiguousKindErrorжerror(Ꮡ(new AmbiguousKindError(PartialKind: gk.WithVersion(""), MatchingKinds: kinds))));
    }
    if (len(errors) > 0) {
        return (default, utilerrors.NewAggregate(errors));
    }
    return (default, new NoKindMatchErrorжerror(Ꮡ(new NoKindMatchError(GroupKind: gk, SearchedVersions: versions))));
}

internal static (slice<ж<RESTMapping>>, error) RESTMappingsWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp.slice();

    slice<ж<RESTMapping>> allMappings = default;
    slice<error> errors = default;

    foreach (var (_, t) in range<RESTMapperWithContext>(m)) {
        var (currMappings, err) = t.RESTMappingsWithContext(ctx, gk, versions.ꓸꓸꓸ);
        if (IsNoMatchError(err)) {
            continue;
        }
        if (err != nil) {
            errors = append(errors, err);
            continue;
        }
        allMappings = appendꓸꓸꓸ(allMappings, currMappings);
    }
    if (len(errors) > 0) {
        return (default, utilerrors.NewAggregate(errors));
    }
    if (len(allMappings) == 0) {
        return (default, new NoKindMatchErrorжerror(Ꮡ(new NoKindMatchError(GroupKind: gk, SearchedVersions: versions))));
    }
    return (allMappings, default);
}

internal static void ResetWithContext⁔(/*this*/ MultiRESTMapperWithContext m, context.Context ctx) {
    foreach (var (_, t) in range<RESTMapperWithContext>(m)) {
        MaybeResetRESTMapperWithContext(ctx, t);
    }
}

} // end meta_package
