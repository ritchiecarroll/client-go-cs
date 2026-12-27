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
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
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

partial struct fakeReplicationControllers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.ReplicationController>, ж<k8s.io.api.core.v1_package.ReplicationControllerList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.ReplicationControllerApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.ReplicationController>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.ReplicationControllerList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.ReplicationControllerApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.ReplicationControllerInterface newFakeReplicationControllers(ж<FakeCoreV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("replicationcontrollers");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("ReplicationController");
    return new fakeReplicationControllersжReplicationControllerInterface(Ꮡ(new fakeReplicationControllers(
        gentype.NewFakeClientWithListAndApply<ж<v1.ReplicationController>, ж<v1.ReplicationControllerList>, ж<corev1.ReplicationControllerApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.ReplicationController>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.ReplicationControllerList>>, gentype.namedObjectΔshapeDyn<ж<corev1.ReplicationControllerApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeReplicationControllers.func1")] () => Ꮡ(new v1.ReplicationController()),
            [GoFunc("newFakeReplicationControllers.func2")] () => Ꮡ(new v1.ReplicationControllerList()),
            [GoFunc("newFakeReplicationControllers.func3")] (ж<v1.ReplicationControllerList> dst, ж<v1.ReplicationControllerList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeReplicationControllers.func4")] (ж<v1.ReplicationControllerList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeReplicationControllers.func5")] (ж<v1.ReplicationControllerList> list, slice<ж<v1.ReplicationController>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<autoscalingv1.Scale> result, error err) GetScale⁔(/*this*/ ref fakeReplicationControllers c, context.Context ctx, @string replicationControllerName, metav1.GetOptions options) {
    error err = default;

    var emptyResult = Ꮡ(new autoscalingv1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewGetSubresourceActionWithOptions(evalᴛ1, evalᴛ2, "scale", replicationControllerName, options);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_GetActionImplᴠAction(evalᴛ3), new autoscalingv1.ScaleжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

internal static (ж<autoscalingv1.Scale> result, error err) UpdateScale⁔(/*this*/ ref fakeReplicationControllers c, context.Context ctx, @string replicationControllerName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new autoscalingv1.Scale());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewUpdateSubresourceActionWithOptions(evalᴛ1, "scale", evalᴛ2, new autoscalingv1.ScaleжObject(scale), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ3), new autoscalingv1.ScaleжObject(Ꮡ(new autoscalingv1.Scale())));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<autoscalingv1.Scale>>(), err);
}

} // end fake_package
