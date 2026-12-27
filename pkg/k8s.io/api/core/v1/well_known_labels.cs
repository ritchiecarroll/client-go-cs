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

namespace go.k8s.io.api.core;

partial class v1_package {

public static readonly @string LabelHostname = "kubernetes.io/hostname"u8;
public static readonly @string AnnotationPeerAdvertiseAddress = "kubernetes.io/peer-advertise-address"u8;
public static readonly @string LabelTopologyZone = "topology.kubernetes.io/zone"u8;
public static readonly @string LabelTopologyRegion = "topology.kubernetes.io/region"u8;
public static readonly @string LabelFailureDomainBetaZone = "failure-domain.beta.kubernetes.io/zone"u8;
public static readonly @string LabelFailureDomainBetaRegion = "failure-domain.beta.kubernetes.io/region"u8;
public static readonly @string LabelZoneFailureDomain = "failure-domain.beta.kubernetes.io/zone";
public static readonly @string LabelZoneRegion = "failure-domain.beta.kubernetes.io/region";
public static readonly @string LabelZoneFailureDomainStable = "topology.kubernetes.io/zone";
public static readonly @string LabelZoneRegionStable = "topology.kubernetes.io/region";
public static readonly @string LabelInstanceType = "beta.kubernetes.io/instance-type"u8;
public static readonly @string LabelInstanceTypeStable = "node.kubernetes.io/instance-type"u8;
public static readonly @string LabelOSStable = "kubernetes.io/os"u8;
public static readonly @string LabelArchStable = "kubernetes.io/arch"u8;
public static readonly @string LabelWindowsBuild = "node.kubernetes.io/windows-build"u8;
public static readonly @string LabelNamespaceSuffixKubelet = "kubelet.kubernetes.io"u8;
public static readonly @string LabelNamespaceSuffixNode = "node.kubernetes.io"u8;
public static readonly @string LabelNamespaceNodeRestriction = "node-restriction.kubernetes.io"u8;
public static readonly @string IsHeadlessService = "service.kubernetes.io/headless"u8;
public static readonly @string LabelNodeExcludeBalancers = "node.kubernetes.io/exclude-from-external-load-balancers"u8;
public static readonly @string LabelMetadataName = "kubernetes.io/metadata.name"u8;

} // end v1_package
