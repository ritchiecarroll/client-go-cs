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

partial interface PodsGetter {
    PodInterface Pods(@string @namespace);
}

partial interface PodInterface :
    PodExpansion
{
    (ж<corev1.Pod>, error) Create(context.Context ctx, ж<corev1.Pod> pod, metav1.CreateOptions opts);
    (ж<corev1.Pod>, error) Update(context.Context ctx, ж<corev1.Pod> pod, metav1.UpdateOptions opts);
    (ж<corev1.Pod>, error) UpdateStatus(context.Context ctx, ж<corev1.Pod> pod, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<corev1.Pod>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<corev1.PodList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<corev1.Pod> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<corev1.Pod> result, error err) Apply(context.Context ctx, ж<applyconfigurationscorev1.PodApplyConfiguration> pod, metav1.ApplyOptions opts);
    (ж<corev1.Pod> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationscorev1.PodApplyConfiguration> pod, metav1.ApplyOptions opts);
    (ж<corev1.Pod>, error) UpdateEphemeralContainers(context.Context ctx, @string podName, ж<corev1.Pod> pod, metav1.UpdateOptions opts);
    (ж<corev1.Pod>, error) UpdateResize(context.Context ctx, @string podName, ж<corev1.Pod> pod, metav1.UpdateOptions opts);
}

partial struct pods {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.core.v1_package.Pod>, ж<k8s.io.api.core.v1_package.PodList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.PodApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.Pod>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.PodList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.PodApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<pods> newPods(ж<CoreV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<corev1.Pod>, gentype.objectWithMetaΔshapeDyn<ж<corev1.Pod>>>();
    return Ꮡ(new pods(
        gentype.NewClientWithListAndApply<ж<corev1.Pod>, ж<corev1.PodList>, ж<applyconfigurationscorev1.PodApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<corev1.Pod>>, gentype.runtimeꓸObjectΔshapeDyn<ж<corev1.PodList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscorev1.PodApplyConfiguration>>>(
            "pods",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newPods.func1")] () => Ꮡ(new corev1.Pod()),
            [GoFunc("newPods.func2")] () => Ꮡ(new corev1.PodList()),
            evalᴛ2)
    ));
}

internal static partial (ж<corev1.Pod> result, error err) UpdateEphemeralContainers⁔(/*this*/ ref pods c, context.Context ctx, @string podName, ж<corev1.Pod> pod, metav1.UpdateOptions optsʗp) {
    ж<corev1.Pod> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new corev1.Pod());
    err = c.GetClient().Put().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("pods").Name(podName).SubResource("ephemeralcontainers").VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(pod.OrTypedNil()).Do(ctx).Into(new corev1.PodжObject(result));
    return (result, err);
}

internal static partial (ж<corev1.Pod> result, error err) UpdateResize⁔(/*this*/ ref pods c, context.Context ctx, @string podName, ж<corev1.Pod> pod, metav1.UpdateOptions optsʗp) {
    ж<corev1.Pod> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new corev1.Pod());
    err = c.GetClient().Put().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("pods").Name(podName).SubResource("resize").VersionedParams(new metav1.UpdateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(pod.OrTypedNil()).Do(ctx).Into(new corev1.PodжObject(result));
    return (result, err);
}

} // end v1_package
