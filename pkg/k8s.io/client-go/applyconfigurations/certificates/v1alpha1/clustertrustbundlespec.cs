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

namespace go.k8s.io.client_go.applyconfigurations.certificates;

partial class v1alpha1_package {

partial struct ClusterTrustBundleSpecApplyConfiguration {
    public ж<@string> SignerName; /*`json:"signerName,omitempty"`*/
    public ж<@string> TrustBundle; /*`json:"trustBundle,omitempty"`*/
}

public static ж<ClusterTrustBundleSpecApplyConfiguration> ClusterTrustBundleSpec() {
    return Ꮡ(new ClusterTrustBundleSpecApplyConfiguration());
}

internal static ж<ClusterTrustBundleSpecApplyConfiguration> WithSignerName⁔(/*this*/ ж<ClusterTrustBundleSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SignerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ClusterTrustBundleSpecApplyConfiguration> WithTrustBundle⁔(/*this*/ ж<ClusterTrustBundleSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TrustBundle = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
