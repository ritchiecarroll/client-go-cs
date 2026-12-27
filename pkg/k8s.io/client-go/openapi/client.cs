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
using json = encoding.json_package;
using strings = strings_package;
using Δrest = global::go.k8s.io.client_go.rest_package;
using handler3 = global::go.k8s.io.kube_openapi.pkg.handler3_package;
using encoding;
using global::go.k8s.io.client_go;
using global::go.k8s.io.kube_openapi.pkg;
using url = net.url_package;

partial class openapi_package {

partial interface Client {
    (map<@string, GroupVersion>, error) Paths();
}

partial interface ClientWithContext {
    (map<@string, GroupVersionWithContext>, error) PathsWithContext(context.Context ctx);
}

public static ClientWithContext ToClientWithContext(Client c) {
    if (c == nil) {
        return default;
    }
    var (cΔ1, ok) = c._<ClientWithContext>(ᐧ); if (ok) {
        return cΔ1;
    }
    return new clientWrapperжClientWithContext(Ꮡ(new clientWrapper(
        @delegate: c
    )));
}

partial struct clientWrapper {
    internal Client @delegate;
}

internal static (map<@string, GroupVersionWithContext>, error) PathsWithContext⁔(/*this*/ ref clientWrapper c, context.Context ctx) {
    var (resultWithoutContext, err) = c.@delegate.Paths();
    var result = new map<@string, GroupVersionWithContext>(len(resultWithoutContext));
    foreach (var (key, entry) in resultWithoutContext) {
        result[key] = ToGroupVersionWithContext(entry);
    }
    return (result, err);
}

partial struct client {
    internal Δrest.Interface restClient;
}

public static Client NewClient(Δrest.Interface restClient) {
    return new clientжClient(newClient(restClient));
}

public static ClientWithContext NewClientWithContext(Δrest.Interface restClient) {
    return new clientжClientWithContext(newClient(restClient));
}

internal static ж<client> newClient(Δrest.Interface restClient) {
    return Ꮡ(new client(
        restClient: restClient
    ));
}

internal static (map<@string, GroupVersion>, error) Paths⁔(/*this*/ ж<client> Ꮡc) {
    var (resultWithContext, err) = Ꮡc.PathsWithContext(context.Background());
    var result = new map<@string, GroupVersion>(len(resultWithContext));
    foreach (var (key, entry) in resultWithContext) {
        result[key] = entry._<GroupVersion>();
    }
    return (result, err);
}

internal static (map<@string, GroupVersionWithContext>, error) PathsWithContext⁔(/*this*/ ж<client> Ꮡc, context.Context ctx) {
    ref var c = ref Ꮡc.DerefOrNull();

    var (data, err) = c.restClient.Get().AbsPath("/openapi/v3").Do(ctx).Raw();

    if (err != nil) {
        return (default, err);
    }

    var discoMap = Ꮡ(new handler3.OpenAPIV3Discovery());
    err = json.Unmarshal(data, discoMap.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }

    @string rootPrefix = strings.TrimSuffix(c.restClient.Get().AbsPath("/").URL().Path, "/");
    var result = new map<@string, GroupVersionWithContext>(len(discoMap.Paths));
    foreach (var (k, vᴛ1) in discoMap.Paths) {
        var v = vᴛ1;

        v.ServerRelativeURL = strings.TrimPrefix(v.ServerRelativeURL, rootPrefix);
        var useClientPrefix = strings.HasPrefix(v.ServerRelativeURL, "/openapi/v3");
        result[k] = new groupversionжGroupVersionWithContext(newGroupVersion(Ꮡc, v, useClientPrefix));
    }
    return (result, default);
}

} // end openapi_package
