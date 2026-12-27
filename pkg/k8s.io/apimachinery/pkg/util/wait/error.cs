/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using context = context_package;
using errors = errors_package;

partial class wait_package {

public static error ErrWaitTimeout = ErrorInterrupted(errors.New("timed out waiting for the condition"));

public static bool Interrupted(error err) {
    switch (ᐧ) {
    case {} when (errors.Is(err, errWaitTimeout)) || (errors.Is(err, context.Canceled)) || (errors.Is(err, context.DeadlineExceeded)): {
        return true;
    }
    default: {
        return false;
    }}

}

partial struct errInterrupted {
    internal error cause;
}

public static error ErrorInterrupted(error cause) {
    switch (cause.type()) {
    case errInterrupted: {
        return cause;
    }
    default: {
        return new errInterrupted(cause);
    }}

}

internal static errInterrupted errWaitTimeout = new errInterrupted();

internal static error Unwrap⁔(/*this*/ errInterrupted e) { return e.cause; }
internal static bool Is⁔(/*this*/ errInterrupted e, error target) { return AreEqual(target, errWaitTimeout); }
internal static partial @string Error⁔(/*this*/ errInterrupted e) {
    if (e.cause == nil) {
        return "timed out waiting for the condition";
    }
    return e.cause.Error();
}

} // end wait_package
