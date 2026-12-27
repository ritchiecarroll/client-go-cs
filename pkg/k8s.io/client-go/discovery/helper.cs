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

using fmt = fmt_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using apimachineryversion = global::go.k8s.io.apimachinery.pkg.version_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;

partial class discovery_package {

public static (bool, error) IsResourceEnabled(DiscoveryInterface client, schema.GroupVersionResource resourceToCheck) {
    var (resourceList, err) = client.ServerResourcesForGroupVersion(resourceToCheck.GroupVersion().String());
    if (apierrors.IsNotFound(err)) {
        return (false, default);
    }
    if (err != nil) {
        return (false, err);
    }
    foreach (var (_, actualResource) in range(resourceList.APIResources)) {
        if (actualResource.Name == resourceToCheck.Resource) {
            return (true, default);
        }
    }

    return (false, default);
}

public static partial error MatchesServerVersion(apimachineryversion.Info clientVersion, DiscoveryInterface client) {
    var (sVer, err) = client.ServerVersion();
    if (err != nil) {
        return fmt.Errorf("couldn't read version from server: %v"u8, err);
    }
    if (clientVersion.GitVersion != sVer.GitVersion || clientVersion.GitCommit != sVer.GitCommit || clientVersion.GitTreeState != sVer.GitTreeState) {
        return fmt.Errorf("server version (%#v) differs from client version (%#v)"u8, sVer.OrTypedNil(), clientVersion);
    }

    return default;
}

public static error ServerSupportsVersion(DiscoveryInterface client, schema.GroupVersion requiredGV) {
    var (groups, err) = client.ServerGroups();
    if (err != nil) {
        return err;
    }
    var versions = metav1.ExtractGroupVersions(groups);
    var serverVersions = new sets.Set<@string>(new map<@string, sets.Empty>{});
    foreach (var (_, v) in range(versions)) {
        serverVersions.Insert(v);
    }

    if (serverVersions.Has(requiredGV.String())) {
        return default;
    }

    if (len(serverVersions) == 0) {
        return default;
    }

    return fmt.Errorf("server does not support API version %q"u8, requiredGV);
}

public static (map<schema.GroupVersionResource, EmptyStruct>, error) GroupVersionResources(slice<ж<metav1.APIResourceList>> rls) {
    var gvrs = new map<schema.GroupVersionResource, EmptyStruct>{};
    foreach (var (_, rl) in range(rls)) {
        var (gv, err) = schema.ParseGroupVersion(rl.GroupVersion);
        if (err != nil) {
            return (default, err);
        }
        foreach (var i in range(len(rl.APIResources))) {
            gvrs[new schema.GroupVersionResource(Group: gv.Group, Version: gv.Version, Resource: rl.APIResources[i].Name)] = new EmptyStruct();
        }
    }
    return (gvrs, default);
}

public static slice<ж<metav1.APIResourceList>> FilteredBy(ResourcePredicate pred, slice<ж<metav1.APIResourceList>> rls) {
    var result = slice<ж<metav1.APIResourceList>>([]);
    foreach (var (_, rl) in range(rls)) {
        ref var filtered = ref heap<metav1.APIResourceList>(rl.Value, out var Ꮡfiltered);
        filtered.APIResources = default;
        foreach (var i in range(len(rl.APIResources))) {
            if (pred.Match(rl.GroupVersion, Ꮡ(rl.APIResources, i))) {
                filtered.APIResources = append(filtered.APIResources, rl.APIResources[i]);
            }
        }
        if (filtered.APIResources != nil) {
            result = append(result, Ꮡfiltered);
        }
    }
    return result;
}

partial interface ResourcePredicate {
    bool Match(@string groupVersion, ж<metav1.APIResource> r);
}

public delegate bool ResourcePredicateFunc(@string groupVersion, ж<metav1.APIResource> r);

internal static partial bool Match⁔(/*this*/ ResourcePredicateFunc fn, @string groupVersion, ж<metav1.APIResource> r) {
    return fn(groupVersion, r);
}

partial struct SupportsAllVerbs {
    public slice<@string> Verbs;
}

internal static bool Match⁔(/*this*/ SupportsAllVerbs p, @string groupVersion, ж<metav1.APIResource> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    return sets.NewString(((slice<@string>)r.Verbs).ꓸꓸꓸ).HasAll(p.Verbs.ꓸꓸꓸ);
}

} // end discovery_package
