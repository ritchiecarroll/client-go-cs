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

public static readonly @string TaintNodeNotReady = "node.kubernetes.io/not-ready"u8;
public static readonly @string TaintNodeUnreachable = "node.kubernetes.io/unreachable"u8;
public static readonly @string TaintNodeUnschedulable = "node.kubernetes.io/unschedulable"u8;
public static readonly @string TaintNodeMemoryPressure = "node.kubernetes.io/memory-pressure"u8;
public static readonly @string TaintNodeDiskPressure = "node.kubernetes.io/disk-pressure"u8;
public static readonly @string TaintNodeNetworkUnavailable = "node.kubernetes.io/network-unavailable"u8;
public static readonly @string TaintNodePIDPressure = "node.kubernetes.io/pid-pressure"u8;
public static readonly @string TaintNodeOutOfService = "node.kubernetes.io/out-of-service"u8;

} // end v1_package
