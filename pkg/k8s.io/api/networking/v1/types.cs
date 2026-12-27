/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.api.networking;

using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg.util;

partial class v1_package {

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
    public ж<IngressBackend> DefaultBackend; /*`json:"defaultBackend,omitempty" protobuf:"bytes,1,opt,name=defaultBackend"`*/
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
    public ж<PathType> PathType; /*`json:"pathType" protobuf:"bytes,3,opt,name=pathType"`*/
    public IngressBackend Backend; /*`json:"backend" protobuf:"bytes,2,opt,name=backend"`*/
}

partial struct IngressBackend {
    public ж<IngressServiceBackend> Service; /*`json:"service,omitempty" protobuf:"bytes,4,opt,name=service"`*/
    public ж<v1.TypedLocalObjectReference> Resource; /*`json:"resource,omitempty" protobuf:"bytes,3,opt,name=resource"`*/
}

partial struct IngressServiceBackend {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ServiceBackendPort Port; /*`json:"port,omitempty" protobuf:"bytes,2,opt,name=port"`*/
}

partial struct ServiceBackendPort {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public int32 Number; /*`json:"number,omitempty" protobuf:"bytes,2,opt,name=number"`*/
}

partial struct IngressClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public IngressClassSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct IngressClassSpec {
    public @string Controller; /*`json:"controller,omitempty" protobuf:"bytes,1,opt,name=controller"`*/
    public ж<IngressClassParametersReference> Parameters; /*`json:"parameters,omitempty" protobuf:"bytes,2,opt,name=parameters"`*/
}

public static readonly @string IngressClassParametersReferenceScopeNamespace = "Namespace"u8;
public static readonly @string IngressClassParametersReferenceScopeCluster = "Cluster"u8;

partial struct IngressClassParametersReference {
    public ж<@string> APIGroup; /*`json:"apiGroup,omitempty" protobuf:"bytes,1,opt,name=aPIGroup"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
    public ж<@string> Scope; /*`json:"scope" protobuf:"bytes,4,opt,name=scope"`*/
    public ж<@string> Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,5,opt,name=namespace"`*/
}

partial struct IngressClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<IngressClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct IPAddress {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public IPAddressSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct IPAddressSpec {
    public ж<ParentReference> ParentRef; /*`json:"parentRef,omitempty" protobuf:"bytes,1,opt,name=parentRef"`*/
}

partial struct ParentReference {
    public @string Group; /*`json:"group,omitempty" protobuf:"bytes,1,opt,name=group"`*/
    public @string Resource; /*`json:"resource,omitempty" protobuf:"bytes,2,opt,name=resource"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,3,opt,name=namespace"`*/
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,4,opt,name=name"`*/
}

partial struct IPAddressList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<IPAddress> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ServiceCIDR {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ServiceCIDRSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ServiceCIDRStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ServiceCIDRSpec {
    public slice<@string> CIDRs; /*`json:"cidrs,omitempty" protobuf:"bytes,1,opt,name=cidrs"`*/
}

public static readonly @string ServiceCIDRConditionReady = "Ready"u8;
public static readonly @string ServiceCIDRReasonTerminating = "Terminating"u8;

partial struct ServiceCIDRStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
}

partial struct ServiceCIDRList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ServiceCIDR> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1_package
