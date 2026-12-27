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

namespace go.k8s.io.client_go.applyconfigurations.batch;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using ꓸꓸꓸжv1ꓸObjectReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.ObjectReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct CronJobStatusApplyConfiguration {
    public slice<v1.ObjectReferenceApplyConfiguration> Active; /*`json:"active,omitempty"`*/
    public ж<metav1.Time> LastScheduleTime; /*`json:"lastScheduleTime,omitempty"`*/
    public ж<metav1.Time> LastSuccessfulTime; /*`json:"lastSuccessfulTime,omitempty"`*/
}

public static ж<CronJobStatusApplyConfiguration> CronJobStatus() {
    return Ꮡ(new CronJobStatusApplyConfiguration());
}

internal static ж<CronJobStatusApplyConfiguration> WithActive⁔(/*this*/ ж<CronJobStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸObjectReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithActive");
        }
        b.Active = append(b.Active, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<CronJobStatusApplyConfiguration> WithLastScheduleTime⁔(/*this*/ ж<CronJobStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastScheduleTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobStatusApplyConfiguration> WithLastSuccessfulTime⁔(/*this*/ ж<CronJobStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastSuccessfulTime = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
