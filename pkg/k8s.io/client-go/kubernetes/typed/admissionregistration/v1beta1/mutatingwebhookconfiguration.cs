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
using admissionregistrationv1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsadmissionregistrationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface MutatingWebhookConfigurationsGetter {
    MutatingWebhookConfigurationInterface MutatingWebhookConfigurations();
}

partial interface MutatingWebhookConfigurationInterface {
    (ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>, error) Create(context.Context ctx, ж<admissionregistrationv1beta1.MutatingWebhookConfiguration> mutatingWebhookConfiguration, v1.CreateOptions opts);
    (ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>, error) Update(context.Context ctx, ж<admissionregistrationv1beta1.MutatingWebhookConfiguration> mutatingWebhookConfiguration, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<admissionregistrationv1beta1.MutatingWebhookConfigurationList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<admissionregistrationv1beta1.MutatingWebhookConfiguration> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<admissionregistrationv1beta1.MutatingWebhookConfiguration> result, error err) Apply(context.Context ctx, ж<applyconfigurationsadmissionregistrationv1beta1.MutatingWebhookConfigurationApplyConfiguration> mutatingWebhookConfiguration, v1.ApplyOptions opts);
}

partial struct mutatingWebhookConfigurations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>, ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfigurationList>, ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.MutatingWebhookConfigurationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfiguration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.admissionregistration.v1beta1_package.MutatingWebhookConfigurationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package.MutatingWebhookConfigurationApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<mutatingWebhookConfigurations> newMutatingWebhookConfigurations(ж<AdmissionregistrationV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>>>();
    return Ꮡ(new mutatingWebhookConfigurations(
        gentype.NewClientWithListAndApply<ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>, ж<admissionregistrationv1beta1.MutatingWebhookConfigurationList>, ж<applyconfigurationsadmissionregistrationv1beta1.MutatingWebhookConfigurationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<admissionregistrationv1beta1.MutatingWebhookConfiguration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<admissionregistrationv1beta1.MutatingWebhookConfigurationList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsadmissionregistrationv1beta1.MutatingWebhookConfigurationApplyConfiguration>>>(
            "mutatingwebhookconfigurations",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newMutatingWebhookConfigurations.func1")] () => Ꮡ(new admissionregistrationv1beta1.MutatingWebhookConfiguration()),
            [GoFunc("newMutatingWebhookConfigurations.func2")] () => Ꮡ(new admissionregistrationv1beta1.MutatingWebhookConfigurationList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
