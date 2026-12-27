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

namespace go.k8s.io.client_go.kubernetes.typed.policy;

using context = context_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationspolicyv1 = global::go.k8s.io.client_go.applyconfigurations.policy.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface PodDisruptionBudgetsGetter {
    PodDisruptionBudgetInterface PodDisruptionBudgets(@string @namespace);
}

partial interface PodDisruptionBudgetInterface {
    (ж<policyv1.PodDisruptionBudget>, error) Create(context.Context ctx, ж<policyv1.PodDisruptionBudget> podDisruptionBudget, metav1.CreateOptions opts);
    (ж<policyv1.PodDisruptionBudget>, error) Update(context.Context ctx, ж<policyv1.PodDisruptionBudget> podDisruptionBudget, metav1.UpdateOptions opts);
    (ж<policyv1.PodDisruptionBudget>, error) UpdateStatus(context.Context ctx, ж<policyv1.PodDisruptionBudget> podDisruptionBudget, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<policyv1.PodDisruptionBudget>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<policyv1.PodDisruptionBudgetList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<policyv1.PodDisruptionBudget> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<policyv1.PodDisruptionBudget> result, error err) Apply(context.Context ctx, ж<applyconfigurationspolicyv1.PodDisruptionBudgetApplyConfiguration> podDisruptionBudget, metav1.ApplyOptions opts);
    (ж<policyv1.PodDisruptionBudget> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationspolicyv1.PodDisruptionBudgetApplyConfiguration> podDisruptionBudget, metav1.ApplyOptions opts);
}

partial struct podDisruptionBudgets {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.policy.v1_package.PodDisruptionBudget>, ж<k8s.io.api.policy.v1_package.PodDisruptionBudgetList>, ж<k8s.io.client_go.applyconfigurations.policy.v1_package.PodDisruptionBudgetApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.policy.v1_package.PodDisruptionBudget>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.policy.v1_package.PodDisruptionBudgetList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.policy.v1_package.PodDisruptionBudgetApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<podDisruptionBudgets> newPodDisruptionBudgets(ж<PolicyV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<policyv1.PodDisruptionBudget>, gentype.objectWithMetaΔshapeDyn<ж<policyv1.PodDisruptionBudget>>>();
    return Ꮡ(new podDisruptionBudgets(
        gentype.NewClientWithListAndApply<ж<policyv1.PodDisruptionBudget>, ж<policyv1.PodDisruptionBudgetList>, ж<applyconfigurationspolicyv1.PodDisruptionBudgetApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<policyv1.PodDisruptionBudget>>, gentype.runtimeꓸObjectΔshapeDyn<ж<policyv1.PodDisruptionBudgetList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationspolicyv1.PodDisruptionBudgetApplyConfiguration>>>(
            "poddisruptionbudgets",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newPodDisruptionBudgets.func1")] () => Ꮡ(new policyv1.PodDisruptionBudget()),
            [GoFunc("newPodDisruptionBudgets.func2")] () => Ꮡ(new policyv1.PodDisruptionBudgetList()),
            evalᴛ2)
    ));
}

} // end v1_package
