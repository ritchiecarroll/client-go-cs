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

namespace go.k8s.io.client_go.kubernetes.typed.autoscaling;

using context = context_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsautoscalingv1 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface HorizontalPodAutoscalersGetter {
    HorizontalPodAutoscalerInterface HorizontalPodAutoscalers(@string @namespace);
}

partial interface HorizontalPodAutoscalerInterface {
    (ж<autoscalingv1.HorizontalPodAutoscaler>, error) Create(context.Context ctx, ж<autoscalingv1.HorizontalPodAutoscaler> horizontalPodAutoscaler, metav1.CreateOptions opts);
    (ж<autoscalingv1.HorizontalPodAutoscaler>, error) Update(context.Context ctx, ж<autoscalingv1.HorizontalPodAutoscaler> horizontalPodAutoscaler, metav1.UpdateOptions opts);
    (ж<autoscalingv1.HorizontalPodAutoscaler>, error) UpdateStatus(context.Context ctx, ж<autoscalingv1.HorizontalPodAutoscaler> horizontalPodAutoscaler, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<autoscalingv1.HorizontalPodAutoscaler>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<autoscalingv1.HorizontalPodAutoscalerList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<autoscalingv1.HorizontalPodAutoscaler> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<autoscalingv1.HorizontalPodAutoscaler> result, error err) Apply(context.Context ctx, ж<applyconfigurationsautoscalingv1.HorizontalPodAutoscalerApplyConfiguration> horizontalPodAutoscaler, metav1.ApplyOptions opts);
    (ж<autoscalingv1.HorizontalPodAutoscaler> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsautoscalingv1.HorizontalPodAutoscalerApplyConfiguration> horizontalPodAutoscaler, metav1.ApplyOptions opts);
}

partial struct horizontalPodAutoscalers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>, ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscalerList>, ж<k8s.io.client_go.applyconfigurations.autoscaling.v1_package.HorizontalPodAutoscalerApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscaler>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.autoscaling.v1_package.HorizontalPodAutoscalerList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.autoscaling.v1_package.HorizontalPodAutoscalerApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<horizontalPodAutoscalers> newHorizontalPodAutoscalers(ж<AutoscalingV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<autoscalingv1.HorizontalPodAutoscaler>, gentype.objectWithMetaΔshapeDyn<ж<autoscalingv1.HorizontalPodAutoscaler>>>();
    return Ꮡ(new horizontalPodAutoscalers(
        gentype.NewClientWithListAndApply<ж<autoscalingv1.HorizontalPodAutoscaler>, ж<autoscalingv1.HorizontalPodAutoscalerList>, ж<applyconfigurationsautoscalingv1.HorizontalPodAutoscalerApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<autoscalingv1.HorizontalPodAutoscaler>>, gentype.runtimeꓸObjectΔshapeDyn<ж<autoscalingv1.HorizontalPodAutoscalerList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsautoscalingv1.HorizontalPodAutoscalerApplyConfiguration>>>(
            "horizontalpodautoscalers",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newHorizontalPodAutoscalers.func1")] () => Ꮡ(new autoscalingv1.HorizontalPodAutoscaler()),
            [GoFunc("newHorizontalPodAutoscalers.func2")] () => Ꮡ(new autoscalingv1.HorizontalPodAutoscalerList()),
            evalᴛ2)
    ));
}

} // end v1_package
