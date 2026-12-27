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

namespace go.k8s.io.client_go;

using v1 = global::go.k8s.io.api.admissionregistration.v1_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using apiserverinternalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using appsv1 = global::go.k8s.io.api.apps.v1_package;
using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using autoscalingv1 = global::go.k8s.io.api.autoscaling.v1_package;
using v2 = global::go.k8s.io.api.autoscaling.v2_package;
using batchv1 = global::go.k8s.io.api.batch.v1_package;
using batchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using certificatesv1alpha1 = global::go.k8s.io.api.certificates.v1alpha1_package;
using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using coordinationv1 = global::go.k8s.io.api.coordination.v1_package;
using v1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using coordinationv1beta1 = global::go.k8s.io.api.coordination.v1beta1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using discoveryv1 = global::go.k8s.io.api.discovery.v1_package;
using discoveryv1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using eventsv1 = global::go.k8s.io.api.events.v1_package;
using eventsv1beta1 = global::go.k8s.io.api.events.v1beta1_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using flowcontrolv1 = global::go.k8s.io.api.flowcontrol.v1_package;
using flowcontrolv1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using v1beta3 = global::go.k8s.io.api.flowcontrol.v1beta3_package;
using imagepolicyv1alpha1 = global::go.k8s.io.api.imagepolicy.v1alpha1_package;
using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using networkingv1 = global::go.k8s.io.api.networking.v1_package;
using networkingv1beta1 = global::go.k8s.io.api.networking.v1beta1_package;
using nodev1 = global::go.k8s.io.api.node.v1_package;
using nodev1alpha1 = global::go.k8s.io.api.node.v1alpha1_package;
using nodev1beta1 = global::go.k8s.io.api.node.v1beta1_package;
using policyv1 = global::go.k8s.io.api.policy.v1_package;
using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using rbacv1 = global::go.k8s.io.api.rbac.v1_package;
using rbacv1alpha1 = global::go.k8s.io.api.rbac.v1alpha1_package;
using rbacv1beta1 = global::go.k8s.io.api.rbac.v1beta1_package;
using resourcev1 = global::go.k8s.io.api.resource.v1_package;
using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using schedulingv1 = global::go.k8s.io.api.scheduling.v1_package;
using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using schedulingv1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using storagev1 = global::go.k8s.io.api.storage.v1_package;
using storagev1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using storagemigrationv1 = global::go.k8s.io.api.storagemigration.v1_package;
using storagemigrationv1beta1 = global::go.k8s.io.api.storagemigration.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using admissionregistrationv1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package;
using admissionregistrationv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1alpha1_package;
using admissionregistrationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1beta1_package;
using applyconfigurationsapiserverinternalv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package;
using applyconfigurationsappsv1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1_package;
using applyconfigurationsappsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta1_package;
using appsv1beta2 = global::go.k8s.io.client_go.applyconfigurations.apps.v1beta2_package;
using applyconfigurationsautoscalingv1 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v1_package;
using autoscalingv2 = global::go.k8s.io.client_go.applyconfigurations.autoscaling.v2_package;
using applyconfigurationsbatchv1 = global::go.k8s.io.client_go.applyconfigurations.batch.v1_package;
using applyconfigurationsbatchv1beta1 = global::go.k8s.io.client_go.applyconfigurations.batch.v1beta1_package;
using applyconfigurationscertificatesv1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1_package;
using applyconfigurationscertificatesv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1alpha1_package;
using applyconfigurationscertificatesv1beta1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1beta1_package;
using applyconfigurationscoordinationv1 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1_package;
using coordinationv1alpha2 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package;
using applyconfigurationscoordinationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1beta1_package;
using applyconfigurationscorev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using applyconfigurationsdiscoveryv1 = global::go.k8s.io.client_go.applyconfigurations.discovery.v1_package;
using applyconfigurationsdiscoveryv1beta1 = global::go.k8s.io.client_go.applyconfigurations.discovery.v1beta1_package;
using applyconfigurationseventsv1 = global::go.k8s.io.client_go.applyconfigurations.events.v1_package;
using applyconfigurationseventsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.events.v1beta1_package;
using applyconfigurationsextensionsv1beta1 = global::go.k8s.io.client_go.applyconfigurations.extensions.v1beta1_package;
using applyconfigurationsflowcontrolv1 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1_package;
using applyconfigurationsflowcontrolv1beta1 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta1_package;
using applyconfigurationsflowcontrolv1beta2 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta2_package;
using flowcontrolv1beta3 = global::go.k8s.io.client_go.applyconfigurations.flowcontrol.v1beta3_package;
using applyconfigurationsimagepolicyv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.imagepolicy.v1alpha1_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using applyconfigurationslifecyclev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.lifecycle.v1alpha1_package;
using applyconfigurationsmetav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using applyconfigurationsnetworkingv1 = global::go.k8s.io.client_go.applyconfigurations.networking.v1_package;
using applyconfigurationsnetworkingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.networking.v1beta1_package;
using applyconfigurationsnodev1 = global::go.k8s.io.client_go.applyconfigurations.node.v1_package;
using applyconfigurationsnodev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.node.v1alpha1_package;
using applyconfigurationsnodev1beta1 = global::go.k8s.io.client_go.applyconfigurations.node.v1beta1_package;
using applyconfigurationspolicyv1 = global::go.k8s.io.client_go.applyconfigurations.policy.v1_package;
using applyconfigurationspolicyv1beta1 = global::go.k8s.io.client_go.applyconfigurations.policy.v1beta1_package;
using applyconfigurationsrbacv1 = global::go.k8s.io.client_go.applyconfigurations.rbac.v1_package;
using applyconfigurationsrbacv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.rbac.v1alpha1_package;
using applyconfigurationsrbacv1beta1 = global::go.k8s.io.client_go.applyconfigurations.rbac.v1beta1_package;
using applyconfigurationsresourcev1 = global::go.k8s.io.client_go.applyconfigurations.resource.v1_package;
using resourcev1alpha3 = global::go.k8s.io.client_go.applyconfigurations.resource.v1alpha3_package;
using applyconfigurationsresourcev1beta1 = global::go.k8s.io.client_go.applyconfigurations.resource.v1beta1_package;
using applyconfigurationsresourcev1beta2 = global::go.k8s.io.client_go.applyconfigurations.resource.v1beta2_package;
using applyconfigurationsschedulingv1 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1_package;
using applyconfigurationsschedulingv1alpha3 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using applyconfigurationsschedulingv1beta1 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1beta1_package;
using applyconfigurationsstoragev1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1_package;
using applyconfigurationsstoragev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1alpha1_package;
using applyconfigurationsstoragev1beta1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1beta1_package;
using applyconfigurationsstoragemigrationv1 = global::go.k8s.io.client_go.applyconfigurations.storagemigration.v1_package;
using applyconfigurationsstoragemigrationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.storagemigration.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;

partial class applyconfigurations_package {

public static any ForKind(schema.GroupVersionKind kind) {
    switch (kind) {
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ApplyConfiguration"): {
        return Ꮡ(new admissionregistrationv1.ApplyConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("AuditAnnotation"): {
        return Ꮡ(new admissionregistrationv1.AuditAnnotationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ExpressionWarning"): {
        return Ꮡ(new admissionregistrationv1.ExpressionWarningApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("JSONPatch"): {
        return Ꮡ(new admissionregistrationv1.JSONPatchApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MatchCondition"): {
        return Ꮡ(new admissionregistrationv1.MatchConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MatchResources"): {
        return Ꮡ(new admissionregistrationv1.MatchResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicy"): {
        return Ꮡ(new admissionregistrationv1.MutatingAdmissionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBinding"): {
        return Ꮡ(new admissionregistrationv1.MutatingAdmissionPolicyBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBindingSpec"): {
        return Ꮡ(new admissionregistrationv1.MutatingAdmissionPolicyBindingSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicySpec"): {
        return Ꮡ(new admissionregistrationv1.MutatingAdmissionPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MutatingWebhook"): {
        return Ꮡ(new admissionregistrationv1.MutatingWebhookApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("MutatingWebhookConfiguration"): {
        return Ꮡ(new admissionregistrationv1.MutatingWebhookConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("Mutation"): {
        return Ꮡ(new admissionregistrationv1.MutationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("NamedRuleWithOperations"): {
        return Ꮡ(new admissionregistrationv1.NamedRuleWithOperationsApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ParamKind"): {
        return Ꮡ(new admissionregistrationv1.ParamKindApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ParamRef"): {
        return Ꮡ(new admissionregistrationv1.ParamRefApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("Rule"): {
        return Ꮡ(new admissionregistrationv1.RuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("RuleWithOperations"): {
        return Ꮡ(new admissionregistrationv1.RuleWithOperationsApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ServiceReference"): {
        return Ꮡ(new admissionregistrationv1.ServiceReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("TypeChecking"): {
        return Ꮡ(new admissionregistrationv1.TypeCheckingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicy"): {
        return Ꮡ(new admissionregistrationv1.ValidatingAdmissionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBinding"): {
        return Ꮡ(new admissionregistrationv1.ValidatingAdmissionPolicyBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBindingSpec"): {
        return Ꮡ(new admissionregistrationv1.ValidatingAdmissionPolicyBindingSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicySpec"): {
        return Ꮡ(new admissionregistrationv1.ValidatingAdmissionPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyStatus"): {
        return Ꮡ(new admissionregistrationv1.ValidatingAdmissionPolicyStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingWebhook"): {
        return Ꮡ(new admissionregistrationv1.ValidatingWebhookApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("ValidatingWebhookConfiguration"): {
        return Ꮡ(new admissionregistrationv1.ValidatingWebhookConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("Validation"): {
        return Ꮡ(new admissionregistrationv1.ValidationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("Variable"): {
        return Ꮡ(new admissionregistrationv1.VariableApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1.SchemeGroupVersion.WithKind("WebhookClientConfig"): {
        return Ꮡ(new admissionregistrationv1.WebhookClientConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ApplyConfiguration"): {
        return Ꮡ(new admissionregistrationv1alpha1.ApplyConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("AuditAnnotation"): {
        return Ꮡ(new admissionregistrationv1alpha1.AuditAnnotationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ExpressionWarning"): {
        return Ꮡ(new admissionregistrationv1alpha1.ExpressionWarningApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("JSONPatch"): {
        return Ꮡ(new admissionregistrationv1alpha1.JSONPatchApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("MatchCondition"): {
        return Ꮡ(new admissionregistrationv1alpha1.MatchConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("MatchResources"): {
        return Ꮡ(new admissionregistrationv1alpha1.MatchResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicy"): {
        return Ꮡ(new admissionregistrationv1alpha1.MutatingAdmissionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBinding"): {
        return Ꮡ(new admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBindingSpec"): {
        return Ꮡ(new admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicySpec"): {
        return Ꮡ(new admissionregistrationv1alpha1.MutatingAdmissionPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("Mutation"): {
        return Ꮡ(new admissionregistrationv1alpha1.MutationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("NamedRuleWithOperations"): {
        return Ꮡ(new admissionregistrationv1alpha1.NamedRuleWithOperationsApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ParamKind"): {
        return Ꮡ(new admissionregistrationv1alpha1.ParamKindApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ParamRef"): {
        return Ꮡ(new admissionregistrationv1alpha1.ParamRefApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("TypeChecking"): {
        return Ꮡ(new admissionregistrationv1alpha1.TypeCheckingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicy"): {
        return Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBinding"): {
        return Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBindingSpec"): {
        return Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyBindingSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicySpec"): {
        return Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyStatus"): {
        return Ꮡ(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("Validation"): {
        return Ꮡ(new admissionregistrationv1alpha1.ValidationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha1.SchemeGroupVersion.WithKind("Variable"): {
        return Ꮡ(new admissionregistrationv1alpha1.VariableApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ApplyConfiguration"): {
        return Ꮡ(new admissionregistrationv1beta1.ApplyConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("AuditAnnotation"): {
        return Ꮡ(new admissionregistrationv1beta1.AuditAnnotationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ExpressionWarning"): {
        return Ꮡ(new admissionregistrationv1beta1.ExpressionWarningApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("JSONPatch"): {
        return Ꮡ(new admissionregistrationv1beta1.JSONPatchApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MatchCondition"): {
        return Ꮡ(new admissionregistrationv1beta1.MatchConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MatchResources"): {
        return Ꮡ(new admissionregistrationv1beta1.MatchResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicy"): {
        return Ꮡ(new admissionregistrationv1beta1.MutatingAdmissionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBinding"): {
        return Ꮡ(new admissionregistrationv1beta1.MutatingAdmissionPolicyBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicyBindingSpec"): {
        return Ꮡ(new admissionregistrationv1beta1.MutatingAdmissionPolicyBindingSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MutatingAdmissionPolicySpec"): {
        return Ꮡ(new admissionregistrationv1beta1.MutatingAdmissionPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MutatingWebhook"): {
        return Ꮡ(new admissionregistrationv1beta1.MutatingWebhookApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("MutatingWebhookConfiguration"): {
        return Ꮡ(new admissionregistrationv1beta1.MutatingWebhookConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("Mutation"): {
        return Ꮡ(new admissionregistrationv1beta1.MutationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("NamedRuleWithOperations"): {
        return Ꮡ(new admissionregistrationv1beta1.NamedRuleWithOperationsApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ParamKind"): {
        return Ꮡ(new admissionregistrationv1beta1.ParamKindApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ParamRef"): {
        return Ꮡ(new admissionregistrationv1beta1.ParamRefApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ServiceReference"): {
        return Ꮡ(new admissionregistrationv1beta1.ServiceReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("TypeChecking"): {
        return Ꮡ(new admissionregistrationv1beta1.TypeCheckingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicy"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingAdmissionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBinding"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingAdmissionPolicyBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyBindingSpec"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingAdmissionPolicyBindingSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicySpec"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingAdmissionPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingAdmissionPolicyStatus"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingAdmissionPolicyStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingWebhook"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingWebhookApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("ValidatingWebhookConfiguration"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidatingWebhookConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("Validation"): {
        return Ꮡ(new admissionregistrationv1beta1.ValidationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("Variable"): {
        return Ꮡ(new admissionregistrationv1beta1.VariableApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta1.SchemeGroupVersion.WithKind("WebhookClientConfig"): {
        return Ꮡ(new admissionregistrationv1beta1.WebhookClientConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("ControllerRevision"): {
        return Ꮡ(new applyconfigurationsappsv1.ControllerRevisionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DaemonSet"): {
        return Ꮡ(new applyconfigurationsappsv1.DaemonSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DaemonSetCondition"): {
        return Ꮡ(new applyconfigurationsappsv1.DaemonSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DaemonSetSpec"): {
        return Ꮡ(new applyconfigurationsappsv1.DaemonSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DaemonSetStatus"): {
        return Ꮡ(new applyconfigurationsappsv1.DaemonSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DaemonSetUpdateStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1.DaemonSetUpdateStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("Deployment"): {
        return Ꮡ(new applyconfigurationsappsv1.DeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DeploymentCondition"): {
        return Ꮡ(new applyconfigurationsappsv1.DeploymentConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DeploymentSpec"): {
        return Ꮡ(new applyconfigurationsappsv1.DeploymentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DeploymentStatus"): {
        return Ꮡ(new applyconfigurationsappsv1.DeploymentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("DeploymentStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1.DeploymentStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("ReplicaSet"): {
        return Ꮡ(new applyconfigurationsappsv1.ReplicaSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("ReplicaSetCondition"): {
        return Ꮡ(new applyconfigurationsappsv1.ReplicaSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("ReplicaSetSpec"): {
        return Ꮡ(new applyconfigurationsappsv1.ReplicaSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("ReplicaSetStatus"): {
        return Ꮡ(new applyconfigurationsappsv1.ReplicaSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("RollingUpdateDaemonSet"): {
        return Ꮡ(new applyconfigurationsappsv1.RollingUpdateDaemonSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("RollingUpdateDeployment"): {
        return Ꮡ(new applyconfigurationsappsv1.RollingUpdateDeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("RollingUpdateStatefulSetStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1.RollingUpdateStatefulSetStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSet"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSetCondition"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSetOrdinals"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetOrdinalsApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSetPersistentVolumeClaimRetentionPolicy"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSetSpec"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSetStatus"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1.SchemeGroupVersion.WithKind("StatefulSetUpdateStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1.StatefulSetUpdateStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("ControllerRevision"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.ControllerRevisionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("Deployment"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.DeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("DeploymentCondition"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.DeploymentConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("DeploymentSpec"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.DeploymentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("DeploymentStatus"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.DeploymentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("DeploymentStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.DeploymentStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("RollbackConfig"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.RollbackConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("RollingUpdateDeployment"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.RollingUpdateDeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("RollingUpdateStatefulSetStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.RollingUpdateStatefulSetStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSet"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSetCondition"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSetOrdinals"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetOrdinalsApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSetPersistentVolumeClaimRetentionPolicy"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSetSpec"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSetStatus"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == appsv1beta1.SchemeGroupVersion.WithKind("StatefulSetUpdateStrategy"): {
        return Ꮡ(new applyconfigurationsappsv1beta1.StatefulSetUpdateStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("ControllerRevision"): {
        return Ꮡ(new appsv1beta2.ControllerRevisionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DaemonSet"): {
        return Ꮡ(new appsv1beta2.DaemonSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DaemonSetCondition"): {
        return Ꮡ(new appsv1beta2.DaemonSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DaemonSetSpec"): {
        return Ꮡ(new appsv1beta2.DaemonSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DaemonSetStatus"): {
        return Ꮡ(new appsv1beta2.DaemonSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DaemonSetUpdateStrategy"): {
        return Ꮡ(new appsv1beta2.DaemonSetUpdateStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("Deployment"): {
        return Ꮡ(new appsv1beta2.DeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DeploymentCondition"): {
        return Ꮡ(new appsv1beta2.DeploymentConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DeploymentSpec"): {
        return Ꮡ(new appsv1beta2.DeploymentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DeploymentStatus"): {
        return Ꮡ(new appsv1beta2.DeploymentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("DeploymentStrategy"): {
        return Ꮡ(new appsv1beta2.DeploymentStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("ReplicaSet"): {
        return Ꮡ(new appsv1beta2.ReplicaSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("ReplicaSetCondition"): {
        return Ꮡ(new appsv1beta2.ReplicaSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("ReplicaSetSpec"): {
        return Ꮡ(new appsv1beta2.ReplicaSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("ReplicaSetStatus"): {
        return Ꮡ(new appsv1beta2.ReplicaSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("RollingUpdateDaemonSet"): {
        return Ꮡ(new appsv1beta2.RollingUpdateDaemonSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("RollingUpdateDeployment"): {
        return Ꮡ(new appsv1beta2.RollingUpdateDeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("RollingUpdateStatefulSetStrategy"): {
        return Ꮡ(new appsv1beta2.RollingUpdateStatefulSetStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("Scale"): {
        return Ꮡ(new appsv1beta2.ScaleApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSet"): {
        return Ꮡ(new appsv1beta2.StatefulSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSetCondition"): {
        return Ꮡ(new appsv1beta2.StatefulSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSetOrdinals"): {
        return Ꮡ(new appsv1beta2.StatefulSetOrdinalsApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSetPersistentVolumeClaimRetentionPolicy"): {
        return Ꮡ(new appsv1beta2.StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSetSpec"): {
        return Ꮡ(new appsv1beta2.StatefulSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSetStatus"): {
        return Ꮡ(new appsv1beta2.StatefulSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta2.SchemeGroupVersion.WithKind("StatefulSetUpdateStrategy"): {
        return Ꮡ(new appsv1beta2.StatefulSetUpdateStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("CrossVersionObjectReference"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.CrossVersionObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("HorizontalPodAutoscaler"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.HorizontalPodAutoscalerApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("HorizontalPodAutoscalerSpec"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.HorizontalPodAutoscalerSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("HorizontalPodAutoscalerStatus"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.HorizontalPodAutoscalerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("Scale"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.ScaleApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("ScaleSpec"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.ScaleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == autoscalingv1.SchemeGroupVersion.WithKind("ScaleStatus"): {
        return Ꮡ(new applyconfigurationsautoscalingv1.ScaleStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ContainerResourceMetricSource"): {
        return Ꮡ(new autoscalingv2.ContainerResourceMetricSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ContainerResourceMetricStatus"): {
        return Ꮡ(new autoscalingv2.ContainerResourceMetricStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("CrossVersionObjectReference"): {
        return Ꮡ(new autoscalingv2.CrossVersionObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ExternalMetricSource"): {
        return Ꮡ(new autoscalingv2.ExternalMetricSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ExternalMetricStatus"): {
        return Ꮡ(new autoscalingv2.ExternalMetricStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HorizontalPodAutoscaler"): {
        return Ꮡ(new autoscalingv2.HorizontalPodAutoscalerApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HorizontalPodAutoscalerBehavior"): {
        return Ꮡ(new autoscalingv2.HorizontalPodAutoscalerBehaviorApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HorizontalPodAutoscalerCondition"): {
        return Ꮡ(new autoscalingv2.HorizontalPodAutoscalerConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HorizontalPodAutoscalerSpec"): {
        return Ꮡ(new autoscalingv2.HorizontalPodAutoscalerSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HorizontalPodAutoscalerStatus"): {
        return Ꮡ(new autoscalingv2.HorizontalPodAutoscalerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HPAScalingPolicy"): {
        return Ꮡ(new autoscalingv2.HPAScalingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("HPAScalingRules"): {
        return Ꮡ(new autoscalingv2.HPAScalingRulesApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("MetricIdentifier"): {
        return Ꮡ(new autoscalingv2.MetricIdentifierApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("MetricSpec"): {
        return Ꮡ(new autoscalingv2.MetricSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("MetricStatus"): {
        return Ꮡ(new autoscalingv2.MetricStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("MetricTarget"): {
        return Ꮡ(new autoscalingv2.MetricTargetApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("MetricValueStatus"): {
        return Ꮡ(new autoscalingv2.MetricValueStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ObjectMetricSource"): {
        return Ꮡ(new autoscalingv2.ObjectMetricSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ObjectMetricStatus"): {
        return Ꮡ(new autoscalingv2.ObjectMetricStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("PodsMetricSource"): {
        return Ꮡ(new autoscalingv2.PodsMetricSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("PodsMetricStatus"): {
        return Ꮡ(new autoscalingv2.PodsMetricStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ResourceMetricSource"): {
        return Ꮡ(new autoscalingv2.ResourceMetricSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v2.SchemeGroupVersion.WithKind("ResourceMetricStatus"): {
        return Ꮡ(new autoscalingv2.ResourceMetricStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("CronJob"): {
        return Ꮡ(new applyconfigurationsbatchv1.CronJobApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("CronJobSpec"): {
        return Ꮡ(new applyconfigurationsbatchv1.CronJobSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("CronJobStatus"): {
        return Ꮡ(new applyconfigurationsbatchv1.CronJobStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("Job"): {
        return Ꮡ(new applyconfigurationsbatchv1.JobApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("JobCondition"): {
        return Ꮡ(new applyconfigurationsbatchv1.JobConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("JobSchedulingConfiguration"): {
        return Ꮡ(new applyconfigurationsbatchv1.JobSchedulingConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("JobSpec"): {
        return Ꮡ(new applyconfigurationsbatchv1.JobSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("JobStatus"): {
        return Ꮡ(new applyconfigurationsbatchv1.JobStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("JobTemplateSpec"): {
        return Ꮡ(new applyconfigurationsbatchv1.JobTemplateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("PodFailurePolicy"): {
        return Ꮡ(new applyconfigurationsbatchv1.PodFailurePolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("PodFailurePolicyOnExitCodesRequirement"): {
        return Ꮡ(new applyconfigurationsbatchv1.PodFailurePolicyOnExitCodesRequirementApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("PodFailurePolicyOnPodConditionsPattern"): {
        return Ꮡ(new applyconfigurationsbatchv1.PodFailurePolicyOnPodConditionsPatternApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("PodFailurePolicyRule"): {
        return Ꮡ(new applyconfigurationsbatchv1.PodFailurePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("SuccessPolicy"): {
        return Ꮡ(new applyconfigurationsbatchv1.SuccessPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("SuccessPolicyRule"): {
        return Ꮡ(new applyconfigurationsbatchv1.SuccessPolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1.SchemeGroupVersion.WithKind("UncountedTerminatedPods"): {
        return Ꮡ(new applyconfigurationsbatchv1.UncountedTerminatedPodsApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1beta1.SchemeGroupVersion.WithKind("CronJob"): {
        return Ꮡ(new applyconfigurationsbatchv1beta1.CronJobApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1beta1.SchemeGroupVersion.WithKind("CronJobSpec"): {
        return Ꮡ(new applyconfigurationsbatchv1beta1.CronJobSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1beta1.SchemeGroupVersion.WithKind("CronJobStatus"): {
        return Ꮡ(new applyconfigurationsbatchv1beta1.CronJobStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == batchv1beta1.SchemeGroupVersion.WithKind("JobTemplateSpec"): {
        return Ꮡ(new applyconfigurationsbatchv1beta1.JobTemplateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("CertificateSigningRequest"): {
        return Ꮡ(new applyconfigurationscertificatesv1.CertificateSigningRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("CertificateSigningRequestCondition"): {
        return Ꮡ(new applyconfigurationscertificatesv1.CertificateSigningRequestConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("CertificateSigningRequestSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1.CertificateSigningRequestSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("CertificateSigningRequestStatus"): {
        return Ꮡ(new applyconfigurationscertificatesv1.CertificateSigningRequestStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("ClusterTrustBundle"): {
        return Ꮡ(new applyconfigurationscertificatesv1.ClusterTrustBundleApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("ClusterTrustBundleSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1.ClusterTrustBundleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("PodCertificateRequest"): {
        return Ꮡ(new applyconfigurationscertificatesv1.PodCertificateRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("PodCertificateRequestSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1.PodCertificateRequestSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1.SchemeGroupVersion.WithKind("PodCertificateRequestStatus"): {
        return Ꮡ(new applyconfigurationscertificatesv1.PodCertificateRequestStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1alpha1.SchemeGroupVersion.WithKind("ClusterTrustBundle"): {
        return Ꮡ(new applyconfigurationscertificatesv1alpha1.ClusterTrustBundleApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1alpha1.SchemeGroupVersion.WithKind("ClusterTrustBundleSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1alpha1.ClusterTrustBundleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("CertificateSigningRequest"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.CertificateSigningRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("CertificateSigningRequestCondition"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.CertificateSigningRequestConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("CertificateSigningRequestSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.CertificateSigningRequestSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("CertificateSigningRequestStatus"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.CertificateSigningRequestStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("ClusterTrustBundle"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.ClusterTrustBundleApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("ClusterTrustBundleSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.ClusterTrustBundleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("PodCertificateRequest"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.PodCertificateRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("PodCertificateRequestSpec"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.PodCertificateRequestSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == certificatesv1beta1.SchemeGroupVersion.WithKind("PodCertificateRequestStatus"): {
        return Ꮡ(new applyconfigurationscertificatesv1beta1.PodCertificateRequestStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == coordinationv1.SchemeGroupVersion.WithKind("Lease"): {
        return Ꮡ(new applyconfigurationscoordinationv1.LeaseApplyConfiguration());
    }
    case var ᴛ when ᴛ == coordinationv1.SchemeGroupVersion.WithKind("LeaseSpec"): {
        return Ꮡ(new applyconfigurationscoordinationv1.LeaseSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha2.SchemeGroupVersion.WithKind("LeaseCandidate"): {
        return Ꮡ(new coordinationv1alpha2.LeaseCandidateApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha2.SchemeGroupVersion.WithKind("LeaseCandidateSpec"): {
        return Ꮡ(new coordinationv1alpha2.LeaseCandidateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == coordinationv1beta1.SchemeGroupVersion.WithKind("Lease"): {
        return Ꮡ(new applyconfigurationscoordinationv1beta1.LeaseApplyConfiguration());
    }
    case var ᴛ when ᴛ == coordinationv1beta1.SchemeGroupVersion.WithKind("LeaseCandidate"): {
        return Ꮡ(new applyconfigurationscoordinationv1beta1.LeaseCandidateApplyConfiguration());
    }
    case var ᴛ when ᴛ == coordinationv1beta1.SchemeGroupVersion.WithKind("LeaseCandidateSpec"): {
        return Ꮡ(new applyconfigurationscoordinationv1beta1.LeaseCandidateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == coordinationv1beta1.SchemeGroupVersion.WithKind("LeaseSpec"): {
        return Ꮡ(new applyconfigurationscoordinationv1beta1.LeaseSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Affinity"): {
        return Ꮡ(new applyconfigurationscorev1.AffinityApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("AppArmorProfile"): {
        return Ꮡ(new applyconfigurationscorev1.AppArmorProfileApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("AttachedVolume"): {
        return Ꮡ(new applyconfigurationscorev1.AttachedVolumeApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("AWSElasticBlockStoreVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.AWSElasticBlockStoreVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("AzureDiskVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.AzureDiskVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("AzureFilePersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.AzureFilePersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("AzureFileVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.AzureFileVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Capabilities"): {
        return Ꮡ(new applyconfigurationscorev1.CapabilitiesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("CephFSPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.CephFSPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("CephFSVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.CephFSVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("CinderPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.CinderPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("CinderVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.CinderVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ClientIPConfig"): {
        return Ꮡ(new applyconfigurationscorev1.ClientIPConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ClusterTrustBundleProjection"): {
        return Ꮡ(new applyconfigurationscorev1.ClusterTrustBundleProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ComponentCondition"): {
        return Ꮡ(new applyconfigurationscorev1.ComponentConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ComponentStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ComponentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ConfigMap"): {
        return Ꮡ(new applyconfigurationscorev1.ConfigMapApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ConfigMapEnvSource"): {
        return Ꮡ(new applyconfigurationscorev1.ConfigMapEnvSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ConfigMapKeySelector"): {
        return Ꮡ(new applyconfigurationscorev1.ConfigMapKeySelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ConfigMapNodeConfigSource"): {
        return Ꮡ(new applyconfigurationscorev1.ConfigMapNodeConfigSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ConfigMapProjection"): {
        return Ꮡ(new applyconfigurationscorev1.ConfigMapProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ConfigMapVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ConfigMapVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Container"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerExtendedResourceRequest"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerExtendedResourceRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerImage"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerImageApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerPort"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerResizePolicy"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerResizePolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerRestartRule"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerRestartRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerRestartRuleOnExitCodes"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerRestartRuleOnExitCodesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerState"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerStateApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerStateRunning"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerStateRunningApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerStateTerminated"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerStateTerminatedApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerStateWaiting"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerStateWaitingApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ContainerUser"): {
        return Ꮡ(new applyconfigurationscorev1.ContainerUserApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("CSIPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.CSIPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("CSIVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.CSIVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("DaemonEndpoint"): {
        return Ꮡ(new applyconfigurationscorev1.DaemonEndpointApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("DownwardAPIProjection"): {
        return Ꮡ(new applyconfigurationscorev1.DownwardAPIProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("DownwardAPIVolumeFile"): {
        return Ꮡ(new applyconfigurationscorev1.DownwardAPIVolumeFileApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("DownwardAPIVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.DownwardAPIVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EmptyDirVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.EmptyDirVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EndpointAddress"): {
        return Ꮡ(new applyconfigurationscorev1.EndpointAddressApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EndpointPort"): {
        return Ꮡ(new applyconfigurationscorev1.EndpointPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Endpoints"): {
        return Ꮡ(new applyconfigurationscorev1.EndpointsApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EndpointSubset"): {
        return Ꮡ(new applyconfigurationscorev1.EndpointSubsetApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EnvFromSource"): {
        return Ꮡ(new applyconfigurationscorev1.EnvFromSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EnvVar"): {
        return Ꮡ(new applyconfigurationscorev1.EnvVarApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EnvVarSource"): {
        return Ꮡ(new applyconfigurationscorev1.EnvVarSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EphemeralContainer"): {
        return Ꮡ(new applyconfigurationscorev1.EphemeralContainerApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EphemeralContainerCommon"): {
        return Ꮡ(new applyconfigurationscorev1.EphemeralContainerCommonApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EphemeralVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.EphemeralVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Event"): {
        return Ꮡ(new applyconfigurationscorev1.EventApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EventSeries"): {
        return Ꮡ(new applyconfigurationscorev1.EventSeriesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EventSource"): {
        return Ꮡ(new applyconfigurationscorev1.EventSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("EvictionResponder"): {
        return Ꮡ(new applyconfigurationscorev1.EvictionResponderApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ExecAction"): {
        return Ꮡ(new applyconfigurationscorev1.ExecActionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("FCVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.FCVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("FileKeySelector"): {
        return Ꮡ(new applyconfigurationscorev1.FileKeySelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("FlexPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.FlexPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("FlexVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.FlexVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("FlockerVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.FlockerVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("GCEPersistentDiskVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.GCEPersistentDiskVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("GitRepoVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.GitRepoVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("GlusterfsPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.GlusterfsPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("GlusterfsVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.GlusterfsVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("GRPCAction"): {
        return Ꮡ(new applyconfigurationscorev1.GRPCActionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("HostAlias"): {
        return Ꮡ(new applyconfigurationscorev1.HostAliasApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("HostIP"): {
        return Ꮡ(new applyconfigurationscorev1.HostIPApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("HostPathVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.HostPathVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("HTTPGetAction"): {
        return Ꮡ(new applyconfigurationscorev1.HTTPGetActionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("HTTPHeader"): {
        return Ꮡ(new applyconfigurationscorev1.HTTPHeaderApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ImageVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ImageVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ImageVolumeStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ImageVolumeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ISCSIPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ISCSIPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ISCSIVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ISCSIVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("KeyToPath"): {
        return Ꮡ(new applyconfigurationscorev1.KeyToPathApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Lifecycle"): {
        return Ꮡ(new applyconfigurationscorev1.LifecycleApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LifecycleHandler"): {
        return Ꮡ(new applyconfigurationscorev1.LifecycleHandlerApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LimitRange"): {
        return Ꮡ(new applyconfigurationscorev1.LimitRangeApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LimitRangeItem"): {
        return Ꮡ(new applyconfigurationscorev1.LimitRangeItemApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LimitRangeSpec"): {
        return Ꮡ(new applyconfigurationscorev1.LimitRangeSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LinuxContainerUser"): {
        return Ꮡ(new applyconfigurationscorev1.LinuxContainerUserApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LoadBalancerIngress"): {
        return Ꮡ(new applyconfigurationscorev1.LoadBalancerIngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LoadBalancerStatus"): {
        return Ꮡ(new applyconfigurationscorev1.LoadBalancerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LocalObjectReference"): {
        return Ꮡ(new applyconfigurationscorev1.LocalObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("LocalVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.LocalVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ModifyVolumeStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ModifyVolumeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Namespace"): {
        return Ꮡ(new applyconfigurationscorev1.NamespaceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NamespaceCondition"): {
        return Ꮡ(new applyconfigurationscorev1.NamespaceConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NamespaceSpec"): {
        return Ꮡ(new applyconfigurationscorev1.NamespaceSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NamespaceStatus"): {
        return Ꮡ(new applyconfigurationscorev1.NamespaceStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NFSVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.NFSVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Node"): {
        return Ꮡ(new applyconfigurationscorev1.NodeApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeAddress"): {
        return Ꮡ(new applyconfigurationscorev1.NodeAddressApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeAffinity"): {
        return Ꮡ(new applyconfigurationscorev1.NodeAffinityApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeAllocatableMappedResources"): {
        return Ꮡ(new applyconfigurationscorev1.NodeAllocatableMappedResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeAllocatableOverheadResources"): {
        return Ꮡ(new applyconfigurationscorev1.NodeAllocatableOverheadResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeAllocatableResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationscorev1.NodeAllocatableResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeCondition"): {
        return Ꮡ(new applyconfigurationscorev1.NodeConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeConfigSource"): {
        return Ꮡ(new applyconfigurationscorev1.NodeConfigSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeConfigStatus"): {
        return Ꮡ(new applyconfigurationscorev1.NodeConfigStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeDaemonEndpoints"): {
        return Ꮡ(new applyconfigurationscorev1.NodeDaemonEndpointsApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeFeatures"): {
        return Ꮡ(new applyconfigurationscorev1.NodeFeaturesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodePodPreemptionPolicy"): {
        return Ꮡ(new applyconfigurationscorev1.NodePodPreemptionPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeRuntimeHandler"): {
        return Ꮡ(new applyconfigurationscorev1.NodeRuntimeHandlerApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeRuntimeHandlerFeatures"): {
        return Ꮡ(new applyconfigurationscorev1.NodeRuntimeHandlerFeaturesApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeSelector"): {
        return Ꮡ(new applyconfigurationscorev1.NodeSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeSelectorRequirement"): {
        return Ꮡ(new applyconfigurationscorev1.NodeSelectorRequirementApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeSelectorTerm"): {
        return Ꮡ(new applyconfigurationscorev1.NodeSelectorTermApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeSpec"): {
        return Ꮡ(new applyconfigurationscorev1.NodeSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeStatus"): {
        return Ꮡ(new applyconfigurationscorev1.NodeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeSwapStatus"): {
        return Ꮡ(new applyconfigurationscorev1.NodeSwapStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("NodeSystemInfo"): {
        return Ꮡ(new applyconfigurationscorev1.NodeSystemInfoApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ObjectFieldSelector"): {
        return Ꮡ(new applyconfigurationscorev1.ObjectFieldSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ObjectReference"): {
        return Ꮡ(new applyconfigurationscorev1.ObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolume"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeClaim"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeClaimCondition"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeClaimConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeClaimSpec"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeClaimSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeClaimStatus"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeClaimTemplate"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeClaimTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeClaimVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeClaimVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeSpec"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PersistentVolumeStatus"): {
        return Ꮡ(new applyconfigurationscorev1.PersistentVolumeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PhotonPersistentDiskVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.PhotonPersistentDiskVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Pod"): {
        return Ꮡ(new applyconfigurationscorev1.PodApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodAffinity"): {
        return Ꮡ(new applyconfigurationscorev1.PodAffinityApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodAffinityTerm"): {
        return Ꮡ(new applyconfigurationscorev1.PodAffinityTermApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodAntiAffinity"): {
        return Ꮡ(new applyconfigurationscorev1.PodAntiAffinityApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodCertificateProjection"): {
        return Ꮡ(new applyconfigurationscorev1.PodCertificateProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodCondition"): {
        return Ꮡ(new applyconfigurationscorev1.PodConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodDNSConfig"): {
        return Ꮡ(new applyconfigurationscorev1.PodDNSConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodDNSConfigOption"): {
        return Ꮡ(new applyconfigurationscorev1.PodDNSConfigOptionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodExtendedResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationscorev1.PodExtendedResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodIP"): {
        return Ꮡ(new applyconfigurationscorev1.PodIPApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodOS"): {
        return Ꮡ(new applyconfigurationscorev1.PodOSApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodReadinessGate"): {
        return Ꮡ(new applyconfigurationscorev1.PodReadinessGateApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodResourceClaim"): {
        return Ꮡ(new applyconfigurationscorev1.PodResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationscorev1.PodResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodSchedulingGate"): {
        return Ꮡ(new applyconfigurationscorev1.PodSchedulingGateApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodSchedulingGroup"): {
        return Ꮡ(new applyconfigurationscorev1.PodSchedulingGroupApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodSecurityContext"): {
        return Ꮡ(new applyconfigurationscorev1.PodSecurityContextApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodSpec"): {
        return Ꮡ(new applyconfigurationscorev1.PodSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodStatus"): {
        return Ꮡ(new applyconfigurationscorev1.PodStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodTemplate"): {
        return Ꮡ(new applyconfigurationscorev1.PodTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodTemplateSpec"): {
        return Ꮡ(new applyconfigurationscorev1.PodTemplateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PodVolumeHealth"): {
        return Ꮡ(new applyconfigurationscorev1.PodVolumeHealthApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PortStatus"): {
        return Ꮡ(new applyconfigurationscorev1.PortStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PortworxVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.PortworxVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("PreferredSchedulingTerm"): {
        return Ꮡ(new applyconfigurationscorev1.PreferredSchedulingTermApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Probe"): {
        return Ꮡ(new applyconfigurationscorev1.ProbeApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ProbeHandler"): {
        return Ꮡ(new applyconfigurationscorev1.ProbeHandlerApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ProjectedVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ProjectedVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("QuobyteVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.QuobyteVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("RBDPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.RBDPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("RBDVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.RBDVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ReplicationController"): {
        return Ꮡ(new applyconfigurationscorev1.ReplicationControllerApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ReplicationControllerCondition"): {
        return Ꮡ(new applyconfigurationscorev1.ReplicationControllerConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ReplicationControllerSpec"): {
        return Ꮡ(new applyconfigurationscorev1.ReplicationControllerSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ReplicationControllerStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ReplicationControllerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceClaim"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceFieldSelector"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceFieldSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceHealth"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceHealthApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceQuota"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceQuotaApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceQuotaSpec"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceQuotaSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceQuotaStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceQuotaStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceRequirements"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceRequirementsApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ResourceStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ResourceStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ScaleIOPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ScaleIOPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ScaleIOVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.ScaleIOVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ScopedResourceSelectorRequirement"): {
        return Ꮡ(new applyconfigurationscorev1.ScopedResourceSelectorRequirementApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ScopeSelector"): {
        return Ꮡ(new applyconfigurationscorev1.ScopeSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SeccompProfile"): {
        return Ꮡ(new applyconfigurationscorev1.SeccompProfileApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Secret"): {
        return Ꮡ(new applyconfigurationscorev1.SecretApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SecretEnvSource"): {
        return Ꮡ(new applyconfigurationscorev1.SecretEnvSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SecretKeySelector"): {
        return Ꮡ(new applyconfigurationscorev1.SecretKeySelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SecretProjection"): {
        return Ꮡ(new applyconfigurationscorev1.SecretProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SecretReference"): {
        return Ꮡ(new applyconfigurationscorev1.SecretReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SecretVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.SecretVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SecurityContext"): {
        return Ꮡ(new applyconfigurationscorev1.SecurityContextApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SELinuxOptions"): {
        return Ꮡ(new applyconfigurationscorev1.SELinuxOptionsApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Service"): {
        return Ꮡ(new applyconfigurationscorev1.ServiceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ServiceAccount"): {
        return Ꮡ(new applyconfigurationscorev1.ServiceAccountApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ServiceAccountTokenProjection"): {
        return Ꮡ(new applyconfigurationscorev1.ServiceAccountTokenProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ServicePort"): {
        return Ꮡ(new applyconfigurationscorev1.ServicePortApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ServiceSpec"): {
        return Ꮡ(new applyconfigurationscorev1.ServiceSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("ServiceStatus"): {
        return Ꮡ(new applyconfigurationscorev1.ServiceStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SessionAffinityConfig"): {
        return Ꮡ(new applyconfigurationscorev1.SessionAffinityConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("SleepAction"): {
        return Ꮡ(new applyconfigurationscorev1.SleepActionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("StorageOSPersistentVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.StorageOSPersistentVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("StorageOSVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.StorageOSVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Sysctl"): {
        return Ꮡ(new applyconfigurationscorev1.SysctlApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Taint"): {
        return Ꮡ(new applyconfigurationscorev1.TaintApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("TCPSocketAction"): {
        return Ꮡ(new applyconfigurationscorev1.TCPSocketActionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Toleration"): {
        return Ꮡ(new applyconfigurationscorev1.TolerationApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("TopologySelectorLabelRequirement"): {
        return Ꮡ(new applyconfigurationscorev1.TopologySelectorLabelRequirementApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("TopologySelectorTerm"): {
        return Ꮡ(new applyconfigurationscorev1.TopologySelectorTermApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("TopologySpreadConstraint"): {
        return Ꮡ(new applyconfigurationscorev1.TopologySpreadConstraintApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("TypedLocalObjectReference"): {
        return Ꮡ(new applyconfigurationscorev1.TypedLocalObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("TypedObjectReference"): {
        return Ꮡ(new applyconfigurationscorev1.TypedObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("Volume"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeDevice"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeDeviceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeHealthCondition"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeHealthConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeHealthStatus"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeHealthStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeMount"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeMountApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeMountStatus"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeMountStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeNodeAffinity"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeNodeAffinityApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeProjection"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeProjectionApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeResourceRequirements"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeResourceRequirementsApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VolumeStatus"): {
        return Ꮡ(new applyconfigurationscorev1.VolumeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("VsphereVirtualDiskVolumeSource"): {
        return Ꮡ(new applyconfigurationscorev1.VsphereVirtualDiskVolumeSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("WeightedPodAffinityTerm"): {
        return Ꮡ(new applyconfigurationscorev1.WeightedPodAffinityTermApplyConfiguration());
    }
    case var ᴛ when ᴛ == corev1.SchemeGroupVersion.WithKind("WindowsSecurityContextOptions"): {
        return Ꮡ(new applyconfigurationscorev1.WindowsSecurityContextOptionsApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("Endpoint"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.EndpointApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("EndpointConditions"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.EndpointConditionsApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("EndpointHints"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.EndpointHintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("EndpointPort"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.EndpointPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("EndpointSlice"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.EndpointSliceApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("ForNode"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.ForNodeApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1.SchemeGroupVersion.WithKind("ForZone"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1.ForZoneApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("Endpoint"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.EndpointApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("EndpointConditions"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.EndpointConditionsApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("EndpointHints"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.EndpointHintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("EndpointPort"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.EndpointPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("EndpointSlice"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.EndpointSliceApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("ForNode"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.ForNodeApplyConfiguration());
    }
    case var ᴛ when ᴛ == discoveryv1beta1.SchemeGroupVersion.WithKind("ForZone"): {
        return Ꮡ(new applyconfigurationsdiscoveryv1beta1.ForZoneApplyConfiguration());
    }
    case var ᴛ when ᴛ == eventsv1.SchemeGroupVersion.WithKind("Event"): {
        return Ꮡ(new applyconfigurationseventsv1.EventApplyConfiguration());
    }
    case var ᴛ when ᴛ == eventsv1.SchemeGroupVersion.WithKind("EventSeries"): {
        return Ꮡ(new applyconfigurationseventsv1.EventSeriesApplyConfiguration());
    }
    case var ᴛ when ᴛ == eventsv1beta1.SchemeGroupVersion.WithKind("Event"): {
        return Ꮡ(new applyconfigurationseventsv1beta1.EventApplyConfiguration());
    }
    case var ᴛ when ᴛ == eventsv1beta1.SchemeGroupVersion.WithKind("EventSeries"): {
        return Ꮡ(new applyconfigurationseventsv1beta1.EventSeriesApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DaemonSet"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DaemonSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DaemonSetCondition"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DaemonSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DaemonSetSpec"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DaemonSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DaemonSetStatus"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DaemonSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DaemonSetUpdateStrategy"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DaemonSetUpdateStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("Deployment"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DeploymentCondition"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DeploymentConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DeploymentSpec"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DeploymentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DeploymentStatus"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DeploymentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("DeploymentStrategy"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.DeploymentStrategyApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("HTTPIngressPath"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.HTTPIngressPathApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("HTTPIngressRuleValue"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.HTTPIngressRuleValueApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("Ingress"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressBackend"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressBackendApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressLoadBalancerIngress"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressLoadBalancerIngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressLoadBalancerStatus"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressLoadBalancerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressPortStatus"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressPortStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressRule"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressRuleValue"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressRuleValueApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressSpec"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressStatus"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IngressTLS"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IngressTLSApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("IPBlock"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.IPBlockApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("NetworkPolicy"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.NetworkPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("NetworkPolicyEgressRule"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.NetworkPolicyEgressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("NetworkPolicyIngressRule"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.NetworkPolicyIngressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("NetworkPolicyPeer"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.NetworkPolicyPeerApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("NetworkPolicyPort"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.NetworkPolicyPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("NetworkPolicySpec"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.NetworkPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("ReplicaSet"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.ReplicaSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("ReplicaSetCondition"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.ReplicaSetConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("ReplicaSetSpec"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.ReplicaSetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("ReplicaSetStatus"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.ReplicaSetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("RollbackConfig"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.RollbackConfigApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("RollingUpdateDaemonSet"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.RollingUpdateDaemonSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("RollingUpdateDeployment"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.RollingUpdateDeploymentApplyConfiguration());
    }
    case var ᴛ when ᴛ == extensionsv1beta1.SchemeGroupVersion.WithKind("Scale"): {
        return Ꮡ(new applyconfigurationsextensionsv1beta1.ScaleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("ExemptPriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.ExemptPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("FlowDistinguisherMethod"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.FlowDistinguisherMethodApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("FlowSchema"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.FlowSchemaApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("FlowSchemaCondition"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.FlowSchemaConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("FlowSchemaSpec"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.FlowSchemaSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("FlowSchemaStatus"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.FlowSchemaStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("GroupSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.GroupSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("LimitedPriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.LimitedPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("LimitResponse"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.LimitResponseApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("NonResourcePolicyRule"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.NonResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("PolicyRulesWithSubjects"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.PolicyRulesWithSubjectsApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("PriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.PriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationCondition"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.PriorityLevelConfigurationConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationReference"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.PriorityLevelConfigurationReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationSpec"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.PriorityLevelConfigurationSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationStatus"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.PriorityLevelConfigurationStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("QueuingConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.QueuingConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("ResourcePolicyRule"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.ResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("ServiceAccountSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.ServiceAccountSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1.SchemeGroupVersion.WithKind("UserSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1.UserSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("ExemptPriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.ExemptPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("FlowDistinguisherMethod"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.FlowDistinguisherMethodApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("FlowSchema"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.FlowSchemaApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("FlowSchemaCondition"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.FlowSchemaConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("FlowSchemaSpec"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.FlowSchemaSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("FlowSchemaStatus"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.FlowSchemaStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("GroupSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.GroupSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("LimitedPriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.LimitedPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("LimitResponse"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.LimitResponseApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("NonResourcePolicyRule"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.NonResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("PolicyRulesWithSubjects"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.PolicyRulesWithSubjectsApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("PriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.PriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationCondition"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.PriorityLevelConfigurationConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationReference"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.PriorityLevelConfigurationReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationSpec"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.PriorityLevelConfigurationSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("PriorityLevelConfigurationStatus"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.PriorityLevelConfigurationStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("QueuingConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.QueuingConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("ResourcePolicyRule"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.ResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("ServiceAccountSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.ServiceAccountSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta1.SchemeGroupVersion.WithKind("UserSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta1.UserSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("ExemptPriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.ExemptPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("FlowDistinguisherMethod"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.FlowDistinguisherMethodApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("FlowSchema"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.FlowSchemaApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("FlowSchemaCondition"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.FlowSchemaConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("FlowSchemaSpec"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.FlowSchemaSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("FlowSchemaStatus"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.FlowSchemaStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("GroupSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.GroupSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("LimitedPriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.LimitedPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("LimitResponse"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.LimitResponseApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("NonResourcePolicyRule"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.NonResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("PolicyRulesWithSubjects"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.PolicyRulesWithSubjectsApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("PriorityLevelConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("PriorityLevelConfigurationCondition"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("PriorityLevelConfigurationReference"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("PriorityLevelConfigurationSpec"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("PriorityLevelConfigurationStatus"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.PriorityLevelConfigurationStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("QueuingConfiguration"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.QueuingConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("ResourcePolicyRule"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.ResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("ServiceAccountSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.ServiceAccountSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == flowcontrolv1beta2.SchemeGroupVersion.WithKind("UserSubject"): {
        return Ꮡ(new applyconfigurationsflowcontrolv1beta2.UserSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("ExemptPriorityLevelConfiguration"): {
        return Ꮡ(new flowcontrolv1beta3.ExemptPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("FlowDistinguisherMethod"): {
        return Ꮡ(new flowcontrolv1beta3.FlowDistinguisherMethodApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("FlowSchema"): {
        return Ꮡ(new flowcontrolv1beta3.FlowSchemaApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("FlowSchemaCondition"): {
        return Ꮡ(new flowcontrolv1beta3.FlowSchemaConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("FlowSchemaSpec"): {
        return Ꮡ(new flowcontrolv1beta3.FlowSchemaSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("FlowSchemaStatus"): {
        return Ꮡ(new flowcontrolv1beta3.FlowSchemaStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("GroupSubject"): {
        return Ꮡ(new flowcontrolv1beta3.GroupSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("LimitedPriorityLevelConfiguration"): {
        return Ꮡ(new flowcontrolv1beta3.LimitedPriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("LimitResponse"): {
        return Ꮡ(new flowcontrolv1beta3.LimitResponseApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("NonResourcePolicyRule"): {
        return Ꮡ(new flowcontrolv1beta3.NonResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("PolicyRulesWithSubjects"): {
        return Ꮡ(new flowcontrolv1beta3.PolicyRulesWithSubjectsApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("PriorityLevelConfiguration"): {
        return Ꮡ(new flowcontrolv1beta3.PriorityLevelConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("PriorityLevelConfigurationCondition"): {
        return Ꮡ(new flowcontrolv1beta3.PriorityLevelConfigurationConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("PriorityLevelConfigurationReference"): {
        return Ꮡ(new flowcontrolv1beta3.PriorityLevelConfigurationReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("PriorityLevelConfigurationSpec"): {
        return Ꮡ(new flowcontrolv1beta3.PriorityLevelConfigurationSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("PriorityLevelConfigurationStatus"): {
        return Ꮡ(new flowcontrolv1beta3.PriorityLevelConfigurationStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("QueuingConfiguration"): {
        return Ꮡ(new flowcontrolv1beta3.QueuingConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("ResourcePolicyRule"): {
        return Ꮡ(new flowcontrolv1beta3.ResourcePolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("ServiceAccountSubject"): {
        return Ꮡ(new flowcontrolv1beta3.ServiceAccountSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new flowcontrolv1beta3.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1beta3.SchemeGroupVersion.WithKind("UserSubject"): {
        return Ꮡ(new flowcontrolv1beta3.UserSubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == imagepolicyv1alpha1.SchemeGroupVersion.WithKind("ImageReview"): {
        return Ꮡ(new applyconfigurationsimagepolicyv1alpha1.ImageReviewApplyConfiguration());
    }
    case var ᴛ when ᴛ == imagepolicyv1alpha1.SchemeGroupVersion.WithKind("ImageReviewContainerSpec"): {
        return Ꮡ(new applyconfigurationsimagepolicyv1alpha1.ImageReviewContainerSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == imagepolicyv1alpha1.SchemeGroupVersion.WithKind("ImageReviewSpec"): {
        return Ꮡ(new applyconfigurationsimagepolicyv1alpha1.ImageReviewSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == imagepolicyv1alpha1.SchemeGroupVersion.WithKind("ImageReviewStatus"): {
        return Ꮡ(new applyconfigurationsimagepolicyv1alpha1.ImageReviewStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == apiserverinternalv1alpha1.SchemeGroupVersion.WithKind("ServerStorageVersion"): {
        return Ꮡ(new applyconfigurationsapiserverinternalv1alpha1.ServerStorageVersionApplyConfiguration());
    }
    case var ᴛ when ᴛ == apiserverinternalv1alpha1.SchemeGroupVersion.WithKind("StorageVersion"): {
        return Ꮡ(new applyconfigurationsapiserverinternalv1alpha1.StorageVersionApplyConfiguration());
    }
    case var ᴛ when ᴛ == apiserverinternalv1alpha1.SchemeGroupVersion.WithKind("StorageVersionCondition"): {
        return Ꮡ(new applyconfigurationsapiserverinternalv1alpha1.StorageVersionConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == apiserverinternalv1alpha1.SchemeGroupVersion.WithKind("StorageVersionStatus"): {
        return Ꮡ(new applyconfigurationsapiserverinternalv1alpha1.StorageVersionStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("Eviction"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionPodReference"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionPodReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionRequest"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionRequestPodReference"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionRequestPodReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionRequestSpec"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionRequestSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionRequestStatus"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionRequestStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionRequestTarget"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionRequestTargetApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionSpec"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionStatus"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("EvictionTarget"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.EvictionTargetApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("Requester"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.RequesterApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("ResponderStatus"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.ResponderStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == lifecyclev1alpha1.SchemeGroupVersion.WithKind("TargetResponder"): {
        return Ꮡ(new applyconfigurationslifecyclev1alpha1.TargetResponderApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("Condition"): {
        return Ꮡ(new applyconfigurationsmetav1.ConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("DeleteOptions"): {
        return Ꮡ(new applyconfigurationsmetav1.DeleteOptionsApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("GroupResource"): {
        return Ꮡ(new applyconfigurationsmetav1.GroupResourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("LabelSelector"): {
        return Ꮡ(new applyconfigurationsmetav1.LabelSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("LabelSelectorRequirement"): {
        return Ꮡ(new applyconfigurationsmetav1.LabelSelectorRequirementApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("ManagedFieldsEntry"): {
        return Ꮡ(new applyconfigurationsmetav1.ManagedFieldsEntryApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("ObjectMeta"): {
        return Ꮡ(new applyconfigurationsmetav1.ObjectMetaApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("OwnerReference"): {
        return Ꮡ(new applyconfigurationsmetav1.OwnerReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("Preconditions"): {
        return Ꮡ(new applyconfigurationsmetav1.PreconditionsApplyConfiguration());
    }
    case var ᴛ when ᴛ == metav1.SchemeGroupVersion.WithKind("TypeMeta"): {
        return Ꮡ(new applyconfigurationsmetav1.TypeMetaApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("HTTPIngressPath"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.HTTPIngressPathApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("HTTPIngressRuleValue"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.HTTPIngressRuleValueApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("Ingress"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressBackend"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressBackendApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressClass"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressClassParametersReference"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressClassParametersReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressClassSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressClassSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressLoadBalancerIngress"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressLoadBalancerIngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressLoadBalancerStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressLoadBalancerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressPortStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressPortStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressRule"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressRuleValue"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressRuleValueApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressServiceBackend"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressServiceBackendApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IngressTLS"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IngressTLSApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IPAddress"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IPAddressApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IPAddressSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IPAddressSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("IPBlock"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.IPBlockApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("NetworkPolicy"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.NetworkPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("NetworkPolicyEgressRule"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.NetworkPolicyEgressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("NetworkPolicyIngressRule"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.NetworkPolicyIngressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("NetworkPolicyPeer"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.NetworkPolicyPeerApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("NetworkPolicyPort"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.NetworkPolicyPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("NetworkPolicySpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.NetworkPolicySpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("ParentReference"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.ParentReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("ServiceBackendPort"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.ServiceBackendPortApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("ServiceCIDR"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.ServiceCIDRApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("ServiceCIDRSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.ServiceCIDRSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1.SchemeGroupVersion.WithKind("ServiceCIDRStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1.ServiceCIDRStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("HTTPIngressPath"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.HTTPIngressPathApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("HTTPIngressRuleValue"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.HTTPIngressRuleValueApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("Ingress"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressBackend"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressBackendApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressClass"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressClassParametersReference"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressClassParametersReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressClassSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressClassSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressLoadBalancerIngress"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressLoadBalancerIngressApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressLoadBalancerStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressLoadBalancerStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressPortStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressPortStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressRule"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressRuleValue"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressRuleValueApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IngressTLS"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IngressTLSApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IPAddress"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IPAddressApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("IPAddressSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.IPAddressSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("ParentReference"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.ParentReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("ServiceCIDR"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.ServiceCIDRApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("ServiceCIDRSpec"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.ServiceCIDRSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == networkingv1beta1.SchemeGroupVersion.WithKind("ServiceCIDRStatus"): {
        return Ꮡ(new applyconfigurationsnetworkingv1beta1.ServiceCIDRStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1.SchemeGroupVersion.WithKind("Overhead"): {
        return Ꮡ(new applyconfigurationsnodev1.OverheadApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1.SchemeGroupVersion.WithKind("RuntimeClass"): {
        return Ꮡ(new applyconfigurationsnodev1.RuntimeClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1.SchemeGroupVersion.WithKind("Scheduling"): {
        return Ꮡ(new applyconfigurationsnodev1.SchedulingApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1alpha1.SchemeGroupVersion.WithKind("Overhead"): {
        return Ꮡ(new applyconfigurationsnodev1alpha1.OverheadApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1alpha1.SchemeGroupVersion.WithKind("RuntimeClass"): {
        return Ꮡ(new applyconfigurationsnodev1alpha1.RuntimeClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1alpha1.SchemeGroupVersion.WithKind("RuntimeClassSpec"): {
        return Ꮡ(new applyconfigurationsnodev1alpha1.RuntimeClassSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1alpha1.SchemeGroupVersion.WithKind("Scheduling"): {
        return Ꮡ(new applyconfigurationsnodev1alpha1.SchedulingApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1beta1.SchemeGroupVersion.WithKind("Overhead"): {
        return Ꮡ(new applyconfigurationsnodev1beta1.OverheadApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1beta1.SchemeGroupVersion.WithKind("RuntimeClass"): {
        return Ꮡ(new applyconfigurationsnodev1beta1.RuntimeClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == nodev1beta1.SchemeGroupVersion.WithKind("Scheduling"): {
        return Ꮡ(new applyconfigurationsnodev1beta1.SchedulingApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1.SchemeGroupVersion.WithKind("Eviction"): {
        return Ꮡ(new applyconfigurationspolicyv1.EvictionApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1.SchemeGroupVersion.WithKind("PodDisruptionBudget"): {
        return Ꮡ(new applyconfigurationspolicyv1.PodDisruptionBudgetApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1.SchemeGroupVersion.WithKind("PodDisruptionBudgetSpec"): {
        return Ꮡ(new applyconfigurationspolicyv1.PodDisruptionBudgetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1.SchemeGroupVersion.WithKind("PodDisruptionBudgetStatus"): {
        return Ꮡ(new applyconfigurationspolicyv1.PodDisruptionBudgetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1beta1.SchemeGroupVersion.WithKind("Eviction"): {
        return Ꮡ(new applyconfigurationspolicyv1beta1.EvictionApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1beta1.SchemeGroupVersion.WithKind("PodDisruptionBudget"): {
        return Ꮡ(new applyconfigurationspolicyv1beta1.PodDisruptionBudgetApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1beta1.SchemeGroupVersion.WithKind("PodDisruptionBudgetSpec"): {
        return Ꮡ(new applyconfigurationspolicyv1beta1.PodDisruptionBudgetSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == policyv1beta1.SchemeGroupVersion.WithKind("PodDisruptionBudgetStatus"): {
        return Ꮡ(new applyconfigurationspolicyv1beta1.PodDisruptionBudgetStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("AggregationRule"): {
        return Ꮡ(new applyconfigurationsrbacv1.AggregationRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("ClusterRole"): {
        return Ꮡ(new applyconfigurationsrbacv1.ClusterRoleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("ClusterRoleBinding"): {
        return Ꮡ(new applyconfigurationsrbacv1.ClusterRoleBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("PolicyRule"): {
        return Ꮡ(new applyconfigurationsrbacv1.PolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("Role"): {
        return Ꮡ(new applyconfigurationsrbacv1.RoleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("RoleBinding"): {
        return Ꮡ(new applyconfigurationsrbacv1.RoleBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("RoleRef"): {
        return Ꮡ(new applyconfigurationsrbacv1.RoleRefApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new applyconfigurationsrbacv1.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("AggregationRule"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.AggregationRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("ClusterRole"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.ClusterRoleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("ClusterRoleBinding"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.ClusterRoleBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("PolicyRule"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.PolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("Role"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.RoleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("RoleBinding"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.RoleBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("RoleRef"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.RoleRefApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1alpha1.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new applyconfigurationsrbacv1alpha1.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("AggregationRule"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.AggregationRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("ClusterRole"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.ClusterRoleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("ClusterRoleBinding"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.ClusterRoleBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("PolicyRule"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.PolicyRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("Role"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.RoleApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("RoleBinding"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.RoleBindingApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("RoleRef"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.RoleRefApplyConfiguration());
    }
    case var ᴛ when ᴛ == rbacv1beta1.SchemeGroupVersion.WithKind("Subject"): {
        return Ꮡ(new applyconfigurationsrbacv1beta1.SubjectApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("AllocatedDeviceStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1.AllocatedDeviceStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("AllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1.AllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("CapacityRequestPolicy"): {
        return Ꮡ(new applyconfigurationsresourcev1.CapacityRequestPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("CapacityRequestPolicyRange"): {
        return Ꮡ(new applyconfigurationsresourcev1.CapacityRequestPolicyRangeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("CapacityRequirements"): {
        return Ꮡ(new applyconfigurationsresourcev1.CapacityRequirementsApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("CELDeviceSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1.CELDeviceSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("Counter"): {
        return Ꮡ(new applyconfigurationsresourcev1.CounterApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("CounterSet"): {
        return Ꮡ(new applyconfigurationsresourcev1.CounterSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("Device"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceAllocationConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceAllocationConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceAllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceAllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceAttribute"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceAttributeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceCapacity"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceCapacityApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceClaim"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceClaimConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceClaimConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceClass"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceClassConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceClassConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceClassSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceClassSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceConstraint"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceConstraintApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceCounterConsumption"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceCounterConsumptionApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceDerivedAttribute"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceDerivedAttributeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceRequestAllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceRequestAllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceSubRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceSubRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceTaint"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceTaintApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceTaintRule"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceTaintRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceTaintRuleSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceTaintRuleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceTaintRuleStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceTaintRuleStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceTaintSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceTaintSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("DeviceToleration"): {
        return Ꮡ(new applyconfigurationsresourcev1.DeviceTolerationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ExactDeviceRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1.ExactDeviceRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("NetworkDeviceData"): {
        return Ꮡ(new applyconfigurationsresourcev1.NetworkDeviceDataApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("NodeAllocatableMapping"): {
        return Ꮡ(new applyconfigurationsresourcev1.NodeAllocatableMappingApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("NodeAllocatableOverhead"): {
        return Ꮡ(new applyconfigurationsresourcev1.NodeAllocatableOverheadApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("NodeAllocatableResource"): {
        return Ꮡ(new applyconfigurationsresourcev1.NodeAllocatableResourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("OpaqueDeviceConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1.OpaqueDeviceConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceClaim"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceClaimConsumerReference"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceClaimConsumerReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceClaimSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceClaimSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceClaimTemplate"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceClaimTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceClaimTemplateSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceClaimTemplateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourcePool"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourcePoolApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceSlice"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceSliceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1.SchemeGroupVersion.WithKind("ResourceSliceSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1.ResourceSliceSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("DeviceTaint"): {
        return Ꮡ(new resourcev1alpha3.DeviceTaintApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("DeviceTaintRule"): {
        return Ꮡ(new resourcev1alpha3.DeviceTaintRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("DeviceTaintRuleSpec"): {
        return Ꮡ(new resourcev1alpha3.DeviceTaintRuleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("DeviceTaintRuleStatus"): {
        return Ꮡ(new resourcev1alpha3.DeviceTaintRuleStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("DeviceTaintSelector"): {
        return Ꮡ(new resourcev1alpha3.DeviceTaintSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("PartitionTypeStatus"): {
        return Ꮡ(new resourcev1alpha3.PartitionTypeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("PoolStatus"): {
        return Ꮡ(new resourcev1alpha3.PoolStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("ResourcePoolStatusRequest"): {
        return Ꮡ(new resourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("ResourcePoolStatusRequestSpec"): {
        return Ꮡ(new resourcev1alpha3.ResourcePoolStatusRequestSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("ResourcePoolStatusRequestStatus"): {
        return Ꮡ(new resourcev1alpha3.ResourcePoolStatusRequestStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("ShareableCapacityStatus"): {
        return Ꮡ(new resourcev1alpha3.ShareableCapacityStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == v1alpha3.SchemeGroupVersion.WithKind("ShareableSummaryStatus"): {
        return Ꮡ(new resourcev1alpha3.ShareableSummaryStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("AllocatedDeviceStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.AllocatedDeviceStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("AllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.AllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("BasicDevice"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.BasicDeviceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("CapacityRequestPolicy"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.CapacityRequestPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("CapacityRequestPolicyRange"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.CapacityRequestPolicyRangeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("CapacityRequirements"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.CapacityRequirementsApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("CELDeviceSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.CELDeviceSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("Counter"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.CounterApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("CounterSet"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.CounterSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("Device"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceAllocationConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceAllocationConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceAllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceAllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceAttribute"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceAttributeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceCapacity"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceCapacityApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceClaim"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceClaimConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceClaimConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceClass"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceClassConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceClassConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceClassSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceClassSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceConstraint"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceConstraintApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceCounterConsumption"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceCounterConsumptionApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceDerivedAttribute"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceDerivedAttributeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceRequestAllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceRequestAllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceSubRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceSubRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceTaint"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceTaintApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("DeviceToleration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.DeviceTolerationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("NetworkDeviceData"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.NetworkDeviceDataApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("NodeAllocatableMapping"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.NodeAllocatableMappingApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("NodeAllocatableOverhead"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.NodeAllocatableOverheadApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("NodeAllocatableResource"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.NodeAllocatableResourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("OpaqueDeviceConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.OpaqueDeviceConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceClaim"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceClaimConsumerReference"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceClaimConsumerReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceClaimSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceClaimSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceClaimTemplate"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceClaimTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceClaimTemplateSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceClaimTemplateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourcePool"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourcePoolApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceSlice"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceSliceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta1.SchemeGroupVersion.WithKind("ResourceSliceSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta1.ResourceSliceSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("AllocatedDeviceStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.AllocatedDeviceStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("AllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.AllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("CapacityRequestPolicy"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.CapacityRequestPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("CapacityRequestPolicyRange"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.CapacityRequestPolicyRangeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("CapacityRequirements"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.CapacityRequirementsApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("CELDeviceSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.CELDeviceSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("Counter"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.CounterApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("CounterSet"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.CounterSetApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("Device"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceAllocationConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceAllocationConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceAllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceAllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceAttribute"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceAttributeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceCapacity"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceCapacityApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceClaim"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceClaimConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceClaimConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceClass"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceClassConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceClassConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceClassSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceClassSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceConstraint"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceConstraintApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceCounterConsumption"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceCounterConsumptionApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceDerivedAttribute"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceDerivedAttributeApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceRequestAllocationResult"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceRequestAllocationResultApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceSubRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceSubRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceTaint"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceTaintApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceTaintRule"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceTaintRuleApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceTaintRuleSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceTaintRuleSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceTaintRuleStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceTaintRuleStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceTaintSelector"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceTaintSelectorApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("DeviceToleration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.DeviceTolerationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ExactDeviceRequest"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ExactDeviceRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("NetworkDeviceData"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.NetworkDeviceDataApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("NodeAllocatableMapping"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.NodeAllocatableMappingApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("NodeAllocatableOverhead"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.NodeAllocatableOverheadApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("NodeAllocatableResource"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.NodeAllocatableResourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("OpaqueDeviceConfiguration"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.OpaqueDeviceConfigurationApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceClaim"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceClaimConsumerReference"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceClaimConsumerReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceClaimSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceClaimSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceClaimTemplate"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceClaimTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceClaimTemplateSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceClaimTemplateSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourcePool"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourcePoolApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceSlice"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceSliceApplyConfiguration());
    }
    case var ᴛ when ᴛ == resourcev1beta2.SchemeGroupVersion.WithKind("ResourceSliceSpec"): {
        return Ꮡ(new applyconfigurationsresourcev1beta2.ResourceSliceSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1.SchemeGroupVersion.WithKind("PriorityClass"): {
        return Ꮡ(new applyconfigurationsschedulingv1.PriorityClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositeDisruptionMode"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositeDisruptionModeApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositeGangSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositeGangSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositePodGroup"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositePodGroupApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositePodGroupSchedulingConstraints"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositePodGroupSchedulingConstraintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositePodGroupSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositePodGroupSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositePodGroupSpec"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositePodGroupSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositePodGroupStatus"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositePodGroupStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("CompositePodGroupTemplate"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.CompositePodGroupTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("DisruptionMode"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.DisruptionModeApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("GangSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.GangSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroup"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupResourceClaim"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupSchedulingConstraints"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupSchedulingConstraintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupSpec"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupStatus"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("PodGroupTemplate"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.PodGroupTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("TopologyConstraint"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.TopologyConstraintApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("TypedLocalObjectReference"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.TypedLocalObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("Workload"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadPodGroupDisruptionMode"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadPodGroupDisruptionModeApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadPodGroupGangSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadPodGroupGangSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadPodGroupResourceClaim"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadPodGroupResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadPodGroupSchedulingConstraints"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadPodGroupSchedulingConstraintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadPodGroupSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadPodGroupSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadReference"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1alpha3.SchemeGroupVersion.WithKind("WorkloadSpec"): {
        return Ꮡ(new applyconfigurationsschedulingv1alpha3.WorkloadSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("CompositeDisruptionMode"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.CompositeDisruptionModeApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("CompositeGangSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.CompositeGangSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("CompositePodGroupSchedulingConstraints"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.CompositePodGroupSchedulingConstraintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("CompositePodGroupSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.CompositePodGroupSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("CompositePodGroupTemplate"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.CompositePodGroupTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("DisruptionMode"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.DisruptionModeApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("GangSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.GangSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroup"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupResourceClaim"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupResourceClaimApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupResourceClaimStatus"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupResourceClaimStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupSchedulingConstraints"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupSchedulingConstraintsApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupSchedulingPolicy"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupSchedulingPolicyApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupSpec"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupStatus"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PodGroupTemplate"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PodGroupTemplateApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("PriorityClass"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.PriorityClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("TopologyConstraint"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.TopologyConstraintApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("TypedLocalObjectReference"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.TypedLocalObjectReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("Workload"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.WorkloadApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("WorkloadReference"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.WorkloadReferenceApplyConfiguration());
    }
    case var ᴛ when ᴛ == schedulingv1beta1.SchemeGroupVersion.WithKind("WorkloadSpec"): {
        return Ꮡ(new applyconfigurationsschedulingv1beta1.WorkloadSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSIDriver"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSIDriverApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSIDriverSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSIDriverSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSINode"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSINodeApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSINodeDriver"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSINodeDriverApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSINodeSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSINodeSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSINodeStatus"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSINodeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("CSIStorageCapacity"): {
        return Ꮡ(new applyconfigurationsstoragev1.CSIStorageCapacityApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("StorageClass"): {
        return Ꮡ(new applyconfigurationsstoragev1.StorageClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("StorageHealth"): {
        return Ꮡ(new applyconfigurationsstoragev1.StorageHealthApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("StorageHealthCondition"): {
        return Ꮡ(new applyconfigurationsstoragev1.StorageHealthConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("TokenRequest"): {
        return Ꮡ(new applyconfigurationsstoragev1.TokenRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeAttachment"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeAttachmentApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeAttachmentSource"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeAttachmentSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeAttachmentSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeAttachmentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeAttachmentStatus"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeAttachmentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeAttributesClass"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeAttributesClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeError"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeErrorApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1.SchemeGroupVersion.WithKind("VolumeNodeResources"): {
        return Ꮡ(new applyconfigurationsstoragev1.VolumeNodeResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("CSIStorageCapacity"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.CSIStorageCapacityApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("VolumeAttachment"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.VolumeAttachmentApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("VolumeAttachmentSource"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.VolumeAttachmentSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("VolumeAttachmentSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.VolumeAttachmentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("VolumeAttachmentStatus"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.VolumeAttachmentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("VolumeAttributesClass"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.VolumeAttributesClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1alpha1.SchemeGroupVersion.WithKind("VolumeError"): {
        return Ꮡ(new applyconfigurationsstoragev1alpha1.VolumeErrorApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSIDriver"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSIDriverApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSIDriverSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSIDriverSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSINode"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSINodeApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSINodeDriver"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSINodeDriverApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSINodeSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSINodeSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSINodeStatus"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSINodeStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("CSIStorageCapacity"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.CSIStorageCapacityApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("StorageClass"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.StorageClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("StorageHealth"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.StorageHealthApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("StorageHealthCondition"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.StorageHealthConditionApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("TokenRequest"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.TokenRequestApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeAttachment"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeAttachmentApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeAttachmentSource"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeAttachmentSourceApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeAttachmentSpec"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeAttachmentSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeAttachmentStatus"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeAttachmentStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeAttributesClass"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeAttributesClassApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeError"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeErrorApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagev1beta1.SchemeGroupVersion.WithKind("VolumeNodeResources"): {
        return Ꮡ(new applyconfigurationsstoragev1beta1.VolumeNodeResourcesApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagemigrationv1.SchemeGroupVersion.WithKind("StorageVersionMigration"): {
        return Ꮡ(new applyconfigurationsstoragemigrationv1.StorageVersionMigrationApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagemigrationv1.SchemeGroupVersion.WithKind("StorageVersionMigrationSpec"): {
        return Ꮡ(new applyconfigurationsstoragemigrationv1.StorageVersionMigrationSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagemigrationv1.SchemeGroupVersion.WithKind("StorageVersionMigrationStatus"): {
        return Ꮡ(new applyconfigurationsstoragemigrationv1.StorageVersionMigrationStatusApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagemigrationv1beta1.SchemeGroupVersion.WithKind("StorageVersionMigration"): {
        return Ꮡ(new applyconfigurationsstoragemigrationv1beta1.StorageVersionMigrationApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagemigrationv1beta1.SchemeGroupVersion.WithKind("StorageVersionMigrationSpec"): {
        return Ꮡ(new applyconfigurationsstoragemigrationv1beta1.StorageVersionMigrationSpecApplyConfiguration());
    }
    case var ᴛ when ᴛ == storagemigrationv1beta1.SchemeGroupVersion.WithKind("StorageVersionMigrationStatus"): {
        return Ꮡ(new applyconfigurationsstoragemigrationv1beta1.StorageVersionMigrationStatusApplyConfiguration());
    }}

    return default;
}

public static global::go.k8s.io.apimachinery.pkg.util.managedfields.internal_package.TypeConverter NewTypeConverter(ж<runtime.Scheme> scheme) {
    return managedfields.NewSchemeTypeConverter(scheme, @internal.Parser());
}

} // end applyconfigurations_package
