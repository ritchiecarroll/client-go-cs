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

partial class v1_package {

partial struct VolumeProjectionApplyConfiguration {
    public ж<SecretProjectionApplyConfiguration> Secret; /*`json:"secret,omitempty"`*/
    public ж<DownwardAPIProjectionApplyConfiguration> DownwardAPI; /*`json:"downwardAPI,omitempty"`*/
    public ж<ConfigMapProjectionApplyConfiguration> ConfigMap; /*`json:"configMap,omitempty"`*/
    public ж<ServiceAccountTokenProjectionApplyConfiguration> ServiceAccountToken; /*`json:"serviceAccountToken,omitempty"`*/
    public ж<ClusterTrustBundleProjectionApplyConfiguration> ClusterTrustBundle; /*`json:"clusterTrustBundle,omitempty"`*/
    public ж<PodCertificateProjectionApplyConfiguration> PodCertificate; /*`json:"podCertificate,omitempty"`*/
}

public static ж<VolumeProjectionApplyConfiguration> VolumeProjection() {
    return Ꮡ(new VolumeProjectionApplyConfiguration());
}

internal static ж<VolumeProjectionApplyConfiguration> WithSecret⁔(/*this*/ ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<SecretProjectionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Secret = value;
    return Ꮡb;
}

internal static ж<VolumeProjectionApplyConfiguration> WithDownwardAPI⁔(/*this*/ ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<DownwardAPIProjectionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DownwardAPI = value;
    return Ꮡb;
}

internal static ж<VolumeProjectionApplyConfiguration> WithConfigMap⁔(/*this*/ ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<ConfigMapProjectionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ConfigMap = value;
    return Ꮡb;
}

internal static ж<VolumeProjectionApplyConfiguration> WithServiceAccountToken⁔(/*this*/ ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<ServiceAccountTokenProjectionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ServiceAccountToken = value;
    return Ꮡb;
}

internal static ж<VolumeProjectionApplyConfiguration> WithClusterTrustBundle⁔(/*this*/ ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<ClusterTrustBundleProjectionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ClusterTrustBundle = value;
    return Ꮡb;
}

internal static ж<VolumeProjectionApplyConfiguration> WithPodCertificate⁔(/*this*/ ж<VolumeProjectionApplyConfiguration> Ꮡb, ж<PodCertificateProjectionApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodCertificate = value;
    return Ꮡb;
}

} // end v1_package
