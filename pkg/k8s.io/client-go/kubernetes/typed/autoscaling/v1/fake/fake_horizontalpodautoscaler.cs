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

namespace go.k8s.io.client_go.kubernetes.typed.autoscaling.v1;

using v1 = global::go.k8s.io.api.autoscaling.v1_package;
using autoscalingv1 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedautoscalingv1 = global::go.k8s.io.client_go.kubernetes.typed.autoscaling.v1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeHorizontalPodAutoscalers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscalerList>, ж<k8s.io.client_go.applyconfigurations.autoscaling.v1_package.HorizontalPodAutoscalerApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscalerList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.autoscaling.v1_package.HorizontalPodAutoscalerApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeAutoscalingV1> Fake;
}

internal static typedautoscalingv1.HorizontalPodAutoscalerInterface newFakeHorizontalPodAutoscalers(ж<FakeAutoscalingV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("horizontalpodautoscalers");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("HorizontalPodAutoscaler");
    return new fakeHorizontalPodAutoscalersжHorizontalPodAutoscalerInterface(Ꮡ(new fakeHorizontalPodAutoscalers(
        gentype.NewFakeClientWithListAndApply<ж<v1.HorizontalPodAutoscaler>, ж<v1.HorizontalPodAutoscalerList>, ж<autoscalingv1.HorizontalPodAutoscalerApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.HorizontalPodAutoscaler>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.HorizontalPodAutoscalerList>>, gentype.namedObjectΔshapeDyn<ж<autoscalingv1.HorizontalPodAutoscalerApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeHorizontalPodAutoscalers.func1")] () => Ꮡ(new v1.HorizontalPodAutoscaler()),
            [GoFunc("newFakeHorizontalPodAutoscalers.func2")] () => Ꮡ(new v1.HorizontalPodAutoscalerList()),
            [GoFunc("newFakeHorizontalPodAutoscalers.func3")] (ж<v1.HorizontalPodAutoscalerList> dst, ж<v1.HorizontalPodAutoscalerList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeHorizontalPodAutoscalers.func4")] (ж<v1.HorizontalPodAutoscalerList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeHorizontalPodAutoscalers.func5")] (ж<v1.HorizontalPodAutoscalerList> list, slice<ж<v1.HorizontalPodAutoscaler>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
