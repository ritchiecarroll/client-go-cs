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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct DeleteOptionsApplyConfiguration {
    /*embed*/ public TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    public ж<int64> GracePeriodSeconds; /*`json:"gracePeriodSeconds,omitempty"`*/
    public ж<PreconditionsApplyConfiguration> Preconditions; /*`json:"preconditions,omitempty"`*/
    public ж<bool> OrphanDependents; /*`json:"orphanDependents,omitempty"`*/
    public ж<metav1.DeletionPropagation> PropagationPolicy; /*`json:"propagationPolicy,omitempty"`*/
    public slice<@string> DryRun; /*`json:"dryRun,omitempty"`*/
    public ж<bool> IgnoreStoreReadErrorWithClusterBreakingPotential; /*`json:"ignoreStoreReadErrorWithClusterBreakingPotential,omitempty"`*/
}

public static ж<DeleteOptionsApplyConfiguration> DeleteOptions() {
    var b = Ꮡ(new DeleteOptionsApplyConfiguration());
    b.WithKind("DeleteOptions");
    b.WithAPIVersion("meta.k8s.io/v1");
    return b;
}

internal static void IsApplyConfiguration⁔(/*this*/ DeleteOptionsApplyConfiguration b) { }

internal static ж<DeleteOptionsApplyConfiguration> WithKind⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithGracePeriodSeconds⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.GracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithPreconditions⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, ж<PreconditionsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Preconditions = value;
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithOrphanDependents⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.OrphanDependents = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithPropagationPolicy⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, metav1.DeletionPropagation valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PropagationPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithDryRun⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.DryRun = append(b.DryRun, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeleteOptionsApplyConfiguration> WithIgnoreStoreReadErrorWithClusterBreakingPotential⁔(/*this*/ ж<DeleteOptionsApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IgnoreStoreReadErrorWithClusterBreakingPotential = Ꮡvalue;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref DeleteOptionsApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref DeleteOptionsApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

} // end v1_package
