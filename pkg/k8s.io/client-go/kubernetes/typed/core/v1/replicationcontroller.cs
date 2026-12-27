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

namespace go.k8s.io.client_go.kubernetes.typed.core;

using context = context_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscorev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface ReplicationControllersGetter {
    ReplicationControllerInterface ReplicationControllers(@string @namespace);
}

partial interface ReplicationControllerInterface {
    (ж<corev1.ReplicationController>, error) Create(context.Context ctx, ж<corev1.ReplicationController> replicationController, metav1.CreateOptions opts);
    (ж<corev1.ReplicationController>, error) Update(context.Context ctx, ж<corev1.ReplicationController> replicationController, metav1.UpdateOptions opts);
    (ж<corev1.ReplicationController>, error) UpdateStatus(context.Context ctx, ж<corev1.ReplicationController> replicationController, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<corev1.ReplicationController>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<corev1.ReplicationControllerList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<corev1.ReplicationController> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<corev1.ReplicationController> result, error err) Apply(context.Context ctx, ж<applyconfigurationscorev1.ReplicationControllerApplyConfiguration> replicationController, metav1.ApplyOptions opts);
    (ж<corev1.ReplicationController> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationscorev1.ReplicationControllerApplyConfiguration> replicationController, metav1.ApplyOptions opts);
    (ж<autoscalingv1.Scale>, error) GetScale(context.Context ctx, @string replicationControllerName, metav1.GetOptions options);
    (ж<autoscalingv1.Scale>, error) UpdateScale(context.Context ctx, @string replicationControllerName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions opts);
}

partial struct replicationControllers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.core.v1_package.ReplicationController>, ж<k8s.io.api.core.v1_package.ReplicationControllerList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.ReplicationControllerApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.ReplicationController>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.ReplicationControllerList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.ReplicationControllerApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<replicationControllers> newReplicationControllers(ж<CoreV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<corev1.ReplicationController>, gentype.objectWithMetaΔshapeDyn<ж<corev1.ReplicationController>>>();
    return Ꮡ(new replicationControllers(
        gentype.NewClientWithListAndApply<ж<corev1.ReplicationController>, ж<corev1.ReplicationControllerList>, ж<applyconfigurationscorev1.ReplicationControllerApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<corev1.ReplicationController>>, gentype.runtimeꓸObjectΔshapeDyn<ж<corev1.ReplicationControllerList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscorev1.ReplicationControllerApplyConfiguration>>>(
            "replicationcontrollers",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newReplicationControllers.func1")] () => Ꮡ(new corev1.ReplicationController()),
            [GoFunc("newReplicationControllers.func2")] () => Ꮡ(new corev1.ReplicationControllerList()),
            evalᴛ2)
    ));
}

internal static partial (ж<autoscalingv1.Scale> result, error err) GetScale⁔(/*this*/ ref replicationControllers c, context.Context ctx, @string replicationControllerName, metav1.GetOptions optionsʗp) {
    ж<autoscalingv1.Scale> result = default;
    error err = default;
    ref var options = ref heap(optionsʗp, out var Ꮡoptions);

    result = Ꮡ(new autoscalingv1.Scale());
    err = c.GetClient().Get().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("replicationcontrollers").Name(replicationControllerName).SubResource("scale").VersionedParams(new metav1.GetOptionsжObject(Ꮡoptions), scheme.ParameterCodec).Do(ctx).Into(new autoscalingv1.ScaleжObject(result));
    return (result, err);
}

internal static partial (ж<autoscalingv1.Scale> result, error err) UpdateScale⁔(/*this*/ ref replicationControllers c, context.Context ctx, @string replicationControllerName, ж<autoscalingv1.Scale> scale, metav1.UpdateOptions optsʗp) {
    ж<autoscalingv1.Scale> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new autoscalingv1.Scale());
    err = c.GetClient().Put().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("replicationcontrollers").Name(replicationControllerName).SubResource("scale").VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(scale.OrTypedNil()).Do(ctx).Into(new autoscalingv1.ScaleжObject(result));
    return (result, err);
}

} // end v1_package
