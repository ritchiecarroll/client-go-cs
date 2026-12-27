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
using url = net.url_package;
using handler3 = global::go.k8s.io.kube_openapi.pkg.handler3_package;
using global::go.k8s.io.client_go;
using global::go.k8s.io.kube_openapi.pkg;
using net;
using Δrest = global::go.k8s.io.client_go.rest_package;

partial class openapi_package {

public static readonly @string ContentTypeOpenAPIV3PB = "application/com.github.proto-openapi.spec.v3@v1.0+protobuf"u8;

partial interface GroupVersion {
    (slice<byte>, error) Schema(@string contentType);
    @string ServerRelativeURL();
}

partial interface GroupVersionWithContext {
    (slice<byte>, error) SchemaWithContext(context.Context ctx, @string contentType);
    @string ServerRelativeURL();
}

public static GroupVersionWithContext ToGroupVersionWithContext(GroupVersion gv) {
    if (gv == nil) {
        return default;
    }
    var (gvΔ1, ok) = gv._<GroupVersionWithContext>(ᐧ); if (ok) {
        return gvΔ1;
    }
    return new groupVersionWrapperжGroupVersionWithContext(Ꮡ(new groupVersionWrapper(
        GroupVersion: gv
    )));
}

partial struct groupVersionWrapper {
    /*embed*/ public GroupVersion GroupVersion;
}

internal static (slice<byte>, error) SchemaWithContext⁔(/*this*/ ref groupVersionWrapper gv, context.Context ctx, @string contentType) {
    return gv.GroupVersion.Schema(contentType);
}

partial struct groupversion {
    internal ж<client> client;
    internal handler3.OpenAPIV3DiscoveryGroupVersion item;
    internal bool useClientPrefix;
}

internal static GroupVersion _ᴛ1ʗ = new groupversionжGroupVersion(Ꮡ(new groupversion()));
internal static GroupVersionWithContext _ᴛ2ʗ = new groupversionжGroupVersionWithContext(Ꮡ(new groupversion()));

internal static ж<groupversion> newGroupVersion(ж<client> client, handler3.OpenAPIV3DiscoveryGroupVersion item, bool useClientPrefix) {
    return Ꮡ(new groupversion(client: client, item: item, useClientPrefix: useClientPrefix));
}

internal static (slice<byte>, error) Schema⁔(/*this*/ ref groupversion g, @string contentType) {
    return g.SchemaWithContext(context.Background(), contentType);
}

internal static (slice<byte>, error) SchemaWithContext⁔(/*this*/ ref groupversion g, context.Context ctx, @string contentType) {
    if (!g.useClientPrefix) {
        return g.client.restClient.Get().RequestURI(g.item.ServerRelativeURL).SetHeader("Accept", contentType).Do(ctx).Raw();
    }

    var (locator, err) = url.Parse(g.item.ServerRelativeURL);
    if (err != nil) {
        return (default, err);
    }

    var path = g.client.restClient.Get().AbsPath(locator.Path).SetHeader("Accept", contentType);

    foreach (var (k, value) in locator.Query()) {
        foreach (var (_, v) in range(value)) {
            path.Param(k, v);
        }
    }

    return path.Do(ctx).Raw();
}

internal static @string ServerRelativeURL⁔(/*this*/ ref groupversion g) {
    return g.item.ServerRelativeURL;
}

} // end openapi_package
