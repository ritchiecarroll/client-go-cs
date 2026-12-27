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

partial struct ISCSIVolumeSourceApplyConfiguration {
    public ж<@string> TargetPortal; /*`json:"targetPortal,omitempty"`*/
    public ж<@string> IQN; /*`json:"iqn,omitempty"`*/
    public ж<int32> Lun; /*`json:"lun,omitempty"`*/
    public ж<@string> ISCSIInterface; /*`json:"iscsiInterface,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public slice<@string> Portals; /*`json:"portals,omitempty"`*/
    public ж<bool> DiscoveryCHAPAuth; /*`json:"chapAuthDiscovery,omitempty"`*/
    public ж<bool> SessionCHAPAuth; /*`json:"chapAuthSession,omitempty"`*/
    public ж<LocalObjectReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<@string> InitiatorName; /*`json:"initiatorName,omitempty"`*/
}

public static ж<ISCSIVolumeSourceApplyConfiguration> ISCSIVolumeSource() {
    return Ꮡ(new ISCSIVolumeSourceApplyConfiguration());
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithTargetPortal⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TargetPortal = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithIQN⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IQN = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithLun⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Lun = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithISCSIInterface⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ISCSIInterface = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithPortals⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Portals = append(b.Portals, values[i]);
    }
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithDiscoveryCHAPAuth⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DiscoveryCHAPAuth = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithSessionCHAPAuth⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SessionCHAPAuth = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<ISCSIVolumeSourceApplyConfiguration> WithInitiatorName⁔(/*this*/ ж<ISCSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.InitiatorName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
