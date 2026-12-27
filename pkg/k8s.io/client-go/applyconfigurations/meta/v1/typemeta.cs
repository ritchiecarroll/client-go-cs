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

namespace go.k8s.io.client_go.applyconfigurations.meta;

partial class v1_package {

partial struct TypeMetaApplyConfiguration {
    public ж<@string> Kind; /*`json:"kind,omitempty"`*/
    public ж<@string> APIVersion; /*`json:"apiVersion,omitempty"`*/
}

public static ж<TypeMetaApplyConfiguration> TypeMeta() {
    return Ꮡ(new TypeMetaApplyConfiguration());
}

internal static ж<TypeMetaApplyConfiguration> WithKind⁔(/*this*/ ж<TypeMetaApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TypeMetaApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<TypeMetaApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref TypeMetaApplyConfiguration b) {
    return b.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref TypeMetaApplyConfiguration b) {
    return b.APIVersion;
}

} // end v1_package
