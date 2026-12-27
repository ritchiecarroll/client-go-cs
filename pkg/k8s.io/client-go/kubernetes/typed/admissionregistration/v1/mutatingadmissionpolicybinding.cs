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
using admissionregistrationv1 = global::go.k8s.io.api.admissionregistration.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsadmissionregistrationv1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface MutatingAdmissionPolicyBindingsGetter {
    MutatingAdmissionPolicyBindingInterface MutatingAdmissionPolicyBindings();
}

partial interface MutatingAdmissionPolicyBindingInterface {
    (ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>, error) Create(context.Context ctx, ж<admissionregistrationv1.MutatingAdmissionPolicyBinding> mutatingAdmissionPolicyBinding, metav1.CreateOptions opts);
    (ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>, error) Update(context.Context ctx, ж<admissionregistrationv1.MutatingAdmissionPolicyBinding> mutatingAdmissionPolicyBinding, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<admissionregistrationv1.MutatingAdmissionPolicyBindingList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<admissionregistrationv1.MutatingAdmissionPolicyBinding> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<admissionregistrationv1.MutatingAdmissionPolicyBinding> result, error err) Apply(context.Context ctx, ж<applyconfigurationsadmissionregistrationv1.MutatingAdmissionPolicyBindingApplyConfiguration> mutatingAdmissionPolicyBinding, metav1.ApplyOptions opts);
}

partial struct mutatingAdmissionPolicyBindings {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1_package.MutatingAdmissionPolicyBinding>, ж<k8s.io.api.admissionregistration.v1_package.MutatingAdmissionPolicyBindingList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1_package.MutatingAdmissionPolicyBindingApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1_package.MutatingAdmissionPolicyBinding>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1_package.MutatingAdmissionPolicyBindingList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1_package.MutatingAdmissionPolicyBindingApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<mutatingAdmissionPolicyBindings> newMutatingAdmissionPolicyBindings(ж<AdmissionregistrationV1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>>>();
    return Ꮡ(new mutatingAdmissionPolicyBindings(
        gentype.NewClientWithListAndApply<ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>, ж<admissionregistrationv1.MutatingAdmissionPolicyBindingList>, ж<applyconfigurationsadmissionregistrationv1.MutatingAdmissionPolicyBindingApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1.MutatingAdmissionPolicyBinding>>, gentype.runtimeꓸObjectΔshapeDyn<ж<admissionregistrationv1.MutatingAdmissionPolicyBindingList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsadmissionregistrationv1.MutatingAdmissionPolicyBindingApplyConfiguration>>>(
            "mutatingadmissionpolicybindings",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newMutatingAdmissionPolicyBindings.func1")] () => Ꮡ(new admissionregistrationv1.MutatingAdmissionPolicyBinding()),
            [GoFunc("newMutatingAdmissionPolicyBindings.func2")] () => Ꮡ(new admissionregistrationv1.MutatingAdmissionPolicyBindingList()),
            evalᴛ2)
    ));
}

} // end v1_package
