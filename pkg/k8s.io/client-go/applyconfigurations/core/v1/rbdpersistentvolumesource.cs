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

partial struct RBDPersistentVolumeSourceApplyConfiguration {
    public slice<@string> CephMonitors; /*`json:"monitors,omitempty"`*/
    public ж<@string> RBDImage; /*`json:"image,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<@string> RBDPool; /*`json:"pool,omitempty"`*/
    public ж<@string> RadosUser; /*`json:"user,omitempty"`*/
    public ж<@string> Keyring; /*`json:"keyring,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
}

public static ж<RBDPersistentVolumeSourceApplyConfiguration> RBDPersistentVolumeSource() {
    return Ꮡ(new RBDPersistentVolumeSourceApplyConfiguration());
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithCephMonitors⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.CephMonitors = append(b.CephMonitors, values[i]);
    }
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithRBDImage⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RBDImage = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithRBDPool⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RBDPool = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithRadosUser⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RadosUser = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithKeyring⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Keyring = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<RBDPersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<RBDPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
