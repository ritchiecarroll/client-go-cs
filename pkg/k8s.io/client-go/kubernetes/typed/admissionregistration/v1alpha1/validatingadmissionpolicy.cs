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

namespace go.k8s.io.client_go.kubernetes.typed.admissionregistration;

using context = context_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsadmissionregistrationv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial interface ValidatingAdmissionPoliciesGetter {
    ValidatingAdmissionPolicyInterface ValidatingAdmissionPolicies();
}

partial interface ValidatingAdmissionPolicyInterface {
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>, error) Create(context.Context ctx, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> validatingAdmissionPolicy, v1.CreateOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>, error) Update(context.Context ctx, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> validatingAdmissionPolicy, v1.UpdateOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>, error) UpdateStatus(context.Context ctx, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> validatingAdmissionPolicy, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> result, error err) Apply(context.Context ctx, ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration> validatingAdmissionPolicy, v1.ApplyOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration> validatingAdmissionPolicy, v1.ApplyOptions opts);
}

partial struct validatingAdmissionPolicies {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>, ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicy>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<validatingAdmissionPolicies> newValidatingAdmissionPolicies(ж<AdmissionregistrationV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>>>();
    return Ꮡ(new validatingAdmissionPolicies(
        gentype.NewClientWithListAndApply<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyList>, ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy>>, gentype.runtimeꓸObjectΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration>>>(
            "validatingadmissionpolicies",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newValidatingAdmissionPolicies.func1")] () => Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicy()),
            [GoFunc("newValidatingAdmissionPolicies.func2")] () => Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
