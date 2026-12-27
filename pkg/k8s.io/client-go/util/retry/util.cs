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

namespace go.k8s.io.client_go.util;

using time = time_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;

partial class retry_package {

[GoLazy] partial class lazyᴛDefaultRetry { public static readonly ж<wait.Backoff> ᏑDefaultRetry = new StaticBox<wait.Backoff>(new wait.Backoff(
    Steps: 5,
    Duration: 10 * time.Millisecond,
    Factor: 1.0D,
    Jitter: 0.1D
)); }
public static ref wait.Backoff DefaultRetry => ref ((StaticBox<wait.Backoff>)ᏑDefaultRetry).ValueSlot;

[GoLazy] partial class lazyᴛDefaultBackoff { public static readonly ж<wait.Backoff> ᏑDefaultBackoff = new StaticBox<wait.Backoff>(new wait.Backoff(
    Steps: 4,
    Duration: 10 * time.Millisecond,
    Factor: 5.0D,
    Jitter: 0.1D
)); }
public static ref wait.Backoff DefaultBackoff => ref ((StaticBox<wait.Backoff>)ᏑDefaultBackoff).ValueSlot;

public static error OnError(wait.Backoff backoff, Func<error, bool> retriable, Func<error> fn) {
    ref var lastErr = ref heap<error>(out var ᏑlastErr);
    var err = wait.ExponentialBackoff(backoff, [GoFunc("OnError.func1")] () => {
        var errΔ1 = fn();
        switch (ᐧ) {
        case {} when errΔ1 == nil: {
            return (true, default);
        }
        case {} when retriable(errΔ1): {
            ᏑlastErr.ValueSlot = errΔ1;
            return (false, default);
        }
        default: {
            return (false, errΔ1);
        }}

    });
    if (wait.Interrupted(err) && lastErr != nil) {
        err = lastErr;
    }
    return err;
}

public static error RetryOnConflict(wait.Backoff backoff, Func<error> fn) {
    return OnError(backoff, errors.IsConflict, fn);
}

} // end retry_package
