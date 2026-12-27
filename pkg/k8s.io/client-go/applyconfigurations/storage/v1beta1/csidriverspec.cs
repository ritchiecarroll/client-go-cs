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

namespace go.k8s.io.client_go.applyconfigurations.storage;

using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using ꓸꓸꓸv1beta1ꓸVolumeLifecycleMode = variadic<global::go.k8s.io.api.storage.v1beta1_package.VolumeLifecycleMode>;
using ꓸꓸꓸжTokenRequestApplyConfiguration = variadic<ж<v1beta1_package.TokenRequestApplyConfiguration>>;

partial class v1beta1_package {

partial struct CSIDriverSpecApplyConfiguration {
    public ж<bool> AttachRequired; /*`json:"attachRequired,omitempty"`*/
    public ж<bool> PodInfoOnMount; /*`json:"podInfoOnMount,omitempty"`*/
    public slice<storagev1beta1.VolumeLifecycleMode> VolumeLifecycleModes; /*`json:"volumeLifecycleModes,omitempty"`*/
    public ж<bool> StorageCapacity; /*`json:"storageCapacity,omitempty"`*/
    public ж<storagev1beta1.FSGroupPolicy> FSGroupPolicy; /*`json:"fsGroupPolicy,omitempty"`*/
    public slice<TokenRequestApplyConfiguration> TokenRequests; /*`json:"tokenRequests,omitempty"`*/
    public ж<bool> RequiresRepublish; /*`json:"requiresRepublish,omitempty"`*/
    public ж<bool> SELinuxMount; /*`json:"seLinuxMount,omitempty"`*/
    public ж<int64> NodeAllocatableUpdatePeriodSeconds; /*`json:"nodeAllocatableUpdatePeriodSeconds,omitempty"`*/
    public ж<bool> ServiceAccountTokenInSecrets; /*`json:"serviceAccountTokenInSecrets,omitempty"`*/
    public ж<bool> PreventPodSchedulingIfMissing; /*`json:"preventPodSchedulingIfMissing,omitempty"`*/
}

public static ж<CSIDriverSpecApplyConfiguration> CSIDriverSpec() {
    return Ꮡ(new CSIDriverSpecApplyConfiguration());
}

internal static ж<CSIDriverSpecApplyConfiguration> WithAttachRequired⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AttachRequired = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithPodInfoOnMount⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodInfoOnMount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithVolumeLifecycleModes⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta1ꓸVolumeLifecycleMode valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.VolumeLifecycleModes = append(b.VolumeLifecycleModes, values[i]);
    }
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithStorageCapacity⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StorageCapacity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithFSGroupPolicy⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, storagev1beta1.FSGroupPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSGroupPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithTokenRequests⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTokenRequestApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTokenRequests");
        }
        b.TokenRequests = append(b.TokenRequests, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithRequiresRepublish⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RequiresRepublish = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithSELinuxMount⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SELinuxMount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithNodeAllocatableUpdatePeriodSeconds⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeAllocatableUpdatePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithServiceAccountTokenInSecrets⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServiceAccountTokenInSecrets = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIDriverSpecApplyConfiguration> WithPreventPodSchedulingIfMissing⁔(/*this*/ ж<CSIDriverSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreventPodSchedulingIfMissing = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
