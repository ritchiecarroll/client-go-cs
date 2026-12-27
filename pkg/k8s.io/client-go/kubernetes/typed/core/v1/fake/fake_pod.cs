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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using context = context_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcorev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class fake_package {

partial struct fakePods {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.Pod>, ж<k8s.io.api.core.v1_package.PodList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.PodApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.Pod>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.PodList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.PodApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.PodInterface newFakePods(ж<FakeCoreV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("pods");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("Pod");
    return new fakePodsжPodInterface(Ꮡ(new fakePods(
        gentype.NewFakeClientWithListAndApply<ж<v1.Pod>, ж<v1.PodList>, ж<corev1.PodApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.Pod>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.PodList>>, gentype.namedObjectΔshapeDyn<ж<corev1.PodApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePods.func1")] () => Ꮡ(new v1.Pod()),
            [GoFunc("newFakePods.func2")] () => Ꮡ(new v1.PodList()),
            [GoFunc("newFakePods.func3")] (ж<v1.PodList> dst, ж<v1.PodList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePods.func4")] (ж<v1.PodList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePods.func5")] (ж<v1.PodList> list, slice<ж<v1.Pod>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<v1.Pod> result, error err) UpdateEphemeralContainers⁔(/*this*/ ref fakePods c, context.Context ctx, @string podName, ж<v1.Pod> pod, metav1.UpdateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new v1.Pod());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewUpdateSubresourceActionWithOptions(evalᴛ1, "ephemeralcontainers", evalᴛ2, new v1.PodжObject(pod), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new v1.PodжObject(Ꮡ(new v1.Pod())));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<v1.Pod>>(), err);
}

internal static (ж<v1.Pod> result, error err) UpdateResize⁔(/*this*/ ref fakePods c, context.Context ctx, @string podName, ж<v1.Pod> pod, metav1.UpdateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new v1.Pod());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewUpdateSubresourceActionWithOptions(evalᴛ1, "resize", evalᴛ2, new v1.PodжObject(pod), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new v1.PodжObject(Ꮡ(new v1.Pod())));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<v1.Pod>>(), err);
}

} // end fake_package
