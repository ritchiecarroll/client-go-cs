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

namespace go.k8s.io.api.apiserverinternal;

partial class v1alpha1_package {

internal static map<@string, @string> map_ServerStorageVersion = new map<@string, @string>{
    [""] = "An API server instance reports the version it can decode and the version it encodes objects to when persisting objects in the backend.",
    ["apiServerID"] = "apiServerID is the ID of the reporting API server.",
    ["encodingVersion"] = "encodingVersion the API server encodes the object to when persisting it in the backend (e.g., etcd).",
    ["decodableVersions"] = "decodableVersions are the encoding versions the API server can handle to decode. The API server can decode objects encoded in these versions. The encodingVersion must be included in the decodableVersions.",
    ["servedVersions"] = "servedVersions lists all versions the API server can serve. DecodableVersions must include all ServedVersions."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServerStorageVersion _) {
    return map_ServerStorageVersion;
}

internal static map<@string, @string> map_StorageVersion = new map<@string, @string>{
    [""] = "Storage version of a specific resource.",
    ["metadata"] = "metadata is the standard object metadata. The name is <group>.<resource>.",
    ["spec"] = "spec is an empty spec. It is here to comply with Kubernetes API style.",
    ["status"] = "status on the version the API server instance can decode from and encode objects to when persisting objects in the backend."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersion _) {
    return map_StorageVersion;
}

[GoLazy] partial class lazyᴛmap_StorageVersionCondition { internal static map<@string, @string> map_StorageVersionCondition = new map<@string, @string>{
    [""] = "Describes the state of the storageVersion at a certain point.",
    ["type"] = "type of the condition.",
    ["status"] = "status of the condition, one of True, False, Unknown.",
    ["observedGeneration"] = "observedGeneration represents the .metadata.generation that the condition was set based upon, if field is set.",
    ["lastTransitionTime"] = "lastTransitionTime is the last time the condition transitioned from one status to another.",
    ["reason"] = "reason for the condition's last transition.",
    ["message"] = "message is a human readable string indicating details about the transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionCondition _) {
    return map_StorageVersionCondition;
}

internal static map<@string, @string> map_StorageVersionList = new map<@string, @string>{
    [""] = "A list of StorageVersions.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "Items holds a list of StorageVersion"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionList _) {
    return map_StorageVersionList;
}

internal static map<@string, @string> map_StorageVersionSpec = new map<@string, @string>{
    [""] = "StorageVersionSpec is an empty spec."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionSpec _) {
    return map_StorageVersionSpec;
}

internal static map<@string, @string> map_StorageVersionStatus = new map<@string, @string>{
    [""] = "API server instances report the versions they can decode and the version they encode objects to when persisting objects in the backend.",
    ["storageVersions"] = "storageVersions lists the reported versions per API server instance.",
    ["commonEncodingVersion"] = "commonEncodingVersion is set to an encoding storage version if all API server instances share that same version. If they don't share one storage version, this field is left empty. API servers should finish updating its storageVersionStatus entry before serving write operations, so that this field will be in sync with the reality.",
    ["conditions"] = "conditions lists the latest available observations of the storageVersion's state."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionStatus _) {
    return map_StorageVersionStatus;
}

} // end v1alpha1_package
