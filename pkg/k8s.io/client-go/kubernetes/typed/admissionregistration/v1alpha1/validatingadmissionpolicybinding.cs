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

partial interface ValidatingAdmissionPolicyBindingsGetter {
    ValidatingAdmissionPolicyBindingInterface ValidatingAdmissionPolicyBindings();
}

partial interface ValidatingAdmissionPolicyBindingInterface {
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, error) Create(context.Context ctx, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding> validatingAdmissionPolicyBinding, v1.CreateOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, error) Update(context.Context ctx, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding> validatingAdmissionPolicyBinding, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding> result, error err) Apply(context.Context ctx, ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingApplyConfiguration> validatingAdmissionPolicyBinding, v1.ApplyOptions opts);
}

partial struct validatingAdmissionPolicyBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>, ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package.ValidatingAdmissionPolicyBindingApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<validatingAdmissionPolicyBindings> newValidatingAdmissionPolicyBindings(ж<AdmissionregistrationV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>>>();
    return Ꮡ(new validatingAdmissionPolicyBindings(
        gentype.NewClientWithListAndApply<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>, ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingList>, ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsadmissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingApplyConfiguration>>>(
            "validatingadmissionpolicybindings",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newValidatingAdmissionPolicyBindings.func1")] () => Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyBinding()),
            [GoFunc("newValidatingAdmissionPolicyBindings.func2")] () => Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
