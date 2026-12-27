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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;

partial class remotecommand_package {

internal static Executor _ᴛ1ʗ = new FallbackExecutorжExecutor(Ꮡ(new FallbackExecutor()));

partial struct FallbackExecutor {
    internal Executor primary;
    internal Executor secondary;
    internal Func<error, bool> shouldFallback;
}

public static (Executor, error) NewFallbackExecutor(Executor primary, Executor secondary, Func<error, bool> shouldFallback) {
    return (new FallbackExecutorжExecutor(Ꮡ(new FallbackExecutor(
        primary: primary,
        secondary: secondary,
        shouldFallback: shouldFallback
    ))), default);
}

internal static partial error Stream⁔(/*this*/ ref FallbackExecutor f, StreamOptions options) {
    return f.StreamWithContext(context.Background(), options);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object errˢ = (@string)"err"u8;

internal static partial error StreamWithContext⁔(/*this*/ ref FallbackExecutor f, context.Context ctx, StreamOptions options) {
    var err = f.primary.StreamWithContext(ctx, options);
    if (err != nil && f.shouldFallback(err)) {
        klog.FromContext(ctx).V(4).Info("RemoteCommand fallback", errˢ, err);
        return f.secondary.StreamWithContext(ctx, options);
    }
    return err;
}

} // end remotecommand_package
