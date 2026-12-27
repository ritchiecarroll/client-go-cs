/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.api.admissionregistration;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct Rule {
    public slice<@string> APIGroups; /*`json:"apiGroups,omitempty" protobuf:"bytes,1,rep,name=apiGroups"`*/
    public slice<@string> APIVersions; /*`json:"apiVersions,omitempty" protobuf:"bytes,2,rep,name=apiVersions"`*/
    public slice<@string> Resources; /*`json:"resources,omitempty" protobuf:"bytes,3,rep,name=resources"`*/
    public ж<ScopeType> Scope; /*`json:"scope,omitempty" protobuf:"bytes,4,rep,name=scope"`*/
}

partial struct ScopeType /*@string*/;

public static readonly ScopeType ClusterScope = "Cluster"u8;
public static readonly ScopeType NamespacedScope = "Namespaced"u8;
public static readonly ScopeType AllScopes = "*"u8;

partial struct FailurePolicyType /*@string*/;

public static readonly FailurePolicyType Ignore = "Ignore"u8;
public static readonly FailurePolicyType Fail = "Fail"u8;

partial struct ParameterNotFoundActionType /*@string*/;

public static readonly ParameterNotFoundActionType AllowAction = "Allow"u8;
public static readonly ParameterNotFoundActionType DenyAction = "Deny"u8;

partial struct MatchPolicyType /*@string*/;

public static readonly MatchPolicyType Exact = "Exact"u8;
public static readonly MatchPolicyType Equivalent = "Equivalent"u8;

partial struct SideEffectClass /*@string*/;

public static readonly SideEffectClass SideEffectClassUnknown = "Unknown"u8;
public static readonly SideEffectClass SideEffectClassNone = "None"u8;
public static readonly SideEffectClass SideEffectClassSome = "Some"u8;
public static readonly SideEffectClass SideEffectClassNoneOnDryRun = "NoneOnDryRun"u8;

partial struct ValidatingAdmissionPolicy {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ValidatingAdmissionPolicySpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ValidatingAdmissionPolicyStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ValidatingAdmissionPolicyStatus {
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public ж<TypeChecking> TypeChecking; /*`json:"typeChecking,omitempty" protobuf:"bytes,2,opt,name=typeChecking"`*/
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" protobuf:"bytes,3,rep,name=conditions"`*/
}

partial struct ValidatingAdmissionPolicyConditionType /*@string*/;

partial struct TypeChecking {
    public slice<ExpressionWarning> ExpressionWarnings; /*`json:"expressionWarnings,omitempty" protobuf:"bytes,1,rep,name=expressionWarnings"`*/
}

partial struct ExpressionWarning {
    public @string FieldRef; /*`json:"fieldRef" protobuf:"bytes,2,opt,name=fieldRef"`*/
    public @string Warning; /*`json:"warning" protobuf:"bytes,3,opt,name=warning"`*/
}

partial struct ValidatingAdmissionPolicyList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ValidatingAdmissionPolicy> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ValidatingAdmissionPolicySpec {
    public ж<ParamKind> ParamKind; /*`json:"paramKind,omitempty" protobuf:"bytes,1,rep,name=paramKind"`*/
    public ж<MatchResources> MatchConstraints; /*`json:"matchConstraints,omitempty" protobuf:"bytes,2,rep,name=matchConstraints"`*/
    public slice<Validation> Validations; /*`json:"validations,omitempty" protobuf:"bytes,3,rep,name=validations"`*/
    public ж<FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty" protobuf:"bytes,4,opt,name=failurePolicy,casttype=FailurePolicyType"`*/
    public slice<AuditAnnotation> AuditAnnotations; /*`json:"auditAnnotations,omitempty" protobuf:"bytes,5,rep,name=auditAnnotations"`*/
    public slice<MatchCondition> MatchConditions; /*`json:"matchConditions,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,6,rep,name=matchConditions"`*/
    public slice<Variable> Variables; /*`json:"variables,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,7,rep,name=variables"`*/
}

partial struct ParamKind {
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,1,rep,name=apiVersion"`*/
    public @string Kind; /*`json:"kind,omitempty" protobuf:"bytes,2,rep,name=kind"`*/
}

partial struct Validation {
    public @string Expression; /*`json:"expression" protobuf:"bytes,1,opt,name=Expression"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,2,opt,name=message"`*/
    public ж<metav1.StatusReason> Reason; /*`json:"reason,omitempty" protobuf:"bytes,3,opt,name=reason"`*/
    public @string MessageExpression; /*`json:"messageExpression,omitempty" protobuf:"bytes,4,opt,name=messageExpression"`*/
}

partial struct Variable {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=Name"`*/
    public @string Expression; /*`json:"expression" protobuf:"bytes,2,opt,name=Expression"`*/
}

partial struct AuditAnnotation {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public @string ValueExpression; /*`json:"valueExpression" protobuf:"bytes,2,opt,name=valueExpression"`*/
}

partial struct ValidatingAdmissionPolicyBinding {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ValidatingAdmissionPolicyBindingSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct ValidatingAdmissionPolicyBindingList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ValidatingAdmissionPolicyBinding> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ValidatingAdmissionPolicyBindingSpec {
    public @string PolicyName; /*`json:"policyName,omitempty" protobuf:"bytes,1,rep,name=policyName"`*/
    public ж<ParamRef> ParamRef; /*`json:"paramRef,omitempty" protobuf:"bytes,2,rep,name=paramRef"`*/
    public ж<MatchResources> MatchResources; /*`json:"matchResources,omitempty" protobuf:"bytes,3,rep,name=matchResources"`*/
    public slice<ValidationAction> ValidationActions; /*`json:"validationActions,omitempty" protobuf:"bytes,4,rep,name=validationActions"`*/
}

partial struct ParamRef {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,rep,name=name"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,2,rep,name=namespace"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,3,rep,name=selector"`*/
    public ж<ParameterNotFoundActionType> ParameterNotFoundAction; /*`json:"parameterNotFoundAction,omitempty" protobuf:"bytes,4,rep,name=parameterNotFoundAction"`*/
}

partial struct MatchResources {
    public ж<metav1.LabelSelector> NamespaceSelector; /*`json:"namespaceSelector,omitempty" protobuf:"bytes,1,opt,name=namespaceSelector"`*/
    public ж<metav1.LabelSelector> ObjectSelector; /*`json:"objectSelector,omitempty" protobuf:"bytes,2,opt,name=objectSelector"`*/
    public slice<NamedRuleWithOperations> ResourceRules; /*`json:"resourceRules,omitempty" protobuf:"bytes,3,rep,name=resourceRules"`*/
    public slice<NamedRuleWithOperations> ExcludeResourceRules; /*`json:"excludeResourceRules,omitempty" protobuf:"bytes,4,rep,name=excludeResourceRules"`*/
    public ж<MatchPolicyType> MatchPolicy; /*`json:"matchPolicy,omitempty" protobuf:"bytes,7,opt,name=matchPolicy,casttype=MatchPolicyType"`*/
}

partial struct ValidationAction /*@string*/;

public static readonly ValidationAction Deny = "Deny"u8;
public static readonly ValidationAction Warn = "Warn"u8;
public static readonly ValidationAction Audit = "Audit"u8;

partial struct NamedRuleWithOperations {
    public slice<@string> ResourceNames; /*`json:"resourceNames,omitempty" protobuf:"bytes,1,rep,name=resourceNames"`*/
    /*embed*/ public RuleWithOperations RuleWithOperations; /*`json:"" protobuf:"bytes,2,opt,name=ruleWithOperations"`*/
}

partial struct ValidatingWebhookConfiguration {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ValidatingWebhook> Webhooks; /*`json:"webhooks,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,2,rep,name=Webhooks"`*/
}

partial struct ValidatingWebhookConfigurationList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ValidatingWebhookConfiguration> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct MutatingWebhookConfiguration {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<MutatingWebhook> Webhooks; /*`json:"webhooks,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,2,rep,name=Webhooks"`*/
}

partial struct MutatingWebhookConfigurationList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<MutatingWebhookConfiguration> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ValidatingWebhook {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public WebhookClientConfig ClientConfig; /*`json:"clientConfig" protobuf:"bytes,2,opt,name=clientConfig"`*/
    public slice<RuleWithOperations> Rules; /*`json:"rules,omitempty" protobuf:"bytes,3,rep,name=rules"`*/
    public ж<FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty" protobuf:"bytes,4,opt,name=failurePolicy,casttype=FailurePolicyType"`*/
    public ж<MatchPolicyType> MatchPolicy; /*`json:"matchPolicy,omitempty" protobuf:"bytes,9,opt,name=matchPolicy,casttype=MatchPolicyType"`*/
    public ж<metav1.LabelSelector> NamespaceSelector; /*`json:"namespaceSelector,omitempty" protobuf:"bytes,5,opt,name=namespaceSelector"`*/
    public ж<metav1.LabelSelector> ObjectSelector; /*`json:"objectSelector,omitempty" protobuf:"bytes,10,opt,name=objectSelector"`*/
    public ж<SideEffectClass> SideEffects; /*`json:"sideEffects" protobuf:"bytes,6,opt,name=sideEffects,casttype=SideEffectClass"`*/
    public ж<int32> TimeoutSeconds; /*`json:"timeoutSeconds,omitempty" protobuf:"varint,7,opt,name=timeoutSeconds"`*/
    public slice<@string> AdmissionReviewVersions; /*`json:"admissionReviewVersions" protobuf:"bytes,8,rep,name=admissionReviewVersions"`*/
    public slice<MatchCondition> MatchConditions; /*`json:"matchConditions,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,11,opt,name=matchConditions"`*/
}

partial struct MutatingWebhook {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public WebhookClientConfig ClientConfig; /*`json:"clientConfig" protobuf:"bytes,2,opt,name=clientConfig"`*/
    public slice<RuleWithOperations> Rules; /*`json:"rules,omitempty" protobuf:"bytes,3,rep,name=rules"`*/
    public ж<FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty" protobuf:"bytes,4,opt,name=failurePolicy,casttype=FailurePolicyType"`*/
    public ж<MatchPolicyType> MatchPolicy; /*`json:"matchPolicy,omitempty" protobuf:"bytes,9,opt,name=matchPolicy,casttype=MatchPolicyType"`*/
    public ж<metav1.LabelSelector> NamespaceSelector; /*`json:"namespaceSelector,omitempty" protobuf:"bytes,5,opt,name=namespaceSelector"`*/
    public ж<metav1.LabelSelector> ObjectSelector; /*`json:"objectSelector,omitempty" protobuf:"bytes,11,opt,name=objectSelector"`*/
    public ж<SideEffectClass> SideEffects; /*`json:"sideEffects" protobuf:"bytes,6,opt,name=sideEffects,casttype=SideEffectClass"`*/
    public ж<int32> TimeoutSeconds; /*`json:"timeoutSeconds,omitempty" protobuf:"varint,7,opt,name=timeoutSeconds"`*/
    public slice<@string> AdmissionReviewVersions; /*`json:"admissionReviewVersions" protobuf:"bytes,8,rep,name=admissionReviewVersions"`*/
    public ж<ReinvocationPolicyType> ReinvocationPolicy; /*`json:"reinvocationPolicy,omitempty" protobuf:"bytes,10,opt,name=reinvocationPolicy,casttype=ReinvocationPolicyType"`*/
    public slice<MatchCondition> MatchConditions; /*`json:"matchConditions,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,12,opt,name=matchConditions"`*/
}

partial struct MutatingAdmissionPolicy {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public MutatingAdmissionPolicySpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct MutatingAdmissionPolicyList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<MutatingAdmissionPolicy> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct MutatingAdmissionPolicySpec {
    public ж<ParamKind> ParamKind; /*`json:"paramKind,omitempty" protobuf:"bytes,1,rep,name=paramKind"`*/
    public ж<MatchResources> MatchConstraints; /*`json:"matchConstraints,omitempty" protobuf:"bytes,2,rep,name=matchConstraints"`*/
    public slice<Variable> Variables; /*`json:"variables,omitempty" protobuf:"bytes,3,rep,name=variables"`*/
    public slice<Mutation> Mutations; /*`json:"mutations,omitempty" protobuf:"bytes,4,rep,name=mutations"`*/
    public ж<FailurePolicyType> FailurePolicy; /*`json:"failurePolicy,omitempty" protobuf:"bytes,5,opt,name=failurePolicy,casttype=FailurePolicyType"`*/
    public slice<MatchCondition> MatchConditions; /*`json:"matchConditions,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,6,rep,name=matchConditions"`*/
    public ReinvocationPolicyType ReinvocationPolicy; /*`json:"reinvocationPolicy,omitempty" protobuf:"bytes,7,opt,name=reinvocationPolicy,casttype=ReinvocationPolicyType"`*/
}

partial struct Mutation {
    public PatchType PatchType; /*`json:"patchType" protobuf:"bytes,2,opt,name=patchType,casttype=PatchType"`*/
    public ж<ApplyConfiguration> ApplyConfiguration; /*`json:"applyConfiguration,omitempty" protobuf:"bytes,3,opt,name=applyConfiguration"`*/
    public ж<JSONPatch> JSONPatch; /*`json:"jsonPatch,omitempty" protobuf:"bytes,4,opt,name=jsonPatch"`*/
}

partial struct PatchType /*@string*/;

public static readonly PatchType PatchTypeApplyConfiguration = "ApplyConfiguration"u8;
public static readonly PatchType PatchTypeJSONPatch = "JSONPatch"u8;

partial struct ApplyConfiguration {
    public @string Expression; /*`json:"expression,omitempty" protobuf:"bytes,1,opt,name=expression"`*/
}

partial struct JSONPatch {
    public @string Expression; /*`json:"expression,omitempty" protobuf:"bytes,1,opt,name=expression"`*/
}

partial struct MutatingAdmissionPolicyBinding {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public MutatingAdmissionPolicyBindingSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct MutatingAdmissionPolicyBindingList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<MutatingAdmissionPolicyBinding> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct MutatingAdmissionPolicyBindingSpec {
    public @string PolicyName; /*`json:"policyName,omitempty" protobuf:"bytes,1,rep,name=policyName"`*/
    public ж<ParamRef> ParamRef; /*`json:"paramRef,omitempty" protobuf:"bytes,2,rep,name=paramRef"`*/
    public ж<MatchResources> MatchResources; /*`json:"matchResources,omitempty" protobuf:"bytes,3,rep,name=matchResources"`*/
}

partial struct ReinvocationPolicyType /*@string*/;

public static readonly ReinvocationPolicyType NeverReinvocationPolicy = "Never"u8;
public static readonly ReinvocationPolicyType IfNeededReinvocationPolicy = "IfNeeded"u8;

partial struct RuleWithOperations {
    public slice<OperationType> Operations; /*`json:"operations,omitempty" protobuf:"bytes,1,rep,name=operations,casttype=OperationType"`*/
    /*embed*/ public Rule Rule; /*`json:"" protobuf:"bytes,2,opt,name=rule"`*/
}

partial struct OperationType /*@string*/;

public static readonly OperationType OperationAll = "*"u8;
public static readonly OperationType Create = "CREATE"u8;
public static readonly OperationType Update = "UPDATE"u8;
public static readonly OperationType Delete = "DELETE"u8;
public static readonly OperationType Connect = "CONNECT"u8;

partial struct WebhookClientConfig {
    public ж<@string> URL; /*`json:"url,omitempty" protobuf:"bytes,3,opt,name=url"`*/
    public ж<ServiceReference> Service; /*`json:"service,omitempty" protobuf:"bytes,1,opt,name=service"`*/
    public slice<byte> CABundle; /*`json:"caBundle,omitempty" protobuf:"bytes,2,opt,name=caBundle"`*/
}

partial struct ServiceReference {
    public @string Namespace; /*`json:"namespace" protobuf:"bytes,1,opt,name=namespace"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,2,opt,name=name"`*/
    public ж<@string> Path; /*`json:"path,omitempty" protobuf:"bytes,3,opt,name=path"`*/
    public ж<int32> Port; /*`json:"port,omitempty" protobuf:"varint,4,opt,name=port"`*/
}

partial struct MatchCondition {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Expression; /*`json:"expression" protobuf:"bytes,2,opt,name=expression"`*/
}

} // end v1_package
