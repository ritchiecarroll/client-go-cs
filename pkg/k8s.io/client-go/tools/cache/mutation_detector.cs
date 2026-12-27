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

namespace go.k8s.io.client_go.tools;

using fmt = fmt_package;
using os = os_package;
using reflect = reflect_package;
using strconv = strconv_package;
using sync = sync_package;
using time = time_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using diff = global::go.k8s.io.apimachinery.pkg.util.diff_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;

partial class cache_package {

internal static bool mutationDetectionEnabled = false;

internal static void init() {
    (mutationDetectionEnabled, _) = strconv.ParseBool(os.Getenv("KUBE_CACHE_MUTATION_DETECTOR"));
}

partial interface MutationDetector {
    void AddObject(any obj);
    void Run(/*<-*/channel<EmptyStruct> stopCh);
}

public static MutationDetector NewCacheMutationDetector(@string name) {
    if (!mutationDetectionEnabled) {
        return new dummyMutationDetector();
    }
    klog.Warningln("Mutation detector is enabled, this will result in memory leakage.");
    return new defaultCacheMutationDetectorжMutationDetector(Ꮡ(new defaultCacheMutationDetector(name: name, period: 1 * time.Second, retainDuration: (time.Duration)(120000000000L))));
}

partial struct dummyMutationDetector {
}

internal static void Run⁔(/*this*/ dummyMutationDetector _, /*<-*/channel<EmptyStruct> stopCh) {
}
internal static void AddObject⁔(/*this*/ dummyMutationDetector _, any obj) {
}

partial struct defaultCacheMutationDetector {
    internal @string name;
    internal time.Duration period;
    internal sync.Mutex compareObjectsLock;
    internal sync.Mutex addedObjsLock;
    internal slice<cacheObj> addedObjs;
    internal slice<cacheObj> cachedObjs;
    internal time.Duration retainDuration;
    internal time.Time lastRotated;
    internal slice<cacheObj> retainedCachedObjs;
    internal Action<@string> failureFunc;
}

partial struct cacheObj {
    internal any cached;
    internal any copied;
}

internal static void Run⁔(/*this*/ ж<defaultCacheMutationDetector> Ꮡd, /*<-*/channel<EmptyStruct> stopCh) {
    ref var d = ref Ꮡd.DerefOrNull();

    for (;;) {
        if (d.lastRotated.IsZero()) {
            d.lastRotated = time.Now();
        } else if (time.Since(d.lastRotated) > d.retainDuration) {
            d.retainedCachedObjs = d.cachedObjs;
            d.cachedObjs = default;
            d.lastRotated = time.Now();
        }

        Ꮡd.CompareObjects();

        var stopChᴛ1 = stopCh;
        var selᴛ3 = time.After(d.period);
        switch (select(ᐸꟷ(stopChᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
        case 0 when stopChᴛ1.ꟷᐳ(out _): {
            return;
        }
        case 1 when selᴛ3.ꟷᐳ(out _): {
            break;
        }}
    }
}

internal static void AddObject⁔(/*this*/ ж<defaultCacheMutationDetector> Ꮡd, any obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    if (obj._<DeletedFinalStateUnknown>(out _)) {
        return;
    }
    {
        var (objΔ1, ok) = obj._<runtime.Object>(ᐧ); if (ok) {
            var copiedObj = objΔ1.DeepCopyObject();

            d.addedObjsLock.Lock();
            /* defer d.addedObjsLock.Unlock() */ ᒐd1 = true;
            d.addedObjs = append(d.addedObjs, new cacheObj(cached: objΔ1, copied: copiedObj));
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡd.DerefOrNull().addedObjsLock.Unlock(); ᒐ.Run(); } }

internal static void CompareObjects⁔(/*this*/ ж<defaultCacheMutationDetector> Ꮡd) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var d = ref Ꮡd.DerefOrNull();

    d.compareObjectsLock.Lock();
    /* defer d.compareObjectsLock.Unlock() */ ᒐd1 = true;

    d.addedObjsLock.Lock();
    d.cachedObjs = appendꓸꓸꓸ(d.cachedObjs, d.addedObjs);
    d.addedObjs = default;
    d.addedObjsLock.Unlock();

    var altered = false;
    foreach (var (i, obj) in range(d.cachedObjs)) {
        if (!reflect.DeepEqual(obj.cached, obj.copied)) {
            var evalᴛ1 = diff.ObjectGoPrintSideBySide(obj.cached, obj.copied);
            fmt.Printf("CACHE %s[%d] ALTERED!\n%v\n"u8, d.name, i, evalᴛ1);
            altered = true;
        }
    }
    foreach (var (i, obj) in range(d.retainedCachedObjs)) {
        if (!reflect.DeepEqual(obj.cached, obj.copied)) {
            var evalᴛ2 = diff.ObjectGoPrintSideBySide(obj.cached, obj.copied);
            fmt.Printf("CACHE %s[%d] ALTERED!\n%v\n"u8, d.name, i, evalᴛ2);
            altered = true;
        }
    }

    if (altered) {
        @string msg = fmt.Sprintf("cache %s modified"u8, d.name);
        if (d.failureFunc != nil) {
            d.failureFunc(msg);
            return;
        }
        throw panic(msg);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡd.DerefOrNull().compareObjectsLock.Unlock(); ᒐ.Run(); } }

} // end cache_package
