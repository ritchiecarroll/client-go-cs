/*
Copyright 2015 The Kubernetes Authors.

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
using goerrors = errors_package;
using fmt = fmt_package;
using mime = mime_package;
using http = net.http_package;
using url = net.url_package;
using sort = sort_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using proto = google.golang.org.protobuf.proto_package;
using apidiscoveryv2 = global::go.k8s.io.api.apidiscovery.v2_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using encoding;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.kubernetes;
using google.golang.org.protobuf;
using net;
using protoreflect = google.golang.org.protobuf.reflect.protoreflect_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v2 = global::go.k8s.io.api.apidiscovery.v2_package;
using Δrest = global::go.k8s.io.client_go.rest_package;

partial class discovery_package {

internal static UntypedInt defaultRetries => 2;
internal static readonly @string openAPIV2mimePb = "application/com.github.proto-openapi.spec.v2@v1.0+protobuf"u8;
internal static time.Duration defaultTimeout => /* 32 * time.Second */ 32000000000;
internal static UntypedInt defaultBurst => 300;
public static readonly @string AcceptV1 = "application/json";
public static readonly @string AcceptV2 = "application/json;g=apidiscovery.k8s.io;v=v2;as=APIGroupDiscoveryList";
public static readonly @string AcceptV2NoPeer = "application/json;g=apidiscovery.k8s.io;v=v2;as=APIGroupDiscoveryList;profile=nopeer";
internal static readonly @string acceptDiscoveryFormats = "application/json;g=apidiscovery.k8s.io;v=v2;as=APIGroupDiscoveryList,application/json";

internal static schema.GroupVersionKind v2GVK = new schema.GroupVersionKind(Group: "apidiscovery.k8s.io", Version: "v2", Kind: "APIGroupDiscoveryList");

partial interface DiscoveryInterface :
    ServerGroupsInterface,
    ServerResourcesInterface,
    ServerVersionInterface,
    OpenAPISchemaInterface,
    OpenAPIV3SchemaInterface
{
    restclient.Interface RESTClient();
    DiscoveryInterface WithLegacy();
}

partial interface DiscoveryInterfaceWithContext :
    ServerGroupsInterfaceWithContext,
    ServerResourcesInterfaceWithContext,
    ServerVersionInterfaceWithContext,
    OpenAPISchemaInterfaceWithContext,
    OpenAPIV3SchemaInterfaceWithContext
{
    restclient.Interface RESTClient();
    DiscoveryInterfaceWithContext WithLegacyWithContext(context.Context ctx);
}

partial interface DiscoveryInterfaces :
    DiscoveryInterface,
    DiscoveryInterfaceWithContext
{
    new restclient.Interface RESTClient();
}

public static DiscoveryInterfaceWithContext ToDiscoveryInterfaceWithContext(DiscoveryInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<DiscoveryInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new discoveryInterfaceWrapperжDiscoveryInterfaceWithContext(Ꮡ(new discoveryInterfaceWrapper(
        ServerGroupsInterfaceWithContext: ToServerGroupsInterfaceWithContext(i),
        ServerResourcesInterfaceWithContext: ToServerResourcesInterfaceWithContext(i),
        ServerVersionInterfaceWithContext: ToServerVersionInterfaceWithContext(i),
        OpenAPISchemaInterfaceWithContext: ToOpenAPISchemaInterfaceWithContext(i),
        OpenAPIV3SchemaInterfaceWithContext: OpenAPIV3ToSchemaInterfaceWithContext(i),
        @delegate: i
    )));
}

partial struct discoveryInterfaceWrapper {
    /*embed*/ public ServerGroupsInterfaceWithContext ServerGroupsInterfaceWithContext;
    /*embed*/ public ServerResourcesInterfaceWithContext ServerResourcesInterfaceWithContext;
    /*embed*/ public ServerVersionInterfaceWithContext ServerVersionInterfaceWithContext;
    /*embed*/ public OpenAPISchemaInterfaceWithContext OpenAPISchemaInterfaceWithContext;
    /*embed*/ public OpenAPIV3SchemaInterfaceWithContext OpenAPIV3SchemaInterfaceWithContext;
    internal DiscoveryInterface @delegate;
}

internal static partial restclient.Interface RESTClient⁔(/*this*/ ref discoveryInterfaceWrapper i) {
    return i.@delegate.RESTClient();
}

internal static partial DiscoveryInterfaceWithContext WithLegacyWithContext⁔(/*this*/ ref discoveryInterfaceWrapper i, context.Context ctx) {
    return ToDiscoveryInterfaceWithContext(i.@delegate.WithLegacy());
}

partial interface AggregatedDiscoveryInterface :
    DiscoveryInterface
{
    (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResources();
}

partial interface AggregatedDiscoveryInterfaceWithContext :
    DiscoveryInterfaceWithContext
{
    (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext(context.Context ctx);
}

public static AggregatedDiscoveryInterfaceWithContext ToAggregatedDiscoveryInterfaceWithContext(AggregatedDiscoveryInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<AggregatedDiscoveryInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new aggregatedDiscoveryInterfaceWrapperжAggregatedDiscoveryInterfaceWithContext(Ꮡ(new aggregatedDiscoveryInterfaceWrapper(
        DiscoveryInterfaceWithContext: ToDiscoveryInterfaceWithContext(i),
        @delegate: i
    )));
}

partial struct aggregatedDiscoveryInterfaceWrapper {
    /*embed*/ public DiscoveryInterfaceWithContext DiscoveryInterfaceWithContext;
    internal AggregatedDiscoveryInterface @delegate;
}

internal static partial (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext⁔(/*this*/ ref aggregatedDiscoveryInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.GroupsAndMaybeResources();
}

partial interface CachedDiscoveryInterface :
    DiscoveryInterface
{
    bool Fresh();
    void Invalidate();
}

partial interface CachedDiscoveryInterfaceWithContext :
    DiscoveryInterfaceWithContext
{
    bool FreshWithContext(context.Context ctx);
    void InvalidateWithContext(context.Context ctx);
}

public static CachedDiscoveryInterfaceWithContext ToCachedDiscoveryInterfaceWithContext(CachedDiscoveryInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<CachedDiscoveryInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new cachedDiscoveryInterfaceWrapperжCachedDiscoveryInterfaceWithContext(Ꮡ(new cachedDiscoveryInterfaceWrapper(
        DiscoveryInterfaceWithContext: ToDiscoveryInterfaceWithContext(i),
        @delegate: i
    )));
}

partial struct cachedDiscoveryInterfaceWrapper {
    /*embed*/ public DiscoveryInterfaceWithContext DiscoveryInterfaceWithContext;
    internal CachedDiscoveryInterface @delegate;
}

internal static partial bool FreshWithContext⁔(/*this*/ ref cachedDiscoveryInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.Fresh();
}

internal static partial void InvalidateWithContext⁔(/*this*/ ref cachedDiscoveryInterfaceWrapper i, context.Context ctx) {
    i.@delegate.Invalidate();
}

partial interface ServerGroupsInterface {
    (ж<metav1.APIGroupList>, error) ServerGroups();
}

partial interface ServerGroupsInterfaceWithContext {
    (ж<metav1.APIGroupList>, error) ServerGroupsWithContext(context.Context ctx);
}

public static ServerGroupsInterfaceWithContext ToServerGroupsInterfaceWithContext(ServerGroupsInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<ServerGroupsInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new serverGroupsInterfaceWrapperжServerGroupsInterfaceWithContext(Ꮡ(new serverGroupsInterfaceWrapper(
        @delegate: i
    )));
}

partial struct serverGroupsInterfaceWrapper {
    internal ServerGroupsInterface @delegate;
}

internal static partial (ж<metav1.APIGroupList>, error) ServerGroupsWithContext⁔(/*this*/ ref serverGroupsInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.ServerGroups();
}

partial interface ServerResourcesInterface {
    (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion(@string groupVersion);
    (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources();
    (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources();
    (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources();
}

partial interface ServerResourcesInterfaceWithContext {
    (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext(context.Context ctx, @string groupVersion);
    (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(context.Context ctx);
    (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(context.Context ctx);
    (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(context.Context ctx);
}

public static ServerResourcesInterfaceWithContext ToServerResourcesInterfaceWithContext(ServerResourcesInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<ServerResourcesInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new serverResourcesInterfaceWrapperжServerResourcesInterfaceWithContext(Ꮡ(new serverResourcesInterfaceWrapper(
        @delegate: i
    )));
}

partial struct serverResourcesInterfaceWrapper {
    internal ServerResourcesInterface @delegate;
}

internal static partial (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext⁔(/*this*/ ref serverResourcesInterfaceWrapper i, context.Context ctx, @string groupVersion) {
    return i.@delegate.ServerResourcesForGroupVersion(groupVersion);
}

internal static partial (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext⁔(/*this*/ ref serverResourcesInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.ServerGroupsAndResources();
}

internal static partial (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext⁔(/*this*/ ref serverResourcesInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.ServerPreferredResources();
}

internal static partial (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext⁔(/*this*/ ref serverResourcesInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.ServerPreferredNamespacedResources();
}

partial interface ServerVersionInterface {
    (ж<version.Info>, error) ServerVersion();
}

partial interface ServerVersionInterfaceWithContext {
    (ж<version.Info>, error) ServerVersionWithContext(context.Context ctx);
}

public static ServerVersionInterfaceWithContext ToServerVersionInterfaceWithContext(ServerVersionInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<ServerVersionInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new serverVersionInterfaceWrapperжServerVersionInterfaceWithContext(Ꮡ(new serverVersionInterfaceWrapper(
        @delegate: i
    )));
}

partial struct serverVersionInterfaceWrapper {
    internal ServerVersionInterface @delegate;
}

internal static partial (ж<version.Info>, error) ServerVersionWithContext⁔(/*this*/ ref serverVersionInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.ServerVersion();
}

partial interface OpenAPISchemaInterface {
    (ж<openapi_v2.Document>, error) OpenAPISchema();
}

partial interface OpenAPISchemaInterfaceWithContext {
    (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext(context.Context ctx);
}

public static OpenAPISchemaInterfaceWithContext ToOpenAPISchemaInterfaceWithContext(OpenAPISchemaInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<OpenAPISchemaInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new openAPISchemaInterfaceWrapperжOpenAPISchemaInterfaceWithContext(Ꮡ(new openAPISchemaInterfaceWrapper(
        @delegate: i
    )));
}

partial struct openAPISchemaInterfaceWrapper {
    internal OpenAPISchemaInterface @delegate;
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext⁔(/*this*/ ref openAPISchemaInterfaceWrapper i, context.Context ctx) {
    return i.@delegate.OpenAPISchema();
}

partial interface OpenAPIV3SchemaInterface {
    openapi.Client OpenAPIV3();
}

partial interface OpenAPIV3SchemaInterfaceWithContext {
    openapi.ClientWithContext OpenAPIV3WithContext(context.Context ctx);
}

public static OpenAPIV3SchemaInterfaceWithContext OpenAPIV3ToSchemaInterfaceWithContext(OpenAPIV3SchemaInterface i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<OpenAPIV3SchemaInterfaceWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new openAPIV3SchemaInterfaceWrapperжOpenAPIV3SchemaInterfaceWithContext(Ꮡ(new openAPIV3SchemaInterfaceWrapper(
        @delegate: i
    )));
}

partial struct openAPIV3SchemaInterfaceWrapper {
    internal OpenAPIV3SchemaInterface @delegate;
}

internal static partial openapi.ClientWithContext OpenAPIV3WithContext⁔(/*this*/ ref openAPIV3SchemaInterfaceWrapper i, context.Context ctx) {
    return ToOpenAPIClientWithContext(i.@delegate.OpenAPIV3());
}

public static openapi.ClientWithContext ToOpenAPIClientWithContext(openapi.Client i) {
    if (i == nil) {
        return default;
    }
    var (iΔ1, ok) = i._<openapi.ClientWithContext>(ᐧ); if (ok) {
        return iΔ1;
    }
    return new openAPIClientWrapperжClientWithContext(Ꮡ(new openAPIClientWrapper(
        @delegate: i
    )));
}

partial struct openAPIClientWrapper {
    internal openapi.Client @delegate;
}

internal static (map<@string, openapi.GroupVersionWithContext>, error) PathsWithContext⁔(/*this*/ ref openAPIClientWrapper i, context.Context ctx) {
    var (resultWithoutContext, err) = i.@delegate.Paths();
    var result = new map<@string, openapi.GroupVersionWithContext>(len(resultWithoutContext));
    foreach (var (key, entry) in resultWithoutContext) {
        result[key] = openapi.ToGroupVersionWithContext(entry);
    }
    return (result, err);
}

partial struct DiscoveryClient {
    internal restclient.Interface restClient;
    public @string LegacyPrefix;
    public bool UseLegacyDiscovery;
    public bool NoPeerDiscovery;
}

internal static AggregatedDiscoveryInterface _ᴛ1ʗ = new DiscoveryClientжAggregatedDiscoveryInterface(Ꮡ(new DiscoveryClient()));

internal static metav1.APIGroup /*apiGroup*/ apiVersionsToAPIGroup(ref metav1.APIVersions apiVersions) {
    metav1.APIGroup apiGroup = new(nil);

    var groupVersions = slice<metav1.GroupVersionForDiscovery>([]);
    foreach (var (_, version) in range(apiVersions.Versions)) {
        var groupVersion = new metav1.GroupVersionForDiscovery(
            GroupVersion: version,
            Version: version
        );
        groupVersions = append(groupVersions, groupVersion);
    }
    apiGroup.Versions = groupVersions;
    apiGroup.PreferredVersion = groupVersions[0];
    return apiGroup;
}

internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResources⁔(/*this*/ ref DiscoveryClient d) {
    return d.GroupsAndMaybeResourcesWithContext(context.Background());
}

internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    var errΔ1 = ctx.Err(); if (errΔ1 != nil) {
        return (default, default, default, errΔ1);
    }

    var (groups, resources, failedGVs, err) = d.downloadLegacy(ctx);
    if (err != nil) {
        return (default, default, default, err);
    }
    var (apiGroups, apiResources, failedApisGVs, aerr) = d.downloadAPIs(ctx);
    if (aerr != nil) {
        return (default, default, default, aerr);
    }
    foreach (var (_, group) in range(apiGroups.Groups)) {
        groups.Groups = append(groups.Groups, group);
    }
    if (resources != nil && apiResources != nil) {
        foreach (var (gv, resourceList) in apiResources) {
            resources[gv] = resourceList;
        }
    } else if (resources != nil) {
        resources = default;
    }
    foreach (var (gv, errΔ2) in failedApisGVs) {
        failedGVs[gv] = errΔ2;
    }
    return (groups, resources, failedGVs, err);
}

internal static partial (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) downloadLegacy⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    @string accept = selectDiscoveryAcceptHeader(d.UseLegacyDiscovery, d.NoPeerDiscovery);
    ref var responseContentType = ref heap(new @string(), out var ᏑresponseContentType);
    var (body, err) = d.restClient.Get().AbsPath("/api").SetHeader("Accept", accept).Do(ctx).ContentType(ᏑresponseContentType).Raw();
    var apiGroupList = Ꮡ(new metav1.APIGroupList());
    var failedGVs = new map<schema.GroupVersion, error>{};
    if (err != nil) {
        if (errors.IsNotFound(err)) {
            var emptyGVMap = new map<schema.GroupVersion, ж<metav1.APIResourceList>>{};
            return (apiGroupList, emptyGVMap, failedGVs, default);
        } else {
            return (default, default, default, err);
        }
    }

    map<schema.GroupVersion, ж<metav1.APIResourceList>> resourcesByGV = default;
    var (isGVK, _) = ContentTypeIsGVK(responseContentType, v2GVK); if (isGVK) {
        ref var aggregatedDiscovery = ref heap(new apidiscoveryv2.APIGroupDiscoveryList(), out var ᏑaggregatedDiscovery);
        err = json.Unmarshal(body, ᏑaggregatedDiscovery);
        if (err != nil) {
            return (default, default, default, err);
        }
        (apiGroupList, resourcesByGV, failedGVs) = SplitGroupsAndResources(aggregatedDiscovery);
    } else {
        ref var v = ref heap(new metav1.APIVersions(), out var Ꮡv);
        err = json.Unmarshal(body, Ꮡv);
        if (err != nil) {
            return (default, default, default, err);
        }
        var apiGroup = new metav1.APIGroup();
        if (len(v.Versions) != 0) {
            apiGroup = apiVersionsToAPIGroup(ref v);
        }
        apiGroupList.Groups = [apiGroup];
    }

    return (apiGroupList, resourcesByGV, failedGVs, default);
}

internal static partial (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) downloadAPIs⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    @string accept = selectDiscoveryAcceptHeader(d.UseLegacyDiscovery, d.NoPeerDiscovery);
    ref var responseContentType = ref heap(new @string(), out var ᏑresponseContentType);
    var (body, err) = d.restClient.Get().AbsPath("/apis").SetHeader("Accept", accept).Do(ctx).ContentType(ᏑresponseContentType).Raw();
    if (err != nil) {
        return (default, default, default, err);
    }

    var apiGroupList = Ꮡ(new metav1.APIGroupList());
    var failedGVs = new map<schema.GroupVersion, error>{};
    map<schema.GroupVersion, ж<metav1.APIResourceList>> resourcesByGV = default;
    var (isGVK, _) = ContentTypeIsGVK(responseContentType, v2GVK); if (isGVK) {
        ref var aggregatedDiscovery = ref heap(new apidiscoveryv2.APIGroupDiscoveryList(), out var ᏑaggregatedDiscovery);
        err = json.Unmarshal(body, ᏑaggregatedDiscovery);
        if (err != nil) {
            return (default, default, default, err);
        }
        (apiGroupList, resourcesByGV, failedGVs) = SplitGroupsAndResources(aggregatedDiscovery);
    } else {
        err = json.Unmarshal(body, apiGroupList.OrTypedNil());
        if (err != nil) {
            return (default, default, default, err);
        }
    }

    return (apiGroupList, resourcesByGV, failedGVs, default);
}

internal static @string selectDiscoveryAcceptHeader(bool useLegacy, bool nopeer) {
    if (useLegacy) {
        return AcceptV1;
    }
    if (nopeer) {
        return AcceptV2NoPeer + ","u8 + acceptDiscoveryFormats;
    }
    return acceptDiscoveryFormats;
}

public static (bool, error) ContentTypeIsGVK(@string contentType, schema.GroupVersionKind gvk) {
    var (@base, @params, err) = mime.ParseMediaType(contentType);
    if (err != nil) {
        return (false, err);
    }
    var gvkMatch = runtime.ContentTypeJSON == @base && @params["g"] == gvk.Group && @params["v"] == gvk.Version && @params["as"] == gvk.Kind;
    return (gvkMatch, default);
}

internal static (ж<metav1.APIGroupList>, error) ServerGroups⁔(/*this*/ ref DiscoveryClient d) {
    return d.ServerGroupsWithContext(context.Background());
}

internal static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    var (groups, _, _, err) = d.GroupsAndMaybeResourcesWithContext(ctx);
    if (err != nil) {
        return (default, err);
    }
    return (groups, default);
}

internal static partial (ж<metav1.APIResourceList> resources, error err) ServerResourcesForGroupVersion⁔(/*this*/ ref DiscoveryClient d, @string groupVersion) {
    return d.ServerResourcesForGroupVersionWithContext(context.Background(), groupVersion);
}

internal static partial (ж<metav1.APIResourceList> resources, error err) ServerResourcesForGroupVersionWithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx, @string groupVersion) {
    ж<metav1.APIResourceList> resources = default;
    error err = default;

    var urlΔ1 = new url.URL();
    if (len(groupVersion) == 0) {
        return (default, fmt.Errorf("groupVersion shouldn't be empty"u8));
    }
    if (len(d.LegacyPrefix) > 0 && groupVersion == "v1"u8) {
        urlΔ1.Path = d.LegacyPrefix + "/"u8 + groupVersion;
    } else {
        urlΔ1.Path = "/apis/"u8 + groupVersion;
    }
    resources = Ꮡ(new metav1.APIResourceList(
        GroupVersion: groupVersion
    ));
    err = d.restClient.Get().AbsPath(urlΔ1.String()).Do(ctx).Into(new metav1.APIResourceListжObject(resources));
    if (err != nil) {
        if (groupVersion == "v1"u8 && errors.IsNotFound(err)) {
            return (resources, default);
        }
        return (default, err);
    }
    return (resources, default);
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources⁔(/*this*/ ж<DiscoveryClient> Ꮡd) {
    return Ꮡd.ServerGroupsAndResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext⁔(/*this*/ ж<DiscoveryClient> Ꮡd, context.Context ctx) {
    return withRetries(ctx, defaultRetries, [GoFunc("(*DiscoveryClient).ServerGroupsAndResourcesWithContext.func1")] () => ServerGroupsAndResourcesWithContext(ctx, new DiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd)));
}

partial struct ErrGroupDiscoveryFailed {
    public map<schema.GroupVersion, error> Groups;
}

internal static @string Error⁔(/*this*/ ref ErrGroupDiscoveryFailed e) {
    slice<@string> groups = default;
    foreach (var (k, v) in e.Groups) {
        groups = append(groups, fmt.Sprintf("%s: %v"u8, k, v));
    }
    sort.Strings(groups);
    return fmt.Sprintf("unable to retrieve the complete list of server APIs: %s"u8, strings.Join(groups, ", "));
}

internal static bool Is⁔(/*this*/ ref ErrGroupDiscoveryFailed e, error target) {
    var (_, ok) = target._<ж<ErrGroupDiscoveryFailed>>(ᐧ);
    return ok;
}

public static bool IsGroupDiscoveryFailedError(error err) {
    var (_, ok) = err._<ж<ErrGroupDiscoveryFailed>>(ᐧ);
    return err != nil && ok;
}

public static (map<schema.GroupVersion, error>, bool) GroupDiscoveryFailedErrorGroups(error err) {
    ref var groupDiscoveryError = ref heap<ж<ErrGroupDiscoveryFailed>>(out var ᏑgroupDiscoveryError);
    if (err != nil && goerrors.As(err, ᏑgroupDiscoveryError)) {
        return (groupDiscoveryError.Groups, true);
    }
    return (default, false);
}

public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources(DiscoveryInterface d) {
    return ServerGroupsAndResourcesWithContext(context.Background(), ToDiscoveryInterfaceWithContext(d));
}

public static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext(context.Context ctx, DiscoveryInterfaceWithContext d) {
    var errΔ1 = ctx.Err(); if (errΔ1 != nil) {
        return (default, default, errΔ1);
    }

    ж<metav1.APIGroupList> sgs = default;
    slice<ж<metav1.APIResourceList>> resources = default;
    map<schema.GroupVersion, error> failedGVs = default;
    error err = default;

    var (ad, ok) = d._<AggregatedDiscoveryInterfaceWithContext>(ᐧ);
    if (!ok) {
        var (ad2, ok2) = d._<AggregatedDiscoveryInterface>(ᐧ); if (ok2) {
            ad = ToAggregatedDiscoveryInterfaceWithContext(ad2);
            ok = true;
        }
    }
    if (ok) {
        map<schema.GroupVersion, ж<metav1.APIResourceList>> resourcesByGV = default;
        (sgs, resourcesByGV, failedGVs, err) = ad.GroupsAndMaybeResourcesWithContext(ctx);
        foreach (var (_, resourceList) in resourcesByGV) {
            resources = append(resources, resourceList);
        }
    } else {
        (sgs, err) = d.ServerGroupsWithContext(ctx);
    }

    if (sgs == nil) {
        return (default, default, err);
    }
    var resultGroups = slice<ж<metav1.APIGroup>>([]);
    foreach (var i in range(len(sgs.Groups))) {
        resultGroups = append(resultGroups, Ꮡ(sgs.Groups, i));
    }
    if (resources != nil) {
        error ferr = default;
        if (len(failedGVs) > 0) {
            ferr = new ErrGroupDiscoveryFailedжerror(Ꮡ(new ErrGroupDiscoveryFailed(Groups: failedGVs)));
        }
        return (resultGroups, resources, ferr);
    }

    var (groupVersionResources, failedGroups) = fetchGroupVersionResources(ctx, d, ref (sgs).DerefOrNull());

    var result = slice<ж<metav1.APIResourceList>>([]);
    foreach (var (_, apiGroup) in range(sgs.Groups)) {
        foreach (var (_, version) in range(apiGroup.Versions)) {
            var gv = new schema.GroupVersion(Group: apiGroup.Name, Version: version.Version);
            var (resourcesΔ1, okΔ1) = groupVersionResources[gv, ꟷ]; if (okΔ1) {
                result = append(result, resourcesΔ1);
            }
        }
    }

    if (len(failedGroups) == 0) {
        return (resultGroups, result, default);
    }

    return (resultGroups, result, new ErrGroupDiscoveryFailedжerror(Ꮡ(new ErrGroupDiscoveryFailed(Groups: failedGroups))));
}

public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources(DiscoveryInterface d) {
    return ServerPreferredResourcesWithContext(context.Background(), ToDiscoveryInterfaceWithContext(d));
}

public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext(context.Context ctx, DiscoveryInterfaceWithContext d) {
    var errΔ1 = ctx.Err(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    ж<metav1.APIGroupList> serverGroupList = default;
    map<schema.GroupVersion, error> failedGroups = default;
    map<schema.GroupVersion, ж<metav1.APIResourceList>> groupVersionResources = default;
    error err = default;

    var (ad, ok) = d._<AggregatedDiscoveryInterfaceWithContext>(ᐧ);
    if (!ok) {
        var (ad2, ok2) = d._<AggregatedDiscoveryInterface>(ᐧ); if (ok2) {
            ad = ToAggregatedDiscoveryInterfaceWithContext(ad2);
            ok = true;
        }
    }
    if (ok) {
        (serverGroupList, groupVersionResources, failedGroups, err) = ad.GroupsAndMaybeResourcesWithContext(ctx);
    } else {
        (serverGroupList, err) = d.ServerGroupsWithContext(ctx);
    }
    if (err != nil) {
        return (default, err);
    }
    if (groupVersionResources == nil) {
        (groupVersionResources, failedGroups) = fetchGroupVersionResources(ctx, d, ref (serverGroupList).DerefOrNull());
    }

    var result = slice<ж<metav1.APIResourceList>>([]);
    var grVersions = new map<schema.GroupResource, @string>{};
    var grAPIResources = new map<schema.GroupResource, ж<metav1.APIResource>>{};
    var gvAPIResourceLists = new map<schema.GroupVersion, ж<metav1.APIResourceList>>{};

    foreach (var (_, apiGroup) in range(serverGroupList.Groups)) {
        foreach (var (_, version) in range(apiGroup.Versions)) {
            var groupVersion = new schema.GroupVersion(Group: apiGroup.Name, Version: version.Version);

            var (apiResourceList, okΔ1) = groupVersionResources[groupVersion, ꟷ];
            if (!okΔ1) {
                continue;
            }

            ref var emptyAPIResourceList = ref heap<metav1.APIResourceList>(new metav1.APIResourceList(
                GroupVersion: version.GroupVersion
            ), out var ᏑemptyAPIResourceList);
            gvAPIResourceLists[groupVersion] = ᏑemptyAPIResourceList;
            result = append(result, ᏑemptyAPIResourceList);

            foreach (var i in range(len(apiResourceList.APIResources))) {
                var apiResource = Ꮡ(apiResourceList.APIResources, i);
                if (strings.Contains(apiResource.Name, "/")) {
                    continue;
                }
                var gv = new schema.GroupResource(Group: apiGroup.Name, Resource: apiResource.Name);
                var (_, okΔ2) = grAPIResources[gv, ꟷ]; if (okΔ2 && version.Version != apiGroup.PreferredVersion.Version) {
                    continue;
                }
                grVersions[gv] = version.Version;
                grAPIResources[gv] = apiResource;
            }
        }
    }

    foreach (var (groupResource, apiResource) in grAPIResources) {
        @string version = grVersions[groupResource];
        var groupVersion = new schema.GroupVersion(Group: groupResource.Group, Version: version);
        var apiResourceList = gvAPIResourceLists[groupVersion];
        apiResourceList.APIResources = append(apiResourceList.APIResources, apiResource.Value);
    }

    if (len(failedGroups) == 0) {
        return (result, default);
    }

    return (result, new ErrGroupDiscoveryFailedжerror(Ꮡ(new ErrGroupDiscoveryFailed(Groups: failedGroups))));
}

internal static partial (map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>) fetchGroupVersionResources(context.Context ctx, DiscoveryInterfaceWithContext d, ref metav1.APIGroupList apiGroups) {
    var groupVersionResources = new map<schema.GroupVersion, ж<metav1.APIResourceList>>();
    var failedGroups = new map<schema.GroupVersion, error>();

    var wg = Ꮡ(new sync.WaitGroup());
    var resultLock = Ꮡ(new sync.Mutex());
    foreach (var (_, apiGroup) in range(apiGroups.Groups)) {
        foreach (var (_, version) in range(apiGroup.Versions)) {
            ref var groupVersion = ref heap<schema.GroupVersion>(new schema.GroupVersion(Group: apiGroup.Name, Version: version.Version), out var ᏑgroupVersion);
            wg.Add(1);
            var failedGroupsʗ1 = failedGroups;
            var groupVersionʗ1 = groupVersion;
            var groupVersionResourcesʗ1 = groupVersionResources;
            var resultLockʗ1 = resultLock;
            var wgʗ1 = wg;
            goǃ([GoFunc("fetchGroupVersionResources.func1")] () => { GoFrame ᒐ = default; try {
                var wgʗ2 = wgʗ1;
                defer(wgʗ2.Done, ref ᒐ);
                defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);

                var (apiResourceList, err) = d.ServerResourcesForGroupVersionWithContext(ctx, groupVersionʗ1.String());

                resultLockʗ1.Lock();
                var resultLockʗ2 = resultLockʗ1;
                defer(resultLockʗ2.Unlock, ref ᒐ);

                if (err != nil) {
                    failedGroupsʗ1[groupVersionʗ1] = err;
                }
                if (apiResourceList != nil) {
                    groupVersionResourcesʗ1[groupVersionʗ1] = apiResourceList;
                }
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
        }
    }
    wg.Wait();

    return (groupVersionResources, failedGroups);
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources⁔(/*this*/ ж<DiscoveryClient> Ꮡd) {
    var (_, rs, err) = withRetries(context.Background(), defaultRetries, [GoFunc("(*DiscoveryClient).ServerPreferredResources.func1")] () => {
        var (rsΔ1, errΔ1) = ServerPreferredResources(new DiscoveryClientжDiscoveryInterface(Ꮡd));
        return (default, rsΔ1, errΔ1);
    });
    return (rs, err);
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext⁔(/*this*/ ж<DiscoveryClient> Ꮡd, context.Context ctx) {
    var (_, rs, err) = withRetries(ctx, defaultRetries, [GoFunc("(*DiscoveryClient).ServerPreferredResourcesWithContext.func1")] () => {
        var (rsΔ1, errΔ1) = ServerPreferredResourcesWithContext(ctx, new DiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd));
        return (default, rsΔ1, errΔ1);
    });
    return (rs, err);
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources⁔(/*this*/ ж<DiscoveryClient> Ꮡd) {
    return ServerPreferredNamespacedResources(new DiscoveryClientжDiscoveryInterface(Ꮡd));
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext⁔(/*this*/ ж<DiscoveryClient> Ꮡd, context.Context ctx) {
    return ServerPreferredNamespacedResourcesWithContext(ctx, new DiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd));
}

public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources(DiscoveryInterface d) {
    return ServerPreferredNamespacedResourcesWithContext(context.Background(), ToDiscoveryInterfaceWithContext(d));
}

public static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext(context.Context ctx, DiscoveryInterfaceWithContext d) {
    var (all, err) = ServerPreferredResourcesWithContext(ctx, d);
    return (FilteredBy(new ResourcePredicateFuncᴠResourcePredicate(new ResourcePredicateFunc([GoFunc("ServerPreferredNamespacedResourcesWithContext.func1")] (@string groupVersion, ж<metav1.APIResource> r) => r.Namespaced)), all), err);
}

internal static partial (ж<version.Info>, error) ServerVersion⁔(/*this*/ ref DiscoveryClient d) {
    return d.ServerVersionWithContext(context.Background());
}

internal static partial (ж<version.Info>, error) ServerVersionWithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    var (body, err) = d.restClient.Get().AbsPath("/version").Do(ctx).Raw();
    if (err != nil) {
        return (default, err);
    }
    ref var info = ref heap(new version.Info(), out var Ꮡinfo);
    err = json.Unmarshal(body, Ꮡinfo);
    if (err != nil) {
        return (default, fmt.Errorf("unable to parse the server version: %v"u8, err));
    }
    return (Ꮡinfo, default);
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchema⁔(/*this*/ ref DiscoveryClient d) {
    return d.OpenAPISchemaWithContext(context.Background());
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    var (data, err) = d.restClient.Get().AbsPath("/openapi/v2").SetHeader("Accept", openAPIV2mimePb).Do(ctx).Raw();
    if (err != nil) {
        return (default, err);
    }
    var document = Ꮡ(new openapi_v2.Document());
    err = proto.Unmarshal(data, new openapi_v2.DocumentжProtoMessage(document));
    if (err != nil) {
        return (default, err);
    }
    return (document, default);
}

internal static openapi.Client OpenAPIV3⁔(/*this*/ ref DiscoveryClient d) {
    return openapi.NewClient(d.restClient);
}

internal static openapi.ClientWithContext OpenAPIV3WithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    return openapi.NewClientWithContext(d.restClient);
}

internal static DiscoveryInterface WithLegacy⁔(/*this*/ ref DiscoveryClient d) {
    ref var client = ref heap<DiscoveryClient>(d, out var Ꮡclient);
    client.UseLegacyDiscovery = true;
    return new DiscoveryClientжDiscoveryInterface(Ꮡclient);
}

internal static DiscoveryInterfaceWithContext WithLegacyWithContext⁔(/*this*/ ref DiscoveryClient d, context.Context ctx) {
    ref var client = ref heap<DiscoveryClient>(d, out var Ꮡclient);
    client.UseLegacyDiscovery = true;
    return new DiscoveryClientжDiscoveryInterfaceWithContext(Ꮡclient);
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) withRetries(context.Context ctx, nint maxRetries, Func<(slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error)> f) {
    slice<ж<metav1.APIResourceList>> result = default;
    slice<ж<metav1.APIGroup>> resultGroups = default;
    error err = default;
    for (nint i = 0; i < maxRetries; i++) {
        (resultGroups, result, err) = f();
        if (err == nil) {
            return (resultGroups, result, default);
        }
        var (_, ok) = err._<ж<ErrGroupDiscoveryFailed>>(ᐧ); if (!ok) {
            return (default, default, err);
        }
        if (ctx.Err() != nil) {
            return (default, default, err);
        }
    }
    return (resultGroups, result, err);
}

internal static error setDiscoveryDefaults(ref restclient.Config config) {
    config.APIPath = "";
    config.GroupVersion = default;
    if (config.Timeout == 0) {
        config.Timeout = defaultTimeout;
    }
    if (config.Burst == 0) {
        config.Burst = defaultBurst;
    }
    var codec = new runtime.NoopEncoder(Decoder: scheme.Codecs.UniversalDecoder());
    config.NegotiatedSerializer = serializer.NegotiatedSerializerWrapper(new runtime.SerializerInfo(Serializer: codec));
    if (len(config.UserAgent) == 0) {
        config.UserAgent = restclient.DefaultKubernetesUserAgent();
    }
    return default;
}

public static (ж<DiscoveryClient>, error) NewDiscoveryClientForConfig(ж<restclient.Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<restclient.Config>(c, out var Ꮡconfig);
    var errΔ1 = setDiscoveryDefaults(ref config); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (httpClient, err) = restclient.HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    return NewDiscoveryClientForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<DiscoveryClient>, error) NewDiscoveryClientForConfigAndClient(ж<restclient.Config> Ꮡc, ж<http.Client> httpClient) {
    ref var c = ref Ꮡc.DerefOrNull();

    ref var config = ref heap<restclient.Config>(c, out var Ꮡconfig);
    var errΔ1 = setDiscoveryDefaults(ref config); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    var (client, err) = restclient.UnversionedRESTClientForConfigAndClient(Ꮡconfig, httpClient);
    return (Ꮡ(new DiscoveryClient(restClient: new restclient.RESTClientжInterface(client), LegacyPrefix: "/api", UseLegacyDiscovery: false)), err);
}

public static ж<DiscoveryClient> NewDiscoveryClientForConfigOrDie(ж<restclient.Config> c) {
    var (client, err) = NewDiscoveryClientForConfig(c);
    if (err != nil) {
        throw panic(err);
    }
    return client;
}

public static ж<DiscoveryClient> NewDiscoveryClient(restclient.Interface c) {
    return Ꮡ(new DiscoveryClient(restClient: c, LegacyPrefix: "/api", UseLegacyDiscovery: false));
}

internal static restclient.Interface RESTClient⁔(/*this*/ ж<DiscoveryClient> Ꮡd) {
    ref var d = ref Ꮡd.DerefOrNull();

    if (Ꮡd == nil) {
        return default;
    }
    return d.restClient;
}

} // end discovery_package
