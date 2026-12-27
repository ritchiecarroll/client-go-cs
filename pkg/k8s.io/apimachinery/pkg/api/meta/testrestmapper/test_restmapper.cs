/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api.meta;

using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using reflect = reflect_package;
using ꓸꓸꓸschemaꓸGroupVersion = variadic<global::go.k8s.io.apimachinery.pkg.runtime.schema_package.GroupVersion>;
using ꓸꓸꓸstring = variadic<@string>;

partial class testrestmapper_package {

public static meta.RESTMapper TestOnlyStaticRESTMapper(ж<runtime.Scheme> Ꮡscheme, params ꓸꓸꓸschemaꓸGroupVersion versionPatternsʗp) {
    var versionPatterns = versionPatternsʗp.sslice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var unionMapper = new meta.MultiRESTMapper(new meta.RESTMapper[]{}.slice());
    var unionedGroups = sets.NewString();
    foreach (var (_, enabledVersion) in range(scheme.PrioritizedVersionsAllGroups())) {
        if (!unionedGroups.Has(enabledVersion.Group)) {
            unionedGroups.Insert(enabledVersion.Group);
            unionMapper = append(unionMapper, newRESTMapper(enabledVersion.Group, Ꮡscheme));
        }
    }

    if (len(versionPatterns) != 0) {
        var resourcePriorityΔ1 = slice<schema.GroupVersionResource>([]);
        var kindPriorityΔ1 = slice<schema.GroupVersionKind>([]);
        foreach (var (_, versionPriority) in range(versionPatterns)) {
            resourcePriorityΔ1 = append(resourcePriorityΔ1, versionPriority.WithResource(meta.AnyResource));
            kindPriorityΔ1 = append(kindPriorityΔ1, versionPriority.WithKind(meta.AnyKind));
        }

        return new meta_PriorityRESTMapperᴠRESTMapper(new meta.PriorityRESTMapper(Delegate: new meta_MultiRESTMapperᴠRESTMapper(unionMapper), ResourcePriority: resourcePriorityΔ1, KindPriority: kindPriorityΔ1));
    }

    var prioritizedGroups = slice<@string>(["", "extensions", "metrics"]);
    var (resourcePriority, kindPriority) = prioritiesForGroups(Ꮡscheme, prioritizedGroups.ꓸꓸꓸ);

    var prioritizedGroupsSet = sets.NewString(prioritizedGroups.ꓸꓸꓸ);
    var remainingGroups = new sets.String(new map<@string, sets.Empty>{});
    foreach (var (_, enabledVersion) in range(scheme.PrioritizedVersionsAllGroups())) {
        if (!prioritizedGroupsSet.Has(enabledVersion.Group)) {
            remainingGroups.Insert(enabledVersion.Group);
        }
    }

    var (remainingResourcePriority, remainingKindPriority) = prioritiesForGroups(Ꮡscheme, remainingGroups.List().ꓸꓸꓸ);
    resourcePriority = appendꓸꓸꓸ(resourcePriority, remainingResourcePriority);
    kindPriority = appendꓸꓸꓸ(kindPriority, remainingKindPriority);

    return new meta_PriorityRESTMapperᴠRESTMapper(new meta.PriorityRESTMapper(Delegate: new meta_MultiRESTMapperᴠRESTMapper(unionMapper), ResourcePriority: resourcePriority, KindPriority: kindPriority));
}

internal static (slice<schema.GroupVersionResource>, slice<schema.GroupVersionKind>) prioritiesForGroups(ж<runtime.Scheme> Ꮡscheme, params ꓸꓸꓸstring groupsʗp) {
    var groups = groupsʗp.sslice();
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var resourcePriority = slice<schema.GroupVersionResource>([]);
    var kindPriority = slice<schema.GroupVersionKind>([]);

    foreach (var (_, group) in range(groups)) {
        var availableVersions = scheme.PrioritizedVersionsForGroup(group);
        if (len(availableVersions) > 0) {
            resourcePriority = append(resourcePriority, availableVersions[0].WithResource(meta.AnyResource));
            kindPriority = append(kindPriority, availableVersions[0].WithKind(meta.AnyKind));
        }
    }
    foreach (var (_, group) in range(groups)) {
        resourcePriority = append(resourcePriority, new schema.GroupVersionResource(Group: group, Version: meta.AnyVersion, Resource: meta.AnyResource));
        kindPriority = append(kindPriority, new schema.GroupVersionKind(Group: group, Version: meta.AnyVersion, Kind: meta.AnyKind));
    }

    return (resourcePriority, kindPriority);
}

internal static meta.RESTMapper newRESTMapper(@string group, ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    var mapper = meta.NewDefaultRESTMapper(scheme.PrioritizedVersionsForGroup(group));
    foreach (var (_, gv) in range(scheme.PrioritizedVersionsForGroup(group))) {
        foreach (var (kind, _) in scheme.KnownTypes(gv)) {
            if (ignoredKinds.Has(kind)) {
                continue;
            }
            var scope = meta.RESTScopeNamespace;
            var evalᴛ1 = gv.WithKind(kind);
            var evalᴛ2 = evalᴛ1.GroupKind();
            if (rootScopedKinds[evalᴛ2]) {
                scope = meta.RESTScopeRoot;
            }
            mapper.Add(gv.WithKind(kind), new meta_restScopeжRESTScope(scope));
        }
    }

    return new meta.DefaultRESTMapperжRESTMapper(mapper);
}

[GoLazy] partial class lazyᴛrootScopedKinds { internal static map<schema.GroupKind, bool> rootScopedKinds = new map<schema.GroupKind, bool>{
    [new(Group: "admission.k8s.io", Kind: "AdmissionReview")] = true,

    [new(Group: "admissionregistration.k8s.io", Kind: "ValidatingWebhookConfiguration")] = true,
    [new(Group: "admissionregistration.k8s.io", Kind: "MutatingWebhookConfiguration")] = true,

    [new(Group: "authentication.k8s.io", Kind: "TokenReview")] = true,

    [new(Group: "authorization.k8s.io", Kind: "SubjectAccessReview")] = true,
    [new(Group: "authorization.k8s.io", Kind: "SelfSubjectAccessReview")] = true,
    [new(Group: "authorization.k8s.io", Kind: "SelfSubjectRulesReview")] = true,

    [new(Group: "certificates.k8s.io", Kind: "CertificateSigningRequest")] = true,

    [new(Group: "", Kind: "Node")] = true,
    [new(Group: "", Kind: "Namespace")] = true,
    [new(Group: "", Kind: "PersistentVolume")] = true,
    [new(Group: "", Kind: "ComponentStatus")] = true,

    [new(Group: "rbac.authorization.k8s.io", Kind: "ClusterRole")] = true,
    [new(Group: "rbac.authorization.k8s.io", Kind: "ClusterRoleBinding")] = true,

    [new(Group: "scheduling.k8s.io", Kind: "PriorityClass")] = true,

    [new(Group: "storage.k8s.io", Kind: "StorageClass")] = true,
    [new(Group: "storage.k8s.io", Kind: "VolumeAttachment")] = true,

    [new(Group: "apiextensions.k8s.io", Kind: "CustomResourceDefinition")] = true,

    [new(Group: "apiserver.k8s.io", Kind: "AdmissionConfiguration")] = true,

    [new(Group: "audit.k8s.io", Kind: "Event")] = true,
    [new(Group: "audit.k8s.io", Kind: "Policy")] = true,

    [new(Group: "apiregistration.k8s.io", Kind: "APIService")] = true,

    [new(Group: "metrics.k8s.io", Kind: "NodeMetrics")] = true,

    [new(Group: "wardle.example.com", Kind: "Fischer")] = true
}; }

internal static sets.String ignoredKinds = sets.NewString(
    "ListOptions",
    "DeleteOptions",
    "Status",
    "PodLogOptions",
    "PodExecOptions",
    "PodAttachOptions",
    "PodPortForwardOptions",
    "PodProxyOptions",
    "NodeProxyOptions",
    "ServiceProxyOptions");

} // end testrestmapper_package
