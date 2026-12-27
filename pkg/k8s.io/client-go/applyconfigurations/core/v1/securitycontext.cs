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

partial struct SecurityContextApplyConfiguration {
    public ж<CapabilitiesApplyConfiguration> Capabilities; /*`json:"capabilities,omitempty"`*/
    public ж<bool> Privileged; /*`json:"privileged,omitempty"`*/
    public ж<SELinuxOptionsApplyConfiguration> SELinuxOptions; /*`json:"seLinuxOptions,omitempty"`*/
    public ж<WindowsSecurityContextOptionsApplyConfiguration> WindowsOptions; /*`json:"windowsOptions,omitempty"`*/
    public ж<int64> RunAsUser; /*`json:"runAsUser,omitempty"`*/
    public ж<int64> RunAsGroup; /*`json:"runAsGroup,omitempty"`*/
    public ж<bool> RunAsNonRoot; /*`json:"runAsNonRoot,omitempty"`*/
    public ж<bool> ReadOnlyRootFilesystem; /*`json:"readOnlyRootFilesystem,omitempty"`*/
    public ж<bool> AllowPrivilegeEscalation; /*`json:"allowPrivilegeEscalation,omitempty"`*/
    public ж<corev1.ProcMountType> ProcMount; /*`json:"procMount,omitempty"`*/
    public ж<SeccompProfileApplyConfiguration> SeccompProfile; /*`json:"seccompProfile,omitempty"`*/
    public ж<AppArmorProfileApplyConfiguration> AppArmorProfile; /*`json:"appArmorProfile,omitempty"`*/
}

public static ж<SecurityContextApplyConfiguration> SecurityContext() {
    return Ꮡ(new SecurityContextApplyConfiguration());
}

internal static ж<SecurityContextApplyConfiguration> WithCapabilities⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, ж<CapabilitiesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Capabilities = value;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithPrivileged⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Privileged = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithSELinuxOptions⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, ж<SELinuxOptionsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SELinuxOptions = value;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithWindowsOptions⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, ж<WindowsSecurityContextOptionsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WindowsOptions = value;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithRunAsUser⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsUser = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithRunAsGroup⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsGroup = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithRunAsNonRoot⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsNonRoot = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithReadOnlyRootFilesystem⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnlyRootFilesystem = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithAllowPrivilegeEscalation⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllowPrivilegeEscalation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithProcMount⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, corev1.ProcMountType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ProcMount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithSeccompProfile⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, ж<SeccompProfileApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SeccompProfile = value;
    return Ꮡb;
}

internal static ж<SecurityContextApplyConfiguration> WithAppArmorProfile⁔(/*this*/ ж<SecurityContextApplyConfiguration> Ꮡb, ж<AppArmorProfileApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AppArmorProfile = value;
    return Ꮡb;
}

} // end v1_package
