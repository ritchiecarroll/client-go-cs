/*
Copyright 2022 The Kubernetes Authors.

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
using apidiscovery = global::go.k8s.io.api.apidiscovery.v2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v2 = global::go.k8s.io.api.apidiscovery.v2_package;

partial class discovery_package {

partial struct StaleGroupVersionError {
    internal schema.GroupVersion gv;
}

internal static @string Error⁔(/*this*/ StaleGroupVersionError s) {
    return fmt.Sprintf("stale GroupVersion discovery: %v"u8, s.gv);
}

public static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>) SplitGroupsAndResources(apidiscovery.APIGroupDiscoveryList aggregatedGroups) {
    var groups = slice<ж<metav1.APIGroup>>([]);
    var failedGVs = new map<schema.GroupVersion, error>{};
    var resourcesByGV = new map<schema.GroupVersion, ж<metav1.APIResourceList>>{};
    foreach (var (_, aggGroup) in range(aggregatedGroups.Items)) {
        var (group, resources, failed) = convertAPIGroup(aggGroup);
        groups = append(groups, group);
        foreach (var (gv, resourceList) in resources) {
            resourcesByGV[gv] = resourceList;
        }
        foreach (var (gv, err) in failed) {
            failedGVs[gv] = err;
        }
    }
    var groupList = Ꮡ(new metav1.APIGroupList());
    groupList.Groups = new slice<metav1.APIGroup>(0, () => new(nil), len(groups));
    foreach (var (_, group) in range(groups)) {
        groupList.Groups = append(groupList.Groups, group.Value);
    }
    return (groupList, resourcesByGV, failedGVs);
}

internal static (ж<metav1.APIGroup>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>) convertAPIGroup(apidiscovery.APIGroupDiscovery g) {
    var group = Ꮡ(new metav1.APIGroup());
    var gvResources = new map<schema.GroupVersion, ж<metav1.APIResourceList>>{};
    var failedGVs = new map<schema.GroupVersion, error>{};
    group.Name = g.ObjectMeta.Name;
    foreach (var (_, v) in range(g.Versions)) {
        var gv = new schema.GroupVersion(Group: g.Name, Version: v.Version);
        if (v.Freshness == apidiscovery.DiscoveryFreshnessStale) {
            failedGVs[gv] = new StaleGroupVersionError(gv: gv);
            continue;
        }
        var version = new metav1.GroupVersionForDiscovery();
        version.GroupVersion = gv.String();
        version.Version = v.Version;
        group.Versions = append(group.Versions, version);
        if (group.PreferredVersion == (new metav1.GroupVersionForDiscovery())) {
            group.PreferredVersion = version;
        }
        var resourceList = Ꮡ(new metav1.APIResourceList());
        resourceList.GroupVersion = gv.String();
        foreach (var (_, r) in range(v.Resources)) {
            var (resource, err) = convertAPIResource(r);
            if (err == nil) {
                resourceList.APIResources = append(resourceList.APIResources, resource);
            }
            foreach (var (_, subresource) in range(r.Subresources)) {
                var (sr, errΔ1) = convertAPISubresource(resource, subresource);
                if (errΔ1 == nil) {
                    resourceList.APIResources = append(resourceList.APIResources, sr);
                }
            }
        }
        gvResources[gv] = resourceList;
    }
    return (group, gvResources, failedGVs);
}

internal static metav1.GroupVersionKind emptyKind = new metav1.GroupVersionKind();

internal static (metav1.APIResource, error) convertAPIResource(apidiscovery.APIResourceDiscovery @in) {
    var result = new metav1.APIResource(
        Name: @in.Resource,
        SingularName: @in.SingularResource,
        Namespaced: @in.Scope == apidiscovery.ScopeNamespace,
        Verbs: @in.Verbs,
        ShortNames: @in.ShortNames,
        Categories: @in.Categories
    );
    error err = default;
    if (@in.ResponseKind != nil && (@in.ResponseKind.Value) != emptyKind) {
        result.Group = @in.ResponseKind.Group;
        result.Version = @in.ResponseKind.Version;
        result.Kind = @in.ResponseKind.Kind;
    } else {
        err = fmt.Errorf("discovery resource %s missing GVK"u8, @in.Resource);
    }
    return (result, err);
}

internal static (metav1.APIResource, error) convertAPISubresource(metav1.APIResource parent, apidiscovery.APISubresourceDiscovery @in) {
    var result = new metav1.APIResource();
    if (@in.ResponseKind == nil || (@in.ResponseKind.Value) == emptyKind) {
        return (result, fmt.Errorf("subresource %s/%s missing GVK"u8, parent.Name, @in.Subresource));
    }
    result.Name = fmt.Sprintf("%s/%s"u8, parent.Name, @in.Subresource);
    result.SingularName = parent.SingularName;
    result.Namespaced = parent.Namespaced;
    result.Group = @in.ResponseKind.Group;
    result.Version = @in.ResponseKind.Version;
    result.Kind = @in.ResponseKind.Kind;
    result.Verbs = @in.Verbs;
    return (result, default);
}

} // end discovery_package
