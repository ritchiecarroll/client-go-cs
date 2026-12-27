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

namespace go.k8s.io.client_go.discovery;

using context = context_package;
using fmt = fmt_package;
using http = net.http_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using kubeversion = global::go.k8s.io.client_go.pkg.version_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using net;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class fake_package {

partial struct FakeDiscovery {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
    public ж<version.Info> FakedServerVersion;
}

internal static discovery.DiscoveryInterface _ᴛ1ʗ = new FakeDiscoveryжDiscoveryInterface(Ꮡ(new FakeDiscovery()));
internal static discovery.DiscoveryInterfaceWithContext _ᴛ2ʗ = new FakeDiscoveryжDiscoveryInterfaceWithContext(Ꮡ(new FakeDiscovery()));

internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion⁔(/*this*/ ж<FakeDiscovery> Ꮡc, @string groupVersion) {
    return Ꮡc.ServerResourcesForGroupVersionWithContext(context.Background(), groupVersion);
}

internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext⁔(/*this*/ ж<FakeDiscovery> Ꮡc, context.Context ctx, @string groupVersion) {
    ref var c = ref Ꮡc.DerefOrNull();

    var action = new testing.ActionImpl(
        Verb: "get",
        Resource: new schema.GroupVersionResource(Resource: "resource")
    );
    var (_, err) = c.Fake.Invokes(action, default); if (err != nil) {
        return (default, err);
    }
    foreach (var (_, resourceList) in range(c.Resources)) {
        if (resourceList.GroupVersion == groupVersion) {
            return (resourceList, default);
        }
    }
    return (default, new errors.StatusErrorжerror(Ꮡ(new errors.StatusError(
        ErrStatus: new metav1.Status(
            ΔStatus: metav1.StatusFailure,
            Code: http.StatusNotFound,
            Reason: metav1.StatusReasonNotFound,
            Message: fmt.Sprintf("the server could not find the requested resource, GroupVersion %q not found"u8, groupVersion)
        )
    ))));
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources⁔(/*this*/ ж<FakeDiscovery> Ꮡc) {
    return Ꮡc.ServerGroupsAndResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext⁔(/*this*/ ж<FakeDiscovery> Ꮡc, context.Context ctx) {
    ref var c = ref Ꮡc.DerefOrNull();

    var (sgs, err) = Ꮡc.ServerGroupsWithContext(ctx);
    if (err != nil) {
        return (default, default, err);
    }
    var resultGroups = slice<ж<metav1.APIGroup>>([]);
    foreach (var i in range(len(sgs.Groups))) {
        resultGroups = append(resultGroups, Ꮡ(sgs.Groups, i));
    }

    var action = new testing.ActionImpl(
        Verb: "get",
        Resource: new schema.GroupVersionResource(Resource: "resource")
    );
    (_, err) = c.Fake.Invokes(action, default); if (err != nil) {
        return (resultGroups, c.Resources, err);
    }
    return (resultGroups, c.Resources, default);
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources⁔(/*this*/ ref FakeDiscovery c) {
    return c.ServerPreferredResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext⁔(/*this*/ ref FakeDiscovery c, context.Context ctx) {
    return (default, default);
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources⁔(/*this*/ ref FakeDiscovery c) {
    return c.ServerPreferredNamespacedResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext⁔(/*this*/ ref FakeDiscovery c, context.Context ctx) {
    return (default, default);
}

internal static (ж<metav1.APIGroupList>, error) ServerGroups⁔(/*this*/ ж<FakeDiscovery> Ꮡc) {
    return Ꮡc.ServerGroupsWithContext(context.Background());
}

internal static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext⁔(/*this*/ ж<FakeDiscovery> Ꮡc, context.Context ctx) {
    ref var c = ref Ꮡc.DerefOrNull();

    var action = new testing.ActionImpl(
        Verb: "get",
        Resource: new schema.GroupVersionResource(Resource: "group")
    );
    {
        var (_, err) = c.Fake.Invokes(action, default); if (err != nil) {
            return (default, err);
        }
    }

    var groups = new map<@string, ж<metav1.APIGroup>>{};

    foreach (var (_, res) in range(c.Resources)) {
        var (gv, err) = schema.ParseGroupVersion(res.GroupVersion);
        if (err != nil) {
            return (default, err);
        }
        var group = groups[gv.Group];
        if (group == nil) {
            group = Ꮡ(new metav1.APIGroup(
                Name: gv.Group,
                PreferredVersion: new metav1.GroupVersionForDiscovery(
                    GroupVersion: res.GroupVersion,
                    Version: gv.Version
                )
            ));
            groups[gv.Group] = group;
        }

        group.Versions = append(group.Versions, new metav1.GroupVersionForDiscovery(
            GroupVersion: res.GroupVersion,
            Version: gv.Version
        ));
    }

    var list = Ꮡ(new metav1.APIGroupList());
    foreach (var (_, apiGroup) in groups) {
        list.Groups = append(list.Groups, apiGroup.Value);
    }

    return (list, default);
}

internal static (ж<version.Info>, error) ServerVersion⁔(/*this*/ ж<FakeDiscovery> Ꮡc) {
    return Ꮡc.ServerVersionWithContext(context.Background());
}

internal static (ж<version.Info>, error) ServerVersionWithContext⁔(/*this*/ ж<FakeDiscovery> Ꮡc, context.Context ctx) {
    ref var c = ref Ꮡc.DerefOrNull();

    var action = new testing.ActionImpl();
    action.Verb = "get";
    action.Resource = new schema.GroupVersionResource(Resource: "version");
    var (_, err) = c.Fake.Invokes(action, default);
    if (err != nil) {
        return (default, err);
    }

    if (c.FakedServerVersion != nil) {
        return (c.FakedServerVersion, default);
    }

    ref var versionInfo = ref heap<version.Info>(kubeversion.Get(), out var ᏑversionInfo);
    return (ᏑversionInfo, default);
}

internal static (ж<openapi_v2.Document>, error) OpenAPISchema⁔(/*this*/ ref FakeDiscovery c) {
    return c.OpenAPISchemaWithContext(context.Background());
}

internal static (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext⁔(/*this*/ ref FakeDiscovery c, context.Context ctx) {
    return (Ꮡ(new openapi_v2.Document()), default);
}

internal static openapi.Client OpenAPIV3⁔(/*this*/ ref FakeDiscovery c) {
    throw panic("unimplemented");
}

internal static openapi.ClientWithContext OpenAPIV3WithContext⁔(/*this*/ ref FakeDiscovery c, context.Context ctx) {
    throw panic("unimplemented");
}

internal static restclient.Interface RESTClient⁔(/*this*/ ref FakeDiscovery c) {
    return default;
}

internal static discovery.DiscoveryInterface WithLegacy⁔(/*this*/ ref FakeDiscovery c) {
    throw panic("unimplemented");
}

internal static discovery.DiscoveryInterfaceWithContext WithLegacyWithContext⁔(/*this*/ ref FakeDiscovery c, context.Context ctx) {
    throw panic("unimplemented");
}

} // end fake_package
