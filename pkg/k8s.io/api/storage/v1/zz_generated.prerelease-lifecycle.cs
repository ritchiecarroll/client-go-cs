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

namespace go.k8s.io.api.storage;

partial class v1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIDriver @in) {
    return (1, 18);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIDriverList @in) {
    return (1, 18);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSINode @in) {
    return (1, 17);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSINodeList @in) {
    return (1, 17);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIStorageCapacity @in) {
    return (1, 24);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIStorageCapacityList @in) {
    return (1, 24);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref StorageClass @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref StorageClassList @in) {
    return (1, 6);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttachment @in) {
    return (1, 13);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttachmentList @in) {
    return (1, 13);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttributesClass @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttributesClassList @in) {
    return (1, 34);
}

} // end v1_package
