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
using iter = iter_package;
using slices = slices_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class restmapper_package {

partial interface CategoryExpander {
    (slice<schema.GroupResource>, bool) Expand(@string category);
}

partial interface CategoryExpanderWithContext {
    (slice<schema.GroupResource>, bool) ExpandWithContext(context.Context ctx, @string category);
}

public static CategoryExpanderWithContext ToCategoryExpanderWithContext(CategoryExpander c) {
    if (c == nil) {
        return default;
    }
    var (cΔ1, ok) = c._<CategoryExpanderWithContext>(ᐧ); if (ok) {
        return cΔ1;
    }
    return new categoryExpanderWrapperжCategoryExpanderWithContext(Ꮡ(new categoryExpanderWrapper(
        @delegate: c
    )));
}

partial struct categoryExpanderWrapper {
    internal CategoryExpander @delegate;
}

internal static partial (slice<schema.GroupResource>, bool) ExpandWithContext⁔(/*this*/ ref categoryExpanderWrapper c, context.Context ctx, @string category) {
    return c.@delegate.Expand(category);
}

partial struct SimpleCategoryExpander {
    public map<@string, slice<schema.GroupResource>> Expansions;
}

internal static CategoryExpander _ᴛ1ʗ = new SimpleCategoryExpander();
internal static CategoryExpanderWithContext _ᴛ2ʗ = new SimpleCategoryExpander();

internal static (slice<schema.GroupResource>, bool) Expand⁔(/*this*/ SimpleCategoryExpander e, @string category) {
    var (ret, ok) = e.Expansions[category, ꟷ];
    return (ret, ok);
}

internal static (slice<schema.GroupResource>, bool) ExpandWithContext⁔(/*this*/ SimpleCategoryExpander e, context.Context ctx, @string category) {
    return e.Expand(category);
}

partial struct discoveryCategoryExpander {
    internal discovery.DiscoveryInterfaceWithContext discoveryClient;
}

public static CategoryExpander NewDiscoveryCategoryExpander(discovery.DiscoveryInterface client) {
    return newDiscoveryCategoryExpander(discovery.ToDiscoveryInterfaceWithContext(client));
}

public static CategoryExpanderWithContext NewDiscoveryCategoryExpanderWithContext(discovery.DiscoveryInterfaceWithContext client) {
    return newDiscoveryCategoryExpander(client);
}

internal static discoveryCategoryExpander newDiscoveryCategoryExpander(discovery.DiscoveryInterfaceWithContext client) {
    if (client == nil) {
        throw panic("Please provide discovery client to shortcut expander");
    }
    return new discoveryCategoryExpander(discoveryClient: client);
}

internal static (slice<schema.GroupResource>, bool) Expand⁔(/*this*/ discoveryCategoryExpander e, @string category) {
    return e.ExpandWithContext(context.Background(), category);
}

internal static (slice<schema.GroupResource>, bool) ExpandWithContext⁔(/*this*/ discoveryCategoryExpander e, context.Context ctx, @string category) {
    var (_, apiResourceLists, _) = e.discoveryClient.ServerGroupsAndResourcesWithContext(ctx);
    if (len(apiResourceLists) == 0) {
        return (default, false);
    }

    var discoveredExpansions = new map<@string, slice<schema.GroupResource>>{};
    foreach (var (_, apiResourceList) in range(apiResourceLists)) {
        var (gv, err) = schema.ParseGroupVersion(apiResourceList.GroupVersion);
        if (err != nil) {
            continue;
        }
        foreach (var (_, apiResource) in range(apiResourceList.APIResources)) {
            var categories = apiResource.Categories; if (len(categories) > 0) {
                foreach (var (_, categoryΔ1) in range(categories)) {
                    var groupResource = new schema.GroupResource(
                        Group: gv.Group,
                        Resource: apiResource.Name
                    );
                    discoveredExpansions[categoryΔ1] = append(discoveredExpansions[categoryΔ1], groupResource);
                }
            }
        }
    }

    var (ret, ok) = discoveredExpansions[category, ꟷ];
    return (ret, ok);
}

partial struct UnionCategoryExpander /*[]CategoryExpander*/;

internal static CategoryExpander _ᴛ3ʗ = new UnionCategoryExpander(new CategoryExpander[]{}.slice());

internal static (slice<schema.GroupResource>, bool) Expand⁔(/*this*/ UnionCategoryExpander u, @string category) {
    var uʗ1 = u;
    return unionExpand(context.Background(), [GoFunc("UnionCategoryExpander.Expand.func1")] (Func<nint, CategoryExpanderWithContext, bool> yield) => {
        foreach (var (i, expander) in range<CategoryExpander>(uʗ1)) {
            if (!yield(i, ToCategoryExpanderWithContext(expander))) {
                break;
            }
        }
    }, category);
}

partial struct UnionCategoryExpanderWithContext /*[]CategoryExpanderWithContext*/;

internal static CategoryExpanderWithContext _ᴛ4ʗ = new UnionCategoryExpanderWithContext(new CategoryExpanderWithContext[]{}.slice());

internal static (slice<schema.GroupResource>, bool) ExpandWithContext⁔(/*this*/ UnionCategoryExpanderWithContext u, context.Context ctx, @string category) {
    return unionExpand(ctx, slices.All<UnionCategoryExpanderWithContext, CategoryExpanderWithContext>(u), category);
}

internal static (slice<schema.GroupResource>, bool) unionExpand(context.Context ctx, iter.Seq2<nint, CategoryExpanderWithContext> expanders, @string category) {
    ref var ret = ref heap<slice<schema.GroupResource>>(slice<schema.GroupResource>([]), out var Ꮡret);
    var ok = false;

    // for _, expansion := range expanders
    var rangeᴛ1 = new golib.RangeFuncState();
    expanders([GoFunc("unionExpand-range1")] (nint _, CategoryExpanderWithContext expansion) => {
        rangeᴛ1.Enter();
        var (curr, currOk) = expansion.ExpandWithContext(ctx, category);

        foreach (var (_, currGR) in range(curr)) {
            var found = false;
            foreach (var (_, existing) in range(Ꮡret.ValueSlot)) {
                if (existing == currGR) {
                    found = true;
                    break;
                }
            }
            if (!found) {
                Ꮡret.ValueSlot = append(Ꮡret.ValueSlot, currGR);
            }
        }
        ok = ok || currOk;
        return rangeᴛ1.Continue();
    });
    rangeᴛ1.Exit();

    return (ret, ok);
}

} // end restmapper_package
