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

global using RateLimitingInterface = go.k8s.io.client_go.util.workqueue_package.TypedRateLimitingInterface<object>;
global using RateLimitingQueueConfig = go.k8s.io.client_go.util.workqueue_package.TypedRateLimitingQueueConfig<object>;

namespace go.k8s.io.client_go.util;

using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.utils;
using time = time_package;

partial class workqueue_package {

partial interface TypedRateLimitingInterface<T> :
    TypedDelayingInterface<T>
{
    void AddRateLimited(T item);
    void Forget(T item);
    nint NumRequeues(T item);
}

partial struct TypedRateLimitingQueueConfig<T> {
    public @string Name;
    public MetricsProvider MetricsProvider;
    public clock.WithTicker Clock;
    public TypedDelayingInterface<T> DelayingQueue;
}

public static RateLimitingInterface NewRateLimitingQueue(RateLimiter rateLimiter) {
    return NewRateLimitingQueueWithConfig(rateLimiter, new RateLimitingQueueConfig());
}

public static TypedRateLimitingInterface<T> NewTypedRateLimitingQueue<T>(TypedRateLimiter<T> rateLimiter) {
    return NewTypedRateLimitingQueueWithConfig<T>(rateLimiter, new TypedRateLimitingQueueConfig<T>());
}

public static RateLimitingInterface NewRateLimitingQueueWithConfig(RateLimiter rateLimiter, RateLimitingQueueConfig config) {
    return NewTypedRateLimitingQueueWithConfig<any>(rateLimiter, config);
}

public static TypedRateLimitingInterface<T> NewTypedRateLimitingQueueWithConfig<T>(TypedRateLimiter<T> rateLimiter, TypedRateLimitingQueueConfig<T> config) {
    if (config.Clock == nil) {
        config.Clock = new clock_RealClockᴠWithTicker(new clock.RealClock());
    }

    if (config.DelayingQueue == nil) {
        config.DelayingQueue = NewTypedDelayingQueueWithConfig<T>(new TypedDelayingQueueConfig<T>(
            Name: config.Name,
            MetricsProvider: config.MetricsProvider,
            Clock: config.Clock
        ));
    }

    return new rateLimitingTypeжTypedRateLimitingInterface<T>(Ꮡ(new rateLimitingType<T>(
        TypedDelayingInterface: config.DelayingQueue,
        rateLimiter: rateLimiter
    )));
}

public static RateLimitingInterface NewNamedRateLimitingQueue(RateLimiter rateLimiter, @string name) {
    return NewRateLimitingQueueWithConfig(rateLimiter, new RateLimitingQueueConfig(
        Name: name
    ));
}

public static RateLimitingInterface NewRateLimitingQueueWithDelayingInterface(DelayingInterface di, RateLimiter rateLimiter) {
    return NewRateLimitingQueueWithConfig(rateLimiter, new RateLimitingQueueConfig(
        DelayingQueue: di
    ));
}

partial struct rateLimitingType<T> {
    /*embed*/ public TypedDelayingInterface<T> TypedDelayingInterface;
    internal TypedRateLimiter<T> rateLimiter;
}

// Go method set entry for the promoted 'TypedDelayingInterface.Add()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static void Add⁔<T>(/*this*/ rateLimitingType<T> recvᴛ, T item) => recvᴛ.TypedDelayingInterface.Add(item);

// Go method set entry for the promoted 'TypedDelayingInterface.AddAfter()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static void AddAfter⁔<T>(/*this*/ rateLimitingType<T> recvᴛ, T item, time.Duration duration) => recvᴛ.TypedDelayingInterface.AddAfter(item, duration);

// Go method set entry for the promoted 'TypedDelayingInterface.Done()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static void Done⁔<T>(/*this*/ rateLimitingType<T> recvᴛ, T item) => recvᴛ.TypedDelayingInterface.Done(item);

// Go method set entry for the promoted 'TypedDelayingInterface.Get()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static (T, bool) Get⁔<T>(/*this*/ rateLimitingType<T> recvᴛ) => recvᴛ.TypedDelayingInterface.Get();

// Go method set entry for the promoted 'TypedDelayingInterface.Len()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static nint Len⁔<T>(/*this*/ rateLimitingType<T> recvᴛ) => recvᴛ.TypedDelayingInterface.Len();

// Go method set entry for the promoted 'TypedDelayingInterface.ShutDown()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static void ShutDown⁔<T>(/*this*/ rateLimitingType<T> recvᴛ) => recvᴛ.TypedDelayingInterface.ShutDown();

// Go method set entry for the promoted 'TypedDelayingInterface.ShutDownWithDrain()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static void ShutDownWithDrain⁔<T>(/*this*/ rateLimitingType<T> recvᴛ) => recvᴛ.TypedDelayingInterface.ShutDownWithDrain();

// Go method set entry for the promoted 'TypedDelayingInterface.ShuttingDown()' - provided ONLY by the embedded
// interface field in *rateLimitingType's method set; see the pointer-only satisfaction record.
internal static bool ShuttingDown⁔<T>(/*this*/ rateLimitingType<T> recvᴛ) => recvᴛ.TypedDelayingInterface.ShuttingDown();

internal static partial void AddRateLimited⁔<T>(/*this*/ ref rateLimitingType<T> q, T item) {
    var evalᴛ1 = q.rateLimiter.When(item);
    q.TypedDelayingInterface.AddAfter(item, evalᴛ1);
}

internal static partial nint NumRequeues⁔<T>(/*this*/ ref rateLimitingType<T> q, T item) {
    return q.rateLimiter.NumRequeues(item);
}

internal static partial void Forget⁔<T>(/*this*/ ref rateLimitingType<T> q, T item) {
    q.rateLimiter.Forget(item);
}

} // end workqueue_package
