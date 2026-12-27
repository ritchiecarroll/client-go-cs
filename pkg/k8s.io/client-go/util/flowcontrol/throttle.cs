/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using context = context_package;
using errors = errors_package;
using sync = sync_package;
using time = time_package;
using rate = golang.org.x.time.rate_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.utils;
using golang.org.x.time;

partial class flowcontrol_package {

partial interface PassiveRateLimiter {
    bool TryAccept();
    void Stop();
    float32 QPS();
}

partial interface RateLimiter :
    PassiveRateLimiter
{
    void Accept();
    error Wait(context.Context ctx);
}

partial struct tokenBucketPassiveRateLimiter {
    internal ж<rate.Limiter> limiter;
    internal float32 qps;
    internal clock.PassiveClock clock;
}

partial struct tokenBucketRateLimiter {
    /*embed*/ internal tokenBucketPassiveRateLimiter tokenBucketPassiveRateLimiter;
    internal Clock clock;
}

public static RateLimiter NewTokenBucketRateLimiter(float32 qps, nint burst) {
    var limiter = rate.NewLimiter((rate.Limit)(float64)qps, burst);
    return new tokenBucketRateLimiterжRateLimiter(newTokenBucketRateLimiterWithClock(limiter, new clock_RealClockᴠClock(new clock.RealClock()), qps));
}

public static PassiveRateLimiter NewTokenBucketPassiveRateLimiter(float32 qps, nint burst) {
    var limiter = rate.NewLimiter((rate.Limit)(float64)qps, burst);
    return new tokenBucketPassiveRateLimiterжPassiveRateLimiter(newTokenBucketRateLimiterWithPassiveClock(limiter, new clock_RealClockᴠPassiveClock(new clock.RealClock()), qps));
}

partial interface Clock :
    clock.PassiveClock
{
    void Sleep(time.Duration _);
}

internal static Clock _ᴛ1ʗ = new clock_RealClockжClock(((ж<clock.RealClock>)nil));

public static RateLimiter NewTokenBucketRateLimiterWithClock(float32 qps, nint burst, Clock c) {
    var limiter = rate.NewLimiter((rate.Limit)(float64)qps, burst);
    return new tokenBucketRateLimiterжRateLimiter(newTokenBucketRateLimiterWithClock(limiter, c, qps));
}

public static PassiveRateLimiter NewTokenBucketPassiveRateLimiterWithClock(float32 qps, nint burst, clock.PassiveClock c) {
    var limiter = rate.NewLimiter((rate.Limit)(float64)qps, burst);
    return new tokenBucketPassiveRateLimiterжPassiveRateLimiter(newTokenBucketRateLimiterWithPassiveClock(limiter, c, qps));
}

internal static ж<tokenBucketRateLimiter> newTokenBucketRateLimiterWithClock(ж<rate.Limiter> limiter, Clock c, float32 qps) {
    return Ꮡ(new tokenBucketRateLimiter(
        tokenBucketPassiveRateLimiter: newTokenBucketRateLimiterWithPassiveClock(limiter, c, qps).Value,
        clock: c
    ));
}

internal static ж<tokenBucketPassiveRateLimiter> newTokenBucketRateLimiterWithPassiveClock(ж<rate.Limiter> limiter, clock.PassiveClock c, float32 qps) {
    return Ꮡ(new tokenBucketPassiveRateLimiter(
        limiter: limiter,
        qps: qps,
        clock: c
    ));
}

internal static void Stop⁔(/*this*/ ref tokenBucketPassiveRateLimiter tbprl) {
}

internal static float32 QPS⁔(/*this*/ ref tokenBucketPassiveRateLimiter tbprl) {
    return tbprl.qps;
}

internal static partial bool TryAccept⁔(/*this*/ ref tokenBucketPassiveRateLimiter tbprl) {
    var evalᴛ1 = tbprl.clock.Now();
    return tbprl.limiter.AllowN(evalᴛ1, 1);
}

internal static partial void Accept⁔(/*this*/ ref tokenBucketRateLimiter tbrl) {
    var now = tbrl.clock.Now();
    var evalᴛ1 = tbrl.limiter.ReserveN(now, 1);
    var evalᴛ2 = evalᴛ1.DelayFrom(now);
    tbrl.clock.Sleep(evalᴛ2);
}

internal static error Wait⁔(/*this*/ ref tokenBucketRateLimiter tbrl, context.Context ctx) {
    return tbrl.limiter.Wait(ctx);
}

partial struct fakeAlwaysRateLimiter {
}

public static RateLimiter NewFakeAlwaysRateLimiter() {
    return new fakeAlwaysRateLimiterжRateLimiter(Ꮡ(new fakeAlwaysRateLimiter()));
}

internal static bool TryAccept⁔(/*this*/ ref fakeAlwaysRateLimiter t) {
    return true;
}

internal static void Stop⁔(/*this*/ ref fakeAlwaysRateLimiter t) { }

internal static void Accept⁔(/*this*/ ref fakeAlwaysRateLimiter t) { }

internal static float32 QPS⁔(/*this*/ ref fakeAlwaysRateLimiter t) {
    return 1F;
}

internal static error Wait⁔(/*this*/ ref fakeAlwaysRateLimiter t, context.Context ctx) {
    return default;
}

partial struct fakeNeverRateLimiter {
    internal sync.WaitGroup wg;
}

public static RateLimiter NewFakeNeverRateLimiter() {
    ref var rl = ref heap<fakeNeverRateLimiter>(new fakeNeverRateLimiter(), out var Ꮡrl);
    Ꮡrl.Ꮡwg.Add(1);
    return new fakeNeverRateLimiterжRateLimiter(Ꮡrl);
}

internal static bool TryAccept⁔(/*this*/ ref fakeNeverRateLimiter t) {
    return false;
}

internal static void Stop⁔(/*this*/ ж<fakeNeverRateLimiter> Ꮡt) {
    Ꮡt.Ꮡwg.Done();
}

internal static void Accept⁔(/*this*/ ж<fakeNeverRateLimiter> Ꮡt) {
    Ꮡt.Ꮡwg.Wait();
}

internal static float32 QPS⁔(/*this*/ ref fakeNeverRateLimiter t) {
    return 1F;
}

internal static error Wait⁔(/*this*/ ref fakeNeverRateLimiter t, context.Context ctx) {
    return errors.New("can not be accept");
}

internal static RateLimiter _ᴛ2ʗ = new tokenBucketRateLimiterжRateLimiter(((ж<tokenBucketRateLimiter>)nil));
internal static RateLimiter _ᴛ3ʗ = new fakeAlwaysRateLimiterжRateLimiter(((ж<fakeAlwaysRateLimiter>)nil));
internal static RateLimiter _ᴛ4ʗ = new fakeNeverRateLimiterжRateLimiter(((ж<fakeNeverRateLimiter>)nil));

internal static PassiveRateLimiter _ᴛ5ʗ = new tokenBucketPassiveRateLimiterжPassiveRateLimiter(((ж<tokenBucketPassiveRateLimiter>)nil));

} // end flowcontrol_package
