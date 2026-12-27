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

partial struct RBDVolumeSourceApplyConfiguration {
    public slice<@string> CephMonitors; /*`json:"monitors,omitempty"`*/
    public ж<@string> RBDImage; /*`json:"image,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<@string> RBDPool; /*`json:"pool,omitempty"`*/
    public ж<@string> RadosUser; /*`json:"user,omitempty"`*/
    public ж<@string> Keyring; /*`json:"keyring,omitempty"`*/
    public ж<LocalObjectReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
}

public static ж<RBDVolumeSourceApplyConfiguration> RBDVolumeSource() {
    return Ꮡ(new RBDVolumeSourceApplyConfiguration());
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithCephMonitors⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.CephMonitors = append(b.CephMonitors, values[i]);
    }
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithRBDImage⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RBDImage = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithRBDPool⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RBDPool = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithRadosUser⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RadosUser = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithKeyring⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Keyring = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<RBDVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<RBDVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
