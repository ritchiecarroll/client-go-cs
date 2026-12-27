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

partial struct FCVolumeSourceApplyConfiguration {
    public slice<@string> TargetWWNs; /*`json:"targetWWNs,omitempty"`*/
    public ж<int32> Lun; /*`json:"lun,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public slice<@string> WWIDs; /*`json:"wwids,omitempty"`*/
}

public static ж<FCVolumeSourceApplyConfiguration> FCVolumeSource() {
    return Ꮡ(new FCVolumeSourceApplyConfiguration());
}

internal static ж<FCVolumeSourceApplyConfiguration> WithTargetWWNs⁔(/*this*/ ж<FCVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.TargetWWNs = append(b.TargetWWNs, values[i]);
    }
    return Ꮡb;
}

internal static ж<FCVolumeSourceApplyConfiguration> WithLun⁔(/*this*/ ж<FCVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Lun = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FCVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<FCVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FCVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<FCVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FCVolumeSourceApplyConfiguration> WithWWIDs⁔(/*this*/ ж<FCVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.WWIDs = append(b.WWIDs, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
