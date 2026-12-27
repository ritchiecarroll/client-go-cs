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

namespace go.k8s.io.apimachinery.pkg;

partial class types_package {

partial struct PatchType /*@string*/;

public static readonly PatchType JSONPatchType = "application/json-patch+json"u8;
public static readonly PatchType MergePatchType = "application/merge-patch+json"u8;
public static readonly PatchType StrategicMergePatchType = "application/strategic-merge-patch+json"u8;
public static readonly PatchType ApplyPatchType = "application/apply-patch+yaml"u8;
public static readonly PatchType ApplyYAMLPatchType = "application/apply-patch+yaml"u8;
public static readonly PatchType ApplyCBORPatchType = "application/apply-patch+cbor"u8;

} // end types_package
