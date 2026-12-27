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

namespace go.k8s.io.client_go.applyconfigurations.core;

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;

partial class v1_package {

partial struct ClusterTrustBundleProjectionApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> SignerName; /*`json:"signerName,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> LabelSelector; /*`json:"labelSelector,omitempty"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty"`*/
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<int64> User; /*`json:"user,omitempty"`*/
}

public static ж<ClusterTrustBundleProjectionApplyConfiguration> ClusterTrustBundleProjection() {
    return Ꮡ(new ClusterTrustBundleProjectionApplyConfiguration());
}

internal static ж<ClusterTrustBundleProjectionApplyConfiguration> WithName⁔(/*this*/ ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterTrustBundleProjectionApplyConfiguration> WithSignerName⁔(/*this*/ ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SignerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterTrustBundleProjectionApplyConfiguration> WithLabelSelector⁔(/*this*/ ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LabelSelector = value;
    return Ꮡb;
}

internal static ж<ClusterTrustBundleProjectionApplyConfiguration> WithOptional⁔(/*this*/ ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Optional = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterTrustBundleProjectionApplyConfiguration> WithPath⁔(/*this*/ ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterTrustBundleProjectionApplyConfiguration> WithUser⁔(/*this*/ ж<ClusterTrustBundleProjectionApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.User = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
