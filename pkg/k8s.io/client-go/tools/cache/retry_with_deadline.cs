/*
Copyright 2022 The Kubernetes Authors.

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

using clock = global::go.k8s.io.utils.clock_package;
using time = time_package;
using global::go.k8s.io.utils;

partial class cache_package {

partial interface RetryWithDeadline {
    void After(error _);
    bool ShouldRetry();
}

partial struct retryWithDeadlineImpl {
    internal time.Time firstErrorTime;
    internal time.Time lastErrorTime;
    internal time.Duration maxRetryDuration;
    internal time.Duration minResetPeriod;
    internal Func<error, bool> isRetryable;
    internal clock.Clock clock;
}

public static RetryWithDeadline NewRetryWithDeadline(time.Duration maxRetryDuration, time.Duration minResetPeriod, Func<error, bool> isRetryable, clock.Clock clockΔ1) {
    return new retryWithDeadlineImplжRetryWithDeadline(Ꮡ(new retryWithDeadlineImpl(
        firstErrorTime: new time.Time(),
        lastErrorTime: new time.Time(),
        maxRetryDuration: maxRetryDuration,
        minResetPeriod: minResetPeriod,
        isRetryable: isRetryable,
        clock: clockΔ1
    )));
}

internal static void reset⁔(/*this*/ ref retryWithDeadlineImpl r) {
    r.firstErrorTime = new time.Time();
    r.lastErrorTime = new time.Time();
}

internal static partial void After⁔(/*this*/ ref retryWithDeadlineImpl r, error err) {
    if (r.isRetryable(err)) {
        if (r.clock.Now().Sub(r.lastErrorTime) >= r.minResetPeriod) {
            r.reset();
        }

        if (r.firstErrorTime.IsZero()) {
            r.firstErrorTime = r.clock.Now();
        }
        r.lastErrorTime = r.clock.Now();
    }
}

internal static partial bool ShouldRetry⁔(/*this*/ ref retryWithDeadlineImpl r) {
    if (r.maxRetryDuration <= ((time.Duration)0)) {
        return false;
    }

    if (r.clock.Now().Sub(r.firstErrorTime) <= r.maxRetryDuration) {
        return true;
    }

    r.reset();
    return false;
}

} // end cache_package
