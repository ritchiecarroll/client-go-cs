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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct AppArmorProfileApplyConfiguration {
    public ж<corev1.AppArmorProfileType> Type; /*`json:"type,omitempty"`*/
    public ж<@string> LocalhostProfile; /*`json:"localhostProfile,omitempty"`*/
}

public static ж<AppArmorProfileApplyConfiguration> AppArmorProfile() {
    return Ꮡ(new AppArmorProfileApplyConfiguration());
}

internal static ж<AppArmorProfileApplyConfiguration> WithType⁔(/*this*/ ж<AppArmorProfileApplyConfiguration> Ꮡb, corev1.AppArmorProfileType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AppArmorProfileApplyConfiguration> WithLocalhostProfile⁔(/*this*/ ж<AppArmorProfileApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LocalhostProfile = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
