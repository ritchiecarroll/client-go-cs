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

namespace go.k8s.io.client_go.discovery.cached;

using context = context_package;
using errors = errors_package;
using io = io_package;
using http = net.http_package;
using os = os_package;
using filepath = path.filepath_package;
using sync = sync_package;
using time = time_package;
using openapi_v2 = github.com.google.gnostic_models.openapiv2.openapi_v2_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using version = global::go.k8s.io.apimachinery.pkg.version_package;
using discovery = global::go.k8s.io.client_go.discovery_package;
using memory = global::go.k8s.io.client_go.discovery.cached.memory_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using cachedopenapi = global::go.k8s.io.client_go.openapi.cached_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using cached = global::go.k8s.io.client_go.openapi.cached_package;
using fs = global::go.io.fs_package;
using github.com.go_logr;
using global::go.io;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.discovery.cached;
using global::go.k8s.io.client_go.kubernetes;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using net;
using path;
using rest = global::go.k8s.io.client_go.rest_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using transport = global::go.k8s.io.client_go.transport_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class disk_package {

partial struct CachedDiscoveryClient {
    internal discovery.DiscoveryInterfaceWithContext @delegate;
    internal @string cacheDirectory;
    internal time.Duration ttl;
    internal sync.Mutex mutex;
    internal map<@string, EmptyStruct> ourFiles;
    internal bool invalidated;
    internal bool fresh;
    internal ж<cachedopenapi.Client> openapiClient;
}

internal static discovery.CachedDiscoveryInterface _ᴛ1ʗ = new CachedDiscoveryClientжCachedDiscoveryInterface(Ꮡ(new CachedDiscoveryClient()));
internal static discovery.CachedDiscoveryInterfaceWithContext _ᴛ2ʗ = new CachedDiscoveryClientжCachedDiscoveryInterfaceWithContext(Ꮡ(new CachedDiscoveryClient()));

internal static partial (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersion⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, @string groupVersion) {
    return Ꮡd.ServerResourcesForGroupVersionWithContext(context.Background(), groupVersion);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object fileNameˢ = (@string)"fileName"u8;
internal static readonly object errˢ = (@string)"err"u8;

internal static partial (ж<metav1.APIResourceList>, error) ServerResourcesForGroupVersionWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx, @string groupVersion) {
    ref var d = ref Ꮡd.DerefOrNull();

    @string filename = filepath.Join(d.cacheDirectory, groupVersion, "serverresources.json");
    var (cachedBytes, err) = Ꮡd.getCachedFile(filename);
    if (err == nil) {
        var cachedResources = Ꮡ(new metav1.APIResourceList());
        var errΔ1 = runtime.DecodeInto(scheme.Codecs.UniversalDecoder(), cachedBytes, new metav1.APIResourceListжObject(cachedResources)); if (errΔ1 == nil) {
            klog.FromContext(ctx).V(10).Info("Returning cached discovery info", fileNameˢ, filename);
            return (cachedResources, default);
        }
    }

    (var liveResources, err) = d.@delegate.ServerResourcesForGroupVersionWithContext(ctx, groupVersion);
    if (err != nil) {
        klog.FromContext(ctx).V(3).Info("Skipped caching discovery info due to error", errˢ, err);
        return (liveResources, err);
    }
    if (liveResources == nil || len(liveResources.APIResources) == 0) {
        klog.FromContext(ctx).V(3).Info("skipped caching discovery info, no resources found");
        return (liveResources, err);
    }

    var errΔ2 = Ꮡd.writeCachedFile(filename, new metav1.APIResourceListжObject(liveResources)); if (errΔ2 != nil) {
        klog.FromContext(ctx).V(1).Info("Failed to write cache", fileNameˢ, filename, errˢ, errΔ2);
    }

    return (liveResources, default);
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResources⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return Ꮡd.ServerGroupsAndResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIGroup>>, slice<ж<metav1.APIResourceList>>, error) ServerGroupsAndResourcesWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) {
    return discovery.ServerGroupsAndResourcesWithContext(ctx, new CachedDiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd));
}

internal static partial (ж<metav1.APIGroupList>, error) ServerGroups⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return Ꮡd.ServerGroupsWithContext(context.Background());
}

internal static partial (ж<metav1.APIGroupList>, error) ServerGroupsWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) {
    ref var d = ref Ꮡd.DerefOrNull();

    @string filename = filepath.Join(d.cacheDirectory, "servergroups.json");
    var (cachedBytes, err) = Ꮡd.getCachedFile(filename);
    if (err == nil) {
        var cachedGroups = Ꮡ(new metav1.APIGroupList());
        var errΔ1 = runtime.DecodeInto(scheme.Codecs.UniversalDecoder(), cachedBytes, new metav1.APIGroupListжObject(cachedGroups)); if (errΔ1 == nil) {
            klog.FromContext(ctx).V(10).Info("Returning cached discovery info", fileNameˢ, filename);
            return (cachedGroups, default);
        }
    }

    (var liveGroups, err) = d.@delegate.ServerGroupsWithContext(ctx);
    if (err != nil) {
        klog.FromContext(ctx).V(3).Info("Skipped caching discovery info due to error", errˢ, err);
        return (liveGroups, err);
    }
    if (liveGroups == nil || len(liveGroups.Groups) == 0) {
        klog.FromContext(ctx).V(3).Info("Skipped caching discovery info, no groups found");
        return (liveGroups, err);
    }

    var errΔ2 = Ꮡd.writeCachedFile(filename, new metav1.APIGroupListжObject(liveGroups)); if (errΔ2 != nil) {
        klog.FromContext(ctx).V(1).Info("Failed to write cache", fileNameˢ, filename, errˢ, errΔ2);
    }

    return (liveGroups, default);
}

internal static (slice<byte>, error) getCachedFile⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, @string filename) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    d.mutex.Lock();
    var (_, ourFile) = d.ourFiles[filename, ꟷ];
    if (d.invalidated && !ourFile) {
        d.mutex.Unlock();
        return (default, errors.New("cache invalidated"));
    }
    d.mutex.Unlock();

    var (@file, err) = os.Open(filename);
    if (err != nil) {
        return (default, err);
    }
    var fileʗ1 = @file;
    defer(() => fileʗ1.Close(), ref ᒐ);

    (var fileInfo, err) = @file.Stat();
    if (err != nil) {
        return (default, err);
    }

    if (time.Now().After(fileInfo.ModTime().Add(d.ttl))) {
        return (default, errors.New("cache expired"));
    }

    (var cachedBytes, err) = io.ReadAll(new os_FileжReader(@file));
    if (err != nil) {
        return (default, err);
    }

    d.mutex.Lock();
    defer(Ꮡd.Ꮡmutex.Unlock, ref ᒐ);
    d.fresh = d.fresh && ourFile;

    return (cachedBytes, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error writeCachedFile⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, @string filename, runtime.Object obj) { GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    var errΔ1 = os.MkdirAll(filepath.Dir(filename), 488); if (errΔ1 != nil) {
        return errΔ1;
    }

    var (bytes, err) = runtime.Encode(scheme.Codecs.LegacyCodec(), obj);
    if (err != nil) {
        return err;
    }

    (var f, err) = os.CreateTemp(filepath.Dir(filename), filepath.Base(filename) + "."u8);
    if (err != nil) {
        return err;
    }
    defer(os.Remove, f.Name(), ref ᒐ);
    (_, err) = f.Write(bytes);
    if (err != nil) {
        return err;
    }

    err = os.Chmod(f.Name(), 432);
    if (err != nil) {
        return err;
    }

    @string name = f.Name();
    err = f.Close();
    if (err != nil) {
        return err;
    }

    d.mutex.Lock();
    defer(Ꮡd.Ꮡmutex.Unlock, ref ᒐ);
    err = os.Rename(name, filename);
    if (err == nil) {
        d.ourFiles[filename] = new EmptyStruct();
    }
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial restclient.Interface RESTClient⁔(/*this*/ ref CachedDiscoveryClient d) {
    return d.@delegate.RESTClient();
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResources⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return Ꮡd.ServerPreferredResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredResourcesWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) {
    return discovery.ServerPreferredResourcesWithContext(ctx, new CachedDiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd));
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResources⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return Ꮡd.ServerPreferredNamespacedResourcesWithContext(context.Background());
}

internal static (slice<ж<metav1.APIResourceList>>, error) ServerPreferredNamespacedResourcesWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) {
    return discovery.ServerPreferredNamespacedResourcesWithContext(ctx, new CachedDiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd));
}

internal static partial (ж<version.Info>, error) ServerVersion⁔(/*this*/ ref CachedDiscoveryClient d) {
    return d.ServerVersionWithContext(context.Background());
}

internal static partial (ж<version.Info>, error) ServerVersionWithContext⁔(/*this*/ ref CachedDiscoveryClient d, context.Context ctx) {
    return d.@delegate.ServerVersionWithContext(ctx);
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchema⁔(/*this*/ ref CachedDiscoveryClient d) {
    return d.OpenAPISchemaWithContext(context.Background());
}

internal static partial (ж<openapi_v2.Document>, error) OpenAPISchemaWithContext⁔(/*this*/ ref CachedDiscoveryClient d, context.Context ctx) {
    return d.@delegate.OpenAPISchemaWithContext(ctx);
}

internal static openapi.Client OpenAPIV3⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return new cachedopenapi.ClientжClient(Ꮡd.openAPIV3(context.Background()));
}

internal static openapi.ClientWithContext OpenAPIV3WithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) {
    return new cachedopenapi.ClientжClientWithContext(Ꮡd.openAPIV3(ctx));
}

internal static ж<cachedopenapi.Client> openAPIV3⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    d.mutex.Lock();
    /* defer d.mutex.Unlock() */ ᒐd1 = true;

    if (d.openapiClient == nil) {
        d.openapiClient = cachedopenapi.NewClientWithContext(d.@delegate.OpenAPIV3WithContext(ctx));
    }

    return d.openapiClient;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static bool Fresh⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return Ꮡd.FreshWithContext(context.Background());
}

internal static bool FreshWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    d.mutex.Lock();
    /* defer d.mutex.Unlock() */ ᒐd1 = true;

    return d.fresh;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡd.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static void Invalidate⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    Ꮡd.InvalidateWithContext(context.Background());
}

internal static void InvalidateWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    d.mutex.Lock();
    /* defer d.mutex.Unlock() */ ᒐd1 = true;

    d.ourFiles = new map<@string, EmptyStruct>{};
    d.fresh = true;
    d.invalidated = true;
    d.openapiClient = default;
    var (ad, ok) = d.@delegate._<discovery.CachedDiscoveryInterfaceWithContext>(ᐧ);
    if (!ok) {
        var (ad2, ok2) = d.@delegate._<discovery.CachedDiscoveryInterface>(ᐧ); if (ok2) {
            ad = discovery.ToCachedDiscoveryInterfaceWithContext(ad2);
            ok = true;
        }
    }
    if (ok) {
        ad.InvalidateWithContext(ctx);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡd.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static discovery.DiscoveryInterface WithLegacy⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd) {
    return new CachedDiscoveryClientжDiscoveryInterface(Ꮡd);
}

internal static discovery.DiscoveryInterfaceWithContext WithLegacyWithContext⁔(/*this*/ ж<CachedDiscoveryClient> Ꮡd, context.Context ctx) {
    return new CachedDiscoveryClientжDiscoveryInterfaceWithContext(Ꮡd);
}

public static (ж<CachedDiscoveryClient>, error) NewCachedDiscoveryClientForConfig(ж<restclient.Config> Ꮡconfig, @string discoveryCacheDir, @string httpCacheDir, time.Duration ttl) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (len(httpCacheDir) > 0) {
        Ꮡconfig = restclient.CopyConfig(Ꮡconfig); config = ref Ꮡconfig.DerefOrNull();
        config.Wrap([GoFunc("NewCachedDiscoveryClientForConfig.func1")] (http.RoundTripper rt) => newCacheRoundTripper(httpCacheDir, rt));
    }

    var (discoveryClient, err) = discovery.NewDiscoveryClientForConfig(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    return (newCachedDiscoveryClient(memory.NewMemCacheClientWithContext(new discovery.DiscoveryClientжDiscoveryInterfaceWithContext(discoveryClient)), discoveryCacheDir, ttl), default);
}

internal static ж<CachedDiscoveryClient> newCachedDiscoveryClient(discovery.DiscoveryInterfaceWithContext @delegate, @string cacheDirectory, time.Duration ttl) {
    return Ꮡ(new CachedDiscoveryClient(
        @delegate: @delegate,
        cacheDirectory: cacheDirectory,
        ttl: ttl,
        ourFiles: new map<@string, EmptyStruct>{},
        fresh: true
    ));
}

} // end disk_package
