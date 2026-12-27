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

partial struct ISCSIPersistentVolumeSourceApplyConfiguration {
    public ж<@string> TargetPortal; /*`json:"targetPortal,omitempty"`*/
    public ж<@string> IQN; /*`json:"iqn,omitempty"`*/
    public ж<int32> Lun; /*`json:"lun,omitempty"`*/
    public ж<@string> ISCSIInterface; /*`json:"iscsiInterface,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public slice<@string> Portals; /*`json:"portals,omitempty"`*/
    public ж<bool> DiscoveryCHAPAuth; /*`json:"chapAuthDiscovery,omitempty"`*/
    public ж<bool> SessionCHAPAuth; /*`json:"chapAuthSession,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<@string> InitiatorName; /*`json:"initiatorName,omitempty"`*/
}

public static ж<ISCSIPersistentVolumeSourceApplyConfiguration> ISCSIPersistentVolumeSource() {
    return Ꮡ(new ISCSIPersistentVolumeSourceApplyConfiguration());
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithTargetPortal⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TargetPortal = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithIQN⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IQN = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithLun⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Lun = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithISCSIInterface⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ISCSIInterface = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithPortals⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Portals = append(b.Portals, values[i]);
    }
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithDiscoveryCHAPAuth⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DiscoveryCHAPAuth = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithSessionCHAPAuth⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SessionCHAPAuth = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<ISCSIPersistentVolumeSourceApplyConfiguration> WithInitiatorName⁔(/*this*/ ж<ISCSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.InitiatorName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
