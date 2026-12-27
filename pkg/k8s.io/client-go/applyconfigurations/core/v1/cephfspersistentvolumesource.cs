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

using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct CephFSPersistentVolumeSourceApplyConfiguration {
    public slice<@string> Monitors; /*`json:"monitors,omitempty"`*/
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<@string> User; /*`json:"user,omitempty"`*/
    public ж<@string> SecretFile; /*`json:"secretFile,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
}

public static ж<CephFSPersistentVolumeSourceApplyConfiguration> CephFSPersistentVolumeSource() {
    return Ꮡ(new CephFSPersistentVolumeSourceApplyConfiguration());
}

internal static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithMonitors⁔(/*this*/ ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Monitors = append(b.Monitors, values[i]);
    }
    return Ꮡb;
}

internal static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithPath⁔(/*this*/ ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithUser⁔(/*this*/ ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.User = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithSecretFile⁔(/*this*/ ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SecretFile = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<CephFSPersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<CephFSPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
