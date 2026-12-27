/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.api.extensions;

using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg.util;

partial class v1beta1_package {

partial struct ScaleSpec {
    public int32 Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
}

partial struct ScaleStatus {
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,1,opt,name=replicas"`*/
    public map<@string, @string> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,rep,name=selector"`*/
    public @string TargetSelector; /*`json:"targetSelector,omitempty" protobuf:"bytes,3,opt,name=targetSelector"`*/
}

partial struct Scale {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ScaleSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ScaleStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct Deployment {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public DeploymentSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public DeploymentStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct DeploymentSpec {
    public ж<int32> Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template" protobuf:"bytes,3,opt,name=template"`*/
    public DeploymentStrategy Strategy; /*`json:"strategy,omitempty" patchStrategy:"retainKeys" protobuf:"bytes,4,opt,name=strategy"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,5,opt,name=minReadySeconds"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty" protobuf:"varint,6,opt,name=revisionHistoryLimit"`*/
    public bool Paused; /*`json:"paused,omitempty" protobuf:"varint,7,opt,name=paused"`*/
    public ж<RollbackConfig> RollbackTo; /*`json:"rollbackTo,omitempty" protobuf:"bytes,8,opt,name=rollbackTo"`*/
    public ж<int32> ProgressDeadlineSeconds; /*`json:"progressDeadlineSeconds,omitempty" protobuf:"varint,9,opt,name=progressDeadlineSeconds"`*/
}

partial struct DeploymentRollback {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public map<@string, @string> UpdatedAnnotations; /*`json:"updatedAnnotations,omitempty" protobuf:"bytes,2,rep,name=updatedAnnotations"`*/
    public RollbackConfig RollbackTo; /*`json:"rollbackTo" protobuf:"bytes,3,opt,name=rollbackTo"`*/
}

partial struct RollbackConfig {
    public int64 Revision; /*`json:"revision,omitempty" protobuf:"varint,1,opt,name=revision"`*/
}

public static readonly @string DefaultDeploymentUniqueLabelKey = "pod-template-hash"u8;

partial struct DeploymentStrategy {
    public DeploymentStrategyType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type,casttype=DeploymentStrategyType"`*/
    public ж<RollingUpdateDeployment> RollingUpdate; /*`json:"rollingUpdate,omitempty" protobuf:"bytes,2,opt,name=rollingUpdate"`*/
}

partial struct DeploymentStrategyType /*@string*/;

public static readonly DeploymentStrategyType RecreateDeploymentStrategyType = "Recreate"u8;
public static readonly DeploymentStrategyType RollingUpdateDeploymentStrategyType = "RollingUpdate"u8;

partial struct RollingUpdateDeployment {
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty" protobuf:"bytes,1,opt,name=maxUnavailable"`*/
    public ж<intstr.IntOrString> MaxSurge; /*`json:"maxSurge,omitempty" protobuf:"bytes,2,opt,name=maxSurge"`*/
}

partial struct DeploymentStatus {
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public int32 Replicas; /*`json:"replicas,omitempty" protobuf:"varint,2,opt,name=replicas"`*/
    public int32 UpdatedReplicas; /*`json:"updatedReplicas,omitempty" protobuf:"varint,3,opt,name=updatedReplicas"`*/
    public int32 ReadyReplicas; /*`json:"readyReplicas,omitempty" protobuf:"varint,7,opt,name=readyReplicas"`*/
    public int32 AvailableReplicas; /*`json:"availableReplicas,omitempty" protobuf:"varint,4,opt,name=availableReplicas"`*/
    public int32 UnavailableReplicas; /*`json:"unavailableReplicas,omitempty" protobuf:"varint,5,opt,name=unavailableReplicas"`*/
    public ж<int32> TerminatingReplicas; /*`json:"terminatingReplicas,omitempty" protobuf:"varint,9,opt,name=terminatingReplicas"`*/
    public slice<DeploymentCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,6,rep,name=conditions"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty" protobuf:"varint,8,opt,name=collisionCount"`*/
}

partial struct DeploymentConditionType /*@string*/;

public static readonly DeploymentConditionType DeploymentAvailable = "Available"u8;
public static readonly DeploymentConditionType DeploymentProgressing = "Progressing"u8;
public static readonly DeploymentConditionType DeploymentReplicaFailure = "ReplicaFailure"u8;

partial struct DeploymentCondition {
    public DeploymentConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=DeploymentConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastUpdateTime; /*`json:"lastUpdateTime,omitempty" protobuf:"bytes,6,opt,name=lastUpdateTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,7,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct DeploymentList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Deployment> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct DaemonSetUpdateStrategy {
    public DaemonSetUpdateStrategyType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type"`*/
    public ж<RollingUpdateDaemonSet> RollingUpdate; /*`json:"rollingUpdate,omitempty" protobuf:"bytes,2,opt,name=rollingUpdate"`*/
}

partial struct DaemonSetUpdateStrategyType /*@string*/;

public static readonly DaemonSetUpdateStrategyType RollingUpdateDaemonSetStrategyType = "RollingUpdate"u8;
public static readonly DaemonSetUpdateStrategyType OnDeleteDaemonSetStrategyType = "OnDelete"u8;

partial struct RollingUpdateDaemonSet {
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty" protobuf:"bytes,1,opt,name=maxUnavailable"`*/
    public ж<intstr.IntOrString> MaxSurge; /*`json:"maxSurge,omitempty" protobuf:"bytes,2,opt,name=maxSurge"`*/
}

partial struct DaemonSetSpec {
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,1,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template" protobuf:"bytes,2,opt,name=template"`*/
    public DaemonSetUpdateStrategy UpdateStrategy; /*`json:"updateStrategy,omitempty" protobuf:"bytes,3,opt,name=updateStrategy"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,4,opt,name=minReadySeconds"`*/
    public int64 TemplateGeneration; /*`json:"templateGeneration,omitempty" protobuf:"varint,5,opt,name=templateGeneration"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty" protobuf:"varint,6,opt,name=revisionHistoryLimit"`*/
}

partial struct DaemonSetStatus {
    public int32 CurrentNumberScheduled; /*`json:"currentNumberScheduled" protobuf:"varint,1,opt,name=currentNumberScheduled"`*/
    public int32 NumberMisscheduled; /*`json:"numberMisscheduled" protobuf:"varint,2,opt,name=numberMisscheduled"`*/
    public int32 DesiredNumberScheduled; /*`json:"desiredNumberScheduled" protobuf:"varint,3,opt,name=desiredNumberScheduled"`*/
    public int32 NumberReady; /*`json:"numberReady" protobuf:"varint,4,opt,name=numberReady"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,5,opt,name=observedGeneration"`*/
    public int32 UpdatedNumberScheduled; /*`json:"updatedNumberScheduled,omitempty" protobuf:"varint,6,opt,name=updatedNumberScheduled"`*/
    public int32 NumberAvailable; /*`json:"numberAvailable,omitempty" protobuf:"varint,7,opt,name=numberAvailable"`*/
    public int32 NumberUnavailable; /*`json:"numberUnavailable,omitempty" protobuf:"varint,8,opt,name=numberUnavailable"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty" protobuf:"varint,9,opt,name=collisionCount"`*/
    public slice<DaemonSetCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,10,rep,name=conditions"`*/
}

partial struct DaemonSetConditionType /*@string*/;

partial struct DaemonSetCondition {
    public DaemonSetConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=DaemonSetConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct DaemonSet {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public DaemonSetSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public DaemonSetStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

public static readonly @string DaemonSetTemplateGenerationKey = "pod-template-generation"u8;
public static readonly @string DefaultDaemonSetUniqueLabelKey = "controller-revision-hash";

partial struct DaemonSetList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<DaemonSet> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Ingress {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public IngressSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public IngressStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct IngressList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Ingress> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct IngressSpec {
    public ж<@string> IngressClassName; /*`json:"ingressClassName,omitempty" protobuf:"bytes,4,opt,name=ingressClassName"`*/
    public ж<IngressBackend> Backend; /*`json:"backend,omitempty" protobuf:"bytes,1,opt,name=backend"`*/
    public slice<IngressTLS> TLS; /*`json:"tls,omitempty" protobuf:"bytes,2,rep,name=tls"`*/
    public slice<IngressRule> Rules; /*`json:"rules,omitempty" protobuf:"bytes,3,rep,name=rules"`*/
}

partial struct IngressTLS {
    public slice<@string> Hosts; /*`json:"hosts,omitempty" protobuf:"bytes,1,rep,name=hosts"`*/
    public @string SecretName; /*`json:"secretName,omitempty" protobuf:"bytes,2,opt,name=secretName"`*/
}

partial struct IngressStatus {
    public IngressLoadBalancerStatus LoadBalancer; /*`json:"loadBalancer,omitempty" protobuf:"bytes,1,opt,name=loadBalancer"`*/
}

partial struct IngressLoadBalancerStatus {
    public slice<IngressLoadBalancerIngress> Ingress; /*`json:"ingress,omitempty" protobuf:"bytes,1,rep,name=ingress"`*/
}

partial struct IngressLoadBalancerIngress {
    public @string IP; /*`json:"ip,omitempty" protobuf:"bytes,1,opt,name=ip"`*/
    public @string Hostname; /*`json:"hostname,omitempty" protobuf:"bytes,2,opt,name=hostname"`*/
    public slice<IngressPortStatus> Ports; /*`json:"ports,omitempty" protobuf:"bytes,4,rep,name=ports"`*/
}

partial struct IngressPortStatus {
    public int32 Port; /*`json:"port" protobuf:"varint,1,opt,name=port"`*/
    public v1.Protocol Protocol; /*`json:"protocol" protobuf:"bytes,2,opt,name=protocol,casttype=Protocol"`*/
    public ж<@string> Error; /*`json:"error,omitempty" protobuf:"bytes,3,opt,name=error"`*/
}

partial struct IngressRule {
    public @string Host; /*`json:"host,omitempty" protobuf:"bytes,1,opt,name=host"`*/
    /*embed*/ public IngressRuleValue IngressRuleValue; /*`json:"" protobuf:"bytes,2,opt,name=ingressRuleValue"`*/
}

partial struct IngressRuleValue {
    public ж<HTTPIngressRuleValue> HTTP; /*`json:"http,omitempty" protobuf:"bytes,1,opt,name=http"`*/
}

partial struct HTTPIngressRuleValue {
    public slice<HTTPIngressPath> Paths; /*`json:"paths" protobuf:"bytes,1,rep,name=paths"`*/
}

partial struct PathType /*@string*/;

public static readonly PathType PathTypeExact = "Exact"u8;
public static readonly PathType PathTypePrefix = "Prefix"u8;
public static readonly PathType PathTypeImplementationSpecific = "ImplementationSpecific"u8;

partial struct HTTPIngressPath {
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,1,opt,name=path"`*/
    public ж<PathType> PathType; /*`json:"pathType,omitempty" protobuf:"bytes,3,opt,name=pathType"`*/
    public IngressBackend Backend; /*`json:"backend" protobuf:"bytes,2,opt,name=backend"`*/
}

partial struct IngressBackend {
    public @string ServiceName; /*`json:"serviceName,omitempty" protobuf:"bytes,1,opt,name=serviceName"`*/
    public intstr.IntOrString ServicePort; /*`json:"servicePort,omitempty" protobuf:"bytes,2,opt,name=servicePort"`*/
    public ж<v1.TypedLocalObjectReference> Resource; /*`json:"resource,omitempty" protobuf:"bytes,3,opt,name=resource"`*/
}

partial struct ReplicaSet {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ReplicaSetSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ReplicaSetStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ReplicaSetList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ReplicaSet> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ReplicaSetSpec {
    public ж<int32> Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,4,opt,name=minReadySeconds"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template,omitempty" protobuf:"bytes,3,opt,name=template"`*/
}

partial struct ReplicaSetStatus {
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,1,opt,name=replicas"`*/
    public int32 FullyLabeledReplicas; /*`json:"fullyLabeledReplicas,omitempty" protobuf:"varint,2,opt,name=fullyLabeledReplicas"`*/
    public int32 ReadyReplicas; /*`json:"readyReplicas,omitempty" protobuf:"varint,4,opt,name=readyReplicas"`*/
    public int32 AvailableReplicas; /*`json:"availableReplicas,omitempty" protobuf:"varint,5,opt,name=availableReplicas"`*/
    public ж<int32> TerminatingReplicas; /*`json:"terminatingReplicas,omitempty" protobuf:"varint,7,opt,name=terminatingReplicas"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,3,opt,name=observedGeneration"`*/
    public slice<ReplicaSetCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,6,rep,name=conditions"`*/
}

partial struct ReplicaSetConditionType /*@string*/;

public static readonly ReplicaSetConditionType ReplicaSetReplicaFailure = "ReplicaFailure"u8;

partial struct ReplicaSetCondition {
    public ReplicaSetConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=ReplicaSetConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct NetworkPolicy {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public NetworkPolicySpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct PolicyType /*@string*/;

public static readonly PolicyType PolicyTypeIngress = "Ingress"u8;
public static readonly PolicyType PolicyTypeEgress = "Egress"u8;

partial struct NetworkPolicySpec {
    public metav1.LabelSelector PodSelector; /*`json:"podSelector" protobuf:"bytes,1,opt,name=podSelector"`*/
    public slice<NetworkPolicyIngressRule> Ingress; /*`json:"ingress,omitempty" protobuf:"bytes,2,rep,name=ingress"`*/
    public slice<NetworkPolicyEgressRule> Egress; /*`json:"egress,omitempty" protobuf:"bytes,3,rep,name=egress"`*/
    public slice<PolicyType> PolicyTypes; /*`json:"policyTypes,omitempty" protobuf:"bytes,4,rep,name=policyTypes,casttype=PolicyType"`*/
}

partial struct NetworkPolicyIngressRule {
    public slice<NetworkPolicyPort> Ports; /*`json:"ports,omitempty" protobuf:"bytes,1,rep,name=ports"`*/
    public slice<NetworkPolicyPeer> From; /*`json:"from,omitempty" protobuf:"bytes,2,rep,name=from"`*/
}

partial struct NetworkPolicyEgressRule {
    public slice<NetworkPolicyPort> Ports; /*`json:"ports,omitempty" protobuf:"bytes,1,rep,name=ports"`*/
    public slice<NetworkPolicyPeer> To; /*`json:"to,omitempty" protobuf:"bytes,2,rep,name=to"`*/
}

partial struct NetworkPolicyPort {
    public ж<v1.Protocol> Protocol; /*`json:"protocol,omitempty" protobuf:"bytes,1,opt,name=protocol,casttype=k8s.io/api/core/v1.Protocol"`*/
    public ж<intstr.IntOrString> Port; /*`json:"port,omitempty" protobuf:"bytes,2,opt,name=port"`*/
    public ж<int32> EndPort; /*`json:"endPort,omitempty" protobuf:"bytes,3,opt,name=endPort"`*/
}

partial struct IPBlock {
    public @string CIDR; /*`json:"cidr" protobuf:"bytes,1,name=cidr"`*/
    public slice<@string> Except; /*`json:"except,omitempty" protobuf:"bytes,2,rep,name=except"`*/
}

partial struct NetworkPolicyPeer {
    public ж<metav1.LabelSelector> PodSelector; /*`json:"podSelector,omitempty" protobuf:"bytes,1,opt,name=podSelector"`*/
    public ж<metav1.LabelSelector> NamespaceSelector; /*`json:"namespaceSelector,omitempty" protobuf:"bytes,2,opt,name=namespaceSelector"`*/
    public ж<IPBlock> IPBlock; /*`json:"ipBlock,omitempty" protobuf:"bytes,3,rep,name=ipBlock"`*/
}

partial struct NetworkPolicyList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<NetworkPolicy> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1beta1_package
