/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.scale.scheme;

using fmt = fmt_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using scheme = global::go.k8s.io.client_go.scale.scheme_package;
using global::go.k8s.io.apimachinery.pkg;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class extensionsv1beta1_package {

public static partial error Convert_scheme_ScaleStatus_To_v1beta1_ScaleStatus(ж<scheme.ScaleStatus> Ꮡin, ж<v1beta1.ScaleStatus> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Replicas = @in.Replicas;
    @out.Selector = default;
    @out.TargetSelector = "";
    if (@in.Selector != nil) {
        if (@in.Selector.MatchExpressions == nil || len(@in.Selector.MatchExpressions) == 0) {
            @out.Selector = @in.Selector.MatchLabels;
        }

        var (selector, err) = metav1.LabelSelectorAsSelector(@in.Selector);
        if (err != nil) {
            return fmt.Errorf("invalid label selector: %v"u8, err);
        }
        @out.TargetSelector = selector.String();
    }

    return default;
}

public static error Convert_v1beta1_ScaleStatus_To_scheme_ScaleStatus(ж<v1beta1.ScaleStatus> Ꮡin, ж<scheme.ScaleStatus> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Replicas = @in.Replicas;

    if (@in.TargetSelector != ""u8) {
        var (labelSelector, err) = metav1.ParseToLabelSelector(@in.TargetSelector);
        if (err != nil) {
            @out.Selector = default;
            return fmt.Errorf("failed to parse target selector: %v"u8, err);
        }
        @out.Selector = labelSelector;
    } else if (@in.Selector != nil) {
        @out.Selector = @new<metav1.LabelSelector>();
        var selector = new map<@string, @string>();
        foreach (var (key, val) in @in.Selector) {
            selector[key] = val;
        }
        @out.Selector.MatchLabels = selector;
    } else {
        @out.Selector = default;
    }

    return default;
}

} // end extensionsv1beta1_package
