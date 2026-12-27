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

using types = global::go.k8s.io.apimachinery.pkg.types_package;

partial class v1_package {

partial struct ConfigMapNodeConfigSourceApplyConfiguration {
    public ж<@string> Namespace; /*`json:"namespace,omitempty"`*/
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<types.UID> UID; /*`json:"uid,omitempty"`*/
    public ж<@string> ResourceVersion; /*`json:"resourceVersion,omitempty"`*/
    public ж<@string> KubeletConfigKey; /*`json:"kubeletConfigKey,omitempty"`*/
}

public static ж<ConfigMapNodeConfigSourceApplyConfiguration> ConfigMapNodeConfigSource() {
    return Ꮡ(new ConfigMapNodeConfigSourceApplyConfiguration());
}

internal static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithNamespace⁔(/*this*/ ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithName⁔(/*this*/ ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithUID⁔(/*this*/ ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapNodeConfigSourceApplyConfiguration> WithKubeletConfigKey⁔(/*this*/ ж<ConfigMapNodeConfigSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.KubeletConfigKey = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
