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

namespace go.k8s.io.client_go.kubernetes.typed.autoscaling.v2;

using v2 = global::go.k8s.io.api.autoscaling.v2_package;
using autoscalingv2 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedautoscalingv2 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v2_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeHorizontalPodAutoscalers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.autoscaling.v2_package.HorizontalPodAutoscaler>, ж<k8s.io.api.autoscaling.v2_package.HorizontalPodAutoscalerList>, ж<k8s.io.client_go.applyconfigurations.autoscaling.v2_package.HorizontalPodAutoscalerApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.autoscaling.v2_package.HorizontalPodAutoscaler>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.autoscaling.v2_package.HorizontalPodAutoscalerList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.autoscaling.v2_package.HorizontalPodAutoscalerApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAutoscalingV2> Fake;
}

internal static typedautoscalingv2.HorizontalPodAutoscalerInterface newFakeHorizontalPodAutoscalers(ж<FakeAutoscalingV2> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v2.SchemeGroupVersion.WithResource("horizontalpodautoscalers");
    var evalᴛ2 = v2.SchemeGroupVersion.WithKind("HorizontalPodAutoscaler");
    return new fakeHorizontalPodAutoscalersжHorizontalPodAutoscalerInterface(Ꮡ(new fakeHorizontalPodAutoscalers(
        gentype.NewFakeClientWithListAndApply<ж<v2.HorizontalPodAutoscaler>, ж<v2.HorizontalPodAutoscalerList>, ж<autoscalingv2.HorizontalPodAutoscalerApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v2.HorizontalPodAutoscaler>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v2.HorizontalPodAutoscalerList>>, gentype.namedObjectΔshapeDyn<ж<autoscalingv2.HorizontalPodAutoscalerApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeHorizontalPodAutoscalers.func1")] () => Ꮡ(new v2.HorizontalPodAutoscaler()),
            [GoFunc("newFakeHorizontalPodAutoscalers.func2")] () => Ꮡ(new v2.HorizontalPodAutoscalerList()),
            [GoFunc("newFakeHorizontalPodAutoscalers.func3")] (ж<v2.HorizontalPodAutoscalerList> dst, ж<v2.HorizontalPodAutoscalerList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeHorizontalPodAutoscalers.func4")] (ж<v2.HorizontalPodAutoscalerList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeHorizontalPodAutoscalers.func5")] (ж<v2.HorizontalPodAutoscalerList> list, slice<ж<v2.HorizontalPodAutoscaler>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
