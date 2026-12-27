/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.klog.v2;

using slog = go.log.slog_package;
using go.log;

partial class klog_package {

internal static slog.Value LogValue⁔(/*this*/ ObjectRef @ref) {
    if (@ref.Namespace != ""u8) {
        return slog.GroupValue(slog.String("name", @ref.Name), slog.String("namespace", @ref.Namespace));
    }
    return slog.GroupValue(slog.String("name", @ref.Name));
}

internal static slog.LogValuer _ᴛ6ʗ = new ObjectRef();

internal static slog.Value LogValue⁔(/*this*/ kobjSlice ks) {
    return slog.AnyValue(ks.MarshalLog());
}

internal static slog.LogValuer _ᴛ7ʗ = new kobjSlice();

} // end klog_package
