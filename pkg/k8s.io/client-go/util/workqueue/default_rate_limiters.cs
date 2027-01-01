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

global using RateLimiter = go.k8s.io.client_go.util.workqueue_package.TypedRateLimiter<object>;
global using BucketRateLimiter = go.k8s.io.client_go.util.workqueue_package.TypedBucketRateLimiter<object>;
global using ItemExponentialFailureRateLimiter = go.k8s.io.client_go.util.workqueue_package.TypedItemExponentialFailureRateLimiter<object>;
global using ItemFastSlowRateLimiter = go.k8s.io.client_go.util.workqueue_package.TypedItemFastSlowRateLimiter<object>;
global using MaxOfRateLimiter = go.k8s.io.client_go.util.workqueue_package.TypedMaxOfRateLimiter<object>;
global using WithMaxWaitRateLimiter = go.k8s.io.client_go.util.workqueue_package.TypedWithMaxWaitRateLimiter<object>;

namespace go.k8s.io.client_go.util;

using math = math_package;
using sync = sync_package;
using time = time_package;
using rate = golang.org.x.time.rate_package;
using golang.org.x.time;

partial class workqueue_package {

partial interface TypedRateLimiter<T> {
    time.Duration When(T item);
    void Forget(T item);
    nint NumRequeues(T item);
}

public static RateLimiter DefaultControllerRateLimiter() {
    return DefaultTypedControllerRateLimiter<any>();
}

public static TypedRateLimiter<T> DefaultTypedControllerRateLimiter<T>() {
    return NewTypedMaxOfRateLimiter<T>(
        NewTypedItemExponentialFailureRateLimiter<T>(5 * time.Millisecond, (time.Duration)(1000000000000L)),
        new TypedBucketRateLimiterжTypedRateLimiter<T>(Ꮡ(new TypedBucketRateLimiter<T>(Limiter: rate.NewLimiter((rate.Limit)10D, 100)))));
}

partial struct TypedBucketRateLimiter<T> {
    /*embed*/ public ж<golang.org.x.time.rate_package.Limiter> Limiter;
}

internal static RateLimiter _ᴛ1ʗ = new TypedBucketRateLimiterжTypedRateLimiter<any>(Ꮡ(new BucketRateLimiter()));

internal static time.Duration When⁔<T>(/*this*/ ref TypedBucketRateLimiter<T> r, T item) {
    return r.Limiter.Reserve().Delay();
}

internal static nint NumRequeues⁔<T>(/*this*/ ref TypedBucketRateLimiter<T> r, T item) {
    return 0;
}

internal static void Forget⁔<T>(/*this*/ ref TypedBucketRateLimiter<T> r, T item) {
}

partial struct TypedItemExponentialFailureRateLimiter<T> {
    internal sync.Mutex failuresLock;
    internal map<T, nint> failures;
    internal time.Duration baseDelay;
    internal time.Duration maxDelay;
}

internal static RateLimiter _ᴛ2ʗ = new TypedItemExponentialFailureRateLimiterжTypedRateLimiter<any>(Ꮡ(new ItemExponentialFailureRateLimiter()));

public static RateLimiter NewItemExponentialFailureRateLimiter(time.Duration baseDelay, time.Duration maxDelay) {
    return NewTypedItemExponentialFailureRateLimiter<any>(baseDelay, maxDelay);
}

public static TypedRateLimiter<T> NewTypedItemExponentialFailureRateLimiter<T>(time.Duration baseDelay, time.Duration maxDelay) {
    return new TypedItemExponentialFailureRateLimiterжTypedRateLimiter<T>(Ꮡ(new TypedItemExponentialFailureRateLimiter<T>(
        failures: new map<T, nint>{},
        baseDelay: baseDelay,
        maxDelay: maxDelay
    )));
}

public static RateLimiter DefaultItemBasedRateLimiter() {
    return DefaultTypedItemBasedRateLimiter<any>();
}

public static TypedRateLimiter<T> DefaultTypedItemBasedRateLimiter<T>() {
    return NewTypedItemExponentialFailureRateLimiter<T>(time.Millisecond, (time.Duration)(1000000000000L));
}

internal static time.Duration When⁔<T>(/*this*/ ж<TypedItemExponentialFailureRateLimiter<T>> Ꮡr, T item) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    item = item.ΔCopy();
    ref var r = ref Ꮡr.DerefOrNull();

    r.failuresLock.Lock();
    /* defer r.failuresLock.Unlock() */ ᒐd1 = true;

    nint exp = r.failures[item];
    r.failures[item] = r.failures[item] + 1;

    var backoff = (float64)r.baseDelay.Nanoseconds() * math.Pow(2D, (float64)exp);
    if (backoff > math.MaxInt64) {
        return r.maxDelay;
    }

    var calculated = (time.Duration)trunc<int64>(backoff);
    if (calculated > r.maxDelay) {
        return r.maxDelay;
    }

    return calculated;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.DerefOrNull().failuresLock.Unlock(); ᒐ.Run(); } }

internal static nint NumRequeues⁔<T>(/*this*/ ж<TypedItemExponentialFailureRateLimiter<T>> Ꮡr, T item) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    item = item.ΔCopy();
    ref var r = ref Ꮡr.DerefOrNull();

    r.failuresLock.Lock();
    /* defer r.failuresLock.Unlock() */ ᒐd1 = true;

    return r.failures[item];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.DerefOrNull().failuresLock.Unlock(); ᒐ.Run(); } }

internal static void Forget⁔<T>(/*this*/ ж<TypedItemExponentialFailureRateLimiter<T>> Ꮡr, T item) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    item = item.ΔCopy();
    ref var r = ref Ꮡr.DerefOrNull();

    r.failuresLock.Lock();
    /* defer r.failuresLock.Unlock() */ ᒐd1 = true;

    delete(r.failures, item);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡr.DerefOrNull().failuresLock.Unlock(); ᒐ.Run(); } }

partial struct TypedItemFastSlowRateLimiter<T> {
    internal sync.Mutex failuresLock;
    internal map<T, nint> failures;
    internal nint maxFastAttempts;
    internal time.Duration fastDelay;
    internal time.Duration slowDelay;
}

internal static RateLimiter _ᴛ3ʗ = new TypedItemFastSlowRateLimiterжTypedRateLimiter<any>(Ꮡ(new ItemFastSlowRateLimiter()));

public static RateLimiter NewItemFastSlowRateLimiter(time.Duration fastDelay, time.Duration slowDelay, nint maxFastAttempts) {
    return NewTypedItemFastSlowRateLimiter<any>(fastDelay, slowDelay, maxFastAttempts);
}

public static TypedRateLimiter<T> NewTypedItemFastSlowRateLimiter<T>(time.Duration fastDelay, time.Duration slowDelay, nint maxFastAttempts) {
    return new TypedItemFastSlowRateLimiterжTypedRateLimiter<T>(Ꮡ(new TypedItemFastSlowRateLimiter<T>(
        failures: new map<T, nint>{},
        fastDelay: fastDelay,
        slowDelay: slowDelay,
        maxFastAttempts: maxFastAttempts
    )));
}

internal static time.Duration When⁔<T>(/*this*/ ж<TypedItemFastSlowRateLimiter<T>> Ꮡr, T item) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    item = item.ΔCopy();
    ref var r = ref Ꮡr.DerefOrNull();

    r.failuresLock.Lock();
    /* defer r.failuresLock.Unlock() */ ᒐd1 = true;

    r.failures[item] = r.failures[item] + 1;

    if (r.failures[item] <= r.maxFastAttempts) {
        return r.fastDelay;
    }

    return r.slowDelay;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.DerefOrNull().failuresLock.Unlock(); ᒐ.Run(); } }

internal static nint NumRequeues⁔<T>(/*this*/ ж<TypedItemFastSlowRateLimiter<T>> Ꮡr, T item) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    item = item.ΔCopy();
    ref var r = ref Ꮡr.DerefOrNull();

    r.failuresLock.Lock();
    /* defer r.failuresLock.Unlock() */ ᒐd1 = true;

    return r.failures[item];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.DerefOrNull().failuresLock.Unlock(); ᒐ.Run(); } }

internal static void Forget⁔<T>(/*this*/ ж<TypedItemFastSlowRateLimiter<T>> Ꮡr, T item) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    item = item.ΔCopy();
    ref var r = ref Ꮡr.DerefOrNull();

    r.failuresLock.Lock();
    /* defer r.failuresLock.Unlock() */ ᒐd1 = true;

    delete(r.failures, item);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡr.DerefOrNull().failuresLock.Unlock(); ᒐ.Run(); } }

partial struct TypedMaxOfRateLimiter<T> {
    internal slice<TypedRateLimiter<T>> limiters;
}

internal static time.Duration When⁔<T>(/*this*/ ref TypedMaxOfRateLimiter<T> r, T item) {
    item = item.ΔCopy();

    var ret = (time.Duration)0;
    foreach (var (_, limiter) in range(r.limiters)) {
        var curr = limiter.When(item);
        if (curr > ret) {
            ret = curr;
        }
    }

    return ret;
}

public static RateLimiter NewMaxOfRateLimiter(params variadic<TypedRateLimiter<any>> limitersʗp) {
    var limiters = limitersʗp;

    return NewTypedMaxOfRateLimiter<any>(limiters.ꓸꓸꓸ);
}

public static TypedRateLimiter<T> NewTypedMaxOfRateLimiter<T>(params variadic<TypedRateLimiter<T>> limitersʗp) {
    var limiters = limitersʗp.slice();

    return new TypedMaxOfRateLimiterжTypedRateLimiter<T>(Ꮡ(new TypedMaxOfRateLimiter<T>(limiters: limiters)));
}

internal static nint NumRequeues⁔<T>(/*this*/ ref TypedMaxOfRateLimiter<T> r, T item) {
    item = item.ΔCopy();

    nint ret = 0;
    foreach (var (_, limiter) in range(r.limiters)) {
        nint curr = limiter.NumRequeues(item);
        if (curr > ret) {
            ret = curr;
        }
    }

    return ret;
}

internal static void Forget⁔<T>(/*this*/ ref TypedMaxOfRateLimiter<T> r, T item) {
    item = item.ΔCopy();

    foreach (var (_, limiter) in range(r.limiters)) {
        limiter.Forget(item);
    }
}

partial struct TypedWithMaxWaitRateLimiter<T> {
    internal TypedRateLimiter<T> limiter;
    internal time.Duration maxDelay;
}

public static RateLimiter NewWithMaxWaitRateLimiter(RateLimiter limiter, time.Duration maxDelay) {
    return NewTypedWithMaxWaitRateLimiter<any>(limiter, maxDelay);
}

public static TypedRateLimiter<T> NewTypedWithMaxWaitRateLimiter<T>(TypedRateLimiter<T> limiter, time.Duration maxDelay) {
    return new TypedWithMaxWaitRateLimiterжTypedRateLimiter<T>(Ꮡ(new TypedWithMaxWaitRateLimiter<T>(limiter: limiter, maxDelay: maxDelay)));
}

internal static partial time.Duration When⁔<T>(/*this*/ TypedWithMaxWaitRateLimiter<T> w, T item) {
    var delay = w.limiter.When(item);
    if (delay > w.maxDelay) {
        return w.maxDelay;
    }

    return delay;
}

internal static partial void Forget⁔<T>(/*this*/ TypedWithMaxWaitRateLimiter<T> w, T item) {
    w.limiter.Forget(item);
}

internal static partial nint NumRequeues⁔<T>(/*this*/ TypedWithMaxWaitRateLimiter<T> w, T item) {
    return w.limiter.NumRequeues(item);
}

} // end workqueue_package
