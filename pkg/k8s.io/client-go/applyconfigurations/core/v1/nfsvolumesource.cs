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

partial struct NFSVolumeSourceApplyConfiguration {
    public ж<@string> Server; /*`json:"server,omitempty"`*/
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
}

public static ж<NFSVolumeSourceApplyConfiguration> NFSVolumeSource() {
    return Ꮡ(new NFSVolumeSourceApplyConfiguration());
}

internal static ж<NFSVolumeSourceApplyConfiguration> WithServer⁔(/*this*/ ж<NFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Server = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NFSVolumeSourceApplyConfiguration> WithPath⁔(/*this*/ ж<NFSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NFSVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<NFSVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
