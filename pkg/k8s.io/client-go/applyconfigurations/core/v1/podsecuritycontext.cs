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
using ꓸꓸꓸint64 = variadic<int64>;
using ꓸꓸꓸжSysctlApplyConfiguration = variadic<ж<v1_package.SysctlApplyConfiguration>>;

partial class v1_package {

partial struct PodSecurityContextApplyConfiguration {
    public ж<SELinuxOptionsApplyConfiguration> SELinuxOptions; /*`json:"seLinuxOptions,omitempty"`*/
    public ж<WindowsSecurityContextOptionsApplyConfiguration> WindowsOptions; /*`json:"windowsOptions,omitempty"`*/
    public ж<int64> RunAsUser; /*`json:"runAsUser,omitempty"`*/
    public ж<int64> RunAsGroup; /*`json:"runAsGroup,omitempty"`*/
    public ж<bool> RunAsNonRoot; /*`json:"runAsNonRoot,omitempty"`*/
    public slice<int64> SupplementalGroups; /*`json:"supplementalGroups,omitempty"`*/
    public ж<corev1.SupplementalGroupsPolicy> SupplementalGroupsPolicy; /*`json:"supplementalGroupsPolicy,omitempty"`*/
    public ж<int64> FSGroup; /*`json:"fsGroup,omitempty"`*/
    public slice<SysctlApplyConfiguration> Sysctls; /*`json:"sysctls,omitempty"`*/
    public ж<corev1.PodFSGroupChangePolicy> FSGroupChangePolicy; /*`json:"fsGroupChangePolicy,omitempty"`*/
    public ж<SeccompProfileApplyConfiguration> SeccompProfile; /*`json:"seccompProfile,omitempty"`*/
    public ж<AppArmorProfileApplyConfiguration> AppArmorProfile; /*`json:"appArmorProfile,omitempty"`*/
    public ж<corev1.PodSELinuxChangePolicy> SELinuxChangePolicy; /*`json:"seLinuxChangePolicy,omitempty"`*/
}

public static ж<PodSecurityContextApplyConfiguration> PodSecurityContext() {
    return Ꮡ(new PodSecurityContextApplyConfiguration());
}

internal static ж<PodSecurityContextApplyConfiguration> WithSELinuxOptions⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<SELinuxOptionsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SELinuxOptions = value;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithWindowsOptions⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<WindowsSecurityContextOptionsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WindowsOptions = value;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithRunAsUser⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsUser = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithRunAsGroup⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsGroup = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithRunAsNonRoot⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RunAsNonRoot = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithSupplementalGroups⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, params ꓸꓸꓸint64 valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.SupplementalGroups = append(b.SupplementalGroups, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithSupplementalGroupsPolicy⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, corev1.SupplementalGroupsPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SupplementalGroupsPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithFSGroup⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSGroup = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithSysctls⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, params ꓸꓸꓸжSysctlApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSysctls");
        }
        b.Sysctls = append(b.Sysctls, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithFSGroupChangePolicy⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, corev1.PodFSGroupChangePolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSGroupChangePolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithSeccompProfile⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<SeccompProfileApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SeccompProfile = value;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithAppArmorProfile⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, ж<AppArmorProfileApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AppArmorProfile = value;
    return Ꮡb;
}

internal static ж<PodSecurityContextApplyConfiguration> WithSELinuxChangePolicy⁔(/*this*/ ж<PodSecurityContextApplyConfiguration> Ꮡb, corev1.PodSELinuxChangePolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SELinuxChangePolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
