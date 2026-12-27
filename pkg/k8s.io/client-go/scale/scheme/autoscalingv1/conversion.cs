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
using v1 = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using scheme = global::go.k8s.io.client_go.scale.scheme_package;
using global::go.k8s.io.apimachinery.pkg;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;

partial class autoscalingv1_package {

public static partial error Convert_scheme_ScaleStatus_To_v1_ScaleStatus(ж<scheme.ScaleStatus> Ꮡin, ж<v1.ScaleStatus> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Replicas = @in.Replicas;
    @out.Selector = "";
    if (@in.Selector != nil) {
        var (selector, err) = metav1.LabelSelectorAsSelector(@in.Selector);
        if (err != nil) {
            return fmt.Errorf("invalid label selector: %v"u8, err);
        }
        @out.Selector = selector.String();
    }

    return default;
}

public static error Convert_v1_ScaleStatus_To_scheme_ScaleStatus(ж<v1.ScaleStatus> Ꮡin, ж<scheme.ScaleStatus> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out.Replicas = @in.Replicas;
    if (@in.Selector != ""u8) {
        var (labelSelector, err) = metav1.ParseToLabelSelector(@in.Selector);
        if (err != nil) {
            @out.Selector = default;
            return fmt.Errorf("failed to parse target selector: %v"u8, err);
        }
        @out.Selector = labelSelector;
    }

    return default;
}

} // end autoscalingv1_package
