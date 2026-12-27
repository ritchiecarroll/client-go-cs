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

partial struct EnvVarSourceApplyConfiguration {
    public ж<ObjectFieldSelectorApplyConfiguration> FieldRef; /*`json:"fieldRef,omitempty"`*/
    public ж<ResourceFieldSelectorApplyConfiguration> ResourceFieldRef; /*`json:"resourceFieldRef,omitempty"`*/
    public ж<ConfigMapKeySelectorApplyConfiguration> ConfigMapKeyRef; /*`json:"configMapKeyRef,omitempty"`*/
    public ж<SecretKeySelectorApplyConfiguration> SecretKeyRef; /*`json:"secretKeyRef,omitempty"`*/
    public ж<FileKeySelectorApplyConfiguration> FileKeyRef; /*`json:"fileKeyRef,omitempty"`*/
}

public static ж<EnvVarSourceApplyConfiguration> EnvVarSource() {
    return Ꮡ(new EnvVarSourceApplyConfiguration());
}

internal static ж<EnvVarSourceApplyConfiguration> WithFieldRef⁔(/*this*/ ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<ObjectFieldSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.FieldRef = value;
    return Ꮡb;
}

internal static ж<EnvVarSourceApplyConfiguration> WithResourceFieldRef⁔(/*this*/ ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<ResourceFieldSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ResourceFieldRef = value;
    return Ꮡb;
}

internal static ж<EnvVarSourceApplyConfiguration> WithConfigMapKeyRef⁔(/*this*/ ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<ConfigMapKeySelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ConfigMapKeyRef = value;
    return Ꮡb;
}

internal static ж<EnvVarSourceApplyConfiguration> WithSecretKeyRef⁔(/*this*/ ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<SecretKeySelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretKeyRef = value;
    return Ꮡb;
}

internal static ж<EnvVarSourceApplyConfiguration> WithFileKeyRef⁔(/*this*/ ж<EnvVarSourceApplyConfiguration> Ꮡb, ж<FileKeySelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.FileKeyRef = value;
    return Ꮡb;
}

} // end v1_package
