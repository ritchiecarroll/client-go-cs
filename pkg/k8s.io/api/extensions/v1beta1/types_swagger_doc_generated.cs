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

namespace go.k8s.io.api.extensions;

partial class v1beta1_package {

internal static map<@string, @string> map_DaemonSet = new map<@string, @string>{
    [""] = "DEPRECATED - This group version of DaemonSet is deprecated by apps/v1beta2/DaemonSet. See the release notes for more information. DaemonSet represents the configuration of a daemon set.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "The desired behavior of this daemon set. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "The current status of this daemon set. This data may be out of date by some window of time. Populated by the system. Read-only. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonSet _) {
    return map_DaemonSet;
}

[GoLazy] partial class lazyᴛmap_DaemonSetCondition { internal static map<@string, @string> map_DaemonSetCondition = new map<@string, @string>{
    [""] = "DaemonSetCondition describes the state of a DaemonSet at a certain point.",
    ["type"] = "Type of DaemonSet condition.",
    ["status"] = "Status of the condition, one of True, False, Unknown.",
    ["lastTransitionTime"] = "Last time the condition transitioned from one status to another.",
    ["reason"] = "The reason for the condition's last transition.",
    ["message"] = "A human readable message indicating details about the transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonSetCondition _) {
    return map_DaemonSetCondition;
}

internal static map<@string, @string> map_DaemonSetList = new map<@string, @string>{
    [""] = "DaemonSetList is a collection of daemon sets.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "A list of daemon sets."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonSetList _) {
    return map_DaemonSetList;
}

[GoLazy] partial class lazyᴛmap_DaemonSetSpec { internal static map<@string, @string> map_DaemonSetSpec = new map<@string, @string>{
    [""] = "DaemonSetSpec is the specification of a daemon set.",
    ["selector"] = "A label query over pods that are managed by the daemon set. Must match in order to be controlled. If empty, defaulted to labels on Pod template. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/#label-selectors",
    ["template"] = "An object that describes the pod that will be created. The DaemonSet will create exactly one copy of this pod on every node that matches the template's node selector (or on every node if no node selector is specified). More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicationcontroller#pod-template",
    ["updateStrategy"] = "An update strategy to replace existing DaemonSet pods with new pods.",
    ["minReadySeconds"] = "The minimum number of seconds for which a newly created DaemonSet pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready).",
    ["templateGeneration"] = "DEPRECATED. A sequence number representing a specific generation of the template. Populated by the system. It can be set only during the creation.",
    ["revisionHistoryLimit"] = "The number of old history to retain to allow rollback. This is a pointer to distinguish between explicit zero and not specified. Defaults to 10."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonSetSpec _) {
    return map_DaemonSetSpec;
}

[GoLazy] partial class lazyᴛmap_DaemonSetStatus { internal static map<@string, @string> map_DaemonSetStatus = new map<@string, @string>{
    [""] = "DaemonSetStatus represents the current status of a daemon set.",
    ["currentNumberScheduled"] = "The number of nodes that are running at least 1 daemon pod and are supposed to run the daemon pod. More info: https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/",
    ["numberMisscheduled"] = "The number of nodes that are running the daemon pod, but are not supposed to run the daemon pod. More info: https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/",
    ["desiredNumberScheduled"] = "The total number of nodes that should be running the daemon pod (including nodes correctly running the daemon pod). More info: https://kubernetes.io/docs/concepts/workloads/controllers/daemonset/",
    ["numberReady"] = "The number of nodes that should be running the daemon pod and have one or more of the daemon pod running and ready.",
    ["observedGeneration"] = "The most recent generation observed by the daemon set controller.",
    ["updatedNumberScheduled"] = "The total number of nodes that are running updated daemon pod",
    ["numberAvailable"] = "The number of nodes that should be running the daemon pod and have one or more of the daemon pod running and available (ready for at least spec.minReadySeconds)",
    ["numberUnavailable"] = "The number of nodes that should be running the daemon pod and have none of the daemon pod running and available (ready for at least spec.minReadySeconds)",
    ["collisionCount"] = "Count of hash collisions for the DaemonSet. The DaemonSet controller uses this field as a collision avoidance mechanism when it needs to create the name for the newest ControllerRevision.",
    ["conditions"] = "Represents the latest available observations of a DaemonSet's current state."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonSetStatus _) {
    return map_DaemonSetStatus;
}

internal static map<@string, @string> map_DaemonSetUpdateStrategy = new map<@string, @string>{
    [""] = "DaemonSetUpdateStrategy indicates the strategy that the DaemonSet controller will use to perform updates. It includes any additional parameters necessary to perform the update for the indicated strategy.",
    ["type"] = "Type of daemon set update. Can be \"RollingUpdate\" or \"OnDelete\". Default is OnDelete.",
    ["rollingUpdate"] = "Rolling update config params. Present only if type = \"RollingUpdate\"."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonSetUpdateStrategy _) {
    return map_DaemonSetUpdateStrategy;
}

internal static map<@string, @string> map_Deployment = new map<@string, @string>{
    [""] = "DEPRECATED - This group version of Deployment is deprecated by apps/v1beta2/Deployment. See the release notes for more information. Deployment enables declarative updates for Pods and ReplicaSets.",
    ["metadata"] = "Standard object metadata.",
    ["spec"] = "Specification of the desired behavior of the Deployment.",
    ["status"] = "Most recently observed status of the Deployment."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Deployment _) {
    return map_Deployment;
}

[GoLazy] partial class lazyᴛmap_DeploymentCondition { internal static map<@string, @string> map_DeploymentCondition = new map<@string, @string>{
    [""] = "DeploymentCondition describes the state of a deployment at a certain point.",
    ["type"] = "Type of deployment condition.",
    ["status"] = "Status of the condition, one of True, False, Unknown.",
    ["lastUpdateTime"] = "The last time this condition was updated.",
    ["lastTransitionTime"] = "Last time the condition transitioned from one status to another.",
    ["reason"] = "The reason for the condition's last transition.",
    ["message"] = "A human readable message indicating details about the transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DeploymentCondition _) {
    return map_DeploymentCondition;
}

internal static map<@string, @string> map_DeploymentList = new map<@string, @string>{
    [""] = "DeploymentList is a list of Deployments.",
    ["metadata"] = "Standard list metadata.",
    ["items"] = "Items is the list of Deployments."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DeploymentList _) {
    return map_DeploymentList;
}

internal static map<@string, @string> map_DeploymentRollback = new map<@string, @string>{
    [""] = "DEPRECATED. DeploymentRollback stores the information required to rollback a deployment.",
    ["name"] = "Required: This must match the Name of a deployment.",
    ["updatedAnnotations"] = "The annotations to be updated to a deployment",
    ["rollbackTo"] = "The config of this deployment rollback."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DeploymentRollback _) {
    return map_DeploymentRollback;
}

[GoLazy] partial class lazyᴛmap_DeploymentSpec { internal static map<@string, @string> map_DeploymentSpec = new map<@string, @string>{
    [""] = "DeploymentSpec is the specification of the desired behavior of the Deployment.",
    ["replicas"] = "Number of desired pods. This is a pointer to distinguish between explicit zero and not specified. Defaults to 1.",
    ["selector"] = "Label selector for pods. Existing ReplicaSets whose pods are selected by this will be the ones affected by this deployment.",
    ["template"] = "Template describes the pods that will be created.",
    ["strategy"] = "The deployment strategy to use to replace existing pods with new ones.",
    ["minReadySeconds"] = "Minimum number of seconds for which a newly created pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready)",
    ["revisionHistoryLimit"] = "The number of old ReplicaSets to retain to allow rollback. This is a pointer to distinguish between explicit zero and not specified. This is set to the max value of int32 (i.e. 2147483647) by default, which means \"retaining all old ReplicaSets\".",
    ["paused"] = "Indicates that the deployment is paused and will not be processed by the deployment controller.",
    ["rollbackTo"] = "DEPRECATED. The config this deployment is rolling back to. Will be cleared after rollback is done.",
    ["progressDeadlineSeconds"] = "The maximum time in seconds for a deployment to make progress before it is considered to be failed. The deployment controller will continue to process failed deployments and a condition with a ProgressDeadlineExceeded reason will be surfaced in the deployment status. Note that progress will not be estimated during the time a deployment is paused. This is set to the max value of int32 (i.e. 2147483647) by default, which means \"no deadline\"."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DeploymentSpec _) {
    return map_DeploymentSpec;
}

[GoLazy] partial class lazyᴛmap_DeploymentStatus { internal static map<@string, @string> map_DeploymentStatus = new map<@string, @string>{
    [""] = "DeploymentStatus is the most recently observed status of the Deployment.",
    ["observedGeneration"] = "The generation observed by the deployment controller.",
    ["replicas"] = "Total number of non-terminating pods targeted by this deployment (their labels match the selector).",
    ["updatedReplicas"] = "Total number of non-terminating pods targeted by this deployment that have the desired template spec.",
    ["readyReplicas"] = "Total number of non-terminating pods targeted by this Deployment with a Ready Condition.",
    ["availableReplicas"] = "Total number of available non-terminating pods (ready for at least minReadySeconds) targeted by this deployment.",
    ["unavailableReplicas"] = "Total number of unavailable pods targeted by this deployment. This is the total number of pods that are still required for the deployment to have 100% available capacity. They may either be pods that are running but not yet available or pods that still have not been created.",
    ["terminatingReplicas"] = "Total number of terminating pods targeted by this deployment. Terminating pods have a non-null .metadata.deletionTimestamp and have not yet reached the Failed or Succeeded .status.phase.\n\nThis is a beta field and requires enabling DeploymentReplicaSetTerminatingReplicas feature (enabled by default).",
    ["conditions"] = "Represents the latest available observations of a deployment's current state.",
    ["collisionCount"] = "Count of hash collisions for the Deployment. The Deployment controller uses this field as a collision avoidance mechanism when it needs to create the name for the newest ReplicaSet."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DeploymentStatus _) {
    return map_DeploymentStatus;
}

internal static map<@string, @string> map_DeploymentStrategy = new map<@string, @string>{
    [""] = "DeploymentStrategy describes how to replace existing pods with new ones.",
    ["type"] = "Type of deployment. Can be \"Recreate\" or \"RollingUpdate\". Default is RollingUpdate.",
    ["rollingUpdate"] = "Rolling update config params. Present only if DeploymentStrategyType = RollingUpdate."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DeploymentStrategy _) {
    return map_DeploymentStrategy;
}

internal static map<@string, @string> map_HTTPIngressPath = new map<@string, @string>{
    [""] = "HTTPIngressPath associates a path with a backend. Incoming urls matching the path are forwarded to the backend.",
    ["path"] = "Path is matched against the path of an incoming request. Currently it can contain characters disallowed from the conventional \"path\" part of a URL as defined by RFC 3986. Paths must begin with a '/'. When unspecified, all paths from incoming requests are matched.",
    ["pathType"] = "PathType determines the interpretation of the Path matching. PathType can be one of the following values: * Exact: Matches the URL path exactly. * Prefix: Matches based on a URL path prefix split by '/'. Matching is\n  done on a path element by element basis. A path element refers is the\n  list of labels in the path split by the '/' separator. A request is a\n  match for path p if every p is an element-wise prefix of p of the\n  request path. Note that if the last element of the path is a substring\n  of the last element in request path, it is not a match (e.g. /foo/bar\n  matches /foo/bar/baz, but does not match /foo/barbaz).\n* ImplementationSpecific: Interpretation of the Path matching is up to\n  the IngressClass. Implementations can treat this as a separate PathType\n  or treat it identically to Prefix or Exact path types.\nImplementations are required to support all path types. Defaults to ImplementationSpecific.",
    ["backend"] = "Backend defines the referenced service endpoint to which the traffic will be forwarded to."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HTTPIngressPath _) {
    return map_HTTPIngressPath;
}

internal static map<@string, @string> map_HTTPIngressRuleValue = new map<@string, @string>{
    [""] = "HTTPIngressRuleValue is a list of http selectors pointing to backends. In the example: http://<host>/<path>?<searchpart> -> backend where where parts of the url correspond to RFC 3986, this resource will be used to match against everything after the last '/' and before the first '?' or '#'.",
    ["paths"] = "A collection of paths that map requests to backends."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HTTPIngressRuleValue _) {
    return map_HTTPIngressRuleValue;
}

internal static map<@string, @string> map_IPBlock = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of IPBlock is deprecated by networking/v1/IPBlock. IPBlock describes a particular CIDR (Ex. \"192.168.1.0/24\",\"2001:db8::/64\") that is allowed to the pods matched by a NetworkPolicySpec's podSelector. The except entry describes CIDRs that should not be included within this rule.",
    ["cidr"] = "CIDR is a string representing the IP Block Valid examples are \"192.168.1.0/24\" or \"2001:db8::/64\"",
    ["except"] = "Except is a slice of CIDRs that should not be included within an IP Block Valid examples are \"192.168.1.0/24\" or \"2001:db8::/64\" Except values will be rejected if they are outside the CIDR range"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IPBlock _) {
    return map_IPBlock;
}

internal static map<@string, @string> map_Ingress = new map<@string, @string>{
    [""] = "Ingress is a collection of rules that allow inbound connections to reach the endpoints defined by a backend. An Ingress can be configured to give services externally-reachable urls, load balance traffic, terminate SSL, offer name based virtual hosting etc. DEPRECATED - This group version of Ingress is deprecated by networking.k8s.io/v1beta1 Ingress. See the release notes for more information.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec is the desired state of the Ingress. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Status is the current state of the Ingress. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Ingress _) {
    return map_Ingress;
}

internal static map<@string, @string> map_IngressBackend = new map<@string, @string>{
    [""] = "IngressBackend describes all endpoints for a given service and port.",
    ["serviceName"] = "Specifies the name of the referenced service.",
    ["servicePort"] = "Specifies the port of the referenced service.",
    ["resource"] = "Resource is an ObjectRef to another Kubernetes resource in the namespace of the Ingress object. If resource is specified, serviceName and servicePort must not be specified."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressBackend _) {
    return map_IngressBackend;
}

internal static map<@string, @string> map_IngressList = new map<@string, @string>{
    [""] = "IngressList is a collection of Ingress.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "Items is the list of Ingress."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressList _) {
    return map_IngressList;
}

internal static map<@string, @string> map_IngressLoadBalancerIngress = new map<@string, @string>{
    [""] = "IngressLoadBalancerIngress represents the status of a load-balancer ingress point.",
    ["ip"] = "IP is set for load-balancer ingress points that are IP based.",
    ["hostname"] = "Hostname is set for load-balancer ingress points that are DNS based.",
    ["ports"] = "Ports provides information about the ports exposed by this LoadBalancer."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressLoadBalancerIngress _) {
    return map_IngressLoadBalancerIngress;
}

internal static map<@string, @string> map_IngressLoadBalancerStatus = new map<@string, @string>{
    [""] = "LoadBalancerStatus represents the status of a load-balancer.",
    ["ingress"] = "Ingress is a list containing ingress points for the load-balancer."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressLoadBalancerStatus _) {
    return map_IngressLoadBalancerStatus;
}

internal static map<@string, @string> map_IngressPortStatus = new map<@string, @string>{
    [""] = "IngressPortStatus represents the error condition of a service port",
    ["port"] = "Port is the port number of the ingress port.",
    ["protocol"] = "Protocol is the protocol of the ingress port. The supported values are: \"TCP\", \"UDP\", \"SCTP\"",
    ["error"] = "Error is to record the problem with the service port The format of the error shall comply with the following rules: - built-in error values shall be specified in this file and those shall use\n  CamelCase names\n- cloud provider specific error values must have names that comply with the\n  format foo.example.com/CamelCase."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressPortStatus _) {
    return map_IngressPortStatus;
}

internal static map<@string, @string> map_IngressRule = new map<@string, @string>{
    [""] = "IngressRule represents the rules mapping the paths under a specified host to the related backend services. Incoming requests are first evaluated for a host match, then routed to the backend associated with the matching IngressRuleValue.",
    ["host"] = "Host is the fully qualified domain name of a network host, as defined by RFC 3986. Note the following deviations from the \"host\" part of the URI as defined in RFC 3986: 1. IPs are not allowed. Currently an IngressRuleValue can only apply to\n   the IP in the Spec of the parent Ingress.\n2. The `:` delimiter is not respected because ports are not allowed.\n\t  Currently the port of an Ingress is implicitly :80 for http and\n\t  :443 for https.\nBoth these may change in the future. Incoming requests are matched against the host before the IngressRuleValue. If the host is unspecified, the Ingress routes all traffic based on the specified IngressRuleValue.\n\nHost can be \"precise\" which is a domain name without the terminating dot of a network host (e.g. \"foo.bar.com\") or \"wildcard\", which is a domain name prefixed with a single wildcard label (e.g. \"*.foo.com\"). The wildcard character '*' must appear by itself as the first DNS label and matches only a single label. You cannot have a wildcard label by itself (e.g. Host == \"*\"). Requests will be matched against the Host field in the following way: 1. If Host is precise, the request matches this rule if the http host header is equal to Host. 2. If Host is a wildcard, then the request matches this rule if the http host header is to equal to the suffix (removing the first label) of the wildcard rule."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressRule _) {
    return map_IngressRule;
}

internal static map<@string, @string> map_IngressRuleValue = new map<@string, @string>{
    [""] = "IngressRuleValue represents a rule to apply against incoming requests. If the rule is satisfied, the request is routed to the specified backend. Currently mixing different types of rules in a single Ingress is disallowed, so exactly one of the following must be set.",
    ["http"] = "http is a list of http selectors pointing to backends. A path is matched against the path of an incoming request. Currently it can contain characters disallowed from the conventional \"path\" part of a URL as defined by RFC 3986. Paths must begin with a '/'. A backend defines the referenced service endpoint to which the traffic will be forwarded to."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressRuleValue _) {
    return map_IngressRuleValue;
}

internal static map<@string, @string> map_IngressSpec = new map<@string, @string>{
    [""] = "IngressSpec describes the Ingress the user wishes to exist.",
    ["ingressClassName"] = "IngressClassName is the name of the IngressClass cluster resource. The associated IngressClass defines which controller will implement the resource. This replaces the deprecated `kubernetes.io/ingress.class` annotation. For backwards compatibility, when that annotation is set, it must be given precedence over this field. The controller may emit a warning if the field and annotation have different values. Implementations of this API should ignore Ingresses without a class specified. An IngressClass resource may be marked as default, which can be used to set a default value for this field. For more information, refer to the IngressClass documentation.",
    ["backend"] = "A default backend capable of servicing requests that don't match any rule. At least one of 'backend' or 'rules' must be specified. This field is optional to allow the loadbalancer controller or defaulting logic to specify a global default.",
    ["tls"] = "TLS configuration. Currently the Ingress only supports a single TLS port, 443. If multiple members of this list specify different hosts, they will be multiplexed on the same port according to the hostname specified through the SNI TLS extension, if the ingress controller fulfilling the ingress supports SNI.",
    ["rules"] = "A list of host rules used to configure the Ingress. If unspecified, or no rule matches, all traffic is sent to the default backend."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressSpec _) {
    return map_IngressSpec;
}

internal static map<@string, @string> map_IngressStatus = new map<@string, @string>{
    [""] = "IngressStatus describe the current state of the Ingress.",
    ["loadBalancer"] = "LoadBalancer contains the current status of the load-balancer."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressStatus _) {
    return map_IngressStatus;
}

internal static map<@string, @string> map_IngressTLS = new map<@string, @string>{
    [""] = "IngressTLS describes the transport layer security associated with an Ingress.",
    ["hosts"] = "Hosts are a list of hosts included in the TLS certificate. The values in this list must match the name/s used in the tlsSecret. Defaults to the wildcard host setting for the loadbalancer controller fulfilling this Ingress, if left unspecified.",
    ["secretName"] = "SecretName is the name of the secret used to terminate SSL traffic on 443. Field is left optional to allow SSL routing based on SNI hostname alone. If the SNI host in a listener conflicts with the \"Host\" header field used by an IngressRule, the SNI host is used for termination and value of the Host header is used for routing."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ IngressTLS _) {
    return map_IngressTLS;
}

internal static map<@string, @string> map_NetworkPolicy = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicy is deprecated by networking/v1/NetworkPolicy. NetworkPolicy describes what network traffic is allowed for a set of Pods",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Specification of the desired behavior for this NetworkPolicy."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicy _) {
    return map_NetworkPolicy;
}

internal static map<@string, @string> map_NetworkPolicyEgressRule = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicyEgressRule is deprecated by networking/v1/NetworkPolicyEgressRule. NetworkPolicyEgressRule describes a particular set of traffic that is allowed out of pods matched by a NetworkPolicySpec's podSelector. The traffic must match both ports and to. This type is beta-level in 1.8",
    ["ports"] = "List of destination ports for outgoing traffic. Each item in this list is combined using a logical OR. If this field is empty or missing, this rule matches all ports (traffic not restricted by port). If this field is present and contains at least one item, then this rule allows traffic only if the traffic matches at least one port in the list.",
    ["to"] = "List of destinations for outgoing traffic of pods selected for this rule. Items in this list are combined using a logical OR operation. If this field is empty or missing, this rule matches all destinations (traffic not restricted by destination). If this field is present and contains at least one item, this rule allows traffic only if the traffic matches at least one item in the to list."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicyEgressRule _) {
    return map_NetworkPolicyEgressRule;
}

internal static map<@string, @string> map_NetworkPolicyIngressRule = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicyIngressRule is deprecated by networking/v1/NetworkPolicyIngressRule. This NetworkPolicyIngressRule matches traffic if and only if the traffic matches both ports AND from.",
    ["ports"] = "List of ports which should be made accessible on the pods selected for this rule. Each item in this list is combined using a logical OR. If this field is empty or missing, this rule matches all ports (traffic not restricted by port). If this field is present and contains at least one item, then this rule allows traffic only if the traffic matches at least one port in the list.",
    ["from"] = "List of sources which should be able to access the pods selected for this rule. Items in this list are combined using a logical OR operation. If this field is empty or missing, this rule matches all sources (traffic not restricted by source). If this field is present and contains at least one item, this rule allows traffic only if the traffic matches at least one item in the from list."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicyIngressRule _) {
    return map_NetworkPolicyIngressRule;
}

internal static map<@string, @string> map_NetworkPolicyList = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicyList is deprecated by networking/v1/NetworkPolicyList. Network Policy List is a list of NetworkPolicy objects.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "Items is a list of schema objects."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicyList _) {
    return map_NetworkPolicyList;
}

internal static map<@string, @string> map_NetworkPolicyPeer = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicyPeer is deprecated by networking/v1/NetworkPolicyPeer.",
    ["podSelector"] = "This is a label selector which selects Pods. This field follows standard label selector semantics; if present but empty, it selects all pods.\n\nIf NamespaceSelector is also set, then the NetworkPolicyPeer as a whole selects the Pods matching PodSelector in the Namespaces selected by NamespaceSelector. Otherwise it selects the Pods matching PodSelector in the policy's own Namespace.",
    ["namespaceSelector"] = "Selects Namespaces using cluster-scoped labels. This field follows standard label selector semantics; if present but empty, it selects all namespaces.\n\nIf PodSelector is also set, then the NetworkPolicyPeer as a whole selects the Pods matching PodSelector in the Namespaces selected by NamespaceSelector. Otherwise it selects all Pods in the Namespaces selected by NamespaceSelector.",
    ["ipBlock"] = "IPBlock defines policy on a particular IPBlock. If this field is set then neither of the other fields can be."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicyPeer _) {
    return map_NetworkPolicyPeer;
}

internal static map<@string, @string> map_NetworkPolicyPort = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicyPort is deprecated by networking/v1/NetworkPolicyPort.",
    ["protocol"] = "Optional.  The protocol (TCP, UDP, or SCTP) which traffic must match. If not specified, this field defaults to TCP.",
    ["port"] = "The port on the given protocol. This can either be a numerical or named port on a pod. If this field is not provided, this matches all port names and numbers. If present, only traffic on the specified protocol AND port will be matched.",
    ["endPort"] = "If set, indicates that the range of ports from port to endPort, inclusive, should be allowed by the policy. This field cannot be defined if the port field is not defined or if the port field is defined as a named (string) port. The endPort must be equal or greater than port."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicyPort _) {
    return map_NetworkPolicyPort;
}

internal static map<@string, @string> map_NetworkPolicySpec = new map<@string, @string>{
    [""] = "DEPRECATED 1.9 - This group version of NetworkPolicySpec is deprecated by networking/v1/NetworkPolicySpec.",
    ["podSelector"] = "Selects the pods to which this NetworkPolicy object applies.  The array of ingress rules is applied to any pods selected by this field. Multiple network policies can select the same set of pods.  In this case, the ingress rules for each are combined additively. This field is NOT optional and follows standard label selector semantics. An empty podSelector matches all pods in this namespace.",
    ["ingress"] = "List of ingress rules to be applied to the selected pods. Traffic is allowed to a pod if there are no NetworkPolicies selecting the pod OR if the traffic source is the pod's local node, OR if the traffic matches at least one ingress rule across all of the NetworkPolicy objects whose podSelector matches the pod. If this field is empty then this NetworkPolicy does not allow any traffic (and serves solely to ensure that the pods it selects are isolated by default).",
    ["egress"] = "List of egress rules to be applied to the selected pods. Outgoing traffic is allowed if there are no NetworkPolicies selecting the pod (and cluster policy otherwise allows the traffic), OR if the traffic matches at least one egress rule across all of the NetworkPolicy objects whose podSelector matches the pod. If this field is empty then this NetworkPolicy limits all outgoing traffic (and serves solely to ensure that the pods it selects are isolated by default). This field is beta-level in 1.8",
    ["policyTypes"] = "List of rule types that the NetworkPolicy relates to. Valid options are [\"Ingress\"], [\"Egress\"], or [\"Ingress\", \"Egress\"]. If this field is not specified, it will default based on the existence of Ingress or Egress rules; policies that contain an Egress section are assumed to affect Egress, and all policies (whether or not they contain an Ingress section) are assumed to affect Ingress. If you want to write an egress-only policy, you must explicitly specify policyTypes [ \"Egress\" ]. Likewise, if you want to write a policy that specifies that no egress is allowed, you must specify a policyTypes value that include \"Egress\" (since such a policy would not include an Egress section and would otherwise default to just [ \"Ingress\" ]). This field is beta-level in 1.8"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NetworkPolicySpec _) {
    return map_NetworkPolicySpec;
}

internal static map<@string, @string> map_ReplicaSet = new map<@string, @string>{
    [""] = "DEPRECATED - This group version of ReplicaSet is deprecated by apps/v1beta2/ReplicaSet. See the release notes for more information. ReplicaSet ensures that a specified number of pod replicas are running at any given time.",
    ["metadata"] = "If the Labels of a ReplicaSet are empty, they are defaulted to be the same as the Pod(s) that the ReplicaSet manages. Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the specification of the desired behavior of the ReplicaSet. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Status is the most recently observed status of the ReplicaSet. This data may be out of date by some window of time. Populated by the system. Read-only. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicaSet _) {
    return map_ReplicaSet;
}

[GoLazy] partial class lazyᴛmap_ReplicaSetCondition { internal static map<@string, @string> map_ReplicaSetCondition = new map<@string, @string>{
    [""] = "ReplicaSetCondition describes the state of a replica set at a certain point.",
    ["type"] = "Type of replica set condition.",
    ["status"] = "Status of the condition, one of True, False, Unknown.",
    ["lastTransitionTime"] = "The last time the condition transitioned from one status to another.",
    ["reason"] = "The reason for the condition's last transition.",
    ["message"] = "A human readable message indicating details about the transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicaSetCondition _) {
    return map_ReplicaSetCondition;
}

internal static map<@string, @string> map_ReplicaSetList = new map<@string, @string>{
    [""] = "ReplicaSetList is a collection of ReplicaSets.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of ReplicaSets. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicaset"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicaSetList _) {
    return map_ReplicaSetList;
}

internal static map<@string, @string> map_ReplicaSetSpec = new map<@string, @string>{
    [""] = "ReplicaSetSpec is the specification of a ReplicaSet.",
    ["replicas"] = "Replicas is the number of desired pods. This is a pointer to distinguish between explicit zero and unspecified. Defaults to 1. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicaset",
    ["minReadySeconds"] = "Minimum number of seconds for which a newly created pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready)",
    ["selector"] = "Selector is a label query over pods that should match the replica count. If the selector is empty, it is defaulted to the labels present on the pod template. Label keys and values that must match in order to be controlled by this replica set. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/#label-selectors",
    ["template"] = "Template is the object that describes the pod that will be created if insufficient replicas are detected. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicaset/#pod-template"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicaSetSpec _) {
    return map_ReplicaSetSpec;
}

[GoLazy] partial class lazyᴛmap_ReplicaSetStatus { internal static map<@string, @string> map_ReplicaSetStatus = new map<@string, @string>{
    [""] = "ReplicaSetStatus represents the current status of a ReplicaSet.",
    ["replicas"] = "Replicas is the most recently observed number of non-terminating pods. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicaset",
    ["fullyLabeledReplicas"] = "The number of non-terminating pods that have labels matching the labels of the pod template of the replicaset.",
    ["readyReplicas"] = "The number of non-terminating pods targeted by this ReplicaSet with a Ready Condition.",
    ["availableReplicas"] = "The number of available non-terminating pods (ready for at least minReadySeconds) for this replica set.",
    ["terminatingReplicas"] = "The number of terminating pods for this replica set. Terminating pods have a non-null .metadata.deletionTimestamp and have not yet reached the Failed or Succeeded .status.phase.\n\nThis is a beta field and requires enabling DeploymentReplicaSetTerminatingReplicas feature (enabled by default).",
    ["observedGeneration"] = "ObservedGeneration reflects the generation of the most recently observed ReplicaSet.",
    ["conditions"] = "Represents the latest available observations of a replica set's current state."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicaSetStatus _) {
    return map_ReplicaSetStatus;
}

internal static map<@string, @string> map_RollbackConfig = new map<@string, @string>{
    [""] = "DEPRECATED.",
    ["revision"] = "The revision to rollback to. If set to 0, rollback to the last revision."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RollbackConfig _) {
    return map_RollbackConfig;
}

internal static map<@string, @string> map_RollingUpdateDaemonSet = new map<@string, @string>{
    [""] = "Spec to control the desired behavior of daemon set rolling update.",
    ["maxUnavailable"] = "The maximum number of DaemonSet pods that can be unavailable during the update. Value can be an absolute number (ex: 5) or a percentage of total number of DaemonSet pods at the start of the update (ex: 10%). Absolute number is calculated from percentage by rounding up. This cannot be 0 if MaxSurge is 0 Default value is 1. Example: when this is set to 30%, at most 30% of the total number of nodes that should be running the daemon pod (i.e. status.desiredNumberScheduled) can have their pods stopped for an update at any given time. The update starts by stopping at most 30% of those DaemonSet pods and then brings up new DaemonSet pods in their place. Once the new pods are available, it then proceeds onto other DaemonSet pods, thus ensuring that at least 70% of original number of DaemonSet pods are available at all times during the update.",
    ["maxSurge"] = "The maximum number of nodes with an existing available DaemonSet pod that can have an updated DaemonSet pod during during an update. Value can be an absolute number (ex: 5) or a percentage of desired pods (ex: 10%). This can not be 0 if MaxUnavailable is 0. Absolute number is calculated from percentage by rounding up to a minimum of 1. Default value is 0. Example: when this is set to 30%, at most 30% of the total number of nodes that should be running the daemon pod (i.e. status.desiredNumberScheduled) can have their a new pod created before the old pod is marked as deleted. The update starts by launching new pods on 30% of nodes. Once an updated pod is available (Ready for at least minReadySeconds) the old DaemonSet pod on that node is marked deleted. If the old pod becomes unavailable for any reason (Ready transitions to false, is evicted, or is drained) an updated pod is immediately created on that node without considering surge limits. Allowing surge implies the possibility that the resources consumed by the daemonset on any given node can double if the readiness check fails, and so resource intensive daemonsets should take into account that they may cause evictions during disruption. This is an alpha field and requires enabling DaemonSetUpdateSurge feature gate."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RollingUpdateDaemonSet _) {
    return map_RollingUpdateDaemonSet;
}

internal static map<@string, @string> map_RollingUpdateDeployment = new map<@string, @string>{
    [""] = "Spec to control the desired behavior of rolling update.",
    ["maxUnavailable"] = "The maximum number of pods that can be unavailable during the update. Value can be an absolute number (ex: 5) or a percentage of desired pods (ex: 10%). Absolute number is calculated from percentage by rounding down. This can not be 0 if MaxSurge is 0. By default, a fixed value of 1 is used. Example: when this is set to 30%, the old RC can be scaled down to 70% of desired pods immediately when the rolling update starts. Once new pods are ready, old RC can be scaled down further, followed by scaling up the new RC, ensuring that the total number of pods available at all times during the update is at least 70% of desired pods.",
    ["maxSurge"] = "The maximum number of pods that can be scheduled above the desired number of pods. Value can be an absolute number (ex: 5) or a percentage of desired pods (ex: 10%). This can not be 0 if MaxUnavailable is 0. Absolute number is calculated from percentage by rounding up. By default, a value of 1 is used. Example: when this is set to 30%, the new RC can be scaled up immediately when the rolling update starts, such that the total number of old and new pods do not exceed 130% of desired pods. Once old pods have been killed, new RC can be scaled up further, ensuring that total number of pods running at any time during the update is at most 130% of desired pods."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RollingUpdateDeployment _) {
    return map_RollingUpdateDeployment;
}

internal static map<@string, @string> map_Scale = new map<@string, @string>{
    [""] = "represents a scaling request for a resource.",
    ["metadata"] = "Standard object metadata; More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata.",
    ["spec"] = "defines the behavior of the scale. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status.",
    ["status"] = "current status of the scale. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status. Read-only."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Scale _) {
    return map_Scale;
}

internal static map<@string, @string> map_ScaleSpec = new map<@string, @string>{
    [""] = "describes the attributes of a scale subresource",
    ["replicas"] = "desired number of instances for the scaled object."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ScaleSpec _) {
    return map_ScaleSpec;
}

internal static map<@string, @string> map_ScaleStatus = new map<@string, @string>{
    [""] = "represents the current status of a scale subresource.",
    ["replicas"] = "actual number of observed instances of the scaled object.",
    ["selector"] = "selector is a label query over pods that should match the replicas count. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/",
    ["targetSelector"] = "label selector for pods that should match the replicas count. This is a serializated version of both map-based and more expressive set-based selectors. This is done to avoid introspection in the clients. The string will be in the same format as the query-param syntax. If the target type only supports map-based selectors, both this field and map-based selector field are populated. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/#label-selectors"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ScaleStatus _) {
    return map_ScaleStatus;
}

} // end v1beta1_package
