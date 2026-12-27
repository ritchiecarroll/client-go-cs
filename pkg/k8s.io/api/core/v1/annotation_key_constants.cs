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

namespace go.k8s.io.api.core;

partial class v1_package {

public static readonly @string ImagePolicyFailedOpenKey = "alpha.image-policy.k8s.io/failed-open"u8;
public static readonly @string MirrorPodAnnotationKey = "kubernetes.io/config.mirror"u8;
public static readonly @string TolerationsAnnotationKey = "scheduler.alpha.kubernetes.io/tolerations"u8;
public static readonly @string TaintsAnnotationKey = "scheduler.alpha.kubernetes.io/taints"u8;
public static readonly @string SeccompPodAnnotationKey = "seccomp.security.alpha.kubernetes.io/pod"u8;
public static readonly @string SeccompContainerAnnotationKeyPrefix = "container.seccomp.security.alpha.kubernetes.io/"u8;
public static readonly @string SeccompProfileRuntimeDefault = "runtime/default"u8;
public static readonly @string SeccompProfileNameUnconfined = "unconfined"u8;
public static readonly @string SeccompLocalhostProfileNamePrefix = "localhost/"u8;
public static readonly @string DeprecatedAppArmorBetaContainerAnnotationKeyPrefix = "container.apparmor.security.beta.kubernetes.io/"u8;
public static readonly @string DeprecatedAppArmorBetaProfileRuntimeDefault = "runtime/default"u8;
public static readonly @string DeprecatedAppArmorBetaProfileNamePrefix = "localhost/"u8;
public static readonly @string DeprecatedAppArmorBetaProfileNameUnconfined = "unconfined"u8;
public static readonly @string DeprecatedSeccompProfileDockerDefault = "docker/default"u8;
public static readonly @string PreferAvoidPodsAnnotationKey = "scheduler.alpha.kubernetes.io/preferAvoidPods"u8;
public static readonly @string ObjectTTLAnnotationKey = "node.alpha.kubernetes.io/ttl"u8;
public static readonly @string NonConvertibleAnnotationPrefix = "non-convertible.kubernetes.io"u8;
internal static readonly @string kubectlPrefix = "kubectl.kubernetes.io/"u8;
public static readonly @string LastAppliedConfigAnnotation = "kubectl.kubernetes.io/last-applied-configuration";
public static readonly @string AnnotationLoadBalancerSourceRangesKey = "service.beta.kubernetes.io/load-balancer-source-ranges"u8;
public static readonly @string EndpointsLastChangeTriggerTime = "endpoints.kubernetes.io/last-change-trigger-time"u8;
public static readonly @string EndpointsOverCapacity = "endpoints.kubernetes.io/over-capacity"u8;
public static readonly @string MigratedPluginsAnnotationKey = "storage.alpha.kubernetes.io/migrated-plugins"u8;
public static readonly @string PodDeletionCost = "controller.kubernetes.io/pod-deletion-cost"u8;
public static readonly @string DeprecatedAnnotationTopologyAwareHints = "service.kubernetes.io/topology-aware-hints"u8;
public static readonly @string AnnotationTopologyMode = "service.kubernetes.io/topology-mode"u8;

} // end v1_package
