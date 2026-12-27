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

namespace go.k8s.io.client_go.discovery.cached;

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using sync = sync_package;
using syscall = syscall_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using errorsutil = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using cachedopenapi = global::go.k8s.io.client_go.openapi.cached_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using cached = global::go.k8s.io.client_go.openapi.cached_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using rest = global::go.k8s.io.client_go.rest_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class memory_package {

partial struct cacheEntry {
    internal ж<metav1.APIResourceList> resourceList;
    internal error err;
}

partial struct memCacheClient {
    internal discovery.DiscoveryInterfaceWithContext @delegate;
    internal sync.RWMutex @lock;
    internal map<@string, ж<cacheEntry>> groupToServerResources;
    internal ж<metav1.APIGroupList> groupList;
    internal bool cacheValid;
    internal ж<cachedopenapi.Client> openapiClient;
    internal bool receivedAggregatedDiscovery;
}

public static error ErrCacheNotFound = errors.New("not found");

partial struct emptyResponseError {
    internal @string gv;
}

internal static @string Error⁔(/*this*/ ref emptyResponseError e) {
    return fmt.Sprintf("received empty response for: %s"u8, e.gv);
}

internal static discovery.CachedDiscoveryInterface _ᴛ1ʗ = new memCacheClientжCachedDiscoveryInterface(Ꮡ(new memCacheClient()));
internal static discovery.CachedDiscoveryInterfaceWithContext _ᴛ2ʗ = new memCacheClientжCachedDiscoveryInterfaceWithContext(Ꮡ(new memCacheClient()));

internal static bool isTransientConnectionError(error err) {
    ref var errno = ref heap(new syscall.Errno(), out var Ꮡerrno);
    if (errors.As(err, Ꮡerrno)) {
        return errno == syscall.ECONNREFUSED || errno == syscall.ECONNRESET;
    }
    return false;
}

internal static partial bool isTransientError(error err) {
    if (errors.Is(err, context.Canceled) || errors.Is(err, context.DeadlineExceeded)) {
        return true;
    }

    if (isTransientConnectionError(err)) {
        return true;
    }

    var (t, ok) = err._<errorsutil.APIStatus>(ᐧ); if (ok && t.Status().Code >= 500) {
        return true;
    }

    return errorsutil.IsTooManyRequests(err);
}

internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion⁔(/*this*/ ж<memCacheClient> Ꮡd, @string groupVersion) {
    return Ꮡd.ServerResourcesForGroupVersionWithContext(context.Background(), groupVersion);
}

internal static (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx, @string groupVersion) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡlock.Lock();
    /* defer d.lock.Unlock() */ ᒐd1 = true;
    if (!d.cacheValid) {
        var err = Ꮡd.refreshLocked(ctx); if (err != nil) {
            return (default, err);
        }
    }
    var (cachedVal, ok) = d.groupToServerResources[groupVersion, ꟷ];
    if (!ok) {
        return (default, ErrCacheNotFound);
    }

    if (cachedVal.err != nil && isTransientError(cachedVal.err)) {
        var (r, err) = d.serverResourcesForGroupVersion(ctx, groupVersion);
        if (err != nil) {
            var (_, emptyErr) = err._<ж<emptyResponseError>>(ᐧ); if (emptyErr) {
                klog.FromContext(ctx).V(3).Info(err.Error());
            } else {
                utilruntime.HandleErrorWithContext(ctx, err, "Couldn't get resource list", "gv", groupVersion);
            }
        }
        cachedVal = Ꮡ(new cacheEntry(r, err));
        d.groupToServerResources[groupVersion] = cachedVal;
    }

    return (cachedVal.resourceList, cachedVal.err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return Ꮡd.ServerGroupsAndResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    return discovery.ServerGroupsAndResourcesWithContext(ctx, new memCacheClientжDiscoveryInterfaceWithContext(Ꮡd));
}

internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResources⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return Ꮡd.GroupsAndMaybeResourcesWithContext(context.Background());
}

internal static (ж<metav1.APIGroupList>, map<schema.GroupVersion, ж<metav1.APIResourceList>>, map<schema.GroupVersion, error>, error) GroupsAndMaybeResourcesWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    {
        var err = ctx.Err(); if (err != nil) {
            return (default, default, default, err);
        }
    }

    Ꮡd.Ꮡlock.Lock();
    /* defer d.lock.Unlock() */ ᒐd1 = true;

    if (!d.cacheValid) {
        var err = Ꮡd.refreshLocked(ctx); if (err != nil) {
            return (default, default, default, err);
        }
    }
    map<schema.GroupVersion, ж<metav1.APIResourceList>> resourcesMap = default;
    map<schema.GroupVersion, error> failedGVs = default;
    if (d.receivedAggregatedDiscovery && len(d.groupToServerResources) > 0) {
        resourcesMap = new map<schema.GroupVersion, ж<metav1.APIResourceList>>{};
        failedGVs = new map<schema.GroupVersion, error>{};
        foreach (var (gv, cacheEntry) in d.groupToServerResources) {
            var (groupVersion, err) = schema.ParseGroupVersion(gv);
            if (err != nil) {
                return (default, default, default, fmt.Errorf("failed to parse group version (%v): %v"u8, gv, err));
            }
            if (cacheEntry.err != nil) {
                failedGVs[groupVersion] = cacheEntry.err;
            } else {
                resourcesMap[groupVersion] = cacheEntry.resourceList;
            }
        }
    }
    return (d.groupList, resourcesMap, failedGVs, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (ж<metav1.APIGroupList>, error) ServerGroups⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return Ꮡd.ServerGroupsWithContext(context.Background());
}

internal static (ж<metav1.APIGroupList>, error) ServerGroupsWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    var (groups, _, _, err) = Ꮡd.GroupsAndMaybeResourcesWithContext(ctx);
    if (err != nil) {
        return (default, err);
    }
    return (groups, default);
}

internal static partial restclient.Interface RESTClient⁔(/*this*/ ref memCacheClient d) {
    return d.@delegate.RESTClient();
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return Ꮡd.ServerPreferredResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    return discovery.ServerPreferredResourcesWithContext(ctx, new memCacheClientжDiscoveryInterfaceWithContext(Ꮡd));
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return Ꮡd.ServerPreferredNamespacedResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    return discovery.ServerPreferredNamespacedResourcesWithContext(ctx, new memCacheClientжDiscoveryInterfaceWithContext(Ꮡd));
}

internal static partial (ж<version.Info>, error) ServerVersion⁔(/*this*/ ref memCacheClient d) {
    return d.ServerVersionWithContext(context.Background());
}

internal static partial (ж<version.Info>, error) ServerVersionWithContext⁔(/*this*/ ref memCacheClient d, context.Context ctx) {
    return d.@delegate.ServerVersionWithContext(ctx);
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchema⁔(/*this*/ ref memCacheClient d) {
    return d.OpenAPISchemaWithContext(context.Background());
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext⁔(/*this*/ ref memCacheClient d, context.Context ctx) {
    return d.@delegate.OpenAPISchemaWithContext(ctx);
}

internal static openapi.Client OpenAPIV3⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return new cachedopenapi.ClientжClient(Ꮡd.openAPIV3(context.Background()));
}

internal static openapi.ClientWithContext OpenAPIV3WithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    return new cachedopenapi.ClientжClientWithContext(Ꮡd.openAPIV3(ctx));
}

internal static ж<cachedopenapi.Client> openAPIV3⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡlock.Lock();
    /* defer d.lock.Unlock() */ ᒐd1 = true;

    if (d.openapiClient == nil) {
        d.openapiClient = cachedopenapi.NewClientWithContext(d.@delegate.OpenAPIV3WithContext(ctx));
    }

    return d.openapiClient;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static bool Fresh⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return Ꮡd.FreshWithContext(context.Background());
}

internal static bool FreshWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡlock.RLock();
    /* defer d.lock.RUnlock() */ ᒐd1 = true;
    return d.cacheValid;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static void Invalidate⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    Ꮡd.InvalidateWithContext(context.Background());
}

internal static void InvalidateWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    Ꮡd.Ꮡlock.Lock();
    /* defer d.lock.Unlock() */ ᒐd1 = true;
    d.cacheValid = false;
    d.groupToServerResources = default;
    d.groupList = default;
    d.openapiClient = default;
    d.receivedAggregatedDiscovery = false;
    var (ad, ok) = d.@delegate._<discovery.CachedDiscoveryInterfaceWithContext>(ᐧ);
    if (!ok) {
        var (ad2, ok2) = d.@delegate._<discovery.CachedDiscoveryInterface>(ᐧ);
        if (ok2) {
            ad = discovery.ToCachedDiscoveryInterfaceWithContext(ad2);
            ok = true;
        }
    }
    if (ok) {
        ad.InvalidateWithContext(ctx);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡd.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static partial error refreshLocked⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    ref var d = ref Ꮡd.DerefOrNull();

    ж<metav1.APIGroupList> gl = default;
    error err = default;

    var (ad, ok) = d.@delegate._<discovery.AggregatedDiscoveryInterfaceWithContext>(ᐧ);
    if (!ok) {
        var (ad2, ok2) = d.@delegate._<discovery.AggregatedDiscoveryInterface>(ᐧ); if (ok2) {
            ad = discovery.ToAggregatedDiscoveryInterfaceWithContext(ad2);
            ok = true;
        }
    }
    if (ok) {
        map<schema.GroupVersion, ж<metav1.APIResourceList>> resources = default;
        map<schema.GroupVersion, error> failedGVs = default;
        (gl, resources, failedGVs, err) = ad.GroupsAndMaybeResourcesWithContext(ctx);
        if (resources != nil && err == nil) {
            d.groupToServerResources = new map<@string, ж<cacheEntry>>{};
            d.groupList = gl;
            foreach (var (gv, resourcesΔ1) in resources) {
                var evalᴛ1 = gv.String();
                d.groupToServerResources[evalᴛ1] = Ꮡ(new cacheEntry(resourcesΔ1, default));
            }
            foreach (var (gv, errΔ1) in failedGVs) {
                var evalᴛ2 = gv.String();
                d.groupToServerResources[evalᴛ2] = Ꮡ(new cacheEntry(nil, errΔ1));
            }
            d.receivedAggregatedDiscovery = true;
            d.cacheValid = true;
            return default;
        }
    } else {
        (gl, err) = d.@delegate.ServerGroupsWithContext(ctx);
    }
    if (err != nil || len(gl.Groups) == 0) {
        utilruntime.HandleErrorWithContext(ctx, err, "Couldn't get current server API group list");
        return err;
    }

    var wg = Ꮡ(new sync.WaitGroup());
    var resultLock = Ꮡ(new sync.Mutex());
    var rl = new map<@string, ж<cacheEntry>>{};
    foreach (var (_, g) in range(gl.Groups)) {
        foreach (var (_, v) in range(g.Versions)) {
            @string gv = v.GroupVersion;
            wg.Add(1);
            var resultLockʗ1 = resultLock;
            var rlʗ1 = rl;
            var wgʗ1 = wg;
            goǃ([GoFunc("(*memCacheClient).refreshLocked.func1")] () => { GoFrame ᒐ = default; try {
                var wgʗ2 = wgʗ1;
                defer(wgʗ2.Done, ref ᒐ);
                defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);

                var (r, errΔ2) = Ꮡd.Value.serverResourcesForGroupVersion(ctx, gv);
                if (errΔ2 != nil) {
                    var (_, emptyErr) = errΔ2._<ж<emptyResponseError>>(ᐧ); if (emptyErr) {
                        klog.FromContext(ctx).V(3).Info(errΔ2.Error());
                    } else {
                        utilruntime.HandleErrorWithContext(ctx, errΔ2, "Couldn't get resource list", "groupVersion", gv);
                    }
                }

                resultLockʗ1.Lock();
                var resultLockʗ2 = resultLockʗ1;
                defer(resultLockʗ2.Unlock, ref ᒐ);
                rlʗ1[gv] = Ꮡ(new cacheEntry(r, errΔ2));
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
        }
    }
    wg.Wait();

    (d.groupToServerResources, d.groupList) = (rl, gl);
    d.cacheValid = true;
    return default;
}

internal static partial (ж<metav1.APIResourceList>, error) serverResourcesForGroupVersion⁔(/*this*/ ref memCacheClient d, context.Context ctx, @string groupVersion) {
    var (r, err) = d.@delegate.ServerResourcesForGroupVersionWithContext(ctx, groupVersion);
    if (err != nil) {
        return (r, err);
    }
    if (len(r.APIResources) == 0) {
        return (r, new emptyResponseErrorжerror(Ꮡ(new emptyResponseError(gv: groupVersion))));
    }
    return (r, default);
}

internal static discovery.DiscoveryInterface WithLegacy⁔(/*this*/ ж<memCacheClient> Ꮡd) {
    return new memCacheClientжDiscoveryInterface(Ꮡd);
}

internal static discovery.DiscoveryInterfaceWithContext WithLegacyWithContext⁔(/*this*/ ж<memCacheClient> Ꮡd, context.Context ctx) {
    return new memCacheClientжDiscoveryInterfaceWithContext(Ꮡd);
}

public static discovery.CachedDiscoveryInterface NewMemCacheClient(discovery.DiscoveryInterface @delegate) {
    return new memCacheClientжCachedDiscoveryInterface(newMemCacheClient(discovery.ToDiscoveryInterfaceWithContext(@delegate)));
}

public static discovery.CachedDiscoveryInterfaceWithContext NewMemCacheClientWithContext(discovery.DiscoveryInterfaceWithContext @delegate) {
    return new memCacheClientжCachedDiscoveryInterfaceWithContext(newMemCacheClient(@delegate));
}

internal static ж<memCacheClient> newMemCacheClient(discovery.DiscoveryInterfaceWithContext @delegate) {
    return Ꮡ(new memCacheClient(
        @delegate: @delegate,
        groupToServerResources: new map<@string, ж<cacheEntry>>{},
        receivedAggregatedDiscovery: false
    ));
}

} // end memory_package
