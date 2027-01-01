/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.streaming.pkg;

using context = context_package;
using fmt = fmt_package;
using klog = go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using ꓸꓸꓸany = variadic<any>;

partial class runtime_package {

public static void HandleError(error err) {
    if (err == nil) {
        return;
    }
    klog.Background().Error(err, "Unhandled Error");
}

public static void HandleErrorWithContext(context.Context ctx, error err, @string msg, params ꓸꓸꓸany keysAndValuesʗp) {
    var keysAndValues = keysAndValuesʗp;

    if (err == nil) {
        return;
    }
    klog.FromContext(ctx).Error(err, msg, keysAndValues.ꓸꓸꓸ);
}

public static void HandleCrash() {
    HandleCrashWithLogger(klog.Background());
}

public static void HandleCrashWithContext(context.Context ctx, params variadic<Action<context.Context, any>> additionalHandlersʗp) { GoFrame ᒐ = default; try {
    var additionalHandlers = additionalHandlersʗp.sslice();

    var r = recover(GoFrame.IsDeferredCall()); if (r != nil) {
        foreach (var (_, fn) in range(additionalHandlers)) {
            fn(ctx, r);
        }
        klog.FromContext(ctx).Error(fmt.Errorf("%v"u8, r), "Observed a panic");
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static void HandleCrashWithLogger(logr.Logger logger) { GoFrame ᒐ = default; try {
    var r = recover(GoFrame.IsDeferredCall()); if (r != nil) {
        logger.Error(fmt.Errorf("%v"u8, r), "Observed a panic");
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end runtime_package
