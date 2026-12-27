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

using ꓸꓸꓸжKeyToPathApplyConfiguration = variadic<ж<v1_package.KeyToPathApplyConfiguration>>;

partial class v1_package {

partial struct ConfigMapVolumeSourceApplyConfiguration {
    /*embed*/ public LocalObjectReferenceApplyConfiguration LocalObjectReferenceApplyConfiguration; /*`json:""`*/
    public slice<KeyToPathApplyConfiguration> Items; /*`json:"items,omitempty"`*/
    public ж<int32> DefaultMode; /*`json:"defaultMode,omitempty"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty"`*/
    public ж<int64> DefaultUser; /*`json:"defaultUser,omitempty"`*/
}

public static ж<ConfigMapVolumeSourceApplyConfiguration> ConfigMapVolumeSource() {
    return Ꮡ(new ConfigMapVolumeSourceApplyConfiguration());
}

internal static ж<ConfigMapVolumeSourceApplyConfiguration> WithName⁔(/*this*/ ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LocalObjectReferenceApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapVolumeSourceApplyConfiguration> WithItems⁔(/*this*/ ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, params ꓸꓸꓸжKeyToPathApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithItems");
        }
        b.Items = append(b.Items, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ConfigMapVolumeSourceApplyConfiguration> WithDefaultMode⁔(/*this*/ ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DefaultMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapVolumeSourceApplyConfiguration> WithOptional⁔(/*this*/ ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Optional = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapVolumeSourceApplyConfiguration> WithDefaultUser⁔(/*this*/ ж<ConfigMapVolumeSourceApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DefaultUser = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
