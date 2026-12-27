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

partial struct AzureFilePersistentVolumeSourceApplyConfiguration {
    public ж<@string> SecretName; /*`json:"secretName,omitempty"`*/
    public ж<@string> ShareName; /*`json:"shareName,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<@string> SecretNamespace; /*`json:"secretNamespace,omitempty"`*/
}

public static ж<AzureFilePersistentVolumeSourceApplyConfiguration> AzureFilePersistentVolumeSource() {
    return Ꮡ(new AzureFilePersistentVolumeSourceApplyConfiguration());
}

internal static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithSecretName⁔(/*this*/ ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SecretName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithShareName⁔(/*this*/ ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ShareName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureFilePersistentVolumeSourceApplyConfiguration> WithSecretNamespace⁔(/*this*/ ж<AzureFilePersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SecretNamespace = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
