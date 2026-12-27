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

namespace go.k8s.io.api.core;

partial class v1_package {

internal static map<@string, @string> map_AWSElasticBlockStoreVolumeSource = new map<@string, @string>{
    [""] = "Represents a Persistent Disk resource in AWS.\n\nAn AWS EBS disk must exist before mounting to a container. The disk must also be in the same AWS zone as the kubelet. An AWS EBS disk can only be mounted as read/write once. AWS EBS volumes support ownership management and SELinux relabeling.",
    ["volumeID"] = "volumeID is unique ID of the persistent disk resource in AWS (Amazon EBS volume). More info: https://kubernetes.io/docs/concepts/storage/volumes#awselasticblockstore",
    ["fsType"] = "fsType is the filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#awselasticblockstore",
    ["partition"] = "partition is the partition in the volume that you want to mount. If omitted, the default is to mount by volume name. Examples: For volume /dev/sda1, you specify the partition as \"1\". Similarly, the volume partition for /dev/sda is \"0\" (or you can leave the property empty).",
    ["readOnly"] = "readOnly value true will force the readOnly setting in VolumeMounts. More info: https://kubernetes.io/docs/concepts/storage/volumes#awselasticblockstore"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AWSElasticBlockStoreVolumeSource _) {
    return map_AWSElasticBlockStoreVolumeSource;
}

internal static map<@string, @string> map_Affinity = new map<@string, @string>{
    [""] = "Affinity is a group of affinity scheduling rules.",
    ["nodeAffinity"] = "Describes node affinity scheduling rules for the pod.",
    ["podAffinity"] = "Describes pod affinity scheduling rules (e.g. co-locate this pod in the same node, zone, etc. as some other pod(s)).",
    ["podAntiAffinity"] = "Describes pod anti-affinity scheduling rules (e.g. avoid putting this pod in the same node, zone, etc. as some other pod(s))."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Affinity _) {
    return map_Affinity;
}

internal static map<@string, @string> map_AppArmorProfile = new map<@string, @string>{
    [""] = "AppArmorProfile defines a pod or container's AppArmor settings.",
    ["type"] = "type indicates which kind of AppArmor profile will be applied. Valid options are:\n  Localhost - a profile pre-loaded on the node.\n  RuntimeDefault - the container runtime's default profile.\n  Unconfined - no AppArmor enforcement.",
    ["localhostProfile"] = "localhostProfile indicates a profile loaded on the node that should be used. The profile must be preconfigured on the node to work. Must match the loaded name of the profile. Must be set if and only if type is \"Localhost\"."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AppArmorProfile _) {
    return map_AppArmorProfile;
}

internal static map<@string, @string> map_AttachedVolume = new map<@string, @string>{
    [""] = "AttachedVolume describes a volume attached to a node",
    ["name"] = "Name of the attached volume",
    ["devicePath"] = "DevicePath represents the device path where the volume should be available"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AttachedVolume _) {
    return map_AttachedVolume;
}

internal static map<@string, @string> map_AvoidPods = new map<@string, @string>{
    [""] = "AvoidPods describes pods that should avoid this node. This is the value for a Node annotation with key scheduler.alpha.kubernetes.io/preferAvoidPods and will eventually become a field of NodeStatus.",
    ["preferAvoidPods"] = "Bounded-sized list of signatures of pods that should avoid this node, sorted in timestamp order from oldest to newest. Size of the slice is unspecified."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AvoidPods _) {
    return map_AvoidPods;
}

[GoLazy] partial class lazyᴛmap_AzureDiskVolumeSource { internal static map<@string, @string> map_AzureDiskVolumeSource = new map<@string, @string>{
    [""] = "AzureDisk represents an Azure Data Disk mount on the host and bind mount to the pod.",
    ["diskName"] = "diskName is the Name of the data disk in the blob storage",
    ["diskURI"] = "diskURI is the URI of data disk in the blob storage",
    ["cachingMode"] = "cachingMode is the Host Caching mode: None, Read Only, Read Write.",
    ["fsType"] = "fsType is Filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified.",
    ["readOnly"] = "readOnly Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["kind"] = "kind expected values are Shared: multiple blob disks per storage account  Dedicated: single blob disk per storage account  Managed: azure managed data disk (only in managed availability set). defaults to shared"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AzureDiskVolumeSource _) {
    return map_AzureDiskVolumeSource;
}

internal static map<@string, @string> map_AzureFilePersistentVolumeSource = new map<@string, @string>{
    [""] = "AzureFile represents an Azure File Service mount on the host and bind mount to the pod.",
    ["secretName"] = "secretName is the name of secret that contains Azure Storage Account Name and Key",
    ["shareName"] = "shareName is the azure Share Name",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["secretNamespace"] = "secretNamespace is the namespace of the secret that contains Azure Storage Account Name and Key default is the same as the Pod"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AzureFilePersistentVolumeSource _) {
    return map_AzureFilePersistentVolumeSource;
}

internal static map<@string, @string> map_AzureFileVolumeSource = new map<@string, @string>{
    [""] = "AzureFile represents an Azure File Service mount on the host and bind mount to the pod.",
    ["secretName"] = "secretName is the  name of secret that contains Azure Storage Account Name and Key",
    ["shareName"] = "shareName is the azure share Name",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AzureFileVolumeSource _) {
    return map_AzureFileVolumeSource;
}

internal static map<@string, @string> map_Binding = new map<@string, @string>{
    [""] = "Binding ties one object to another; for example, a pod is bound to a node by a scheduler.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["target"] = "The target object that you want to bind to the standard object."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Binding _) {
    return map_Binding;
}

[GoLazy] partial class lazyᴛmap_CSIPersistentVolumeSource { internal static map<@string, @string> map_CSIPersistentVolumeSource = new map<@string, @string>{
    [""] = "Represents storage that is managed by an external CSI volume driver",
    ["driver"] = "driver is the name of the driver to use for this volume. Required.",
    ["volumeHandle"] = "volumeHandle is the unique volume name returned by the CSI volume plugin’s CreateVolume to refer to the volume on all subsequent calls. Required.",
    ["readOnly"] = "readOnly value to pass to ControllerPublishVolumeRequest. Defaults to false (read/write).",
    ["fsType"] = "fsType to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\".",
    ["volumeAttributes"] = "volumeAttributes of the volume to publish.",
    ["controllerPublishSecretRef"] = "controllerPublishSecretRef is a reference to the secret object containing sensitive information to pass to the CSI driver to complete the CSI ControllerPublishVolume and ControllerUnpublishVolume calls. This field is optional, and may be empty if no secret is required. If the secret object contains more than one secret, all secrets are passed.",
    ["nodeStageSecretRef"] = "nodeStageSecretRef is a reference to the secret object containing sensitive information to pass to the CSI driver to complete the CSI NodeStageVolume and NodeStageVolume and NodeUnstageVolume calls. This field is optional, and may be empty if no secret is required. If the secret object contains more than one secret, all secrets are passed.",
    ["nodePublishSecretRef"] = "nodePublishSecretRef is a reference to the secret object containing sensitive information to pass to the CSI driver to complete the CSI NodePublishVolume and NodeUnpublishVolume calls. This field is optional, and may be empty if no secret is required. If the secret object contains more than one secret, all secrets are passed.",
    ["controllerExpandSecretRef"] = "controllerExpandSecretRef is a reference to the secret object containing sensitive information to pass to the CSI driver to complete the CSI ControllerExpandVolume call. This field is optional, and may be empty if no secret is required. If the secret object contains more than one secret, all secrets are passed.",
    ["nodeExpandSecretRef"] = "nodeExpandSecretRef is a reference to the secret object containing sensitive information to pass to the CSI driver to complete the CSI NodeExpandVolume call. This field is optional, may be omitted if no secret is required. If the secret object contains more than one secret, all secrets are passed."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CSIPersistentVolumeSource _) {
    return map_CSIPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_CSIVolumeSource { internal static map<@string, @string> map_CSIVolumeSource = new map<@string, @string>{
    [""] = "Represents a source location of a volume to mount, managed by an external CSI driver",
    ["driver"] = "driver is the name of the CSI driver that handles this volume. Consult with your admin for the correct name as registered in the cluster.",
    ["readOnly"] = "readOnly specifies a read-only configuration for the volume. Defaults to false (read/write).",
    ["fsType"] = "fsType to mount. Ex. \"ext4\", \"xfs\", \"ntfs\". If not provided, the empty value is passed to the associated CSI driver which will determine the default filesystem to apply.",
    ["volumeAttributes"] = "volumeAttributes stores driver-specific properties that are passed to the CSI driver. Consult your driver's documentation for supported values.",
    ["nodePublishSecretRef"] = "nodePublishSecretRef is a reference to the secret object containing sensitive information to pass to the CSI driver to complete the CSI NodePublishVolume and NodeUnpublishVolume calls. This field is optional, and  may be empty if no secret is required. If the secret object contains more than one secret, all secret references are passed."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CSIVolumeSource _) {
    return map_CSIVolumeSource;
}

internal static map<@string, @string> map_Capabilities = new map<@string, @string>{
    [""] = "Adds and removes POSIX capabilities from running containers.",
    ["add"] = "Added capabilities",
    ["drop"] = "Removed capabilities"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Capabilities _) {
    return map_Capabilities;
}

[GoLazy] partial class lazyᴛmap_CephFSPersistentVolumeSource { internal static map<@string, @string> map_CephFSPersistentVolumeSource = new map<@string, @string>{
    [""] = "Represents a Ceph Filesystem mount that lasts the lifetime of a pod Cephfs volumes do not support ownership management or SELinux relabeling.",
    ["monitors"] = "monitors is Required: Monitors is a collection of Ceph monitors More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["path"] = "path is Optional: Used as the mounted root, rather than the full Ceph tree, default is /",
    ["user"] = "user is Optional: User is the rados user name, default is admin More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["secretFile"] = "secretFile is Optional: SecretFile is the path to key ring for User, default is /etc/ceph/user.secret More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["secretRef"] = "secretRef is Optional: SecretRef is reference to the authentication secret for User, default is empty. More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["readOnly"] = "readOnly is Optional: Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts. More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CephFSPersistentVolumeSource _) {
    return map_CephFSPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_CephFSVolumeSource { internal static map<@string, @string> map_CephFSVolumeSource = new map<@string, @string>{
    [""] = "Represents a Ceph Filesystem mount that lasts the lifetime of a pod Cephfs volumes do not support ownership management or SELinux relabeling.",
    ["monitors"] = "monitors is Required: Monitors is a collection of Ceph monitors More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["path"] = "path is Optional: Used as the mounted root, rather than the full Ceph tree, default is /",
    ["user"] = "user is optional: User is the rados user name, default is admin More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["secretFile"] = "secretFile is Optional: SecretFile is the path to key ring for User, default is /etc/ceph/user.secret More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["secretRef"] = "secretRef is Optional: SecretRef is reference to the authentication secret for User, default is empty. More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it",
    ["readOnly"] = "readOnly is Optional: Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts. More info: https://examples.k8s.io/volumes/cephfs/README.md#how-to-use-it"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CephFSVolumeSource _) {
    return map_CephFSVolumeSource;
}

internal static map<@string, @string> map_CinderPersistentVolumeSource = new map<@string, @string>{
    [""] = "Represents a cinder volume resource in Openstack. A Cinder volume must exist before mounting to a container. The volume must also be in the same region as the kubelet. Cinder volumes support ownership management and SELinux relabeling.",
    ["volumeID"] = "volumeID used to identify the volume in cinder. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["fsType"] = "fsType Filesystem type to mount. Must be a filesystem type supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["readOnly"] = "readOnly is Optional: Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["secretRef"] = "secretRef is Optional: points to a secret object containing parameters used to connect to OpenStack."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CinderPersistentVolumeSource _) {
    return map_CinderPersistentVolumeSource;
}

internal static map<@string, @string> map_CinderVolumeSource = new map<@string, @string>{
    [""] = "Represents a cinder volume resource in Openstack. A Cinder volume must exist before mounting to a container. The volume must also be in the same region as the kubelet. Cinder volumes support ownership management and SELinux relabeling.",
    ["volumeID"] = "volumeID used to identify the volume in cinder. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["secretRef"] = "secretRef is optional: points to a secret object containing parameters used to connect to OpenStack."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CinderVolumeSource _) {
    return map_CinderVolumeSource;
}

internal static map<@string, @string> map_ClientIPConfig = new map<@string, @string>{
    [""] = "ClientIPConfig represents the configurations of Client IP based session affinity.",
    ["timeoutSeconds"] = "timeoutSeconds specifies the seconds of ClientIP type session sticky time. The value must be >0 && <=86400(for 1 day) if ServiceAffinity == \"ClientIP\". Default value is 10800(for 3 hours)."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ClientIPConfig _) {
    return map_ClientIPConfig;
}

[GoLazy] partial class lazyᴛmap_ClusterTrustBundleProjection { internal static map<@string, @string> map_ClusterTrustBundleProjection = new map<@string, @string>{
    [""] = "ClusterTrustBundleProjection describes how to select a set of ClusterTrustBundle objects and project their contents into the pod filesystem.",
    ["name"] = "Select a single ClusterTrustBundle by object name.  Mutually-exclusive with signerName and labelSelector.",
    ["signerName"] = "Select all ClusterTrustBundles that match this signer name. Mutually-exclusive with name.  The contents of all selected ClusterTrustBundles will be unified and deduplicated.",
    ["labelSelector"] = "Select all ClusterTrustBundles that match this label selector.  Only has effect if signerName is set.  Mutually-exclusive with name.  If unset, interpreted as \"match nothing\".  If set but empty, interpreted as \"match everything\".",
    ["optional"] = "If true, don't block pod startup if the referenced ClusterTrustBundle(s) aren't available.  If using name, then the named ClusterTrustBundle is allowed not to exist.  If using signerName, then the combination of signerName and labelSelector is allowed to match zero ClusterTrustBundles.",
    ["path"] = "Relative path from the volume root to write the bundle.",
    ["user"] = "user is Optional: The owner UID of the created file. If specified, the item-level user field takes precedence over defaultUser. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ClusterTrustBundleProjection _) {
    return map_ClusterTrustBundleProjection;
}

internal static map<@string, @string> map_ComponentCondition = new map<@string, @string>{
    [""] = "Information about the condition of a component.",
    ["type"] = "Type of condition for a component. Valid value: \"Healthy\"",
    ["status"] = "Status of the condition for a component. Valid values for \"Healthy\": \"True\", \"False\", or \"Unknown\".",
    ["message"] = "Message about the condition for a component. For example, information about a health check.",
    ["error"] = "Condition error code for a component. For example, a health check error code."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ComponentCondition _) {
    return map_ComponentCondition;
}

internal static map<@string, @string> map_ComponentStatus = new map<@string, @string>{
    [""] = "ComponentStatus (and ComponentStatusList) holds the cluster validation info. Deprecated: This API is deprecated in v1.19+",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["conditions"] = "List of component conditions observed"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ComponentStatus _) {
    return map_ComponentStatus;
}

internal static map<@string, @string> map_ComponentStatusList = new map<@string, @string>{
    [""] = "Status of all the conditions for the component as a list of ComponentStatus objects. Deprecated: This API is deprecated in v1.19+",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of ComponentStatus objects."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ComponentStatusList _) {
    return map_ComponentStatusList;
}

internal static map<@string, @string> map_ConfigMap = new map<@string, @string>{
    [""] = "ConfigMap holds configuration data for pods to consume.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["immutable"] = "Immutable, if set to true, ensures that data stored in the ConfigMap cannot be updated (only object metadata can be modified). If not set to true, the field can be modified at any time. Defaulted to nil.",
    ["data"] = "Data contains the configuration data. Each key must consist of alphanumeric characters, '-', '_' or '.'. Values with non-UTF-8 byte sequences must use the BinaryData field. The keys stored in Data must not overlap with the keys in the BinaryData field, this is enforced during validation process.",
    ["binaryData"] = "BinaryData contains the binary data. Each key must consist of alphanumeric characters, '-', '_' or '.'. BinaryData can contain byte sequences that are not in the UTF-8 range. The keys stored in BinaryData must not overlap with the ones in the Data field, this is enforced during validation process. Using this field will require 1.10+ apiserver and kubelet. Note: BinaryData keys are not currently propagated to container env vars via ConfigMapKeyRef or ConfigMapRef env sources; only Data keys are used."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMap _) {
    return map_ConfigMap;
}

internal static map<@string, @string> map_ConfigMapEnvSource = new map<@string, @string>{
    [""] = "ConfigMapEnvSource selects a ConfigMap to populate the environment variables with.\n\nThe contents of the target ConfigMap's Data field will represent the key-value pairs as environment variables. Keys in the BinaryData field are not currently propagated to container env vars.",
    ["optional"] = "Specify whether the ConfigMap must be defined"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMapEnvSource _) {
    return map_ConfigMapEnvSource;
}

internal static map<@string, @string> map_ConfigMapKeySelector = new map<@string, @string>{
    [""] = "Selects a key from a ConfigMap.",
    ["key"] = "The key to select from the ConfigMap's Data field. Keys in the BinaryData field are not currently propagated to container env vars.",
    ["optional"] = "Specify whether the ConfigMap or its key must be defined"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMapKeySelector _) {
    return map_ConfigMapKeySelector;
}

internal static map<@string, @string> map_ConfigMapList = new map<@string, @string>{
    [""] = "ConfigMapList is a resource containing a list of ConfigMap objects.",
    ["metadata"] = "More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "Items is the list of ConfigMaps."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMapList _) {
    return map_ConfigMapList;
}

[GoLazy] partial class lazyᴛmap_ConfigMapNodeConfigSource { internal static map<@string, @string> map_ConfigMapNodeConfigSource = new map<@string, @string>{
    [""] = "ConfigMapNodeConfigSource contains the information to reference a ConfigMap as a config source for the Node. This API is deprecated since 1.22: https://git.k8s.io/enhancements/keps/sig-node/281-dynamic-kubelet-configuration",
    ["namespace"] = "Namespace is the metadata.namespace of the referenced ConfigMap. This field is required in all cases.",
    ["name"] = "Name is the metadata.name of the referenced ConfigMap. This field is required in all cases.",
    ["uid"] = "UID is the metadata.UID of the referenced ConfigMap. This field is forbidden in Node.Spec, and required in Node.Status.",
    ["resourceVersion"] = "ResourceVersion is the metadata.ResourceVersion of the referenced ConfigMap. This field is forbidden in Node.Spec, and required in Node.Status.",
    ["kubeletConfigKey"] = "KubeletConfigKey declares which key of the referenced ConfigMap corresponds to the KubeletConfiguration structure This field is required in all cases."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMapNodeConfigSource _) {
    return map_ConfigMapNodeConfigSource;
}

internal static map<@string, @string> map_ConfigMapProjection = new map<@string, @string>{
    [""] = "Adapts a ConfigMap into a projected volume.\n\nThe contents of the target ConfigMap's Data field will be presented in a projected volume as files using the keys in the Data field as the file names, unless the items element is populated with specific mappings of keys to paths. Note that this is identical to a configmap volume source without the default mode.",
    ["items"] = "items if unspecified, each key-value pair in the Data field of the referenced ConfigMap will be projected into the volume as a file whose name is the key and content is the value. If specified, the listed keys will be projected into the specified paths, and unlisted keys will not be present. If a key is specified which is not present in the ConfigMap, the volume setup will error unless it is marked optional. Paths must be relative and may not contain the '..' path or start with '..'.",
    ["optional"] = "optional specify whether the ConfigMap or its keys must be defined"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMapProjection _) {
    return map_ConfigMapProjection;
}

internal static map<@string, @string> map_ConfigMapVolumeSource = new map<@string, @string>{
    [""] = "Adapts a ConfigMap into a volume.\n\nThe contents of the target ConfigMap's Data field will be presented in a volume as files using the keys in the Data field as the file names, unless the items element is populated with specific mappings of keys to paths. ConfigMap volumes support ownership management and SELinux relabeling.",
    ["items"] = "items if unspecified, each key-value pair in the Data field of the referenced ConfigMap will be projected into the volume as a file whose name is the key and content is the value. If specified, the listed keys will be projected into the specified paths, and unlisted keys will not be present. If a key is specified which is not present in the ConfigMap, the volume setup will error unless it is marked optional. Paths must be relative and may not contain the '..' path or start with '..'.",
    ["defaultMode"] = "defaultMode is optional: mode bits used to set permissions on created files by default. Must be an octal value between 0000 and 0777 or a decimal value between 0 and 511. YAML accepts both octal and decimal values, JSON requires decimal values for mode bits. Defaults to 0644. Directories within the path are not affected by this setting. This might be in conflict with other options that affect the file mode, like fsGroup, and the result can be other mode bits set.",
    ["optional"] = "optional specify whether the ConfigMap or its keys must be defined",
    ["defaultUser"] = "defaultUser is Optional: The owner UID of the created files by default. The defaultUser field is only used as a fallback when the item-level user field is unset. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ConfigMapVolumeSource _) {
    return map_ConfigMapVolumeSource;
}

[GoLazy] partial class lazyᴛmap_Container { internal static map<@string, @string> map_Container = new map<@string, @string>{
    [""] = "A single application container that you want to run within a pod.",
    ["name"] = "Name of the container specified as a DNS_LABEL. Each container in a pod must have a unique name (DNS_LABEL). Cannot be updated.",
    ["image"] = "Container image name. More info: https://kubernetes.io/docs/concepts/containers/images This field is optional to allow higher level config management to default or override container images in workload controllers like Deployments and StatefulSets.",
    ["command"] = "Entrypoint array. Not executed within a shell. The container image's ENTRYPOINT is used if this is not provided. Variable references $(VAR_NAME) are expanded using the container's environment. If a variable cannot be resolved, the reference in the input string will be unchanged. Double $$ are reduced to a single $, which allows for escaping the $(VAR_NAME) syntax: i.e. \"$$(VAR_NAME)\" will produce the string literal \"$(VAR_NAME)\". Escaped references will never be expanded, regardless of whether the variable exists or not. Cannot be updated. More info: https://kubernetes.io/docs/tasks/inject-data-application/define-command-argument-container/#running-a-command-in-a-shell",
    ["args"] = "Arguments to the entrypoint. The container image's CMD is used if this is not provided. Variable references $(VAR_NAME) are expanded using the container's environment. If a variable cannot be resolved, the reference in the input string will be unchanged. Double $$ are reduced to a single $, which allows for escaping the $(VAR_NAME) syntax: i.e. \"$$(VAR_NAME)\" will produce the string literal \"$(VAR_NAME)\". Escaped references will never be expanded, regardless of whether the variable exists or not. Cannot be updated. More info: https://kubernetes.io/docs/tasks/inject-data-application/define-command-argument-container/#running-a-command-in-a-shell",
    ["workingDir"] = "Container's working directory. If not specified, the container runtime's default will be used, which might be configured in the container image. Cannot be updated.",
    ["ports"] = "List of ports to expose from the container. Not specifying a port here DOES NOT prevent that port from being exposed. Any port which is listening on the default \"0.0.0.0\" address inside a container will be accessible from the network. Modifying this array with strategic merge patch may corrupt the data. For more information See https://github.com/kubernetes/kubernetes/issues/108255. Cannot be updated.",
    ["envFrom"] = "List of sources to populate environment variables in the container. The keys defined within a source may consist of any printable ASCII characters except '='. When a key exists in multiple sources, the value associated with the last source will take precedence. Values defined by an Env with a duplicate key will take precedence. Cannot be updated.",
    ["env"] = "List of environment variables to set in the container. Cannot be updated.",
    ["resources"] = "Compute Resources required by this container. Cannot be updated. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/",
    ["resizePolicy"] = "Resources resize policy for the container. This field cannot be set on ephemeral containers.",
    ["restartPolicy"] = "RestartPolicy defines the restart behavior of individual containers in a pod. This overrides the pod-level restart policy. When this field is not specified, the restart behavior is defined by the Pod's restart policy and the container type. Additionally, setting the RestartPolicy as \"Always\" for the init container will have the following effect: this init container will be continually restarted on exit until all regular containers have terminated. Once all regular containers have completed, all init containers with restartPolicy \"Always\" will be shut down. This lifecycle differs from normal init containers and is often referred to as a \"sidecar\" container. Although this init container still starts in the init container sequence, it does not wait for the container to complete before proceeding to the next init container. Instead, the next init container starts immediately after this init container is started, or after any startupProbe has successfully completed.",
    ["restartPolicyRules"] = "Represents a list of rules to be checked to determine if the container should be restarted on exit. The rules are evaluated in order. Once a rule matches a container exit condition, the remaining rules are ignored. If no rule matches the container exit condition, the Container-level restart policy determines the whether the container is restarted or not. Constraints on the rules: - At most 20 rules are allowed. - Rules can have the same action. - Identical rules are not forbidden in validations. When rules are specified, container MUST set RestartPolicy explicitly even it if matches the Pod's RestartPolicy.",
    ["volumeMounts"] = "Pod volumes to mount into the container's filesystem. Cannot be updated.",
    ["volumeDevices"] = "volumeDevices is the list of block devices to be used by the container.",
    ["livenessProbe"] = "Periodic probe of container liveness. Container will be restarted if the probe fails. Cannot be updated. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes",
    ["readinessProbe"] = "Periodic probe of container service readiness. Container will be removed from service endpoints if the probe fails. Cannot be updated. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes",
    ["startupProbe"] = "StartupProbe indicates that the Pod has successfully initialized. If specified, no other probes are executed until this completes successfully. If this probe fails, the Pod will be restarted, just as if the livenessProbe failed. This can be used to provide different probe parameters at the beginning of a Pod's lifecycle, when it might take a long time to load data or warm a cache, than during steady-state operation. This cannot be updated. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes",
    ["lifecycle"] = "Actions that the management system should take in response to container lifecycle events. Cannot be updated.",
    ["terminationMessagePath"] = "Optional: Path at which the file to which the container's termination message will be written is mounted into the container's filesystem. Message written is intended to be brief final status, such as an assertion failure message. Will be truncated by the node if greater than 4096 bytes. The total message length across all containers will be limited to 12kb. Defaults to /dev/termination-log. Cannot be updated.",
    ["terminationMessagePolicy"] = "Indicate how the termination message should be populated. File will use the contents of terminationMessagePath to populate the container status message on both success and failure. FallbackToLogsOnError will use the last chunk of container log output if the termination message file is empty and the container exited with an error. The log output is limited to 2048 bytes or 80 lines, whichever is smaller. Defaults to File. Cannot be updated.",
    ["imagePullPolicy"] = "Image pull policy. One of Always, Never, IfNotPresent. Defaults to Always if :latest tag is specified, or IfNotPresent otherwise. Cannot be updated. More info: https://kubernetes.io/docs/concepts/containers/images#updating-images",
    ["securityContext"] = "SecurityContext defines the security options the container should be run with. If set, the fields of SecurityContext override the equivalent fields of PodSecurityContext. More info: https://kubernetes.io/docs/tasks/configure-pod-container/security-context/",
    ["stdin"] = "Whether this container should allocate a buffer for stdin in the container runtime. If this is not set, reads from stdin in the container will always result in EOF. Default is false.",
    ["stdinOnce"] = "Whether the container runtime should close the stdin channel after it has been opened by a single attach. When stdin is true the stdin stream will remain open across multiple attach sessions. If stdinOnce is set to true, stdin is opened on container start, is empty until the first client attaches to stdin, and then remains open and accepts data until the client disconnects, at which time stdin is closed and remains closed until the container is restarted. If this flag is false, a container processes that reads from stdin will never receive an EOF. Default is false",
    ["tty"] = "Whether this container should allocate a TTY for itself, also requires 'stdin' to be true. Default is false."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Container _) {
    return map_Container;
}

internal static map<@string, @string> map_ContainerExtendedResourceRequest = new map<@string, @string>{
    [""] = "ContainerExtendedResourceRequest has the mapping of container name, extended resource name to the device request name.",
    ["containerName"] = "The name of the container requesting resources.",
    ["resourceName"] = "The name of the extended resource in that container which gets backed by DRA.",
    ["requestName"] = "The name of the request in the special ResourceClaim which corresponds to the extended resource."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerExtendedResourceRequest _) {
    return map_ContainerExtendedResourceRequest;
}

internal static map<@string, @string> map_ContainerImage = new map<@string, @string>{
    [""] = "Describe a container image",
    ["names"] = "Names by which this image is known. e.g. [\"kubernetes.example/hyperkube:v1.0.7\", \"cloud-vendor.registry.example/cloud-vendor/hyperkube:v1.0.7\"]",
    ["sizeBytes"] = "The size of the image in bytes."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerImage _) {
    return map_ContainerImage;
}

[GoLazy] partial class lazyᴛmap_ContainerPort { internal static map<@string, @string> map_ContainerPort = new map<@string, @string>{
    [""] = "ContainerPort represents a network port in a single container.",
    ["name"] = "If specified, this must be an IANA_SVC_NAME and unique within the pod. Each named port in a pod must have a unique name. Name for the port that can be referred to by services.",
    ["hostPort"] = "Number of port to expose on the host. If specified, this must be a valid port number, 0 < x < 65536. If HostNetwork is specified, this must match ContainerPort. Most containers do not need this.",
    ["containerPort"] = "Number of port to expose on the pod's IP address. This must be a valid port number, 0 < x < 65536.",
    ["protocol"] = "Protocol for port. Must be UDP, TCP, or SCTP. Defaults to \"TCP\".",
    ["hostIP"] = "What host IP to bind the external port to."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerPort _) {
    return map_ContainerPort;
}

internal static map<@string, @string> map_ContainerResizePolicy = new map<@string, @string>{
    [""] = "ContainerResizePolicy represents resource resize policy for the container.",
    ["resourceName"] = "Name of the resource to which this resource resize policy applies. Supported values: cpu, memory.",
    ["restartPolicy"] = "Restart policy to apply when specified resource is resized. If not specified, it defaults to NotRequired."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerResizePolicy _) {
    return map_ContainerResizePolicy;
}

internal static map<@string, @string> map_ContainerRestartRule = new map<@string, @string>{
    [""] = "ContainerRestartRule describes how a container exit is handled.",
    ["action"] = "Specifies the action taken on a container exit if the requirements are satisfied. The only possible value is \"Restart\" to restart the container.",
    ["exitCodes"] = "Represents the exit codes to check on container exits."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerRestartRule _) {
    return map_ContainerRestartRule;
}

internal static map<@string, @string> map_ContainerRestartRuleOnExitCodes = new map<@string, @string>{
    [""] = "ContainerRestartRuleOnExitCodes describes the condition for handling an exited container based on its exit codes.",
    ["operator"] = "Represents the relationship between the container exit code(s) and the specified values. Possible values are: - In: the requirement is satisfied if the container exit code is in the\n  set of specified values.\n- NotIn: the requirement is satisfied if the container exit code is\n  not in the set of specified values.",
    ["values"] = "Specifies the set of values to check for container exit codes. At most 255 elements are allowed."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerRestartRuleOnExitCodes _) {
    return map_ContainerRestartRuleOnExitCodes;
}

internal static map<@string, @string> map_ContainerState = new map<@string, @string>{
    [""] = "ContainerState holds a possible state of container. Only one of its members may be specified. If none of them is specified, the default one is ContainerStateWaiting.",
    ["waiting"] = "Details about a waiting container",
    ["running"] = "Details about a running container",
    ["terminated"] = "Details about a terminated container"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerState _) {
    return map_ContainerState;
}

internal static map<@string, @string> map_ContainerStateRunning = new map<@string, @string>{
    [""] = "ContainerStateRunning is a running state of a container.",
    ["startedAt"] = "Time at which the container was last (re-)started"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerStateRunning _) {
    return map_ContainerStateRunning;
}

[GoLazy] partial class lazyᴛmap_ContainerStateTerminated { internal static map<@string, @string> map_ContainerStateTerminated = new map<@string, @string>{
    [""] = "ContainerStateTerminated is a terminated state of a container.",
    ["exitCode"] = "Exit status from the last termination of the container",
    ["signal"] = "Signal from the last termination of the container",
    ["reason"] = "(brief) reason from the last termination of the container",
    ["message"] = "Message regarding the last termination of the container",
    ["startedAt"] = "Time at which previous execution of the container started",
    ["finishedAt"] = "Time at which the container last terminated",
    ["containerID"] = "Container's ID in the format '<type>://<container_id>'"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerStateTerminated _) {
    return map_ContainerStateTerminated;
}

internal static map<@string, @string> map_ContainerStateWaiting = new map<@string, @string>{
    [""] = "ContainerStateWaiting is a waiting state of a container.",
    ["reason"] = "(brief) reason the container is not yet running.",
    ["message"] = "Message regarding why the container is not yet running."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerStateWaiting _) {
    return map_ContainerStateWaiting;
}

[GoLazy] partial class lazyᴛmap_ContainerStatus { internal static map<@string, @string> map_ContainerStatus = new map<@string, @string>{
    [""] = "ContainerStatus contains details for the current status of this container.",
    ["name"] = "Name is a DNS_LABEL representing the unique name of the container. Each container in a pod must have a unique name across all container types. Cannot be updated.",
    ["state"] = "State holds details about the container's current condition.",
    ["lastState"] = "LastTerminationState holds the last termination state of the container to help debug container crashes and restarts. This field is not populated if the container is still running and RestartCount is 0.",
    ["ready"] = "Ready specifies whether the container is currently passing its readiness check. The value will change as readiness probes keep executing. If no readiness probes are specified, this field defaults to true once the container is fully started (see Started field).\n\nThe value is typically used to determine whether a container is ready to accept traffic.",
    ["restartCount"] = "RestartCount holds the number of times the container has been restarted. Kubelet makes an effort to always increment the value, but there are cases when the state may be lost due to node restarts and then the value may be reset to 0. The value is never negative.",
    ["image"] = "Image is the name of container image that the container is running. The container image may not match the image used in the PodSpec, as it may have been resolved by the runtime. More info: https://kubernetes.io/docs/concepts/containers/images.",
    ["imageID"] = "ImageID is the image ID of the container's image. The image ID may not match the image ID of the image used in the PodSpec, as it may have been resolved by the runtime.",
    ["containerID"] = "ContainerID is the ID of the container in the format '<type>://<container_id>'. Where type is a container runtime identifier, returned from Version call of CRI API (for example \"containerd\").",
    ["started"] = "Started indicates whether the container has finished its postStart lifecycle hook and passed its startup probe. Initialized as false, becomes true after startupProbe is considered successful. Resets to false when the container is restarted, or if kubelet loses state temporarily. In both cases, startup probes will run again. Is always true when no startupProbe is defined and container is running and has passed the postStart lifecycle hook. The null value must be treated the same as false.",
    ["allocatedResources"] = "AllocatedResources represents the compute resources allocated for this container by the node. Kubelet sets this value to Container.Resources.Requests upon successful pod admission and after successfully admitting desired pod resize.",
    ["resources"] = "Resources represents the compute resource requests and limits that have been successfully enacted on the running container after it has been started or has been successfully resized.",
    ["volumeMounts"] = "Status of volume mounts.",
    ["user"] = "User represents user identity information initially attached to the first process of the container",
    ["allocatedResourcesStatus"] = "AllocatedResourcesStatus represents the status of various resources allocated for this Pod.",
    ["stopSignal"] = "StopSignal reports the effective stop signal for this container"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerStatus _) {
    return map_ContainerStatus;
}

internal static map<@string, @string> map_ContainerUser = new map<@string, @string>{
    [""] = "ContainerUser represents user identity information",
    ["linux"] = "Linux holds user identity information initially attached to the first process of the containers in Linux. Note that the actual running identity can be changed if the process has enough privilege to do so."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ContainerUser _) {
    return map_ContainerUser;
}

internal static map<@string, @string> map_DaemonEndpoint = new map<@string, @string>{
    [""] = "DaemonEndpoint contains information about a single Daemon endpoint.",
    ["Port"] = "Port number of the given endpoint."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DaemonEndpoint _) {
    return map_DaemonEndpoint;
}

internal static map<@string, @string> map_DownwardAPIProjection = new map<@string, @string>{
    [""] = "Represents downward API info for projecting into a projected volume. Note that this is identical to a downwardAPI volume source without the default mode.",
    ["items"] = "Items is a list of DownwardAPIVolume file"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DownwardAPIProjection _) {
    return map_DownwardAPIProjection;
}

[GoLazy] partial class lazyᴛmap_DownwardAPIVolumeFile { internal static map<@string, @string> map_DownwardAPIVolumeFile = new map<@string, @string>{
    [""] = "DownwardAPIVolumeFile represents information to create the file containing the pod field",
    ["path"] = "Required: Path is  the relative path name of the file to be created. Must not be absolute or contain the '..' path. Must be utf-8 encoded. The first item of the relative path must not start with '..'",
    ["fieldRef"] = "Required: Selects a field of the pod: only annotations, labels, name, namespace and uid are supported.",
    ["resourceFieldRef"] = "Selects a resource of the container: only resources limits and requests (limits.cpu, limits.memory, requests.cpu and requests.memory) are currently supported.",
    ["mode"] = "Optional: mode bits used to set permissions on this file, must be an octal value between 0000 and 0777 or a decimal value between 0 and 511. YAML accepts both octal and decimal values, JSON requires decimal values for mode bits. If not specified, the volume defaultMode will be used. This might be in conflict with other options that affect the file mode, like fsGroup, and the result can be other mode bits set.",
    ["user"] = "user is Optional: The owner UID of the created file. If specified, the item-level user field takes precedence over defaultUser. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DownwardAPIVolumeFile _) {
    return map_DownwardAPIVolumeFile;
}

internal static map<@string, @string> map_DownwardAPIVolumeSource = new map<@string, @string>{
    [""] = "DownwardAPIVolumeSource represents a volume containing downward API info. Downward API volumes support ownership management and SELinux relabeling.",
    ["items"] = "Items is a list of downward API volume file",
    ["defaultMode"] = "Optional: mode bits to use on created files by default. Must be a Optional: mode bits used to set permissions on created files by default. Must be an octal value between 0000 and 0777 or a decimal value between 0 and 511. YAML accepts both octal and decimal values, JSON requires decimal values for mode bits. Defaults to 0644. Directories within the path are not affected by this setting. This might be in conflict with other options that affect the file mode, like fsGroup, and the result can be other mode bits set.",
    ["defaultUser"] = "defaultUser is Optional: The owner UID of the created files by default. The defaultUser field is only used as a fallback when the item-level user field is unset. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DownwardAPIVolumeSource _) {
    return map_DownwardAPIVolumeSource;
}

internal static map<@string, @string> map_EmptyDirVolumeSource = new map<@string, @string>{
    [""] = "Represents an empty directory for a pod. Empty directory volumes support ownership management and SELinux relabeling.",
    ["medium"] = "medium represents what type of storage medium should back this directory. The default is \"\" which means to use the node's default medium. Must be an empty string (default) or Memory. More info: https://kubernetes.io/docs/concepts/storage/volumes#emptydir",
    ["sizeLimit"] = "sizeLimit is the total amount of local storage required for this EmptyDir volume. The size limit is also applicable for memory medium. The maximum usage on memory medium EmptyDir would be the minimum value between the SizeLimit specified here and the sum of memory limits of all containers in a pod. The default is nil which means that the limit is undefined. More info: https://kubernetes.io/docs/concepts/storage/volumes#emptydir",
    ["mode"] = "mode specifies the permission bits for the emptyDir directory, in numeric notation (e.g., 0755, 01777). Must be a value between 0000 and 01777. If not specified, defaults to 0777. This might be in conflict with other options that affect the file mode, like fsGroup. If fsGroup is specified, the fsGroup permissions will override the mode specified here. This field has no effect on Windows. This field is alpha and requires EmptyDirVolumeMode featuregate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EmptyDirVolumeSource _) {
    return map_EmptyDirVolumeSource;
}

internal static map<@string, @string> map_EndpointAddress = new map<@string, @string>{
    [""] = "EndpointAddress is a tuple that describes single IP address. Deprecated: This API is deprecated in v1.33+.",
    ["ip"] = "The IP of this endpoint. May not be loopback (127.0.0.0/8 or ::1), link-local (169.254.0.0/16 or fe80::/10), or link-local multicast (224.0.0.0/24 or ff02::/16).",
    ["hostname"] = "The Hostname of this endpoint",
    ["nodeName"] = "Optional: Node hosting this endpoint. This can be used to determine endpoints local to a node.",
    ["targetRef"] = "Reference to object providing the endpoint."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EndpointAddress _) {
    return map_EndpointAddress;
}

internal static map<@string, @string> map_EndpointPort = new map<@string, @string>{
    [""] = "EndpointPort is a tuple that describes a single port. Deprecated: This API is deprecated in v1.33+.",
    ["name"] = "The name of this port.  This must match the 'name' field in the corresponding ServicePort. Must be a DNS_LABEL. Optional only if one port is defined.",
    ["port"] = "The port number of the endpoint.",
    ["protocol"] = "The IP protocol for this port. Must be UDP, TCP, or SCTP. Default is TCP.",
    ["appProtocol"] = "The application protocol for this port. This is used as a hint for implementations to offer richer behavior for protocols that they understand. This field follows standard Kubernetes label syntax. Valid values are either:\n\n* Un-prefixed protocol names - reserved for IANA standard service names (as per RFC-6335 and https://www.iana.org/assignments/service-names).\n\n* Kubernetes-defined prefixed names:\n  * 'kubernetes.io/h2c' - HTTP/2 prior knowledge over cleartext as described in https://www.rfc-editor.org/rfc/rfc9113.html#name-starting-http-2-with-prior-\n  * 'kubernetes.io/ws'  - WebSocket over cleartext as described in https://www.rfc-editor.org/rfc/rfc6455\n  * 'kubernetes.io/wss' - WebSocket over TLS as described in https://www.rfc-editor.org/rfc/rfc6455\n\n* Other protocols should use implementation-defined prefixed names such as mycompany.com/my-custom-protocol."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EndpointPort _) {
    return map_EndpointPort;
}

internal static map<@string, @string> map_EndpointSubset = new map<@string, @string>{
    [""] = "EndpointSubset is a group of addresses with a common set of ports. The expanded set of endpoints is the Cartesian product of Addresses x Ports. For example, given:\n\n\t{\n\t  Addresses: [{\"ip\": \"10.10.1.1\"}, {\"ip\": \"10.10.2.2\"}],\n\t  Ports:     [{\"name\": \"a\", \"port\": 8675}, {\"name\": \"b\", \"port\": 309}]\n\t}\n\nThe resulting set of endpoints can be viewed as:\n\n\ta: [ 10.10.1.1:8675, 10.10.2.2:8675 ],\n\tb: [ 10.10.1.1:309, 10.10.2.2:309 ]\n\nDeprecated: This API is deprecated in v1.33+.",
    ["addresses"] = "IP addresses which offer the related ports that are marked as ready. These endpoints should be considered safe for load balancers and clients to utilize.",
    ["notReadyAddresses"] = "IP addresses which offer the related ports but are not currently marked as ready because they have not yet finished starting, have recently failed a readiness check, or have recently failed a liveness check.",
    ["ports"] = "Port numbers available on the related IP addresses."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EndpointSubset _) {
    return map_EndpointSubset;
}

internal static map<@string, @string> map_Endpoints = new map<@string, @string>{
    [""] = "Endpoints is a collection of endpoints that implement the actual service. Example:\n\n\t Name: \"mysvc\",\n\t Subsets: [\n\t   {\n\t     Addresses: [{\"ip\": \"10.10.1.1\"}, {\"ip\": \"10.10.2.2\"}],\n\t     Ports: [{\"name\": \"a\", \"port\": 8675}, {\"name\": \"b\", \"port\": 309}]\n\t   },\n\t   {\n\t     Addresses: [{\"ip\": \"10.10.3.3\"}],\n\t     Ports: [{\"name\": \"a\", \"port\": 93}, {\"name\": \"b\", \"port\": 76}]\n\t   },\n\t]\n\nEndpoints is a legacy API and does not contain information about all Service features. Use discoveryv1.EndpointSlice for complete information about Service endpoints.\n\nDeprecated: This API is deprecated in v1.33+. Use discoveryv1.EndpointSlice.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["subsets"] = "The set of all endpoints is the union of all subsets. Addresses are placed into subsets according to the IPs they share. A single address with multiple ports, some of which are ready and some of which are not (because they come from different containers) will result in the address being displayed in different subsets for the different ports. No address will appear in both Addresses and NotReadyAddresses in the same subset. Sets of addresses and ports that comprise a service."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Endpoints _) {
    return map_Endpoints;
}

internal static map<@string, @string> map_EndpointsList = new map<@string, @string>{
    [""] = "EndpointsList is a list of endpoints. Deprecated: This API is deprecated in v1.33+.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of endpoints."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EndpointsList _) {
    return map_EndpointsList;
}

internal static map<@string, @string> map_EnvFromSource = new map<@string, @string>{
    [""] = "EnvFromSource represents the source of a set of ConfigMaps or Secrets",
    ["prefix"] = "Optional text to prepend to the name of each environment variable. May consist of any printable ASCII characters except '='.",
    ["configMapRef"] = "The ConfigMap to select from",
    ["secretRef"] = "The Secret to select from"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EnvFromSource _) {
    return map_EnvFromSource;
}

internal static map<@string, @string> map_EnvVar = new map<@string, @string>{
    [""] = "EnvVar represents an environment variable present in a Container.",
    ["name"] = "Name of the environment variable. May consist of any printable ASCII characters except '='.",
    ["value"] = "Variable references $(VAR_NAME) are expanded using the previously defined environment variables in the container and any service environment variables. If a variable cannot be resolved, the reference in the input string will be unchanged. Double $$ are reduced to a single $, which allows for escaping the $(VAR_NAME) syntax: i.e. \"$$(VAR_NAME)\" will produce the string literal \"$(VAR_NAME)\". Escaped references will never be expanded, regardless of whether the variable exists or not. Defaults to \"\".",
    ["valueFrom"] = "Source for the environment variable's value. Cannot be used if value is not empty."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EnvVar _) {
    return map_EnvVar;
}

[GoLazy] partial class lazyᴛmap_EnvVarSource { internal static map<@string, @string> map_EnvVarSource = new map<@string, @string>{
    [""] = "EnvVarSource represents a source for the value of an EnvVar.",
    ["fieldRef"] = "Selects a field of the pod: supports metadata.name, metadata.namespace, `metadata.labels['<KEY>']`, `metadata.annotations['<KEY>']`, spec.nodeName, spec.serviceAccountName, status.hostIP, status.podIP, status.podIPs.",
    ["resourceFieldRef"] = "Selects a resource of the container: only resources limits and requests (limits.cpu, limits.memory, limits.ephemeral-storage, requests.cpu, requests.memory and requests.ephemeral-storage) are currently supported.",
    ["configMapKeyRef"] = "Selects a key of a ConfigMap.",
    ["secretKeyRef"] = "Selects a key of a secret in the pod's namespace",
    ["fileKeyRef"] = "FileKeyRef selects a key of the env file. Requires the EnvFiles feature gate to be enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EnvVarSource _) {
    return map_EnvVarSource;
}

internal static map<@string, @string> map_EphemeralContainer = new map<@string, @string>{
    [""] = "An EphemeralContainer is a temporary container that you may add to an existing Pod for user-initiated activities such as debugging. Ephemeral containers have no resource or scheduling guarantees, and they will not be restarted when they exit or when a Pod is removed or restarted. The kubelet may evict a Pod if an ephemeral container causes the Pod to exceed its resource allocation.\n\nTo add an ephemeral container, use the ephemeralcontainers subresource of an existing Pod. Ephemeral containers may not be removed or restarted.",
    ["targetContainerName"] = "If set, the name of the container from PodSpec that this ephemeral container targets. The ephemeral container will be run in the namespaces (IPC, PID, etc) of this container. If not set then the ephemeral container uses the namespaces configured in the Pod spec.\n\nThe container runtime must implement support for this feature. If the runtime does not support namespace targeting then the result of setting this field is undefined."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EphemeralContainer _) {
    return map_EphemeralContainer;
}

[GoLazy] partial class lazyᴛmap_EphemeralContainerCommon { internal static map<@string, @string> map_EphemeralContainerCommon = new map<@string, @string>{
    [""] = "EphemeralContainerCommon is a copy of all fields in Container to be inlined in EphemeralContainer. This separate type allows easy conversion from EphemeralContainer to Container and allows separate documentation for the fields of EphemeralContainer. When a new field is added to Container it must be added here as well.",
    ["name"] = "Name of the ephemeral container specified as a DNS_LABEL. This name must be unique among all containers, init containers and ephemeral containers.",
    ["image"] = "Container image name. More info: https://kubernetes.io/docs/concepts/containers/images",
    ["command"] = "Entrypoint array. Not executed within a shell. The image's ENTRYPOINT is used if this is not provided. Variable references $(VAR_NAME) are expanded using the container's environment. If a variable cannot be resolved, the reference in the input string will be unchanged. Double $$ are reduced to a single $, which allows for escaping the $(VAR_NAME) syntax: i.e. \"$$(VAR_NAME)\" will produce the string literal \"$(VAR_NAME)\". Escaped references will never be expanded, regardless of whether the variable exists or not. Cannot be updated. More info: https://kubernetes.io/docs/tasks/inject-data-application/define-command-argument-container/#running-a-command-in-a-shell",
    ["args"] = "Arguments to the entrypoint. The image's CMD is used if this is not provided. Variable references $(VAR_NAME) are expanded using the container's environment. If a variable cannot be resolved, the reference in the input string will be unchanged. Double $$ are reduced to a single $, which allows for escaping the $(VAR_NAME) syntax: i.e. \"$$(VAR_NAME)\" will produce the string literal \"$(VAR_NAME)\". Escaped references will never be expanded, regardless of whether the variable exists or not. Cannot be updated. More info: https://kubernetes.io/docs/tasks/inject-data-application/define-command-argument-container/#running-a-command-in-a-shell",
    ["workingDir"] = "Container's working directory. If not specified, the container runtime's default will be used, which might be configured in the container image. Cannot be updated.",
    ["ports"] = "Ports are not allowed for ephemeral containers.",
    ["envFrom"] = "List of sources to populate environment variables in the container. The keys defined within a source may consist of any printable ASCII characters except '='. When a key exists in multiple sources, the value associated with the last source will take precedence. Values defined by an Env with a duplicate key will take precedence. Cannot be updated.",
    ["env"] = "List of environment variables to set in the container. Cannot be updated.",
    ["resources"] = "Resources are not allowed for ephemeral containers. Ephemeral containers use spare resources already allocated to the pod.",
    ["resizePolicy"] = "Resources resize policy for the container.",
    ["restartPolicy"] = "Restart policy for the container to manage the restart behavior of each container within a pod. You cannot set this field on ephemeral containers.",
    ["restartPolicyRules"] = "Represents a list of rules to be checked to determine if the container should be restarted on exit. You cannot set this field on ephemeral containers.",
    ["volumeMounts"] = "Pod volumes to mount into the container's filesystem. Subpath mounts are not allowed for ephemeral containers. Cannot be updated.",
    ["volumeDevices"] = "volumeDevices is the list of block devices to be used by the container.",
    ["livenessProbe"] = "Probes are not allowed for ephemeral containers.",
    ["readinessProbe"] = "Probes are not allowed for ephemeral containers.",
    ["startupProbe"] = "Probes are not allowed for ephemeral containers.",
    ["lifecycle"] = "Lifecycle is not allowed for ephemeral containers.",
    ["terminationMessagePath"] = "Optional: Path at which the file to which the container's termination message will be written is mounted into the container's filesystem. Message written is intended to be brief final status, such as an assertion failure message. Will be truncated by the node if greater than 4096 bytes. The total message length across all containers will be limited to 12kb. Defaults to /dev/termination-log. Cannot be updated.",
    ["terminationMessagePolicy"] = "Indicate how the termination message should be populated. File will use the contents of terminationMessagePath to populate the container status message on both success and failure. FallbackToLogsOnError will use the last chunk of container log output if the termination message file is empty and the container exited with an error. The log output is limited to 2048 bytes or 80 lines, whichever is smaller. Defaults to File. Cannot be updated.",
    ["imagePullPolicy"] = "Image pull policy. One of Always, Never, IfNotPresent. Defaults to Always if :latest tag is specified, or IfNotPresent otherwise. Cannot be updated. More info: https://kubernetes.io/docs/concepts/containers/images#updating-images",
    ["securityContext"] = "Optional: SecurityContext defines the security options the ephemeral container should be run with. If set, the fields of SecurityContext override the equivalent fields of PodSecurityContext.",
    ["stdin"] = "Whether this container should allocate a buffer for stdin in the container runtime. If this is not set, reads from stdin in the container will always result in EOF. Default is false.",
    ["stdinOnce"] = "Whether the container runtime should close the stdin channel after it has been opened by a single attach. When stdin is true the stdin stream will remain open across multiple attach sessions. If stdinOnce is set to true, stdin is opened on container start, is empty until the first client attaches to stdin, and then remains open and accepts data until the client disconnects, at which time stdin is closed and remains closed until the container is restarted. If this flag is false, a container processes that reads from stdin will never receive an EOF. Default is false",
    ["tty"] = "Whether this container should allocate a TTY for itself, also requires 'stdin' to be true. Default is false."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EphemeralContainerCommon _) {
    return map_EphemeralContainerCommon;
}

internal static map<@string, @string> map_EphemeralVolumeSource = new map<@string, @string>{
    [""] = "Represents an ephemeral volume that is handled by a normal storage driver.",
    ["volumeClaimTemplate"] = "Will be used to create a stand-alone PVC to provision the volume. The pod in which this EphemeralVolumeSource is embedded will be the owner of the PVC, i.e. the PVC will be deleted together with the pod.  The name of the PVC will be `<pod name>-<volume name>` where `<volume name>` is the name from the `PodSpec.Volumes` array entry. Pod validation will reject the pod if the concatenated name is not valid for a PVC (for example, too long).\n\nAn existing PVC with that name that is not owned by the pod will *not* be used for the pod to avoid using an unrelated volume by mistake. Starting the pod is then blocked until the unrelated PVC is removed. If such a pre-created PVC is meant to be used by the pod, the PVC has to updated with an owner reference to the pod once the pod exists. Normally this should not be necessary, but it may be useful when manually reconstructing a broken cluster.\n\nThis field is read-only and no changes will be made by Kubernetes to the PVC after it has been created.\n\nRequired, must not be nil."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EphemeralVolumeSource _) {
    return map_EphemeralVolumeSource;
}

[GoLazy] partial class lazyᴛmap_Event { internal static map<@string, @string> map_Event = new map<@string, @string>{
    [""] = "Event is a report of an event somewhere in the cluster.  Events have a limited retention time and triggers and messages may evolve with time.  Event consumers should not rely on the timing of an event with a given Reason reflecting a consistent underlying trigger, or the continued existence of events with that Reason.  Events should be treated as informative, best-effort, supplemental data.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["involvedObject"] = "The object that this event is about.",
    ["reason"] = "This should be a short, machine understandable string that gives the reason for the transition into the object's current status.",
    ["message"] = "A human-readable description of the status of this operation.",
    ["source"] = "The component reporting this event. Should be a short machine understandable string.",
    ["firstTimestamp"] = "The time at which the event was first recorded. (Time of server receipt is in TypeMeta.)",
    ["lastTimestamp"] = "The time at which the most recent occurrence of this event was recorded.",
    ["count"] = "The number of times this event has occurred.",
    ["type"] = "Type of this event (Normal, Warning), new types could be added in the future",
    ["eventTime"] = "Time when this Event was first observed.",
    ["series"] = "Data about the Event series this event represents or nil if it's a singleton Event.",
    ["action"] = "What action was taken/failed regarding to the Regarding object.",
    ["related"] = "Optional secondary object for more complex actions.",
    ["reportingComponent"] = "Name of the controller that emitted this Event, e.g. `kubernetes.io/kubelet`.",
    ["reportingInstance"] = "ID of the controller instance, e.g. `kubelet-xyzf`."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Event _) {
    return map_Event;
}

internal static map<@string, @string> map_EventList = new map<@string, @string>{
    [""] = "EventList is a list of events.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of events"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EventList _) {
    return map_EventList;
}

internal static map<@string, @string> map_EventSeries = new map<@string, @string>{
    [""] = "EventSeries contain information on series of events, i.e. thing that was/is happening continuously for some time.",
    ["count"] = "Number of occurrences in this series up to the last heartbeat time",
    ["lastObservedTime"] = "Time of the last occurrence observed"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EventSeries _) {
    return map_EventSeries;
}

internal static map<@string, @string> map_EventSource = new map<@string, @string>{
    [""] = "EventSource contains information for an event.",
    ["component"] = "Component from which the event is generated.",
    ["host"] = "Node name on which the event is generated."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EventSource _) {
    return map_EventSource;
}

internal static map<@string, @string> map_EvictionResponder = new map<@string, @string>{
    [""] = "EvictionResponder allows you to specify the responder reacting to an Eviction. Responders should observe and communicate through the Eviction Resource API to help with the graceful eviction of a target (e.g. termination of a pod).",
    ["name"] = "name allows you to identify the responder responding to the Eviction.\n\nIt must be a valid domain-prefixed key (such as \"acme.io/foo\"). Domain names *.k8s.io and *.kubernetes.io are reserved. This field must be unique for each responder. This field is required.",
    ["priority"] = "priority for this responder. Higher priorities are selected first by the evictionrequest-controller. If there are responders with the same priority, the responder whose domain name comes first in the alphabetical higher domain order, will be picked. This means that the top domain labels are compared alphabetically first, followed by the lower domain labels. The key is compared last.\n\nThe responder that is the managing controller of the pod should set the value of this field to 10000 to allow both for preemption or fallback registration by other responders.\n\nThe minimum value is 0 and the maximum value is 100000. The interval 0-999 is reserved for responders with *.k8s.io suffix. This field is required."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ EvictionResponder _) {
    return map_EvictionResponder;
}

internal static map<@string, @string> map_ExecAction = new map<@string, @string>{
    [""] = "ExecAction describes a \"run in container\" action.",
    ["command"] = "Command is the command line to execute inside the container, the working directory for the command  is root ('/') in the container's filesystem. The command is simply exec'd, it is not run inside a shell, so traditional shell instructions ('|', etc) won't work. To use a shell, you need to explicitly call out to that shell. Exit status of 0 is treated as live/healthy and non-zero is unhealthy."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ExecAction _) {
    return map_ExecAction;
}

[GoLazy] partial class lazyᴛmap_FCVolumeSource { internal static map<@string, @string> map_FCVolumeSource = new map<@string, @string>{
    [""] = "Represents a Fibre Channel volume. Fibre Channel volumes can only be mounted as read/write once. Fibre Channel volumes support ownership management and SELinux relabeling.",
    ["targetWWNs"] = "targetWWNs is Optional: FC target worldwide names (WWNs)",
    ["lun"] = "lun is Optional: FC target lun number",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified.",
    ["readOnly"] = "readOnly is Optional: Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["wwids"] = "wwids Optional: FC volume world wide identifiers (wwids) Either wwids or combination of targetWWNs and lun must be set, but not both simultaneously."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FCVolumeSource _) {
    return map_FCVolumeSource;
}

internal static map<@string, @string> map_FileKeySelector = new map<@string, @string>{
    [""] = "FileKeySelector selects a key of the env file.",
    ["volumeName"] = "The name of the volume mount containing the env file.",
    ["path"] = "The path within the volume from which to select the file. Must be relative and may not contain the '..' path or start with '..'.",
    ["key"] = "The key within the env file. An invalid key will prevent the pod from starting. The keys defined within a source may consist of any printable ASCII characters except '='. During Alpha stage of the EnvFiles feature gate, the key size is limited to 128 characters.",
    ["optional"] = "Specify whether the file or its key must be defined. If the file or key does not exist, then the env var is not published. If optional is set to true and the specified key does not exist, the environment variable will not be set in the Pod's containers.\n\nIf optional is set to false and the specified key does not exist, an error will be returned during Pod creation."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FileKeySelector _) {
    return map_FileKeySelector;
}

[GoLazy] partial class lazyᴛmap_FlexPersistentVolumeSource { internal static map<@string, @string> map_FlexPersistentVolumeSource = new map<@string, @string>{
    [""] = "FlexPersistentVolumeSource represents a generic persistent volume resource that is provisioned/attached using an exec based plugin.",
    ["driver"] = "driver is the name of the driver to use for this volume.",
    ["fsType"] = "fsType is the Filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". The default filesystem depends on FlexVolume script.",
    ["secretRef"] = "secretRef is Optional: SecretRef is reference to the secret object containing sensitive information to pass to the plugin scripts. This may be empty if no secret object is specified. If the secret object contains more than one secret, all secrets are passed to the plugin scripts.",
    ["readOnly"] = "readOnly is Optional: defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["options"] = "options is Optional: this field holds extra command options if any."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FlexPersistentVolumeSource _) {
    return map_FlexPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_FlexVolumeSource { internal static map<@string, @string> map_FlexVolumeSource = new map<@string, @string>{
    [""] = "FlexVolume represents a generic volume resource that is provisioned/attached using an exec based plugin.",
    ["driver"] = "driver is the name of the driver to use for this volume.",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". The default filesystem depends on FlexVolume script.",
    ["secretRef"] = "secretRef is Optional: secretRef is reference to the secret object containing sensitive information to pass to the plugin scripts. This may be empty if no secret object is specified. If the secret object contains more than one secret, all secrets are passed to the plugin scripts.",
    ["readOnly"] = "readOnly is Optional: defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["options"] = "options is Optional: this field holds extra command options if any."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FlexVolumeSource _) {
    return map_FlexVolumeSource;
}

internal static map<@string, @string> map_FlockerVolumeSource = new map<@string, @string>{
    [""] = "Represents a Flocker volume mounted by the Flocker agent. One and only one of datasetName and datasetUUID should be set. Flocker volumes do not support ownership management or SELinux relabeling.",
    ["datasetName"] = "datasetName is Name of the dataset stored as metadata -> name on the dataset for Flocker should be considered as deprecated",
    ["datasetUUID"] = "datasetUUID is the UUID of the dataset. This is unique identifier of a Flocker dataset"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ FlockerVolumeSource _) {
    return map_FlockerVolumeSource;
}

internal static map<@string, @string> map_GCEPersistentDiskVolumeSource = new map<@string, @string>{
    [""] = "Represents a Persistent Disk resource in Google Compute Engine.\n\nA GCE PD must exist before mounting to a container. The disk must also be in the same GCE project and zone as the kubelet. A GCE PD can only be mounted as read/write once or read-only many times. GCE PDs support ownership management and SELinux relabeling.",
    ["pdName"] = "pdName is unique name of the PD resource in GCE. Used to identify the disk in GCE. More info: https://kubernetes.io/docs/concepts/storage/volumes#gcepersistentdisk",
    ["fsType"] = "fsType is filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#gcepersistentdisk",
    ["partition"] = "partition is the partition in the volume that you want to mount. If omitted, the default is to mount by volume name. Examples: For volume /dev/sda1, you specify the partition as \"1\". Similarly, the volume partition for /dev/sda is \"0\" (or you can leave the property empty). More info: https://kubernetes.io/docs/concepts/storage/volumes#gcepersistentdisk",
    ["readOnly"] = "readOnly here will force the ReadOnly setting in VolumeMounts. Defaults to false. More info: https://kubernetes.io/docs/concepts/storage/volumes#gcepersistentdisk"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ GCEPersistentDiskVolumeSource _) {
    return map_GCEPersistentDiskVolumeSource;
}

internal static map<@string, @string> map_GRPCAction = new map<@string, @string>{
    [""] = "GRPCAction specifies an action involving a GRPC service.",
    ["port"] = "Port number of the gRPC service. Number must be in the range 1 to 65535.",
    ["service"] = "Service is the name of the service to place in the gRPC HealthCheckRequest (see https://github.com/grpc/grpc/blob/master/doc/health-checking.md).\n\nIf this is not specified, the default behavior is defined by gRPC.",
    ["mode"] = "mode specifies the connection mode for the gRPC health probe. Set to \"TLS\" to use TLS without certificate verification. Set to \"Plaintext\" to use a plaintext (insecure) connection explicitly. If not specified, the probe uses a plaintext (insecure) connection."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ GRPCAction _) {
    return map_GRPCAction;
}

internal static map<@string, @string> map_GitRepoVolumeSource = new map<@string, @string>{
    [""] = "Represents a volume that is populated with the contents of a git repository. Git repo volumes do not support ownership management. Git repo volumes support SELinux relabeling.\n\nDEPRECATED: GitRepo is deprecated. To provision a container with a git repo, mount an EmptyDir into an InitContainer that clones the repo using git, then mount the EmptyDir into the Pod's container.",
    ["repository"] = "repository is the URL",
    ["revision"] = "revision is the commit hash for the specified revision.",
    ["directory"] = "directory is the target directory name. Must not contain or start with '..'.  If '.' is supplied, the volume directory will be the git repository.  Otherwise, if specified, the volume will contain the git repository in the subdirectory with the given name."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ GitRepoVolumeSource _) {
    return map_GitRepoVolumeSource;
}

internal static map<@string, @string> map_GlusterfsPersistentVolumeSource = new map<@string, @string>{
    [""] = "Represents a Glusterfs mount that lasts the lifetime of a pod. Glusterfs volumes do not support ownership management or SELinux relabeling.",
    ["endpoints"] = "endpoints is the endpoint name that details Glusterfs topology. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod",
    ["path"] = "path is the Glusterfs volume path. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod",
    ["readOnly"] = "readOnly here will force the Glusterfs volume to be mounted with read-only permissions. Defaults to false. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod",
    ["endpointsNamespace"] = "endpointsNamespace is the namespace that contains Glusterfs endpoint. If this field is empty, the EndpointNamespace defaults to the same namespace as the bound PVC. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ GlusterfsPersistentVolumeSource _) {
    return map_GlusterfsPersistentVolumeSource;
}

internal static map<@string, @string> map_GlusterfsVolumeSource = new map<@string, @string>{
    [""] = "Represents a Glusterfs mount that lasts the lifetime of a pod. Glusterfs volumes do not support ownership management or SELinux relabeling.",
    ["endpoints"] = "endpoints is the endpoint name that details Glusterfs topology.",
    ["path"] = "path is the Glusterfs volume path. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod",
    ["readOnly"] = "readOnly here will force the Glusterfs volume to be mounted with read-only permissions. Defaults to false. More info: https://examples.k8s.io/volumes/glusterfs/README.md#create-a-pod"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ GlusterfsVolumeSource _) {
    return map_GlusterfsVolumeSource;
}

[GoLazy] partial class lazyᴛmap_HTTPGetAction { internal static map<@string, @string> map_HTTPGetAction = new map<@string, @string>{
    [""] = "HTTPGetAction describes an action based on HTTP Get requests.",
    ["path"] = "Path to access on the HTTP server.",
    ["port"] = "Name or number of the port to access on the container. Number must be in the range 1 to 65535. Name must be an IANA_SVC_NAME.",
    ["host"] = "Host name to connect to, defaults to the pod IP. You probably want to set \"Host\" in httpHeaders instead.",
    ["scheme"] = "Scheme to use for connecting to the host. Defaults to HTTP.",
    ["httpHeaders"] = "Custom headers to set in the request. HTTP allows repeated headers.",
    ["protocol"] = "Protocol selects the wire protocol for the probe connection. Nil defaults to HTTP/1.1."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HTTPGetAction _) {
    return map_HTTPGetAction;
}

internal static map<@string, @string> map_HTTPHeader = new map<@string, @string>{
    [""] = "HTTPHeader describes a custom header to be used in HTTP probes",
    ["name"] = "The header field name. This will be canonicalized upon output, so case-variant names will be understood as the same header.",
    ["value"] = "The header field value"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HTTPHeader _) {
    return map_HTTPHeader;
}

internal static map<@string, @string> map_HostAlias = new map<@string, @string>{
    [""] = "HostAlias holds the mapping between IP and hostnames that will be injected as an entry in the pod's hosts file.",
    ["ip"] = "IP address of the host file entry.",
    ["hostnames"] = "Hostnames for the above IP address."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HostAlias _) {
    return map_HostAlias;
}

internal static map<@string, @string> map_HostIP = new map<@string, @string>{
    [""] = "HostIP represents a single IP address allocated to the host.",
    ["ip"] = "IP is the IP address assigned to the host"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HostIP _) {
    return map_HostIP;
}

internal static map<@string, @string> map_HostPathVolumeSource = new map<@string, @string>{
    [""] = "Represents a host path mapped into a pod. Host path volumes do not support ownership management or SELinux relabeling.",
    ["path"] = "path of the directory on the host. If the path is a symlink, it will follow the link to the real path. More info: https://kubernetes.io/docs/concepts/storage/volumes#hostpath",
    ["type"] = "type for HostPath Volume Defaults to \"\" More info: https://kubernetes.io/docs/concepts/storage/volumes#hostpath"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ HostPathVolumeSource _) {
    return map_HostPathVolumeSource;
}

[GoLazy] partial class lazyᴛmap_ISCSIPersistentVolumeSource { internal static map<@string, @string> map_ISCSIPersistentVolumeSource = new map<@string, @string>{
    [""] = "ISCSIPersistentVolumeSource represents an ISCSI disk. ISCSI volumes can only be mounted as read/write once. ISCSI volumes support ownership management and SELinux relabeling.",
    ["targetPortal"] = "targetPortal is iSCSI Target Portal. The Portal is either an IP or ip_addr:port if the port is other than default (typically TCP ports 860 and 3260).",
    ["iqn"] = "iqn is Target iSCSI Qualified Name.",
    ["lun"] = "lun is iSCSI Target Lun number.",
    ["iscsiInterface"] = "iscsiInterface is the interface Name that uses an iSCSI transport. Defaults to 'default' (tcp).",
    ["fsType"] = "fsType is the filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#iscsi",
    ["readOnly"] = "readOnly here will force the ReadOnly setting in VolumeMounts. Defaults to false.",
    ["portals"] = "portals is the iSCSI Target Portal List. The Portal is either an IP or ip_addr:port if the port is other than default (typically TCP ports 860 and 3260).",
    ["chapAuthDiscovery"] = "chapAuthDiscovery defines whether support iSCSI Discovery CHAP authentication",
    ["chapAuthSession"] = "chapAuthSession defines whether support iSCSI Session CHAP authentication",
    ["secretRef"] = "secretRef is the CHAP Secret for iSCSI target and initiator authentication",
    ["initiatorName"] = "initiatorName is the custom iSCSI Initiator Name. If initiatorName is specified with iscsiInterface simultaneously, new iSCSI interface <target portal>:<volume name> will be created for the connection."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ISCSIPersistentVolumeSource _) {
    return map_ISCSIPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_ISCSIVolumeSource { internal static map<@string, @string> map_ISCSIVolumeSource = new map<@string, @string>{
    [""] = "Represents an ISCSI disk. ISCSI volumes can only be mounted as read/write once. ISCSI volumes support ownership management and SELinux relabeling.",
    ["targetPortal"] = "targetPortal is iSCSI Target Portal. The Portal is either an IP or ip_addr:port if the port is other than default (typically TCP ports 860 and 3260).",
    ["iqn"] = "iqn is the target iSCSI Qualified Name.",
    ["lun"] = "lun represents iSCSI Target Lun number.",
    ["iscsiInterface"] = "iscsiInterface is the interface Name that uses an iSCSI transport. Defaults to 'default' (tcp).",
    ["fsType"] = "fsType is the filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#iscsi",
    ["readOnly"] = "readOnly here will force the ReadOnly setting in VolumeMounts. Defaults to false.",
    ["portals"] = "portals is the iSCSI Target Portal List. The portal is either an IP or ip_addr:port if the port is other than default (typically TCP ports 860 and 3260).",
    ["chapAuthDiscovery"] = "chapAuthDiscovery defines whether support iSCSI Discovery CHAP authentication",
    ["chapAuthSession"] = "chapAuthSession defines whether support iSCSI Session CHAP authentication",
    ["secretRef"] = "secretRef is the CHAP Secret for iSCSI target and initiator authentication",
    ["initiatorName"] = "initiatorName is the custom iSCSI Initiator Name. If initiatorName is specified with iscsiInterface simultaneously, new iSCSI interface <target portal>:<volume name> will be created for the connection."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ISCSIVolumeSource _) {
    return map_ISCSIVolumeSource;
}

internal static map<@string, @string> map_ImageVolumeSource = new map<@string, @string>{
    [""] = "ImageVolumeSource represents a image volume resource.",
    ["reference"] = "Required: Image or artifact reference to be used. Behaves in the same way as pod.spec.containers[*].image. Pull secrets will be assembled in the same way as for the container image by looking up node credentials, SA image pull secrets, and pod spec image pull secrets. More info: https://kubernetes.io/docs/concepts/containers/images This field is optional to allow higher level config management to default or override container images in workload controllers like Deployments and StatefulSets.",
    ["pullPolicy"] = "Policy for pulling OCI objects. Possible values are: Always: the kubelet always attempts to pull the reference. Container creation will fail If the pull fails. Never: the kubelet never pulls the reference and only uses a local image or artifact. Container creation will fail if the reference isn't present. IfNotPresent: the kubelet pulls if the reference isn't already present on disk. Container creation will fail if the reference isn't present and the pull fails. Defaults to Always if :latest tag is specified, or IfNotPresent otherwise."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ImageVolumeSource _) {
    return map_ImageVolumeSource;
}

internal static map<@string, @string> map_ImageVolumeStatus = new map<@string, @string>{
    [""] = "ImageVolumeStatus represents the image-based volume status.",
    ["imageRef"] = "ImageRef is the digest of the image used for this volume. It should have a value that's similar to the pod's status.containerStatuses[i].imageID. The ImageRef length should not exceed 256 characters."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ImageVolumeStatus _) {
    return map_ImageVolumeStatus;
}

internal static map<@string, @string> map_KeyToPath = new map<@string, @string>{
    [""] = "Maps a string key to a path within a volume.",
    ["key"] = "key is the key to project.",
    ["path"] = "path is the relative path of the file to map the key to. May not be an absolute path. May not contain the path element '..'. May not start with the string '..'.",
    ["mode"] = "mode is Optional: mode bits used to set permissions on this file. Must be an octal value between 0000 and 0777 or a decimal value between 0 and 511. YAML accepts both octal and decimal values, JSON requires decimal values for mode bits. If not specified, the volume defaultMode will be used. This might be in conflict with other options that affect the file mode, like fsGroup, and the result can be other mode bits set.",
    ["user"] = "user is Optional: The owner UID of the created file. If specified, the item-level user field takes precedence over defaultUser. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ KeyToPath _) {
    return map_KeyToPath;
}

internal static map<@string, @string> map_Lifecycle = new map<@string, @string>{
    [""] = "Lifecycle describes actions that the management system should take in response to container lifecycle events. For the PostStart and PreStop lifecycle handlers, management of the container blocks until the action is complete, unless the container process fails, in which case the handler is aborted.",
    ["postStart"] = "PostStart is called immediately after a container is created. If the handler fails, the container is terminated and restarted according to its restart policy. Other management of the container blocks until the hook completes. More info: https://kubernetes.io/docs/concepts/containers/container-lifecycle-hooks/#container-hooks",
    ["preStop"] = "PreStop is called immediately before a container is terminated due to an API request or management event such as liveness/startup probe failure, preemption, resource contention, etc. The handler is not called if the container crashes or exits. The Pod's termination grace period countdown begins before the PreStop hook is executed. Regardless of the outcome of the handler, the container will eventually terminate within the Pod's termination grace period (unless delayed by finalizers). Other management of the container blocks until the hook completes or until the termination grace period is reached. More info: https://kubernetes.io/docs/concepts/containers/container-lifecycle-hooks/#container-hooks",
    ["stopSignal"] = "StopSignal defines which signal will be sent to a container when it is being stopped. If not specified, the default is defined by the container runtime in use. StopSignal can only be set for Pods with a non-empty .spec.os.name"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Lifecycle _) {
    return map_Lifecycle;
}

internal static map<@string, @string> map_LifecycleHandler = new map<@string, @string>{
    [""] = "LifecycleHandler defines a specific action that should be taken in a lifecycle hook. One and only one of the fields, except TCPSocket must be specified.",
    ["exec"] = "Exec specifies a command to execute in the container.",
    ["httpGet"] = "HTTPGet specifies an HTTP GET request to perform.",
    ["tcpSocket"] = "Deprecated. TCPSocket is NOT supported as a LifecycleHandler and kept for backward compatibility. There is no validation of this field and lifecycle hooks will fail at runtime when it is specified.",
    ["sleep"] = "Sleep represents a duration that the container should sleep."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LifecycleHandler _) {
    return map_LifecycleHandler;
}

internal static map<@string, @string> map_LimitRange = new map<@string, @string>{
    [""] = "LimitRange sets resource usage limits for each kind of resource in a Namespace.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the limits enforced. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LimitRange _) {
    return map_LimitRange;
}

[GoLazy] partial class lazyᴛmap_LimitRangeItem { internal static map<@string, @string> map_LimitRangeItem = new map<@string, @string>{
    [""] = "LimitRangeItem defines a min/max usage limit for any resource that matches on kind.",
    ["type"] = "Type of resource that this limit applies to.",
    ["max"] = "Max usage constraints on this kind by resource name.",
    ["min"] = "Min usage constraints on this kind by resource name.",
    ["default"] = "Default resource requirement limit value by resource name if resource limit is omitted.",
    ["defaultRequest"] = "DefaultRequest is the default resource requirement request value by resource name if resource request is omitted.",
    ["maxLimitRequestRatio"] = "MaxLimitRequestRatio if specified, the named resource must have a request and limit that are both non-zero where limit divided by request is less than or equal to the enumerated value; this represents the max burst for the named resource."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LimitRangeItem _) {
    return map_LimitRangeItem;
}

internal static map<@string, @string> map_LimitRangeList = new map<@string, @string>{
    [""] = "LimitRangeList is a list of LimitRange items.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "Items is a list of LimitRange objects. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LimitRangeList _) {
    return map_LimitRangeList;
}

internal static map<@string, @string> map_LimitRangeSpec = new map<@string, @string>{
    [""] = "LimitRangeSpec defines a min/max usage limit for resources that match on kind.",
    ["limits"] = "Limits is the list of LimitRangeItem objects that are enforced."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LimitRangeSpec _) {
    return map_LimitRangeSpec;
}

internal static map<@string, @string> map_LinuxContainerUser = new map<@string, @string>{
    [""] = "LinuxContainerUser represents user identity information in Linux containers",
    ["uid"] = "UID is the primary uid initially attached to the first process in the container",
    ["gid"] = "GID is the primary gid initially attached to the first process in the container",
    ["supplementalGroups"] = "SupplementalGroups are the supplemental groups initially attached to the first process in the container"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LinuxContainerUser _) {
    return map_LinuxContainerUser;
}

internal static map<@string, @string> map_LoadBalancerIngress = new map<@string, @string>{
    [""] = "LoadBalancerIngress represents the status of a load-balancer ingress point: traffic intended for the service should be sent to an ingress point.",
    ["ip"] = "IP is set for load-balancer ingress points that are IP based (typically GCE or OpenStack load-balancers)",
    ["hostname"] = "Hostname is set for load-balancer ingress points that are DNS based (typically AWS load-balancers)",
    ["ipMode"] = "IPMode specifies how the load-balancer IP behaves, and may only be specified when the ip field is specified. Setting this to \"VIP\" indicates that traffic is delivered to the node with the destination set to the load-balancer's IP and port. Setting this to \"Proxy\" indicates that traffic is delivered to the node or pod with the destination set to the node's IP and node port or the pod's IP and port. Service implementations may use this information to adjust traffic routing.",
    ["ports"] = "Ports is a list of records of service ports If used, every port defined in the service should have an entry in it"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LoadBalancerIngress _) {
    return map_LoadBalancerIngress;
}

internal static map<@string, @string> map_LoadBalancerStatus = new map<@string, @string>{
    [""] = "LoadBalancerStatus represents the status of a load-balancer.",
    ["ingress"] = "Ingress is a list containing ingress points for the load-balancer. Traffic intended for the service should be sent to these ingress points."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LoadBalancerStatus _) {
    return map_LoadBalancerStatus;
}

internal static map<@string, @string> map_LocalObjectReference = new map<@string, @string>{
    [""] = "LocalObjectReference contains enough information to let you locate the referenced object inside the same namespace.",
    ["name"] = "Name of the referent. This field is effectively required, but due to backwards compatibility is allowed to be empty. Instances of this type with an empty value here are almost certainly wrong. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LocalObjectReference _) {
    return map_LocalObjectReference;
}

internal static map<@string, @string> map_LocalVolumeSource = new map<@string, @string>{
    [""] = "Local represents directly-attached storage with node affinity",
    ["path"] = "path of the full path to the volume on the node. It can be either a directory or block device (disk, partition, ...).",
    ["fsType"] = "fsType is the filesystem type to mount. It applies only when the Path is a block device. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". The default value is to auto-select a filesystem if unspecified."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LocalVolumeSource _) {
    return map_LocalVolumeSource;
}

internal static map<@string, @string> map_ModifyVolumeStatus = new map<@string, @string>{
    [""] = "ModifyVolumeStatus represents the status object of ControllerModifyVolume operation",
    ["targetVolumeAttributesClassName"] = "targetVolumeAttributesClassName is the name of the VolumeAttributesClass the PVC currently being reconciled",
    ["status"] = "status is the status of the ControllerModifyVolume operation. It can be in any of following states:\n - Pending\n   Pending indicates that the PersistentVolumeClaim cannot be modified due to unmet requirements, such as\n   the specified VolumeAttributesClass not existing.\n - InProgress\n   InProgress indicates that the volume is being modified.\n - Infeasible\n  Infeasible indicates that the request has been rejected as invalid by the CSI driver. To\n\t  resolve the error, a valid VolumeAttributesClass needs to be specified.\nNote: New statuses can be added in the future. Consumers should check for unknown statuses and fail appropriately."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ModifyVolumeStatus _) {
    return map_ModifyVolumeStatus;
}

internal static map<@string, @string> map_NFSVolumeSource = new map<@string, @string>{
    [""] = "Represents an NFS mount that lasts the lifetime of a pod. NFS volumes do not support ownership management or SELinux relabeling.",
    ["server"] = "server is the hostname or IP address of the NFS server. More info: https://kubernetes.io/docs/concepts/storage/volumes#nfs",
    ["path"] = "path that is exported by the NFS server. More info: https://kubernetes.io/docs/concepts/storage/volumes#nfs",
    ["readOnly"] = "readOnly here will force the NFS export to be mounted with read-only permissions. Defaults to false. More info: https://kubernetes.io/docs/concepts/storage/volumes#nfs"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NFSVolumeSource _) {
    return map_NFSVolumeSource;
}

internal static map<@string, @string> map_Namespace = new map<@string, @string>{
    [""] = "Namespace provides a scope for Names. Use of multiple namespaces is optional.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the behavior of the Namespace. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Status describes the current status of a Namespace. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Namespace _) {
    return map_Namespace;
}

[GoLazy] partial class lazyᴛmap_NamespaceCondition { internal static map<@string, @string> map_NamespaceCondition = new map<@string, @string>{
    [""] = "NamespaceCondition contains details about state of namespace.",
    ["type"] = "Type of namespace controller condition.",
    ["status"] = "Status of the condition, one of True, False, Unknown.",
    ["lastTransitionTime"] = "Last time the condition transitioned from one status to another.",
    ["reason"] = "Unique, one-word, CamelCase reason for the condition's last transition.",
    ["message"] = "Human-readable message indicating details about last transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NamespaceCondition _) {
    return map_NamespaceCondition;
}

internal static map<@string, @string> map_NamespaceList = new map<@string, @string>{
    [""] = "NamespaceList is a list of Namespaces.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "Items is the list of Namespace objects in the list. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/namespaces/"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NamespaceList _) {
    return map_NamespaceList;
}

internal static map<@string, @string> map_NamespaceSpec = new map<@string, @string>{
    [""] = "NamespaceSpec describes the attributes on a Namespace.",
    ["finalizers"] = "Finalizers is an opaque list of values that must be empty to permanently remove object from storage. More info: https://kubernetes.io/docs/tasks/administer-cluster/namespaces/"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NamespaceSpec _) {
    return map_NamespaceSpec;
}

internal static map<@string, @string> map_NamespaceStatus = new map<@string, @string>{
    [""] = "NamespaceStatus is information about the current status of a Namespace.",
    ["phase"] = "Phase is the current lifecycle phase of the namespace. More info: https://kubernetes.io/docs/tasks/administer-cluster/namespaces/",
    ["conditions"] = "Represents the latest available observations of a namespace's current state."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NamespaceStatus _) {
    return map_NamespaceStatus;
}

internal static map<@string, @string> map_Node = new map<@string, @string>{
    [""] = "Node is a worker node in Kubernetes. Each node will have a unique identifier in the cache (i.e. in etcd).",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the behavior of a node. https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Most recently observed status of the node. Populated by the system. Read-only. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Node _) {
    return map_Node;
}

internal static map<@string, @string> map_NodeAddress = new map<@string, @string>{
    [""] = "NodeAddress contains information for the node's address.",
    ["type"] = "Node address type, one of Hostname, ExternalIP or InternalIP.",
    ["address"] = "The node address."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeAddress _) {
    return map_NodeAddress;
}

internal static map<@string, @string> map_NodeAffinity = new map<@string, @string>{
    [""] = "Node affinity is a group of node affinity scheduling rules.",
    ["requiredDuringSchedulingIgnoredDuringExecution"] = "If the affinity requirements specified by this field are not met at scheduling time, the pod will not be scheduled onto the node. If the affinity requirements specified by this field cease to be met at some point during pod execution (e.g. due to an update), the system may or may not try to eventually evict the pod from its node.",
    ["preferredDuringSchedulingIgnoredDuringExecution"] = "The scheduler will prefer to schedule pods to nodes that satisfy the affinity expressions specified by this field, but it may choose a node that violates one or more of the expressions. The node that is most preferred is the one with the greatest sum of weights, i.e. for each node that meets all of the scheduling requirements (resource request, requiredDuringScheduling affinity expressions, etc.), compute a sum by iterating through the elements of this field and adding \"weight\" to the sum if the node matches the corresponding matchExpressions; the node(s) with the highest sum are the most preferred."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeAffinity _) {
    return map_NodeAffinity;
}

internal static map<@string, @string> map_NodeAllocatableMappedResources = new map<@string, @string>{
    [""] = "NodeAllocatableMappedResources describes mapped node allocatable resource allocations.",
    ["name"] = "Name is the name of the resource (e.g., cpu, memory).",
    ["quantity"] = "Quantity is the total node allocatable resource capacity allocated for the claim. This claim's allocated devices is shared by all the containers referencing the claim. Kubelet adds this value to both requests and limits at the pod-level cgroup, and to limits at the container-level cgroup for each container referencing the claim."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeAllocatableMappedResources _) {
    return map_NodeAllocatableMappedResources;
}

internal static map<@string, @string> map_NodeAllocatableOverheadResources = new map<@string, @string>{
    [""] = "NodeAllocatableOverheadResources describes auxiliary overhead resource allocations.",
    ["name"] = "Name is the name of the resource (e.g., cpu, memory).",
    ["perPod"] = "PerPod is the flat overhead quantity allocated per pod. Adding to each container limit allows individual containers to utilize the overhead, while the parent pod-level cgroup limit caps the total usage at the pod boundary where the overhead is accounted for exactly once. At least one of PerPod or PerContainer must be specified. Specifying neither is an invalid configuration.",
    ["perContainer"] = "PerContainer is the variable overhead quantity applied for each container referencing the claim. The container references are recorded in `nodeAllocatableResourceClaimStatuses.containers`. The total overhead quantity allocated for the claim is computed as: Quantity = PerPod + (PerContainer * NumReferences) Kubelet accounts for this overhead in cgroups: - Pod-level cgroup (requests and limits): Kubelet adds PerPod + (PerContainer * NumReferences). - Container-level cgroup (limits only): Kubelet adds PerPod + PerContainer for each referencing container. This allows any single container to access the pod-level overhead, while the parent cgroup caps the total usage to account for PerPod exactly once. At least one of PerPod or PerContainer must be specified. Specifying neither is an invalid configuration."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeAllocatableOverheadResources _) {
    return map_NodeAllocatableOverheadResources;
}

internal static map<@string, @string> map_NodeAllocatableResourceClaimStatus = new map<@string, @string>{
    [""] = "NodeAllocatableResourceClaimStatus describes the status of node allocatable resources allocated via DRA.",
    ["resourceClaimName"] = "ResourceClaimName is the resource claim referenced by the pod that resulted in this node allocatable resource allocation.",
    ["containers"] = "Containers lists the names of all containers in this pod that reference the claim.",
    ["mapping"] = "Mapping contains allocations through devices mapped in the device spec's `nodeAllocatableResources[...].mapping` field. This is used by kubelet for pod level and container-level cgroup enforcement.",
    ["overhead"] = "Overhead contains allocations through devices mapped in the device spec's `nodeAllocatableResources[...].overhead` field. This is used by kubelet for pod level and container-level cgroup enforcement."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeAllocatableResourceClaimStatus _) {
    return map_NodeAllocatableResourceClaimStatus;
}

[GoLazy] partial class lazyᴛmap_NodeCondition { internal static map<@string, @string> map_NodeCondition = new map<@string, @string>{
    [""] = "NodeCondition contains condition information for a node.",
    ["type"] = "Type of node condition.",
    ["status"] = "Status of the condition, one of True, False, Unknown.",
    ["lastHeartbeatTime"] = "Last time we got an update on a given condition.",
    ["lastTransitionTime"] = "Last time the condition transit from one status to another.",
    ["reason"] = "(brief) reason for the condition's last transition.",
    ["message"] = "Human readable message indicating details about last transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeCondition _) {
    return map_NodeCondition;
}

internal static map<@string, @string> map_NodeConfigSource = new map<@string, @string>{
    [""] = "NodeConfigSource specifies a source of node configuration. Exactly one subfield (excluding metadata) must be non-nil. This API is deprecated since 1.22",
    ["configMap"] = "ConfigMap is a reference to a Node's ConfigMap"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeConfigSource _) {
    return map_NodeConfigSource;
}

internal static map<@string, @string> map_NodeConfigStatus = new map<@string, @string>{
    [""] = "NodeConfigStatus describes the status of the config assigned by Node.Spec.ConfigSource.",
    ["assigned"] = "Assigned reports the checkpointed config the node will try to use. When Node.Spec.ConfigSource is updated, the node checkpoints the associated config payload to local disk, along with a record indicating intended config. The node refers to this record to choose its config checkpoint, and reports this record in Assigned. Assigned only updates in the status after the record has been checkpointed to disk. When the Kubelet is restarted, it tries to make the Assigned config the Active config by loading and validating the checkpointed payload identified by Assigned.",
    ["active"] = "Active reports the checkpointed config the node is actively using. Active will represent either the current version of the Assigned config, or the current LastKnownGood config, depending on whether attempting to use the Assigned config results in an error.",
    ["lastKnownGood"] = "LastKnownGood reports the checkpointed config the node will fall back to when it encounters an error attempting to use the Assigned config. The Assigned config becomes the LastKnownGood config when the node determines that the Assigned config is stable and correct. This is currently implemented as a 10-minute soak period starting when the local record of Assigned config is updated. If the Assigned config is Active at the end of this period, it becomes the LastKnownGood. Note that if Spec.ConfigSource is reset to nil (use local defaults), the LastKnownGood is also immediately reset to nil, because the local default config is always assumed good. You should not make assumptions about the node's method of determining config stability and correctness, as this may change or become configurable in the future.",
    ["error"] = "Error describes any problems reconciling the Spec.ConfigSource to the Active config. Errors may occur, for example, attempting to checkpoint Spec.ConfigSource to the local Assigned record, attempting to checkpoint the payload associated with Spec.ConfigSource, attempting to load or validate the Assigned config, etc. Errors may occur at different points while syncing config. Earlier errors (e.g. download or checkpointing errors) will not result in a rollback to LastKnownGood, and may resolve across Kubelet retries. Later errors (e.g. loading or validating a checkpointed config) will result in a rollback to LastKnownGood. In the latter case, it is usually possible to resolve the error by fixing the config assigned in Spec.ConfigSource. You can find additional information for debugging by searching the error message in the Kubelet log. Error is a human-readable description of the error state; machines can check whether or not Error is empty, but should not rely on the stability of the Error text across Kubelet versions."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeConfigStatus _) {
    return map_NodeConfigStatus;
}

internal static map<@string, @string> map_NodeDaemonEndpoints = new map<@string, @string>{
    [""] = "NodeDaemonEndpoints lists ports opened by daemons running on the Node.",
    ["kubeletEndpoint"] = "Endpoint on which Kubelet is listening."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeDaemonEndpoints _) {
    return map_NodeDaemonEndpoints;
}

internal static map<@string, @string> map_NodeFeatures = new map<@string, @string>{
    [""] = "NodeFeatures describes the set of features implemented by the CRI implementation. The features contained in the NodeFeatures should depend only on the cri implementation independent of runtime handlers.",
    ["supplementalGroupsPolicy"] = "SupplementalGroupsPolicy is set to true if the runtime supports SupplementalGroupsPolicy and ContainerUser."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeFeatures _) {
    return map_NodeFeatures;
}

internal static map<@string, @string> map_NodeList = new map<@string, @string>{
    [""] = "NodeList is the whole list of all Nodes which have been registered with master.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of nodes"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeList _) {
    return map_NodeList;
}

internal static map<@string, @string> map_NodePodPreemptionPolicy = new map<@string, @string>{
    [""] = "NodePodPreemptionPolicy defines the node-level policies governing preemption for pods on this node.",
    ["disableResizePreemption"] = "DisableResizePreemption lists the owners (e.g., autoscalers, operators, administrators) that have requested to disable scheduler and Kubelet preemption for in-place pod resize on this node. If this list is non-empty, resize-induced preemption is disabled on this node. This is an alpha field and requires enabling the InPlacePodVerticalScalingSchedulerPreemption feature gate."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodePodPreemptionPolicy _) {
    return map_NodePodPreemptionPolicy;
}

internal static map<@string, @string> map_NodeProxyOptions = new map<@string, @string>{
    [""] = "NodeProxyOptions is the query options to a Node's proxy call.",
    ["path"] = "Path is the URL path to use for the current proxy request to node."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeProxyOptions _) {
    return map_NodeProxyOptions;
}

internal static map<@string, @string> map_NodeRuntimeHandler = new map<@string, @string>{
    [""] = "NodeRuntimeHandler is a set of runtime handler information.",
    ["name"] = "Runtime handler name. Empty for the default runtime handler.",
    ["features"] = "Supported features."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeRuntimeHandler _) {
    return map_NodeRuntimeHandler;
}

internal static map<@string, @string> map_NodeRuntimeHandlerFeatures = new map<@string, @string>{
    [""] = "NodeRuntimeHandlerFeatures is a set of features implemented by the runtime handler.",
    ["recursiveReadOnlyMounts"] = "RecursiveReadOnlyMounts is set to true if the runtime handler supports RecursiveReadOnlyMounts.",
    ["userNamespaces"] = "UserNamespaces is set to true if the runtime handler supports UserNamespaces, including for volumes."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeRuntimeHandlerFeatures _) {
    return map_NodeRuntimeHandlerFeatures;
}

internal static map<@string, @string> map_NodeSelector = new map<@string, @string>{
    [""] = "A node selector represents the union of the results of one or more label queries over a set of nodes; that is, it represents the OR of the selectors represented by the node selector terms.",
    ["nodeSelectorTerms"] = "Required. A list of node selector terms. The terms are ORed."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeSelector _) {
    return map_NodeSelector;
}

internal static map<@string, @string> map_NodeSelectorRequirement = new map<@string, @string>{
    [""] = "A node selector requirement is a selector that contains values, a key, and an operator that relates the key and values.",
    ["key"] = "The label key that the selector applies to.",
    ["operator"] = "Represents a key's relationship to a set of values. Valid operators are In, NotIn, Exists, DoesNotExist. Gt, and Lt.",
    ["values"] = "An array of string values. If the operator is In or NotIn, the values array must be non-empty. If the operator is Exists or DoesNotExist, the values array must be empty. If the operator is Gt or Lt, the values array must have a single element, which will be interpreted as an integer. This array is replaced during a strategic merge patch."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeSelectorRequirement _) {
    return map_NodeSelectorRequirement;
}

internal static map<@string, @string> map_NodeSelectorTerm = new map<@string, @string>{
    [""] = "A null or empty node selector term matches no objects. The requirements of them are ANDed. The TopologySelectorTerm type implements a subset of the NodeSelectorTerm.",
    ["matchExpressions"] = "A list of node selector requirements by node's labels.",
    ["matchFields"] = "A list of node selector requirements by node's fields."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeSelectorTerm _) {
    return map_NodeSelectorTerm;
}

[GoLazy] partial class lazyᴛmap_NodeSpec { internal static map<@string, @string> map_NodeSpec = new map<@string, @string>{
    [""] = "NodeSpec describes the attributes that a node is created with.",
    ["podCIDR"] = "PodCIDR represents the pod IP range assigned to the node.",
    ["podCIDRs"] = "podCIDRs represents the IP ranges assigned to the node for usage by Pods on that node. If this field is specified, the 0th entry must match the podCIDR field. It may contain at most 1 value for each of IPv4 and IPv6.",
    ["providerID"] = "ID of the node assigned by the cloud provider in the format: <ProviderName>://<ProviderSpecificNodeID>",
    ["unschedulable"] = "Unschedulable controls node schedulability of new pods. By default, node is schedulable. More info: https://kubernetes.io/docs/concepts/nodes/node/#manual-node-administration",
    ["taints"] = "If specified, the node's taints.",
    ["configSource"] = "Deprecated: Previously used to specify the source of the node's configuration for the DynamicKubeletConfig feature. This feature is removed.",
    ["externalID"] = "Deprecated. Not all kubelets will set this field. Remove field after 1.13. see: https://issues.k8s.io/61966",
    ["podPreemptionPolicy"] = "PodPreemptionPolicy controls the node-level preemption behaviors for pods on this node. This is an alpha field and requires enabling the InPlacePodVerticalScalingSchedulerPreemption feature gate."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeSpec _) {
    return map_NodeSpec;
}

[GoLazy] partial class lazyᴛmap_NodeStatus { internal static map<@string, @string> map_NodeStatus = new map<@string, @string>{
    [""] = "NodeStatus is information about the current status of a node.",
    ["capacity"] = "Capacity represents the total resources of a node. More info: https://kubernetes.io/docs/reference/node/node-status/#capacity",
    ["allocatable"] = "Allocatable represents the resources of a node that are available for scheduling. Defaults to Capacity.",
    ["phase"] = "NodePhase is the recently observed lifecycle phase of the node. More info: https://kubernetes.io/docs/concepts/nodes/node/#phase The field is never populated, and now is deprecated.",
    ["conditions"] = "Conditions is an array of current observed node conditions. More info: https://kubernetes.io/docs/reference/node/node-status/#condition",
    ["addresses"] = "List of addresses reachable to the node. Queried from cloud provider, if available. More info: https://kubernetes.io/docs/reference/node/node-status/#addresses Note: This field is declared as mergeable, but the merge key is not sufficiently unique, which can cause data corruption when it is merged. Callers should instead use a full-replacement patch. See https://pr.k8s.io/79391 for an example. Consumers should assume that addresses can change during the lifetime of a Node. However, there are some exceptions where this may not be possible, such as Pods that inherit a Node's address in its own status or consumers of the downward API (status.hostIP).",
    ["daemonEndpoints"] = "Endpoints of daemons running on the Node.",
    ["nodeInfo"] = "Set of ids/uuids to uniquely identify the node. More info: https://kubernetes.io/docs/reference/node/node-status/#info",
    ["images"] = "List of container images on this node",
    ["volumesInUse"] = "List of attachable volumes in use (mounted) by the node.",
    ["volumesAttached"] = "List of volumes that are attached to the node.",
    ["config"] = "Status of the config assigned to the node via the dynamic Kubelet config feature.",
    ["runtimeHandlers"] = "The available runtime handlers.",
    ["features"] = "Features describes the set of features implemented by the CRI implementation.",
    ["declaredFeatures"] = "DeclaredFeatures represents the features related to feature gates that are declared by the node."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeStatus _) {
    return map_NodeStatus;
}

internal static map<@string, @string> map_NodeSwapStatus = new map<@string, @string>{
    [""] = "NodeSwapStatus represents swap memory information.",
    ["capacity"] = "Total amount of swap memory in bytes."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeSwapStatus _) {
    return map_NodeSwapStatus;
}

[GoLazy] partial class lazyᴛmap_NodeSystemInfo { internal static map<@string, @string> map_NodeSystemInfo = new map<@string, @string>{
    [""] = "NodeSystemInfo is a set of ids/uuids to uniquely identify the node.",
    ["machineID"] = "MachineID reported by the node. For unique machine identification in the cluster this field is preferred. Learn more from man(5) machine-id: http://man7.org/linux/man-pages/man5/machine-id.5.html",
    ["systemUUID"] = "SystemUUID reported by the node. For unique machine identification MachineID is preferred. This field is specific to Red Hat hosts https://access.redhat.com/documentation/en-us/red_hat_subscription_management/1/html/rhsm/uuid",
    ["bootID"] = "Boot ID reported by the node.",
    ["kernelVersion"] = "Kernel Version reported by the node from 'uname -r' (e.g. 3.16.0-0.bpo.4-amd64).",
    ["osImage"] = "OS Image reported by the node from /etc/os-release (e.g. Debian GNU/Linux 7 (wheezy)).",
    ["containerRuntimeVersion"] = "ContainerRuntime Version reported by the node through runtime remote API (e.g. containerd://1.4.2).",
    ["kubeletVersion"] = "Kubelet Version reported by the node.",
    ["kubeProxyVersion"] = "Deprecated: KubeProxy Version reported by the node.",
    ["operatingSystem"] = "The Operating System reported by the node",
    ["architecture"] = "The Architecture reported by the node",
    ["swap"] = "Swap Info reported by the node.",
    ["runningInUserNamespace"] = "Whether the node is running in a user namespace."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ NodeSystemInfo _) {
    return map_NodeSystemInfo;
}

internal static map<@string, @string> map_ObjectFieldSelector = new map<@string, @string>{
    [""] = "ObjectFieldSelector selects an APIVersioned field of an object.",
    ["apiVersion"] = "Version of the schema the FieldPath is written in terms of, defaults to \"v1\".",
    ["fieldPath"] = "Path of the field to select in the specified API version."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ObjectFieldSelector _) {
    return map_ObjectFieldSelector;
}

[GoLazy] partial class lazyᴛmap_ObjectReference { internal static map<@string, @string> map_ObjectReference = new map<@string, @string>{
    [""] = "ObjectReference contains enough information to let you inspect or modify the referred object.",
    ["kind"] = "Kind of the referent. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["namespace"] = "Namespace of the referent. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/namespaces/",
    ["name"] = "Name of the referent. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names",
    ["uid"] = "UID of the referent. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#uids",
    ["apiVersion"] = "API version of the referent.",
    ["resourceVersion"] = "Specific resourceVersion to which this reference is made, if any. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#concurrency-control-and-consistency",
    ["fieldPath"] = "If referring to a piece of an object instead of an entire object, this string should contain a valid JSON/Go field access statement, such as desiredState.manifest.containers[2]. For example, if the object reference is to a container within a pod, this would take on a value like: \"spec.containers{name}\" (where \"name\" refers to the name of the container that triggered the event) or if no container name is specified \"spec.containers[2]\" (container with index 2 in this pod). This syntax is chosen only to have some well-defined way of referencing a part of an object."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ObjectReference _) {
    return map_ObjectReference;
}

internal static map<@string, @string> map_PersistentVolume = new map<@string, @string>{
    [""] = "PersistentVolume (PV) is a storage resource provisioned by an administrator. It is analogous to a node. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec defines a specification of a persistent volume owned by the cluster. Provisioned by an administrator. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistent-volumes",
    ["status"] = "status represents the current information/status for the persistent volume. Populated by the system. Read-only. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistent-volumes"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolume _) {
    return map_PersistentVolume;
}

internal static map<@string, @string> map_PersistentVolumeClaim = new map<@string, @string>{
    [""] = "PersistentVolumeClaim is a user's request for and claim to a persistent volume",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec defines the desired characteristics of a volume requested by a pod author. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistentvolumeclaims",
    ["status"] = "status represents the current information/status of a persistent volume claim. Read-only. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistentvolumeclaims"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaim _) {
    return map_PersistentVolumeClaim;
}

[GoLazy] partial class lazyᴛmap_PersistentVolumeClaimCondition { internal static map<@string, @string> map_PersistentVolumeClaimCondition = new map<@string, @string>{
    [""] = "PersistentVolumeClaimCondition contains details about state of pvc",
    ["type"] = "Type is the type of the condition. More info: https://kubernetes.io/docs/reference/kubernetes-api/config-and-storage-resources/persistent-volume-claim-v1/#:~:text=set%20to%20%27ResizeStarted%27.-,PersistentVolumeClaimCondition,-contains%20details%20about",
    ["status"] = "Status is the status of the condition. Can be True, False, Unknown. More info: https://kubernetes.io/docs/reference/kubernetes-api/config-and-storage-resources/persistent-volume-claim-v1/#:~:text=state%20of%20pvc-,conditions.status,-(string)%2C%20required",
    ["lastProbeTime"] = "lastProbeTime is the time we probed the condition.",
    ["lastTransitionTime"] = "lastTransitionTime is the time the condition transitioned from one status to another.",
    ["reason"] = "reason is a unique, this should be a short, machine understandable string that gives the reason for condition's last transition. If it reports \"Resizing\" that means the underlying persistent volume is being resized.",
    ["message"] = "message is the human-readable message indicating details about last transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaimCondition _) {
    return map_PersistentVolumeClaimCondition;
}

internal static map<@string, @string> map_PersistentVolumeClaimList = new map<@string, @string>{
    [""] = "PersistentVolumeClaimList is a list of PersistentVolumeClaim items.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "items is a list of persistent volume claims. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistentvolumeclaims"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaimList _) {
    return map_PersistentVolumeClaimList;
}

[GoLazy] partial class lazyᴛmap_PersistentVolumeClaimSpec { internal static map<@string, @string> map_PersistentVolumeClaimSpec = new map<@string, @string>{
    [""] = "PersistentVolumeClaimSpec describes the common attributes of storage devices and allows a Source for provider-specific attributes",
    ["accessModes"] = "accessModes contains the desired access modes the volume should have. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#access-modes-1",
    ["selector"] = "selector is a label query over volumes to consider for binding.",
    ["resources"] = "resources represents the minimum resources the volume should have. Users are allowed to specify resource requirements that are lower than previous value but must still be higher than capacity recorded in the status field of the claim. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#resources",
    ["volumeName"] = "volumeName is the binding reference to the PersistentVolume backing this claim.",
    ["storageClassName"] = "storageClassName is the name of the StorageClass required by the claim. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#class-1",
    ["volumeMode"] = "volumeMode defines what type of volume is required by the claim. Value of Filesystem is implied when not included in claim spec.",
    ["dataSource"] = "dataSource field can be used to specify either: * An existing VolumeSnapshot object (snapshot.storage.k8s.io/VolumeSnapshot) * An existing PVC (PersistentVolumeClaim) If the provisioner or an external controller can support the specified data source, it will create a new volume based on the contents of the specified data source. dataSource contents will be copied to dataSourceRef, and dataSourceRef contents will be copied to dataSource when dataSourceRef.namespace is not specified. If the namespace is specified, then dataSourceRef will not be copied to dataSource.",
    ["dataSourceRef"] = "dataSourceRef specifies the object from which to populate the volume with data, if a non-empty volume is desired. This may be any object from a non-empty API group (non core object) or a PersistentVolumeClaim object. When this field is specified, volume binding will only succeed if the type of the specified object matches some installed volume populator or dynamic provisioner. This field will replace the functionality of the dataSource field and as such if both fields are non-empty, they must have the same value. For backwards compatibility, when namespace isn't specified in dataSourceRef, both fields (dataSource and dataSourceRef) will be set to the same value automatically if one of them is empty and the other is non-empty. When namespace is specified in dataSourceRef, dataSource isn't set to the same value and must be empty. There are three important differences between dataSource and dataSourceRef: * While dataSource only allows two specific types of objects, dataSourceRef\n  allows any non-core object, as well as PersistentVolumeClaim objects.\n* While dataSource ignores disallowed values (dropping them), dataSourceRef\n  preserves all values, and generates an error if a disallowed value is\n  specified.\n* While dataSource only allows local objects, dataSourceRef allows objects\n  in any namespaces.\n(Alpha) Using the namespace field of dataSourceRef requires the CrossNamespaceVolumeDataSource feature gate to be enabled.",
    ["volumeAttributesClassName"] = "volumeAttributesClassName may be used to set the VolumeAttributesClass used by this claim. If specified, the CSI driver will create or update the volume with the attributes defined in the corresponding VolumeAttributesClass. This has a different purpose than storageClassName, it can be changed after the claim is created. An empty string or nil value indicates that no VolumeAttributesClass will be applied to the claim. If the claim enters an Infeasible error state, this field can be reset to its previous value (including nil) to cancel the modification. If the resource referred to by volumeAttributesClass does not exist, this PersistentVolumeClaim will be set to a Pending state, as reflected by the modifyVolumeStatus field, until such as a resource exists. More info: https://kubernetes.io/docs/concepts/storage/volume-attributes-classes/"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaimSpec _) {
    return map_PersistentVolumeClaimSpec;
}

[GoLazy] partial class lazyᴛmap_PersistentVolumeClaimStatus { internal static map<@string, @string> map_PersistentVolumeClaimStatus = new map<@string, @string>{
    [""] = "PersistentVolumeClaimStatus is the current status of a persistent volume claim.",
    ["phase"] = "phase represents the current phase of PersistentVolumeClaim.",
    ["accessModes"] = "accessModes contains the actual access modes the volume backing the PVC has. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#access-modes-1",
    ["capacity"] = "capacity represents the actual resources of the underlying volume.",
    ["conditions"] = "conditions is the current Condition of persistent volume claim. If underlying persistent volume is being resized then the Condition will be set to 'Resizing'.",
    ["allocatedResources"] = "allocatedResources tracks the resources allocated to a PVC including its capacity. Key names follow standard Kubernetes label syntax. Valid values are either:\n\t* Un-prefixed keys:\n\t\t- storage - the capacity of the volume.\n\t* Custom resources must use implementation-defined prefixed names such as \"example.com/my-custom-resource\"\nApart from above values - keys that are unprefixed or have kubernetes.io prefix are considered reserved and hence may not be used.\n\nCapacity reported here may be larger than the actual capacity when a volume expansion operation is requested. For storage quota, the larger value from allocatedResources and PVC.spec.resources is used. If allocatedResources is not set, PVC.spec.resources alone is used for quota calculation. If a volume expansion capacity request is lowered, allocatedResources is only lowered if there are no expansion operations in progress and if the actual volume capacity is equal or lower than the requested capacity.\n\nA controller that receives PVC update with previously unknown resourceName should ignore the update for the purpose it was designed. For example - a controller that only is responsible for resizing capacity of the volume, should ignore PVC updates that change other valid resources associated with PVC.",
    ["allocatedResourceStatuses"] = "allocatedResourceStatuses stores status of resource being resized for the given PVC. Key names follow standard Kubernetes label syntax. Valid values are either:\n\t* Un-prefixed keys:\n\t\t- storage - the capacity of the volume.\n\t* Custom resources must use implementation-defined prefixed names such as \"example.com/my-custom-resource\"\nApart from above values - keys that are unprefixed or have kubernetes.io prefix are considered reserved and hence may not be used.\n\nClaimResourceStatus can be in any of following states:\n\t- ControllerResizeInProgress:\n\t\tState set when resize controller starts resizing the volume in control-plane.\n\t- ControllerResizeFailed:\n\t\tState set when resize has failed in resize controller with a terminal error.\n\t- NodeResizePending:\n\t\tState set when resize controller has finished resizing the volume but further resizing of\n\t\tvolume is needed on the node.\n\t- NodeResizeInProgress:\n\t\tState set when kubelet starts resizing the volume.\n\t- NodeResizeFailed:\n\t\tState set when resizing has failed in kubelet with a terminal error. Transient errors don't set\n\t\tNodeResizeFailed.\nFor example: if expanding a PVC for more capacity - this field can be one of the following states:\n\t- pvc.status.allocatedResourceStatus['storage'] = \"ControllerResizeInProgress\"\n     - pvc.status.allocatedResourceStatus['storage'] = \"ControllerResizeFailed\"\n     - pvc.status.allocatedResourceStatus['storage'] = \"NodeResizePending\"\n     - pvc.status.allocatedResourceStatus['storage'] = \"NodeResizeInProgress\"\n     - pvc.status.allocatedResourceStatus['storage'] = \"NodeResizeFailed\"\nWhen this field is not set, it means that no resize operation is in progress for the given PVC.\n\nA controller that receives PVC update with previously unknown resourceName or ClaimResourceStatus should ignore the update for the purpose it was designed. For example - a controller that only is responsible for resizing capacity of the volume, should ignore PVC updates that change other valid resources associated with PVC.",
    ["currentVolumeAttributesClassName"] = "currentVolumeAttributesClassName is the current name of the VolumeAttributesClass the PVC is using. When unset, there is no VolumeAttributeClass applied to this PersistentVolumeClaim",
    ["modifyVolumeStatus"] = "ModifyVolumeStatus represents the status object of ControllerModifyVolume operation. When this is unset, there is no ModifyVolume operation being attempted.",
    ["healthStatus"] = "healthStatus contains the latest controller-reported health information for the volume bound to this claim."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaimStatus _) {
    return map_PersistentVolumeClaimStatus;
}

internal static map<@string, @string> map_PersistentVolumeClaimTemplate = new map<@string, @string>{
    [""] = "PersistentVolumeClaimTemplate is used to produce PersistentVolumeClaim objects as part of an EphemeralVolumeSource.",
    ["metadata"] = "May contain labels and annotations that will be copied into the PVC when creating it. No other fields are allowed and will be rejected during validation.",
    ["spec"] = "The specification for the PersistentVolumeClaim. The entire content is copied unchanged into the PVC that gets created from this template. The same fields as in a PersistentVolumeClaim are also valid here."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaimTemplate _) {
    return map_PersistentVolumeClaimTemplate;
}

internal static map<@string, @string> map_PersistentVolumeClaimVolumeSource = new map<@string, @string>{
    [""] = "PersistentVolumeClaimVolumeSource references the user's PVC in the same namespace. This volume finds the bound PV and mounts that volume for the pod. A PersistentVolumeClaimVolumeSource is, essentially, a wrapper around another type of volume that is owned by someone else (the system).",
    ["claimName"] = "claimName is the name of a PersistentVolumeClaim in the same namespace as the pod using this volume. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistentvolumeclaims",
    ["readOnly"] = "readOnly Will force the ReadOnly setting in VolumeMounts. Default false."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeClaimVolumeSource _) {
    return map_PersistentVolumeClaimVolumeSource;
}

internal static map<@string, @string> map_PersistentVolumeList = new map<@string, @string>{
    [""] = "PersistentVolumeList is a list of PersistentVolume items.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "items is a list of persistent volumes. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeList _) {
    return map_PersistentVolumeList;
}

[GoLazy] partial class lazyᴛmap_PersistentVolumeSource { internal static map<@string, @string> map_PersistentVolumeSource = new map<@string, @string>{
    [""] = "PersistentVolumeSource is similar to VolumeSource but meant for the administrator who creates PVs. Exactly one of its members must be set.",
    ["gcePersistentDisk"] = "gcePersistentDisk represents a GCE Disk resource that is attached to a kubelet's host machine and then exposed to the pod. Provisioned by an admin. Deprecated: GCEPersistentDisk is deprecated. All operations for the in-tree gcePersistentDisk type are redirected to the pd.csi.storage.gke.io CSI driver. More info: https://kubernetes.io/docs/concepts/storage/volumes#gcepersistentdisk",
    ["awsElasticBlockStore"] = "awsElasticBlockStore represents an AWS Disk resource that is attached to a kubelet's host machine and then exposed to the pod. Deprecated: AWSElasticBlockStore is deprecated. All operations for the in-tree awsElasticBlockStore type are redirected to the ebs.csi.aws.com CSI driver. More info: https://kubernetes.io/docs/concepts/storage/volumes#awselasticblockstore",
    ["hostPath"] = "hostPath represents a directory on the host. Provisioned by a developer or tester. This is useful for single-node development and testing only! On-host storage is not supported in any way and WILL NOT WORK in a multi-node cluster. More info: https://kubernetes.io/docs/concepts/storage/volumes#hostpath",
    ["glusterfs"] = "glusterfs represents a Glusterfs volume that is attached to a host and exposed to the pod. Provisioned by an admin. Deprecated: Glusterfs is deprecated and the in-tree glusterfs type is no longer supported. More info: https://examples.k8s.io/volumes/glusterfs/README.md",
    ["nfs"] = "nfs represents an NFS mount on the host. Provisioned by an admin. More info: https://kubernetes.io/docs/concepts/storage/volumes#nfs",
    ["rbd"] = "rbd represents a Rados Block Device mount on the host that shares a pod's lifetime. Deprecated: RBD is deprecated and the in-tree rbd type is no longer supported. More info: https://examples.k8s.io/volumes/rbd/README.md",
    ["iscsi"] = "iscsi represents an ISCSI Disk resource that is attached to a kubelet's host machine and then exposed to the pod. Provisioned by an admin.",
    ["cinder"] = "cinder represents a cinder volume attached and mounted on kubelets host machine. Deprecated: Cinder is deprecated. All operations for the in-tree cinder type are redirected to the cinder.csi.openstack.org CSI driver. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["cephfs"] = "cephFS represents a Ceph FS mount on the host that shares a pod's lifetime. Deprecated: CephFS is deprecated and the in-tree cephfs type is no longer supported.",
    ["fc"] = "fc represents a Fibre Channel resource that is attached to a kubelet's host machine and then exposed to the pod.",
    ["flocker"] = "flocker represents a Flocker volume attached to a kubelet's host machine and exposed to the pod for its usage. This depends on the Flocker control service being running. Deprecated: Flocker is deprecated and the in-tree flocker type is no longer supported.",
    ["flexVolume"] = "flexVolume represents a generic volume resource that is provisioned/attached using an exec based plugin. Deprecated: FlexVolume is deprecated. Consider using a CSIDriver instead.",
    ["azureFile"] = "azureFile represents an Azure File Service mount on the host and bind mount to the pod. Deprecated: AzureFile is deprecated. All operations for the in-tree azureFile type are redirected to the file.csi.azure.com CSI driver.",
    ["vsphereVolume"] = "vsphereVolume represents a vSphere volume attached and mounted on kubelets host machine. Deprecated: VsphereVolume is deprecated. All operations for the in-tree vsphereVolume type are redirected to the csi.vsphere.vmware.com CSI driver.",
    ["quobyte"] = "quobyte represents a Quobyte mount on the host that shares a pod's lifetime. Deprecated: Quobyte is deprecated and the in-tree quobyte type is no longer supported.",
    ["azureDisk"] = "azureDisk represents an Azure Data Disk mount on the host and bind mount to the pod. Deprecated: AzureDisk is deprecated. All operations for the in-tree azureDisk type are redirected to the disk.csi.azure.com CSI driver.",
    ["photonPersistentDisk"] = "photonPersistentDisk represents a PhotonController persistent disk attached and mounted on kubelets host machine. Deprecated: PhotonPersistentDisk is deprecated and the in-tree photonPersistentDisk type is no longer supported.",
    ["portworxVolume"] = "portworxVolume represents a portworx volume attached and mounted on kubelets host machine. Deprecated: PortworxVolume is deprecated. All operations for the in-tree portworxVolume type are redirected to the pxd.portworx.com CSI driver.",
    ["scaleIO"] = "scaleIO represents a ScaleIO persistent volume attached and mounted on Kubernetes nodes. Deprecated: ScaleIO is deprecated and the in-tree scaleIO type is no longer supported.",
    ["local"] = "local represents directly-attached storage with node affinity",
    ["storageos"] = "storageOS represents a StorageOS volume that is attached to the kubelet's host machine and mounted into the pod. Deprecated: StorageOS is deprecated and the in-tree storageos type is no longer supported. More info: https://examples.k8s.io/volumes/storageos/README.md",
    ["csi"] = "csi represents storage that is handled by an external CSI driver."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeSource _) {
    return map_PersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_PersistentVolumeSpec { internal static map<@string, @string> map_PersistentVolumeSpec = new map<@string, @string>{
    [""] = "PersistentVolumeSpec is the specification of a persistent volume.",
    ["capacity"] = "capacity is the description of the persistent volume's resources and capacity. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#capacity",
    ["accessModes"] = "accessModes contains all ways the volume can be mounted. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#access-modes",
    ["claimRef"] = "claimRef is part of a bi-directional binding between PersistentVolume and PersistentVolumeClaim. Expected to be non-nil when bound. claim.VolumeName is the authoritative bind between PV and PVC. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#binding",
    ["persistentVolumeReclaimPolicy"] = "persistentVolumeReclaimPolicy defines what happens to a persistent volume when released from its claim. Valid options are Retain (default for manually created PersistentVolumes), Delete (default for dynamically provisioned PersistentVolumes), and Recycle (deprecated). Recycle must be supported by the volume plugin underlying this PersistentVolume. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#reclaiming",
    ["storageClassName"] = "storageClassName is the name of StorageClass to which this persistent volume belongs. Empty value means that this volume does not belong to any StorageClass.",
    ["mountOptions"] = "mountOptions is the list of mount options, e.g. [\"ro\", \"soft\"]. Not validated - mount will simply fail if one is invalid. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes/#mount-options",
    ["volumeMode"] = "volumeMode defines if a volume is intended to be used with a formatted filesystem or to remain in raw block state. Value of Filesystem is implied when not included in spec.",
    ["nodeAffinity"] = "nodeAffinity defines constraints that limit what nodes this volume can be accessed from. This field influences the scheduling of pods that use this volume. This field is mutable if MutablePVNodeAffinity feature gate is enabled.",
    ["volumeAttributesClassName"] = "Name of VolumeAttributesClass to which this persistent volume belongs. Empty value is not allowed. When this field is not set, it indicates that this volume does not belong to any VolumeAttributesClass. This field is mutable and can be changed by the CSI driver after a volume has been updated successfully to a new class. For an unbound PersistentVolume, the volumeAttributesClassName will be matched with unbound PersistentVolumeClaims during the binding process."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeSpec _) {
    return map_PersistentVolumeSpec;
}

internal static map<@string, @string> map_PersistentVolumeStatus = new map<@string, @string>{
    [""] = "PersistentVolumeStatus is the current status of a persistent volume.",
    ["phase"] = "phase indicates if a volume is available, bound to a claim, or released by a claim. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#phase",
    ["message"] = "message is a human-readable message indicating details about why the volume is in this state.",
    ["reason"] = "reason is a brief CamelCase string that describes any failure and is meant for machine parsing and tidy display in the CLI.",
    ["lastPhaseTransitionTime"] = "lastPhaseTransitionTime is the time the phase transitioned from one to another and automatically resets to current time everytime a volume phase transitions."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PersistentVolumeStatus _) {
    return map_PersistentVolumeStatus;
}

internal static map<@string, @string> map_PhotonPersistentDiskVolumeSource = new map<@string, @string>{
    [""] = "Represents a Photon Controller persistent disk resource.",
    ["pdID"] = "pdID is the ID that identifies Photon Controller persistent disk",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PhotonPersistentDiskVolumeSource _) {
    return map_PhotonPersistentDiskVolumeSource;
}

internal static map<@string, @string> map_Pod = new map<@string, @string>{
    [""] = "Pod is a collection of containers that can run on a host. This resource is created by clients and scheduled onto hosts.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Specification of the desired behavior of the pod. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Most recently observed status of the pod. This data may not be up to date. Populated by the system. Read-only. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Pod _) {
    return map_Pod;
}

internal static map<@string, @string> map_PodAffinity = new map<@string, @string>{
    [""] = "Pod affinity is a group of inter pod affinity scheduling rules.",
    ["requiredDuringSchedulingIgnoredDuringExecution"] = "If the affinity requirements specified by this field are not met at scheduling time, the pod will not be scheduled onto the node. If the affinity requirements specified by this field cease to be met at some point during pod execution (e.g. due to a pod label update), the system may or may not try to eventually evict the pod from its node. When there are multiple elements, the lists of nodes corresponding to each podAffinityTerm are intersected, i.e. all terms must be satisfied.",
    ["preferredDuringSchedulingIgnoredDuringExecution"] = "The scheduler will prefer to schedule pods to nodes that satisfy the affinity expressions specified by this field, but it may choose a node that violates one or more of the expressions. The node that is most preferred is the one with the greatest sum of weights, i.e. for each node that meets all of the scheduling requirements (resource request, requiredDuringScheduling affinity expressions, etc.), compute a sum by iterating through the elements of this field and adding \"weight\" to the sum if the node has pods which matches the corresponding podAffinityTerm; the node(s) with the highest sum are the most preferred."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodAffinity _) {
    return map_PodAffinity;
}

[GoLazy] partial class lazyᴛmap_PodAffinityTerm { internal static map<@string, @string> map_PodAffinityTerm = new map<@string, @string>{
    [""] = "Defines a set of pods (namely those matching the labelSelector relative to the given namespace(s)) that this pod should be co-located (affinity) or not co-located (anti-affinity) with, where co-located is defined as running on a node whose value of the label with key <topologyKey> matches that of any node on which a pod of the set of pods is running",
    ["labelSelector"] = "A label query over a set of resources, in this case pods. If it's null, this PodAffinityTerm matches with no Pods.",
    ["namespaces"] = "namespaces specifies a static list of namespace names that the term applies to. The term is applied to the union of the namespaces listed in this field and the ones selected by namespaceSelector. null or empty namespaces list and null namespaceSelector means \"this pod's namespace\".",
    ["topologyKey"] = "This pod should be co-located (affinity) or not co-located (anti-affinity) with the pods matching the labelSelector in the specified namespaces, where co-located is defined as running on a node whose value of the label with key topologyKey matches that of any node on which any of the selected pods is running. Empty topologyKey is not allowed.",
    ["namespaceSelector"] = "A label query over the set of namespaces that the term applies to. The term is applied to the union of the namespaces selected by this field and the ones listed in the namespaces field. null selector and null or empty namespaces list means \"this pod's namespace\". An empty selector ({}) matches all namespaces.",
    ["matchLabelKeys"] = "MatchLabelKeys is a set of pod label keys to select which pods will be taken into consideration. The keys are used to lookup values from the incoming pod labels, those key-value labels are merged with `labelSelector` as `key in (value)` to select the group of existing pods which pods will be taken into consideration for the incoming pod's pod (anti) affinity. Keys that don't exist in the incoming pod labels will be ignored. The default value is empty. The same key is forbidden to exist in both matchLabelKeys and labelSelector. Also, matchLabelKeys cannot be set when labelSelector isn't set.",
    ["mismatchLabelKeys"] = "MismatchLabelKeys is a set of pod label keys to select which pods will be taken into consideration. The keys are used to lookup values from the incoming pod labels, those key-value labels are merged with `labelSelector` as `key notin (value)` to select the group of existing pods which pods will be taken into consideration for the incoming pod's pod (anti) affinity. Keys that don't exist in the incoming pod labels will be ignored. The default value is empty. The same key is forbidden to exist in both mismatchLabelKeys and labelSelector. Also, mismatchLabelKeys cannot be set when labelSelector isn't set."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodAffinityTerm _) {
    return map_PodAffinityTerm;
}

internal static map<@string, @string> map_PodAntiAffinity = new map<@string, @string>{
    [""] = "Pod anti affinity is a group of inter pod anti affinity scheduling rules.",
    ["requiredDuringSchedulingIgnoredDuringExecution"] = "If the anti-affinity requirements specified by this field are not met at scheduling time, the pod will not be scheduled onto the node. If the anti-affinity requirements specified by this field cease to be met at some point during pod execution (e.g. due to a pod label update), the system may or may not try to eventually evict the pod from its node. When there are multiple elements, the lists of nodes corresponding to each podAffinityTerm are intersected, i.e. all terms must be satisfied.",
    ["preferredDuringSchedulingIgnoredDuringExecution"] = "The scheduler will prefer to schedule pods to nodes that satisfy the anti-affinity expressions specified by this field, but it may choose a node that violates one or more of the expressions. The node that is most preferred is the one with the greatest sum of weights, i.e. for each node that meets all of the scheduling requirements (resource request, requiredDuringScheduling anti-affinity expressions, etc.), compute a sum by iterating through the elements of this field and subtracting \"weight\" from the sum if the node has pods which matches the corresponding podAffinityTerm; the node(s) with the highest sum are the most preferred."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodAntiAffinity _) {
    return map_PodAntiAffinity;
}

[GoLazy] partial class lazyᴛmap_PodAttachOptions { internal static map<@string, @string> map_PodAttachOptions = new map<@string, @string>{
    [""] = "PodAttachOptions is the query options to a Pod's remote attach call.",
    ["stdin"] = "Stdin if true, redirects the standard input stream of the pod for this call. Defaults to false.",
    ["stdout"] = "Stdout if true indicates that stdout is to be redirected for the attach call. Defaults to true.",
    ["stderr"] = "Stderr if true indicates that stderr is to be redirected for the attach call. Defaults to true.",
    ["tty"] = "TTY if true indicates that a tty will be allocated for the attach call. This is passed through the container runtime so the tty is allocated on the worker node by the container runtime. Defaults to false.",
    ["container"] = "The container in which to execute the command. Defaults to only container if there is only one container in the pod."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodAttachOptions _) {
    return map_PodAttachOptions;
}

[GoLazy] partial class lazyᴛmap_PodCertificateProjection { internal static map<@string, @string> map_PodCertificateProjection = new map<@string, @string>{
    [""] = "PodCertificateProjection provides a private key and X.509 certificate in the pod filesystem.",
    ["signerName"] = "Kubelet's generated CSRs will be addressed to this signer.",
    ["keyType"] = "The type of keypair Kubelet will generate for the pod.\n\nValid values are \"RSA3072\", \"RSA4096\", \"ECDSAP256\", \"ECDSAP384\", \"ECDSAP521\", and \"ED25519\".",
    ["maxExpirationSeconds"] = "maxExpirationSeconds is the maximum lifetime permitted for the certificate.\n\nKubelet copies this value verbatim into the PodCertificateRequests it generates for this projection.\n\nIf omitted, kube-apiserver will set it to 86400(24 hours). kube-apiserver will reject values shorter than 3600 (1 hour).  The maximum allowable value is 7862400 (91 days).\n\nThe signer implementation is then free to issue a certificate with any lifetime *shorter* than MaxExpirationSeconds, but no shorter than 3600 seconds (1 hour).  This constraint is enforced by kube-apiserver. `kubernetes.io` signers will never issue certificates with a lifetime longer than 24 hours.",
    ["credentialBundlePath"] = "Write the credential bundle at this path in the projected volume.\n\nThe credential bundle is a single file that contains multiple PEM blocks. The first PEM block is a PRIVATE KEY block, containing a PKCS#8 private key.\n\nThe remaining blocks are CERTIFICATE blocks, containing the issued certificate chain from the signer (leaf and any intermediates).\n\nUsing credentialBundlePath lets your Pod's application code make a single atomic read that retrieves a consistent key and certificate chain.  If you project them to separate files, your application code will need to additionally check that the leaf certificate was issued to the key.",
    ["keyPath"] = "Write the key at this path in the projected volume.\n\nMost applications should use credentialBundlePath.  When using keyPath and certificateChainPath, your application needs to check that the key and leaf certificate are consistent, because it is possible to read the files mid-rotation.",
    ["certificateChainPath"] = "Write the certificate chain at this path in the projected volume.\n\nMost applications should use credentialBundlePath.  When using keyPath and certificateChainPath, your application needs to check that the key and leaf certificate are consistent, because it is possible to read the files mid-rotation.",
    ["userAnnotations"] = "userAnnotations allow pod authors to pass additional information to the signer implementation.  Kubernetes does not restrict or validate this metadata in any way.\n\nThese values are copied verbatim into the `spec.unverifiedUserAnnotations` field of the PodCertificateRequest objects that Kubelet creates.\n\nEntries are subject to the same validation as object metadata annotations, with the addition that all keys must be domain-prefixed. No restrictions are placed on values, except an overall size limitation on the entire field.\n\nSigners should document the keys and values they support. Signers should deny requests that contain keys they do not recognize.",
    ["user"] = "user is Optional: The owner UID of the created file. If specified, the item-level user field takes precedence over defaultUser. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodCertificateProjection _) {
    return map_PodCertificateProjection;
}

[GoLazy] partial class lazyᴛmap_PodCondition { internal static map<@string, @string> map_PodCondition = new map<@string, @string>{
    [""] = "PodCondition contains details for the current condition of this pod.",
    ["type"] = "Type is the type of the condition. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#pod-conditions",
    ["observedGeneration"] = "If set, this represents the .metadata.generation that the pod condition was set based upon.",
    ["status"] = "Status is the status of the condition. Can be True, False, Unknown. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#pod-conditions",
    ["lastProbeTime"] = "Last time we probed the condition.",
    ["lastTransitionTime"] = "Last time the condition transitioned from one status to another.",
    ["reason"] = "Unique, one-word, CamelCase reason for the condition's last transition.",
    ["message"] = "Human-readable message indicating details about last transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodCondition _) {
    return map_PodCondition;
}

internal static map<@string, @string> map_PodDNSConfig = new map<@string, @string>{
    [""] = "PodDNSConfig defines the DNS parameters of a pod in addition to those generated from DNSPolicy.",
    ["nameservers"] = "A list of DNS name server IP addresses. This will be appended to the base nameservers generated from DNSPolicy. Duplicated nameservers will be removed.",
    ["searches"] = "A list of DNS search domains for host-name lookup. This will be appended to the base search paths generated from DNSPolicy. Duplicated search paths will be removed.",
    ["options"] = "A list of DNS resolver options. This will be merged with the base options generated from DNSPolicy. Duplicated entries will be removed. Resolution options given in Options will override those that appear in the base DNSPolicy."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodDNSConfig _) {
    return map_PodDNSConfig;
}

internal static map<@string, @string> map_PodDNSConfigOption = new map<@string, @string>{
    [""] = "PodDNSConfigOption defines DNS resolver options of a pod.",
    ["name"] = "Name is this DNS resolver option's name. Required.",
    ["value"] = "Value is this DNS resolver option's value."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodDNSConfigOption _) {
    return map_PodDNSConfigOption;
}

[GoLazy] partial class lazyᴛmap_PodExecOptions { internal static map<@string, @string> map_PodExecOptions = new map<@string, @string>{
    [""] = "PodExecOptions is the query options to a Pod's remote exec call.",
    ["stdin"] = "Redirect the standard input stream of the pod for this call. Defaults to false.",
    ["stdout"] = "Redirect the standard output stream of the pod for this call.",
    ["stderr"] = "Redirect the standard error stream of the pod for this call.",
    ["tty"] = "TTY if true indicates that a tty will be allocated for the exec call. Defaults to false.",
    ["container"] = "Container in which to execute the command. Defaults to only container if there is only one container in the pod.",
    ["command"] = "Command is the remote command to execute. argv array. Not executed within a shell."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodExecOptions _) {
    return map_PodExecOptions;
}

internal static map<@string, @string> map_PodExtendedResourceClaimStatus = new map<@string, @string>{
    [""] = "PodExtendedResourceClaimStatus is stored in the PodStatus for the extended resource requests backed by DRA. It stores the generated name for the corresponding special ResourceClaim created by the scheduler.",
    ["requestMappings"] = "RequestMappings identifies the mapping of <container, extended resource backed by DRA> to  device request in the generated ResourceClaim.",
    ["resourceClaimName"] = "ResourceClaimName is the name of the ResourceClaim that was generated for the Pod in the namespace of the Pod."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodExtendedResourceClaimStatus _) {
    return map_PodExtendedResourceClaimStatus;
}

internal static map<@string, @string> map_PodIP = new map<@string, @string>{
    [""] = "PodIP represents a single IP address allocated to the pod.",
    ["ip"] = "IP is the IP address assigned to the pod"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodIP _) {
    return map_PodIP;
}

internal static map<@string, @string> map_PodList = new map<@string, @string>{
    [""] = "PodList is a list of Pods.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of pods. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodList _) {
    return map_PodList;
}

[GoLazy] partial class lazyᴛmap_PodLogOptions { internal static map<@string, @string> map_PodLogOptions = new map<@string, @string>{
    [""] = "PodLogOptions is the query options for a Pod's logs REST call.",
    ["container"] = "The container for which to stream logs. Defaults to only container if there is one container in the pod.",
    ["follow"] = "Follow the log stream of the pod. Defaults to false.",
    ["previous"] = "Return previous terminated container logs. Defaults to false.",
    ["sinceSeconds"] = "A relative time in seconds before the current time from which to show logs. If this value precedes the time a pod was started, only logs since the pod start will be returned. If this value is in the future, no logs will be returned. Only one of sinceSeconds or sinceTime may be specified.",
    ["sinceTime"] = "An RFC3339 timestamp from which to show logs. If this value precedes the time a pod was started, only logs since the pod start will be returned. If this value is in the future, no logs will be returned. Only one of sinceSeconds or sinceTime may be specified.",
    ["timestamps"] = "If true, add an RFC3339 or RFC3339Nano timestamp at the beginning of every line of log output. Defaults to false.",
    ["tailLines"] = "If set, the number of lines from the end of the logs to show. If not specified, logs are shown from the creation of the container or sinceSeconds or sinceTime. Note that when \"TailLines\" is specified, \"Stream\" can only be set to nil or \"All\".",
    ["limitBytes"] = "If set, the number of bytes to read from the server before terminating the log output. This may not display a complete final line of logging, and may return slightly more or slightly less than the specified limit.",
    ["insecureSkipTLSVerifyBackend"] = "insecureSkipTLSVerifyBackend indicates that the apiserver should not confirm the validity of the serving certificate of the backend it is connecting to.  This will make the HTTPS connection between the apiserver and the backend insecure. This means the apiserver cannot verify the log data it is receiving came from the real kubelet.  If the kubelet is configured to verify the apiserver's TLS credentials, it does not mean the connection to the real kubelet is vulnerable to a man in the middle attack (e.g. an attacker could not intercept the actual log data coming from the real kubelet).",
    ["stream"] = "Specify which container log stream to return to the client. Acceptable values are \"All\", \"Stdout\" and \"Stderr\". If not specified, \"All\" is used, and both stdout and stderr are returned interleaved. Note that when \"TailLines\" is specified, \"Stream\" can only be set to nil or \"All\"."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodLogOptions _) {
    return map_PodLogOptions;
}

internal static map<@string, @string> map_PodOS = new map<@string, @string>{
    [""] = "PodOS defines the OS parameters of a pod.",
    ["name"] = "Name is the name of the operating system. The currently supported values are linux and windows. Additional value may be defined in future and can be one of: https://github.com/opencontainers/runtime-spec/blob/master/config.md#platform-specific-configuration Clients should expect to handle additional values and treat unrecognized values in this field as os: null"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodOS _) {
    return map_PodOS;
}

internal static map<@string, @string> map_PodPortForwardOptions = new map<@string, @string>{
    [""] = "PodPortForwardOptions is the query options to a Pod's port forward call when using WebSockets. The `port` query parameter must specify the port or ports (comma separated) to forward over. Port forwarding over SPDY does not use these options. It requires the port to be passed in the `port` header as part of request.",
    ["ports"] = "List of ports to forward Required when using WebSockets"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodPortForwardOptions _) {
    return map_PodPortForwardOptions;
}

internal static map<@string, @string> map_PodProxyOptions = new map<@string, @string>{
    [""] = "PodProxyOptions is the query options to a Pod's proxy call.",
    ["path"] = "Path is the URL path to use for the current proxy request to pod."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodProxyOptions _) {
    return map_PodProxyOptions;
}

internal static map<@string, @string> map_PodReadinessGate = new map<@string, @string>{
    [""] = "PodReadinessGate contains the reference to a pod condition",
    ["conditionType"] = "ConditionType refers to a condition in the pod's condition list with matching type."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodReadinessGate _) {
    return map_PodReadinessGate;
}

internal static map<@string, @string> map_PodResourceClaim = new map<@string, @string>{
    [""] = "PodResourceClaim references exactly one ResourceClaim, either directly or by naming a ResourceClaimTemplate which is then turned into a ResourceClaim for the pod.\n\nIt adds a name to it that uniquely identifies the ResourceClaim inside the Pod. Containers that need access to the ResourceClaim reference it with this name.\n\nWhen the DRAWorkloadResourceClaims feature gate is enabled and this Pod belongs to a PodGroup, a PodResourceClaim is matched to a PodGroupResourceClaim if all of their fields are equal (Name, ResourceClaimName, and ResourceClaimTemplateName). A matched claim references a single ResourceClaim shared across all Pods in the PodGroup, reserved for the PodGroup in ResourceClaimStatus.ReservedFor rather than for individual Pods.",
    ["name"] = "Name uniquely identifies this resource claim inside the pod. This must be a DNS_LABEL.",
    ["resourceClaimName"] = "ResourceClaimName is the name of a ResourceClaim object in the same namespace as this pod.\n\nExactly one of ResourceClaimName and ResourceClaimTemplateName must be set.",
    ["resourceClaimTemplateName"] = "ResourceClaimTemplateName is the name of a ResourceClaimTemplate object in the same namespace as this pod.\n\nThe template will be used to create a new ResourceClaim, which will be bound to this pod. When this pod is deleted, the ResourceClaim will also be deleted. The pod name and resource name, along with a generated component, will be used to form a unique name for the ResourceClaim, which will be recorded in pod.status.resourceClaimStatuses.\n\nWhen the DRAWorkloadResourceClaims feature gate is enabled and the pod belongs to a PodGroup that defines a PodGroupResourceClaim with the same Name and ResourceClaimTemplateName, this PodResourceClaim resolves to the ResourceClaim generated for the PodGroup. All pods in the group that define an equivalent PodResourceClaim matching the PodGroupResourceClaim's Name and ResourceClaimTemplateName share the same generated ResourceClaim. ResourceClaims generated for a PodGroup are owned by the PodGroup and their lifecycles are tied to the PodGroup instead of any individual pod.\n\nThis field is immutable and no changes will be made to the corresponding ResourceClaim by the control plane after creating the ResourceClaim.\n\nExactly one of ResourceClaimName and ResourceClaimTemplateName must be set."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodResourceClaim _) {
    return map_PodResourceClaim;
}

internal static map<@string, @string> map_PodResourceClaimStatus = new map<@string, @string>{
    [""] = "PodResourceClaimStatus is stored in the PodStatus for each PodResourceClaim which references a ResourceClaimTemplate. It stores the generated name for the corresponding ResourceClaim.",
    ["name"] = "Name uniquely identifies this resource claim inside the pod. This must match the name of an entry in pod.spec.resourceClaims, which implies that the string must be a DNS_LABEL.",
    ["resourceClaimName"] = "ResourceClaimName is the name of the ResourceClaim that was generated for the Pod in the namespace of the Pod.\n\nWhen the DRAWorkloadResourceClaims feature is enabled and the corresponding PodResourceClaim matches a PodGroupResourceClaim made by the Pod's PodGroup, then this is the name of the ResourceClaim generated and reserved for the PodGroup.\n\nIf this is unset, then generating a ResourceClaim was not necessary. The pod.spec.resourceClaims entry can be ignored in this case."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodResourceClaimStatus _) {
    return map_PodResourceClaimStatus;
}

internal static map<@string, @string> map_PodSchedulingGate = new map<@string, @string>{
    [""] = "PodSchedulingGate is associated to a Pod to guard its scheduling.",
    ["name"] = "Name of the scheduling gate. Each scheduling gate must have a unique name field."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodSchedulingGate _) {
    return map_PodSchedulingGate;
}

internal static map<@string, @string> map_PodSchedulingGroup = new map<@string, @string>{
    [""] = "PodSchedulingGroup identifies the runtime scheduling group instance that a Pod belongs to. The scheduler uses this information to apply workload-aware scheduling semantics. Exactly one field must be specified.",
    ["podGroupName"] = "PodGroupName specifies the name of the standalone PodGroup object that represents the runtime instance of this group. Must be a DNS subdomain."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodSchedulingGroup _) {
    return map_PodSchedulingGroup;
}

[GoLazy] partial class lazyᴛmap_PodSecurityContext { internal static map<@string, @string> map_PodSecurityContext = new map<@string, @string>{
    [""] = "PodSecurityContext holds pod-level security attributes and common container settings. Some fields are also present in container.securityContext.  Field values of container.securityContext take precedence over field values of PodSecurityContext.",
    ["seLinuxOptions"] = "The SELinux context to be applied to all containers. If unspecified, the container runtime will allocate a random SELinux context for each container.  May also be set in SecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence for that container. Note that this field cannot be set when spec.os.name is windows.",
    ["windowsOptions"] = "The Windows specific settings applied to all containers. If unspecified, the options within a container's SecurityContext will be used. If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence. Note that this field cannot be set when spec.os.name is linux.",
    ["runAsUser"] = "The UID to run the entrypoint of the container process. Defaults to user specified in image metadata if unspecified. May also be set in SecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence for that container. Note that this field cannot be set when spec.os.name is windows.",
    ["runAsGroup"] = "The GID to run the entrypoint of the container process. Uses runtime default if unset. May also be set in SecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence for that container. Note that this field cannot be set when spec.os.name is windows.",
    ["runAsNonRoot"] = "Indicates that the container must run as a non-root user. If true, the Kubelet will validate the image at runtime to ensure that it does not run as UID 0 (root) and fail to start the container if it does. If unset or false, no such validation will be performed. May also be set in SecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence.",
    ["supplementalGroups"] = "A list of groups applied to the first process run in each container, in addition to the container's primary GID and fsGroup (if specified).  If the SupplementalGroupsPolicy feature is enabled, the supplementalGroupsPolicy field determines whether these are in addition to or instead of any group memberships defined in the container image. If unspecified, no additional groups are added, though group memberships defined in the container image may still be used, depending on the supplementalGroupsPolicy field. Note that this field cannot be set when spec.os.name is windows.",
    ["supplementalGroupsPolicy"] = "Defines how supplemental groups of the first container processes are calculated. Valid values are \"Merge\" and \"Strict\". If not specified, \"Merge\" is used. (Alpha) Using the field requires the SupplementalGroupsPolicy feature gate to be enabled and the container runtime must implement support for this feature. Note that this field cannot be set when spec.os.name is windows.",
    ["fsGroup"] = "A special supplemental group that applies to all containers in a pod. Some volume types allow the Kubelet to change the ownership of that volume to be owned by the pod:\n\n1. The owning GID will be the FSGroup 2. The setgid bit is set (new files created in the volume will be owned by FSGroup) 3. The permission bits are OR'd with rw-rw ",
    ["sysctls"] = "Sysctls hold a list of namespaced sysctls used for the pod. Pods with unsupported sysctls (by the container runtime) might fail to launch. Note that this field cannot be set when spec.os.name is windows.",
    ["fsGroupChangePolicy"] = "fsGroupChangePolicy defines behavior of changing ownership and permission of the volume before being exposed inside Pod. This field will only apply to volume types which support fsGroup based ownership(and permissions). It will have no effect on ephemeral volume types such as: secret, configmaps and emptydir. Valid values are \"OnRootMismatch\" and \"Always\". If not specified, \"Always\" is used. Note that this field cannot be set when spec.os.name is windows.",
    ["seccompProfile"] = "The seccomp options to use by the containers in this pod. Note that this field cannot be set when spec.os.name is windows.",
    ["appArmorProfile"] = "appArmorProfile is the AppArmor options to use by the containers in this pod. Note that this field cannot be set when spec.os.name is windows.",
    ["seLinuxChangePolicy"] = "seLinuxChangePolicy defines how the container's SELinux label is applied to all volumes used by the Pod. It has no effect on nodes that do not support SELinux or to volumes does not support SELinux. Valid values are \"MountOption\" and \"Recursive\".\n\n\"Recursive\" means relabeling of all files on all Pod volumes by the container runtime. This may be slow for large volumes, but allows mixing privileged and unprivileged Pods sharing the same volume on the same node.\n\n\"MountOption\" mounts all eligible Pod volumes with `-o context` mount option. This requires all Pods that share the same volume to use the same SELinux label. It is not possible to share the same volume among privileged and unprivileged Pods. Eligible volumes are in-tree FibreChannel and iSCSI volumes, and all CSI volumes whose CSI driver announces SELinux support by setting spec.seLinuxMount: true in their CSIDriver instance. Other volumes are always re-labelled recursively.\n\nIf not specified, \"MountOption\" is used.\n\nThis field affects only Pods that have SELinux label set, either in PodSecurityContext or in SecurityContext of all containers.\n\nAll Pods that use the same volume should use the same seLinuxChangePolicy, otherwise some pods can get stuck in ContainerCreating state. Note that this field cannot be set when spec.os.name is windows."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodSecurityContext _) {
    return map_PodSecurityContext;
}

internal static map<@string, @string> map_PodSignature = new map<@string, @string>{
    [""] = "Describes the class of pods that should avoid this node. Exactly one field should be set.",
    ["podController"] = "Reference to controller whose pods should avoid this node."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodSignature _) {
    return map_PodSignature;
}

[GoLazy] partial class lazyᴛmap_PodSpec { internal static map<@string, @string> map_PodSpec = new map<@string, @string>{
    [""] = "PodSpec is a description of a pod.",
    ["volumes"] = "List of volumes that can be mounted by containers belonging to the pod. More info: https://kubernetes.io/docs/concepts/storage/volumes",
    ["initContainers"] = "List of initialization containers belonging to the pod. Init containers are executed in order prior to containers being started. If any init container fails, the pod is considered to have failed and is handled according to its restartPolicy. The name for an init container or normal container must be unique among all containers. Init containers may not have Lifecycle actions, Readiness probes, Liveness probes, or Startup probes. The resourceRequirements of an init container are taken into account during scheduling by finding the highest request/limit for each resource type, and then using the max of that value or the sum of the normal containers. Limits are applied to init containers in a similar fashion. Init containers cannot currently be added or removed. Cannot be updated. More info: https://kubernetes.io/docs/concepts/workloads/pods/init-containers/",
    ["containers"] = "List of containers belonging to the pod. Containers cannot currently be added or removed. There must be at least one container in a Pod. Cannot be updated.",
    ["ephemeralContainers"] = "List of ephemeral containers run in this pod. Ephemeral containers may be run in an existing pod to perform user-initiated actions such as debugging. This list cannot be specified when creating a pod, and it cannot be modified by updating the pod spec. In order to add an ephemeral container to an existing pod, use the pod's ephemeralcontainers subresource.",
    ["restartPolicy"] = "Restart policy for all containers within the pod. One of Always, OnFailure, Never. In some contexts, only a subset of those values may be permitted. Default to Always. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#restart-policy",
    ["terminationGracePeriodSeconds"] = "Optional duration in seconds the pod needs to terminate gracefully. May be decreased in delete request. Value must be non-negative integer. The value zero indicates stop immediately via the kill signal (no opportunity to shut down). If this value is nil, the default grace period will be used instead. The grace period is the duration in seconds after the processes running in the pod are sent a termination signal and the time when the processes are forcibly halted with a kill signal. Set this value longer than the expected cleanup time for your process. Defaults to 30 seconds.",
    ["activeDeadlineSeconds"] = "Optional duration in seconds the pod may be active on the node relative to StartTime before the system will actively try to mark it failed and kill associated containers. Value must be a positive integer.",
    ["dnsPolicy"] = "Set DNS policy for the pod. Defaults to \"ClusterFirst\". Valid values are 'ClusterFirstWithHostNet', 'ClusterFirst', 'Default' or 'None'. DNS parameters given in DNSConfig will be merged with the policy selected with DNSPolicy. To have DNS options set along with hostNetwork, you have to specify DNS policy explicitly to 'ClusterFirstWithHostNet'.",
    ["nodeSelector"] = "NodeSelector is a selector which must be true for the pod to fit on a node. Selector which must match a node's labels for the pod to be scheduled on that node. More info: https://kubernetes.io/docs/concepts/configuration/assign-pod-node/",
    ["serviceAccountName"] = "ServiceAccountName is the name of the ServiceAccount to use to run this pod. More info: https://kubernetes.io/docs/tasks/configure-pod-container/configure-service-account/",
    ["serviceAccount"] = "DeprecatedServiceAccount is a deprecated alias for ServiceAccountName. Deprecated: Use serviceAccountName instead.",
    ["automountServiceAccountToken"] = "AutomountServiceAccountToken indicates whether a service account token should be automatically mounted.",
    ["nodeName"] = "NodeName indicates in which node this pod is scheduled. If empty, this pod is a candidate for scheduling by the scheduler defined in schedulerName. Once this field is set, the kubelet for this node becomes responsible for the lifecycle of this pod. This field should not be used to express a desire for the pod to be scheduled on a specific node. https://kubernetes.io/docs/concepts/scheduling-eviction/assign-pod-node/#nodename",
    ["hostNetwork"] = "Host networking requested for this pod. Use the host's network namespace. When using HostNetwork you should specify ports so the scheduler is aware. When `hostNetwork` is true, specified `hostPort` fields in port definitions must match `containerPort`, and unspecified `hostPort` fields in port definitions are defaulted to match `containerPort`. Default to false.",
    ["hostPID"] = "Use the host's pid namespace. Optional: Default to false.",
    ["hostIPC"] = "Use the host's ipc namespace. Optional: Default to false.",
    ["shareProcessNamespace"] = "Share a single process namespace between all of the containers in a pod. When this is set containers will be able to view and signal processes from other containers in the same pod, and the first process in each container will not be assigned PID 1. HostPID and ShareProcessNamespace cannot both be set. Optional: Default to false.",
    ["securityContext"] = "SecurityContext holds pod-level security attributes and common container settings. Optional: Defaults to empty.  See type description for default values of each field.",
    ["imagePullSecrets"] = "ImagePullSecrets is an optional list of references to secrets in the same namespace to use for pulling any of the images used by this PodSpec. If specified, these secrets will be passed to individual puller implementations for them to use. More info: https://kubernetes.io/docs/concepts/containers/images#specifying-imagepullsecrets-on-a-pod",
    ["hostname"] = "Specifies the hostname of the Pod If not specified, the pod's hostname will be set to a system-defined value.",
    ["subdomain"] = "If specified, the fully qualified Pod hostname will be \"<hostname>.<subdomain>.<pod namespace>.svc.<cluster domain>\". If not specified, the pod will not have a domainname at all.",
    ["affinity"] = "If specified, the pod's scheduling constraints",
    ["schedulerName"] = "If specified, the pod will be dispatched by specified scheduler. If not specified, the pod will be dispatched by default scheduler.",
    ["tolerations"] = "If specified, the pod's tolerations.",
    ["hostAliases"] = "HostAliases is an optional list of hosts and IPs that will be injected into the pod's hosts file if specified.",
    ["priorityClassName"] = "If specified, indicates the pod's priority. \"system-node-critical\" and \"system-cluster-critical\" are two special keywords which indicate the highest priorities with the former being the highest priority. Any other name must be defined by creating a PriorityClass object with that name. If not specified, the pod priority will be default or zero if there is no default.",
    ["priority"] = "The priority value. Various system components use this field to find the priority of the pod. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. The higher the value, the higher the priority.",
    ["dnsConfig"] = "Specifies the DNS parameters of a pod. Parameters specified here will be merged to the generated DNS configuration based on DNSPolicy.",
    ["readinessGates"] = "If specified, all readiness gates will be evaluated for pod readiness. A pod is ready when all its containers are ready AND all conditions specified in the readiness gates have status equal to \"True\" More info: https://git.k8s.io/enhancements/keps/sig-network/580-pod-readiness-gates",
    ["runtimeClassName"] = "RuntimeClassName refers to a RuntimeClass object in the node.k8s.io group, which should be used to run this pod.  If no RuntimeClass resource matches the named class, the pod will not be run. If unset or empty, the \"legacy\" RuntimeClass will be used, which is an implicit class with an empty definition that uses the default runtime handler. More info: https://git.k8s.io/enhancements/keps/sig-node/585-runtime-class",
    ["enableServiceLinks"] = "EnableServiceLinks indicates whether information about services should be injected into pod's environment variables, matching the syntax of Docker links. Optional: Defaults to true.",
    ["preemptionPolicy"] = "PreemptionPolicy is the Policy for preempting pods with lower priority. One of Never, PreemptLowerPriority. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. Defaults to PreemptLowerPriority if unset.",
    ["overhead"] = "Overhead represents the resource overhead associated with running a pod for a given RuntimeClass. This field will be autopopulated at admission time by the RuntimeClass admission controller. If the RuntimeClass admission controller is enabled, overhead must not be set in Pod create requests. The RuntimeClass admission controller will reject Pod create requests which have the overhead already set. If RuntimeClass is configured and selected in the PodSpec, Overhead will be set to the value defined in the corresponding RuntimeClass, otherwise it will remain unset and treated as zero. More info: https://git.k8s.io/enhancements/keps/sig-node/688-pod-overhead/README.md",
    ["topologySpreadConstraints"] = "TopologySpreadConstraints describes how a group of pods ought to spread across topology domains. Scheduler will schedule pods in a way which abides by the constraints. All topologySpreadConstraints are ANDed.",
    ["setHostnameAsFQDN"] = "If true the pod's hostname will be configured as the pod's FQDN, rather than the leaf name (the default). In Linux containers, this means setting the FQDN in the hostname field of the kernel (the nodename field of struct utsname). In Windows containers, this means setting the registry value of hostname for the registry key HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters to FQDN. If a pod does not have FQDN, this has no effect. Default to false.",
    ["os"] = "Specifies the OS of the containers in the pod. Some pod and container fields are restricted if this is set.\n\nIf the OS field is set to linux, the following fields must be unset: -securityContext.windowsOptions\n\nIf the OS field is set to windows, following fields must be unset: - spec.hostPID - spec.hostIPC - spec.hostUsers - spec.resources - spec.securityContext.appArmorProfile - spec.securityContext.seLinuxOptions - spec.securityContext.seccompProfile - spec.securityContext.fsGroup - spec.securityContext.fsGroupChangePolicy - spec.securityContext.sysctls - spec.shareProcessNamespace - spec.securityContext.runAsUser - spec.securityContext.runAsGroup - spec.securityContext.supplementalGroups - spec.securityContext.supplementalGroupsPolicy - spec.containers[*].securityContext.appArmorProfile - spec.containers[*].securityContext.seLinuxOptions - spec.containers[*].securityContext.seccompProfile - spec.containers[*].securityContext.capabilities - spec.containers[*].securityContext.readOnlyRootFilesystem - spec.containers[*].securityContext.privileged - spec.containers[*].securityContext.allowPrivilegeEscalation - spec.containers[*].securityContext.procMount - spec.containers[*].securityContext.runAsUser - spec.containers[*].securityContext.runAsGroup",
    ["hostUsers"] = "Use the host's user namespace. Optional: Default to true. If set to true or not present, the pod will be run in the host user namespace, useful for when the pod needs a feature only available to the host user namespace, such as loading a kernel module with CAP_SYS_MODULE. When set to false, a new userns is created for the pod. Setting false is useful for mitigating container breakout vulnerabilities even allowing users to run their containers as root without actually having root privileges on the host.",
    ["schedulingGates"] = "SchedulingGates is an opaque list of values that if specified will block scheduling the pod. If schedulingGates is not empty, the pod will stay in the SchedulingGated state and the scheduler will not attempt to schedule the pod.\n\nSchedulingGates can only be set at pod creation time, and be removed only afterwards.",
    ["resourceClaims"] = "ResourceClaims defines which ResourceClaims must be allocated and reserved before the Pod is allowed to start. The resources will be made available to those containers which consume them by name.\n\nThis is a stable field but requires that the DynamicResourceAllocation feature gate is enabled.\n\nThis field is immutable.",
    ["resources"] = "Resources is the total amount of CPU and Memory resources required by all containers in the pod. It supports specifying Requests and Limits for \"cpu\", \"memory\" and \"hugepages-\" resource names only. ResourceClaims are not supported.\n\nThis field enables fine-grained control over resource allocation for the entire pod, allowing resource sharing among containers in a pod.\n\nThis is an alpha field and requires enabling the PodLevelResources feature gate.",
    ["hostnameOverride"] = "HostnameOverride specifies an explicit override for the pod's hostname as perceived by the pod. This field only specifies the pod's hostname and does not affect its DNS records. When this field is set to a non-empty string: - It takes precedence over the values set in `hostname` and `subdomain`. - The Pod's hostname will be set to this value. - `setHostnameAsFQDN` must be nil or set to false. - `hostNetwork` must be set to false.\n\nThis field must be a valid DNS subdomain as defined in RFC 1123 and contain at most 64 characters.",
    ["schedulingGroup"] = "SchedulingGroup provides a reference to the immediate scheduling runtime grouping object that this Pod belongs to. This field is used by the scheduler to identify the group and apply the correct group scheduling policies. The association with a group also impacts other lifecycle aspects of a Pod that are relevant in a wider context of scheduling like preemption, resource attachment, etc. If not specified, the Pod is treated as a single unit in all of these aspects. The group object referenced by this field may not exist at the time the Pod is created. This field is immutable, but a group object with the same name may be recreated with different policies. Doing this during pod scheduling may result in the placement not conforming to the expected policies.",
    ["evictionResponders"] = "evictionResponders reference responders that react to Evictions based on EvictionRequests. Responders should observe and communicate through the Eviction Resource API to help with the graceful termination of a pod. The responders are selected sequentially, according to their specified priority.\n\nResponders should periodically report on an eviction progress by updating the .status.responders[].heartbeatTime field of the Eviction object. If this field is not updated within the heartbeat deadline defined by the Eviction API (currently 20 minutes), the eviction is passed over to the next responder with a lower priority. If there is no other responder, the last default imperative-eviction.k8s.io/evictor responder with a priority of 100 will evict the pod using the imperative Eviction API (pods/<name>/eviction subresource).\n\nThe maximum length of the responders list is 10. Responders are not supported when the pod is part of a PodGroup (.spec.schedulingGroup is set). This field can only be set on creation and is immutable afterwards."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodSpec _) {
    return map_PodSpec;
}

[GoLazy] partial class lazyᴛmap_PodStatus { internal static map<@string, @string> map_PodStatus = new map<@string, @string>{
    [""] = "PodStatus represents information about the status of a pod. Status may trail the actual state of a system, especially if the node that hosts the pod cannot contact the control plane.",
    ["observedGeneration"] = "If set, this represents the .metadata.generation that the pod status was set based upon. The PodObservedGenerationTracking feature gate must be enabled to use this field.",
    ["phase"] = "The phase of a Pod is a simple, high-level summary of where the Pod is in its lifecycle. The conditions array, the reason and message fields, and the individual container status arrays contain more detail about the pod's status. There are five possible phase values:\n\nPending: The pod has been accepted by the Kubernetes system, but one or more of the container images has not been created. This includes time before being scheduled as well as time spent downloading images over the network, which could take a while. Running: The pod has been bound to a node, and all of the containers have been created. At least one container is still running, or is in the process of starting or restarting. Succeeded: All containers in the pod have terminated in success, and will not be restarted. Failed: All containers in the pod have terminated, and at least one container has terminated in failure. The container either exited with non-zero status or was terminated by the system. Unknown: For some reason the state of the pod could not be obtained, typically due to an error in communicating with the host of the pod.\n\nMore info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#pod-phase",
    ["conditions"] = "Current service state of pod. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#pod-conditions",
    ["message"] = "A human readable message indicating details about why the pod is in this condition.",
    ["reason"] = "A brief CamelCase message indicating details about why the pod is in this state. e.g. 'Evicted'",
    ["nominatedNodeName"] = "nominatedNodeName is set only when this pod preempts other pods on the node, but it cannot be scheduled right away as preemption victims receive their graceful termination periods. This field does not guarantee that the pod will be scheduled on this node. Scheduler may decide to place the pod elsewhere if other nodes become available sooner. Scheduler may also decide to give the resources on this node to a higher priority pod that is created after preemption. As a result, this field may be different than PodSpec.nodeName when the pod is scheduled.",
    ["hostIP"] = "hostIP holds the IP address of the host to which the pod is assigned. Empty if the pod has not started yet. A pod can be assigned to a node that has a problem in kubelet which in turns mean that HostIP will not be updated even if there is a node is assigned to pod",
    ["hostIPs"] = "hostIPs holds the IP addresses allocated to the host. If this field is specified, the first entry must match the hostIP field. This list is empty if the pod has not started yet. A pod can be assigned to a node that has a problem in kubelet which in turns means that HostIPs will not be updated even if there is a node is assigned to this pod.",
    ["podIP"] = "podIP address allocated to the pod. Routable at least within the cluster. Empty if not yet allocated.",
    ["podIPs"] = "podIPs holds the IP addresses allocated to the pod. If this field is specified, the 0th entry must match the podIP field. Pods may be allocated at most 1 value for each of IPv4 and IPv6. This list is empty if no IPs have been allocated yet.",
    ["startTime"] = "RFC 3339 date and time at which the object was acknowledged by the Kubelet. This is before the Kubelet pulled the container image(s) for the pod.",
    ["initContainerStatuses"] = "Statuses of init containers in this pod. The most recent successful non-restartable init container will have ready = true, the most recently started container will have startTime set. Each init container in the pod should have at most one status in this list, and all statuses should be for containers in the pod. However this is not enforced. If a status for a non-existent container is present in the list, or the list has duplicate names, the behavior of various Kubernetes components is not defined and those statuses might be ignored. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-and-container-status",
    ["containerStatuses"] = "Statuses of containers in this pod. Each container in the pod should have at most one status in this list, and all statuses should be for containers in the pod. However this is not enforced. If a status for a non-existent container is present in the list, or the list has duplicate names, the behavior of various Kubernetes components is not defined and those statuses might be ignored. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#pod-and-container-status",
    ["qosClass"] = "The Quality of Service (QOS) classification assigned to the pod based on resource requirements See PodQOSClass type for available QOS classes More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-qos/#quality-of-service-classes",
    ["ephemeralContainerStatuses"] = "Statuses for any ephemeral containers that have run in this pod. Each ephemeral container in the pod should have at most one status in this list, and all statuses should be for containers in the pod. However this is not enforced. If a status for a non-existent container is present in the list, or the list has duplicate names, the behavior of various Kubernetes components is not defined and those statuses might be ignored. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#pod-and-container-status",
    ["resize"] = "Status of resources resize desired for pod's containers. It is empty if no resources resize is pending. Any changes to container resources will automatically set this to \"Proposed\" Deprecated: Resize status is moved to two pod conditions PodResizePending and PodResizeInProgress. PodResizePending will track states where the spec has been resized, but the Kubelet has not yet allocated the resources. PodResizeInProgress will track in-progress resizes, and should be present whenever allocated resources != acknowledged resources.",
    ["resourceClaimStatuses"] = "Status of resource claims.",
    ["extendedResourceClaimStatus"] = "Status of extended resource claim backed by DRA.",
    ["allocatedResources"] = "AllocatedResources is the total requests allocated for this pod by the node. If pod-level requests are not set, this will be the total requests aggregated across containers in the pod.",
    ["resources"] = "Resources represents the compute resource requests and limits that have been applied at the pod level if pod-level requests or limits are set in PodSpec.Resources",
    ["nodeAllocatableResourceClaimStatuses"] = "NodeAllocatableResourceClaimStatuses contains the status of node-allocatable resources that were allocated for this pod through DRA claims. This includes resources currently reported in v1.Node `status.allocatable` that are not extended resources (see https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/#extended-resources). Examples include \"cpu\", \"memory\", \"ephemeral-storage\", and hugepages.",
    ["volumeHealth"] = "volumeHealth contains node-reported health for each volume the pod is using. Populated by the kubelet on the pod's node."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodStatus _) {
    return map_PodStatus;
}

internal static map<@string, @string> map_PodTemplate = new map<@string, @string>{
    [""] = "PodTemplate describes a template for creating copies of a predefined pod.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["template"] = "Template defines the pods that will be created from this pod template. https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodTemplate _) {
    return map_PodTemplate;
}

internal static map<@string, @string> map_PodTemplateList = new map<@string, @string>{
    [""] = "PodTemplateList is a list of PodTemplates.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of pod templates"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodTemplateList _) {
    return map_PodTemplateList;
}

internal static map<@string, @string> map_PodTemplateSpec = new map<@string, @string>{
    [""] = "PodTemplateSpec describes the data a pod should have when created from a template",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Specification of the desired behavior of the pod. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodTemplateSpec _) {
    return map_PodTemplateSpec;
}

internal static map<@string, @string> map_PodVolumeHealth = new map<@string, @string>{
    [""] = "PodVolumeHealth contains health information for a volume used by a pod, reported by the CSI node plugin via the kubelet.",
    ["name"] = "name matches an entry in pod.spec.volumes.",
    ["healthConditions"] = "conditions is the set of adverse conditions reported by the CSI node plugin for this volume on this node. At most 16 conditions may be reported.",
    ["lastTransitionTime"] = "lastTransitionTime is when the current set of conditions first appeared."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodVolumeHealth _) {
    return map_PodVolumeHealth;
}

internal static map<@string, @string> map_PortStatus = new map<@string, @string>{
    [""] = "PortStatus represents the error condition of a service port",
    ["port"] = "Port is the port number of the service port of which status is recorded here",
    ["protocol"] = "Protocol is the protocol of the service port of which status is recorded here The supported values are: \"TCP\", \"UDP\", \"SCTP\"",
    ["error"] = "Error is to record the problem with the service port The format of the error shall comply with the following rules: - built-in error values shall be specified in this file and those shall use\n  CamelCase names\n- cloud provider specific error values must have names that comply with the\n  format foo.example.com/CamelCase."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PortStatus _) {
    return map_PortStatus;
}

internal static map<@string, @string> map_PortworxVolumeSource = new map<@string, @string>{
    [""] = "PortworxVolumeSource represents a Portworx volume resource.",
    ["volumeID"] = "volumeID uniquely identifies a Portworx volume",
    ["fsType"] = "fSType represents the filesystem type to mount Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\". Implicitly inferred to be \"ext4\" if unspecified.",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PortworxVolumeSource _) {
    return map_PortworxVolumeSource;
}

internal static map<@string, @string> map_Preconditions = new map<@string, @string>{
    [""] = "Preconditions must be fulfilled before an operation (update, delete, etc.) is carried out.",
    ["uid"] = "Specifies the target UID."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Preconditions _) {
    return map_Preconditions;
}

internal static map<@string, @string> map_PreferAvoidPodsEntry = new map<@string, @string>{
    [""] = "Describes a class of pods that should avoid this node.",
    ["podSignature"] = "The class of pods.",
    ["evictionTime"] = "Time at which this entry was added to the list.",
    ["reason"] = "(brief) reason why this entry was added to the list.",
    ["message"] = "Human readable message indicating why this entry was added to the list."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PreferAvoidPodsEntry _) {
    return map_PreferAvoidPodsEntry;
}

internal static map<@string, @string> map_PreferredSchedulingTerm = new map<@string, @string>{
    [""] = "An empty preferred scheduling term matches all objects with implicit weight 0 (i.e. it's a no-op). A null preferred scheduling term matches no objects (i.e. is also a no-op).",
    ["weight"] = "Weight associated with matching the corresponding nodeSelectorTerm, in the range 1-100.",
    ["preference"] = "A node selector term, associated with the corresponding weight."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PreferredSchedulingTerm _) {
    return map_PreferredSchedulingTerm;
}

[GoLazy] partial class lazyᴛmap_Probe { internal static map<@string, @string> map_Probe = new map<@string, @string>{
    [""] = "Probe describes a health check to be performed against a container to determine whether it is alive or ready to receive traffic.",
    ["initialDelaySeconds"] = "Number of seconds after the container has started before liveness probes are initiated. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes",
    ["timeoutSeconds"] = "Number of seconds after which the probe times out. Defaults to 1 second. Minimum value is 1. More info: https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle#container-probes",
    ["periodSeconds"] = "How often (in seconds) to perform the probe. Default to 10 seconds. Minimum value is 1.",
    ["successThreshold"] = "Minimum consecutive successes for the probe to be considered successful after having failed. Defaults to 1. Must be 1 for liveness and startup. Minimum value is 1.",
    ["failureThreshold"] = "Minimum consecutive failures for the probe to be considered failed after having succeeded. Defaults to 3. Minimum value is 1.",
    ["terminationGracePeriodSeconds"] = "Optional duration in seconds the pod needs to terminate gracefully upon probe failure. The grace period is the duration in seconds after the processes running in the pod are sent a termination signal and the time when the processes are forcibly halted with a kill signal. Set this value longer than the expected cleanup time for your process. If this value is nil, the pod's terminationGracePeriodSeconds will be used. Otherwise, this value overrides the value provided by the pod spec. Value must be non-negative integer. The value zero indicates stop immediately via the kill signal (no opportunity to shut down). This is a beta field and requires enabling ProbeTerminationGracePeriod feature gate. Minimum value is 1. spec.terminationGracePeriodSeconds is used if unset."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Probe _) {
    return map_Probe;
}

internal static map<@string, @string> map_ProbeHandler = new map<@string, @string>{
    [""] = "ProbeHandler defines a specific action that should be taken in a probe. One and only one of the fields must be specified.",
    ["exec"] = "Exec specifies a command to execute in the container.",
    ["httpGet"] = "HTTPGet specifies an HTTP GET request to perform.",
    ["tcpSocket"] = "TCPSocket specifies a connection to a TCP port.",
    ["grpc"] = "GRPC specifies a GRPC HealthCheckRequest."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ProbeHandler _) {
    return map_ProbeHandler;
}

internal static map<@string, @string> map_ProjectedVolumeSource = new map<@string, @string>{
    [""] = "Represents a projected volume source",
    ["sources"] = "sources is the list of volume projections. Each entry in this list handles one source.",
    ["defaultMode"] = "defaultMode are the mode bits used to set permissions on created files by default. Must be an octal value between 0000 and 0777 or a decimal value between 0 and 511. YAML accepts both octal and decimal values, JSON requires decimal values for mode bits. Directories within the path are not affected by this setting. This might be in conflict with other options that affect the file mode, like fsGroup, and the result can be other mode bits set.",
    ["defaultUser"] = "defaultUser is Optional: The owner UID of the created files by default. The defaultUser field is only used as a fallback when the item-level user field is unset. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ProjectedVolumeSource _) {
    return map_ProjectedVolumeSource;
}

[GoLazy] partial class lazyᴛmap_QuobyteVolumeSource { internal static map<@string, @string> map_QuobyteVolumeSource = new map<@string, @string>{
    [""] = "Represents a Quobyte mount that lasts the lifetime of a pod. Quobyte volumes do not support ownership management or SELinux relabeling.",
    ["registry"] = "registry represents a single or multiple Quobyte Registry services specified as a string as host:port pair (multiple entries are separated with commas) which acts as the central registry for volumes",
    ["volume"] = "volume is a string that references an already created Quobyte volume by name.",
    ["readOnly"] = "readOnly here will force the Quobyte volume to be mounted with read-only permissions. Defaults to false.",
    ["user"] = "user to map volume access to Defaults to serivceaccount user",
    ["group"] = "group to map volume access to Default is no group",
    ["tenant"] = "tenant owning the given Quobyte volume in the Backend Used with dynamically provisioned Quobyte volumes, value is set by the plugin"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ QuobyteVolumeSource _) {
    return map_QuobyteVolumeSource;
}

[GoLazy] partial class lazyᴛmap_RBDPersistentVolumeSource { internal static map<@string, @string> map_RBDPersistentVolumeSource = new map<@string, @string>{
    [""] = "Represents a Rados Block Device mount that lasts the lifetime of a pod. RBD volumes support ownership management and SELinux relabeling.",
    ["monitors"] = "monitors is a collection of Ceph monitors. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["image"] = "image is the rados image name. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["fsType"] = "fsType is the filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#rbd",
    ["pool"] = "pool is the rados pool name. Default is rbd. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["user"] = "user is the rados user name. Default is admin. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["keyring"] = "keyring is the path to key ring for RBDUser. Default is /etc/ceph/keyring. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["secretRef"] = "secretRef is name of the authentication secret for RBDUser. If provided overrides keyring. Default is nil. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["readOnly"] = "readOnly here will force the ReadOnly setting in VolumeMounts. Defaults to false. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RBDPersistentVolumeSource _) {
    return map_RBDPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_RBDVolumeSource { internal static map<@string, @string> map_RBDVolumeSource = new map<@string, @string>{
    [""] = "Represents a Rados Block Device mount that lasts the lifetime of a pod. RBD volumes support ownership management and SELinux relabeling.",
    ["monitors"] = "monitors is a collection of Ceph monitors. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["image"] = "image is the rados image name. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["fsType"] = "fsType is the filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#rbd",
    ["pool"] = "pool is the rados pool name. Default is rbd. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["user"] = "user is the rados user name. Default is admin. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["keyring"] = "keyring is the path to key ring for RBDUser. Default is /etc/ceph/keyring. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["secretRef"] = "secretRef is name of the authentication secret for RBDUser. If provided overrides keyring. Default is nil. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it",
    ["readOnly"] = "readOnly here will force the ReadOnly setting in VolumeMounts. Defaults to false. More info: https://examples.k8s.io/volumes/rbd/README.md#how-to-use-it"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RBDVolumeSource _) {
    return map_RBDVolumeSource;
}

internal static map<@string, @string> map_RangeAllocation = new map<@string, @string>{
    [""] = "RangeAllocation is not a public type.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["range"] = "Range is string that identifies the range represented by 'data'.",
    ["data"] = "Data is a bit array containing all allocated addresses in the previous segment."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ RangeAllocation _) {
    return map_RangeAllocation;
}

internal static map<@string, @string> map_ReplicationController = new map<@string, @string>{
    [""] = "ReplicationController represents the configuration of a replication controller.",
    ["metadata"] = "If the Labels of a ReplicationController are empty, they are defaulted to be the same as the Pod(s) that the replication controller manages. Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the specification of the desired behavior of the replication controller. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Status is the most recently observed status of the replication controller. This data may be out of date by some window of time. Populated by the system. Read-only. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicationController _) {
    return map_ReplicationController;
}

[GoLazy] partial class lazyᴛmap_ReplicationControllerCondition { internal static map<@string, @string> map_ReplicationControllerCondition = new map<@string, @string>{
    [""] = "ReplicationControllerCondition describes the state of a replication controller at a certain point.",
    ["type"] = "Type of replication controller condition.",
    ["status"] = "Status of the condition, one of True, False, Unknown.",
    ["lastTransitionTime"] = "The last time the condition transitioned from one status to another.",
    ["reason"] = "The reason for the condition's last transition.",
    ["message"] = "A human readable message indicating details about the transition."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicationControllerCondition _) {
    return map_ReplicationControllerCondition;
}

internal static map<@string, @string> map_ReplicationControllerList = new map<@string, @string>{
    [""] = "ReplicationControllerList is a collection of replication controllers.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of replication controllers. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicationcontroller"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicationControllerList _) {
    return map_ReplicationControllerList;
}

internal static map<@string, @string> map_ReplicationControllerSpec = new map<@string, @string>{
    [""] = "ReplicationControllerSpec is the specification of a replication controller.",
    ["replicas"] = "Replicas is the number of desired replicas. This is a pointer to distinguish between explicit zero and unspecified. Defaults to 1. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicationcontroller#what-is-a-replicationcontroller",
    ["minReadySeconds"] = "Minimum number of seconds for which a newly created pod should be ready without any of its container crashing, for it to be considered available. Defaults to 0 (pod will be considered available as soon as it is ready)",
    ["selector"] = "Selector is a label query over pods that should match the Replicas count. If Selector is empty, it is defaulted to the labels present on the Pod template. Label keys and values that must match in order to be controlled by this replication controller, if empty defaulted to labels on Pod template. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/#label-selectors",
    ["template"] = "Template is the object that describes the pod that will be created if insufficient replicas are detected. This takes precedence over a TemplateRef. The only allowed template.spec.restartPolicy value is \"Always\". More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicationcontroller#pod-template"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicationControllerSpec _) {
    return map_ReplicationControllerSpec;
}

[GoLazy] partial class lazyᴛmap_ReplicationControllerStatus { internal static map<@string, @string> map_ReplicationControllerStatus = new map<@string, @string>{
    [""] = "ReplicationControllerStatus represents the current status of a replication controller.",
    ["replicas"] = "Replicas is the most recently observed number of replicas. More info: https://kubernetes.io/docs/concepts/workloads/controllers/replicationcontroller#what-is-a-replicationcontroller",
    ["fullyLabeledReplicas"] = "The number of pods that have labels matching the labels of the pod template of the replication controller.",
    ["readyReplicas"] = "The number of ready replicas for this replication controller.",
    ["availableReplicas"] = "The number of available replicas (ready for at least minReadySeconds) for this replication controller.",
    ["observedGeneration"] = "ObservedGeneration reflects the generation of the most recently observed replication controller.",
    ["conditions"] = "Represents the latest available observations of a replication controller's current state."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ReplicationControllerStatus _) {
    return map_ReplicationControllerStatus;
}

internal static map<@string, @string> map_ResourceClaim = new map<@string, @string>{
    [""] = "ResourceClaim references one entry in PodSpec.ResourceClaims.",
    ["name"] = "Name must match the name of one entry in pod.spec.resourceClaims of the Pod where this field is used. It makes that resource available inside a container.",
    ["request"] = "Request is the name chosen for a request in the referenced claim. If empty, everything from the claim is made available, otherwise only the result of this request."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceClaim _) {
    return map_ResourceClaim;
}

internal static map<@string, @string> map_ResourceFieldSelector = new map<@string, @string>{
    [""] = "ResourceFieldSelector represents container resources (cpu, memory) and their output format",
    ["containerName"] = "Container name: required for volumes, optional for env vars",
    ["resource"] = "Required: resource to select",
    ["divisor"] = "Specifies the output format of the exposed resources, defaults to \"1\""
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceFieldSelector _) {
    return map_ResourceFieldSelector;
}

internal static map<@string, @string> map_ResourceHealth = new map<@string, @string>{
    [""] = "ResourceHealth represents the health of a resource. It has the latest device health information. This is a part of KEP https://kep.k8s.io/4680.",
    ["resourceID"] = "ResourceID is the unique identifier of the resource. See the ResourceID type for more information.",
    ["health"] = "Health of the resource. can be one of:\n - Healthy: operates as normal\n - Unhealthy: reported unhealthy. We consider this a temporary health issue\n              since we do not have a mechanism today to distinguish\n              temporary and permanent issues.\n - Unknown: The status cannot be determined.\n            For example, Device Plugin got unregistered and hasn't been re-registered since.\n\nIn future we may want to introduce the PermanentlyUnhealthy Status.",
    ["message"] = "Message provides human-readable context for Health (e.g. \"ECC error count exceeded threshold\"). This field is populated by the kubelet when ResourceHealthStatusMessage is enabled if the DRA plugin returns a message, and is null otherwise."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceHealth _) {
    return map_ResourceHealth;
}

internal static map<@string, @string> map_ResourceQuota = new map<@string, @string>{
    [""] = "ResourceQuota sets aggregate quota restrictions enforced per namespace",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the desired quota. https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Status defines the actual enforced quota and its current usage. https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceQuota _) {
    return map_ResourceQuota;
}

internal static map<@string, @string> map_ResourceQuotaList = new map<@string, @string>{
    [""] = "ResourceQuotaList is a list of ResourceQuota items.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "Items is a list of ResourceQuota objects. More info: https://kubernetes.io/docs/concepts/policy/resource-quotas/"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceQuotaList _) {
    return map_ResourceQuotaList;
}

internal static map<@string, @string> map_ResourceQuotaSpec = new map<@string, @string>{
    [""] = "ResourceQuotaSpec defines the desired hard limits to enforce for Quota.",
    ["hard"] = "hard is the set of desired hard limits for each named resource. More info: https://kubernetes.io/docs/concepts/policy/resource-quotas/",
    ["scopes"] = "A collection of filters that must match each object tracked by a quota. If not specified, the quota matches all objects.",
    ["scopeSelector"] = "scopeSelector is also a collection of filters like scopes that must match each object tracked by a quota but expressed using ScopeSelectorOperator in combination with possible values. For a resource to match, both scopes AND scopeSelector (if specified in spec), must be matched."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceQuotaSpec _) {
    return map_ResourceQuotaSpec;
}

internal static map<@string, @string> map_ResourceQuotaStatus = new map<@string, @string>{
    [""] = "ResourceQuotaStatus defines the enforced hard limits and observed use.",
    ["hard"] = "Hard is the set of enforced hard limits for each named resource. More info: https://kubernetes.io/docs/concepts/policy/resource-quotas/",
    ["used"] = "Used is the current observed total usage of the resource in the namespace."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceQuotaStatus _) {
    return map_ResourceQuotaStatus;
}

internal static map<@string, @string> map_ResourceRequirements = new map<@string, @string>{
    [""] = "ResourceRequirements describes the compute resource requirements.",
    ["limits"] = "Limits describes the maximum amount of compute resources allowed. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/",
    ["requests"] = "Requests describes the minimum amount of compute resources required. If Requests is omitted for a container, it defaults to Limits if that is explicitly specified, otherwise to an implementation-defined value. Requests cannot exceed Limits. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/",
    ["claims"] = "Claims lists the names of resources, defined in spec.resourceClaims, that are used by this container.\n\nThis field depends on the DynamicResourceAllocation feature gate.\n\nThis field is immutable. It can only be set for containers."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceRequirements _) {
    return map_ResourceRequirements;
}

internal static map<@string, @string> map_ResourceStatus = new map<@string, @string>{
    [""] = "ResourceStatus represents the status of a single resource allocated to a Pod.",
    ["name"] = "Name of the resource. Must be unique within the pod and in case of non-DRA resource, match one of the resources from the pod spec. For DRA resources, the value must be \"claim:<claim_name>/<request>\" when container.resources.claims[*].request is set or \"claim:<claim_name>\" when container.resources.claims[*].request is empty. For DRA-backed extended resources, \"claim:<claim_name>/<request>\" is used when the claim name and request name are recorded in pod.status.extendedResourceClaimStatus. When this status is reported about a container, the \"claim_name\" and \"request\" must match one of the claims of this container.",
    ["resources"] = "List of unique resources health. Each element in the list contains an unique resource ID and its health. At a minimum, for the lifetime of a Pod, resource ID must uniquely identify the resource allocated to the Pod on the Node. If other Pod on the same Node reports the status with the same resource ID, it must be the same resource they share. See ResourceID type definition for a specific format it has in various use cases."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ResourceStatus _) {
    return map_ResourceStatus;
}

internal static map<@string, @string> map_SELinuxOptions = new map<@string, @string>{
    [""] = "SELinuxOptions are the labels to be applied to the container",
    ["user"] = "User is a SELinux user label that applies to the container.",
    ["role"] = "Role is a SELinux role label that applies to the container.",
    ["type"] = "Type is a SELinux type label that applies to the container.",
    ["level"] = "Level is SELinux level label that applies to the container."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SELinuxOptions _) {
    return map_SELinuxOptions;
}

[GoLazy] partial class lazyᴛmap_ScaleIOPersistentVolumeSource { internal static map<@string, @string> map_ScaleIOPersistentVolumeSource = new map<@string, @string>{
    [""] = "ScaleIOPersistentVolumeSource represents a persistent ScaleIO volume",
    ["gateway"] = "gateway is the host address of the ScaleIO API Gateway.",
    ["system"] = "system is the name of the storage system as configured in ScaleIO.",
    ["secretRef"] = "secretRef references to the secret for ScaleIO user and other sensitive information. If this is not provided, Login operation will fail.",
    ["sslEnabled"] = "sslEnabled is the flag to enable/disable SSL communication with Gateway, default false",
    ["protectionDomain"] = "protectionDomain is the name of the ScaleIO Protection Domain for the configured storage.",
    ["storagePool"] = "storagePool is the ScaleIO Storage Pool associated with the protection domain.",
    ["storageMode"] = "storageMode indicates whether the storage for a volume should be ThickProvisioned or ThinProvisioned. Default is ThinProvisioned.",
    ["volumeName"] = "volumeName is the name of a volume already created in the ScaleIO system that is associated with this volume source.",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Default is \"xfs\"",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ScaleIOPersistentVolumeSource _) {
    return map_ScaleIOPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_ScaleIOVolumeSource { internal static map<@string, @string> map_ScaleIOVolumeSource = new map<@string, @string>{
    [""] = "ScaleIOVolumeSource represents a persistent ScaleIO volume",
    ["gateway"] = "gateway is the host address of the ScaleIO API Gateway.",
    ["system"] = "system is the name of the storage system as configured in ScaleIO.",
    ["secretRef"] = "secretRef references to the secret for ScaleIO user and other sensitive information. If this is not provided, Login operation will fail.",
    ["sslEnabled"] = "sslEnabled Flag enable/disable SSL communication with Gateway, default false",
    ["protectionDomain"] = "protectionDomain is the name of the ScaleIO Protection Domain for the configured storage.",
    ["storagePool"] = "storagePool is the ScaleIO Storage Pool associated with the protection domain.",
    ["storageMode"] = "storageMode indicates whether the storage for a volume should be ThickProvisioned or ThinProvisioned. Default is ThinProvisioned.",
    ["volumeName"] = "volumeName is the name of a volume already created in the ScaleIO system that is associated with this volume source.",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Default is \"xfs\".",
    ["readOnly"] = "readOnly Defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ScaleIOVolumeSource _) {
    return map_ScaleIOVolumeSource;
}

internal static map<@string, @string> map_ScopeSelector = new map<@string, @string>{
    [""] = "A scope selector represents the AND of the selectors represented by the scoped-resource selector requirements.",
    ["matchExpressions"] = "A list of scope selector requirements by scope of the resources."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ScopeSelector _) {
    return map_ScopeSelector;
}

internal static map<@string, @string> map_ScopedResourceSelectorRequirement = new map<@string, @string>{
    [""] = "A scoped-resource selector requirement is a selector that contains values, a scope name, and an operator that relates the scope name and values.",
    ["scopeName"] = "The name of the scope that the selector applies to.",
    ["operator"] = "Represents a scope's relationship to a set of values. Valid operators are In, NotIn, Exists, DoesNotExist.",
    ["values"] = "An array of string values. If the operator is In or NotIn, the values array must be non-empty. If the operator is Exists or DoesNotExist, the values array must be empty. This array is replaced during a strategic merge patch."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ScopedResourceSelectorRequirement _) {
    return map_ScopedResourceSelectorRequirement;
}

internal static map<@string, @string> map_SeccompProfile = new map<@string, @string>{
    [""] = "SeccompProfile defines a pod/container's seccomp profile settings. Only one profile source may be set.",
    ["type"] = "type indicates which kind of seccomp profile will be applied. Valid options are:\n\nLocalhost - a profile defined in a file on the node should be used. RuntimeDefault - the container runtime default profile should be used. Unconfined - no profile should be applied.",
    ["localhostProfile"] = "localhostProfile indicates a profile defined in a file on the node should be used. The profile must be preconfigured on the node to work. Must be a descending path, relative to the kubelet's configured seccomp profile location. Must be set if type is \"Localhost\". Must NOT be set for any other type."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SeccompProfile _) {
    return map_SeccompProfile;
}

[GoLazy] partial class lazyᴛmap_Secret { internal static map<@string, @string> map_Secret = new map<@string, @string>{
    [""] = "Secret holds secret data of a certain type. The total bytes of the values in the Data field must be less than MaxSecretSize bytes.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["immutable"] = "Immutable, if set to true, ensures that data stored in the Secret cannot be updated (only object metadata can be modified). If not set to true, the field can be modified at any time. Defaulted to nil.",
    ["data"] = "Data contains the secret data. Each key must consist of alphanumeric characters, '-', '_' or '.'. The serialized form of the secret data is a base64 encoded string, representing the arbitrary (possibly non-string) data value here. Described in https://tools.ietf.org/html/rfc4648#section-4",
    ["stringData"] = "stringData allows specifying non-binary secret data in string form. It is provided as a write-only input field for convenience. All keys and values are merged into the data field on write, overwriting any existing values. The stringData field is never output when reading from the API.",
    ["type"] = "Used to facilitate programmatic handling of secret data. More info: https://kubernetes.io/docs/concepts/configuration/secret/#secret-types"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Secret _) {
    return map_Secret;
}

internal static map<@string, @string> map_SecretEnvSource = new map<@string, @string>{
    [""] = "SecretEnvSource selects a Secret to populate the environment variables with.\n\nThe contents of the target Secret's Data field will represent the key-value pairs as environment variables.",
    ["optional"] = "Specify whether the Secret must be defined"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecretEnvSource _) {
    return map_SecretEnvSource;
}

internal static map<@string, @string> map_SecretKeySelector = new map<@string, @string>{
    [""] = "SecretKeySelector selects a key of a Secret.",
    ["key"] = "The key of the secret to select from.  Must be a valid secret key.",
    ["optional"] = "Specify whether the Secret or its key must be defined"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecretKeySelector _) {
    return map_SecretKeySelector;
}

internal static map<@string, @string> map_SecretList = new map<@string, @string>{
    [""] = "SecretList is a list of Secret.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "Items is a list of secret objects. More info: https://kubernetes.io/docs/concepts/configuration/secret"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecretList _) {
    return map_SecretList;
}

internal static map<@string, @string> map_SecretProjection = new map<@string, @string>{
    [""] = "Adapts a secret into a projected volume.\n\nThe contents of the target Secret's Data field will be presented in a projected volume as files using the keys in the Data field as the file names. Note that this is identical to a secret volume source without the default mode.",
    ["items"] = "items if unspecified, each key-value pair in the Data field of the referenced Secret will be projected into the volume as a file whose name is the key and content is the value. If specified, the listed keys will be projected into the specified paths, and unlisted keys will not be present. If a key is specified which is not present in the Secret, the volume setup will error unless it is marked optional. Paths must be relative and may not contain the '..' path or start with '..'.",
    ["optional"] = "optional field specify whether the Secret or its key must be defined"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecretProjection _) {
    return map_SecretProjection;
}

internal static map<@string, @string> map_SecretReference = new map<@string, @string>{
    [""] = "SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace",
    ["name"] = "name is unique within a namespace to reference a secret resource.",
    ["namespace"] = "namespace defines the space within which the secret name must be unique."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecretReference _) {
    return map_SecretReference;
}

[GoLazy] partial class lazyᴛmap_SecretVolumeSource { internal static map<@string, @string> map_SecretVolumeSource = new map<@string, @string>{
    [""] = "Adapts a Secret into a volume.\n\nThe contents of the target Secret's Data field will be presented in a volume as files using the keys in the Data field as the file names. Secret volumes support ownership management and SELinux relabeling.",
    ["secretName"] = "secretName is the name of the secret in the pod's namespace to use. More info: https://kubernetes.io/docs/concepts/storage/volumes#secret",
    ["items"] = "items If unspecified, each key-value pair in the Data field of the referenced Secret will be projected into the volume as a file whose name is the key and content is the value. If specified, the listed keys will be projected into the specified paths, and unlisted keys will not be present. If a key is specified which is not present in the Secret, the volume setup will error unless it is marked optional. Paths must be relative and may not contain the '..' path or start with '..'.",
    ["defaultMode"] = "defaultMode is Optional: mode bits used to set permissions on created files by default. Must be an octal value between 0000 and 0777 or a decimal value between 0 and 511. YAML accepts both octal and decimal values, JSON requires decimal values for mode bits. Defaults to 0644. Directories within the path are not affected by this setting. This might be in conflict with other options that affect the file mode, like fsGroup, and the result can be other mode bits set.",
    ["optional"] = "optional field specify whether the Secret or its keys must be defined",
    ["defaultUser"] = "defaultUser is Optional: The owner UID of the created files by default. The defaultUser field is only used as a fallback when the item-level user field is unset. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecretVolumeSource _) {
    return map_SecretVolumeSource;
}

[GoLazy] partial class lazyᴛmap_SecurityContext { internal static map<@string, @string> map_SecurityContext = new map<@string, @string>{
    [""] = "SecurityContext holds security configuration that will be applied to a container. Some fields are present in both SecurityContext and PodSecurityContext.  When both are set, the values in SecurityContext take precedence.",
    ["capabilities"] = "The capabilities to add/drop when running containers. Defaults to the default set of capabilities granted by the container runtime. Note that this field cannot be set when spec.os.name is windows.",
    ["privileged"] = "Run container in privileged mode. Processes in privileged containers are essentially equivalent to root on the host. Defaults to false. Note that this field cannot be set when spec.os.name is windows.",
    ["seLinuxOptions"] = "The SELinux context to be applied to the container. If unspecified, the container runtime will allocate a random SELinux context for each container.  May also be set in PodSecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence. Note that this field cannot be set when spec.os.name is windows.",
    ["windowsOptions"] = "The Windows specific settings applied to all containers. If unspecified, the options from the PodSecurityContext will be used. If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence. Note that this field cannot be set when spec.os.name is linux.",
    ["runAsUser"] = "The UID to run the entrypoint of the container process. Defaults to user specified in image metadata if unspecified. May also be set in PodSecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence. Note that this field cannot be set when spec.os.name is windows.",
    ["runAsGroup"] = "The GID to run the entrypoint of the container process. Uses runtime default if unset. May also be set in PodSecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence. Note that this field cannot be set when spec.os.name is windows.",
    ["runAsNonRoot"] = "Indicates that the container must run as a non-root user. If true, the Kubelet will validate the image at runtime to ensure that it does not run as UID 0 (root) and fail to start the container if it does. If unset or false, no such validation will be performed. May also be set in PodSecurityContext.  If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence.",
    ["readOnlyRootFilesystem"] = "Whether this container has a read-only root filesystem. Default is false. Note that this field cannot be set when spec.os.name is windows.",
    ["allowPrivilegeEscalation"] = "AllowPrivilegeEscalation controls whether a process can gain more privileges than its parent process. This bool directly controls if the no_new_privs flag will be set on the container process. AllowPrivilegeEscalation is true always when the container is: 1) run as Privileged 2) has CAP_SYS_ADMIN Note that this field cannot be set when spec.os.name is windows.",
    ["procMount"] = "procMount denotes the type of proc mount to use for the containers. The default value is Default which uses the container runtime defaults for readonly paths and masked paths. Note that this field cannot be set when spec.os.name is windows.",
    ["seccompProfile"] = "The seccomp options to use by this container. If seccomp options are provided at both the pod & container level, the container options override the pod options. Note that this field cannot be set when spec.os.name is windows.",
    ["appArmorProfile"] = "appArmorProfile is the AppArmor options to use by this container. If set, this profile overrides the pod's appArmorProfile. Note that this field cannot be set when spec.os.name is windows."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SecurityContext _) {
    return map_SecurityContext;
}

internal static map<@string, @string> map_SerializedReference = new map<@string, @string>{
    [""] = "SerializedReference is a reference to serialized object.",
    ["reference"] = "The reference to an object in the system."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SerializedReference _) {
    return map_SerializedReference;
}

internal static map<@string, @string> map_Service = new map<@string, @string>{
    [""] = "Service is a named abstraction of software service (for example, mysql) consisting of local port (for example 3306) that the proxy listens on, and the selector that determines which pods will answer requests sent through the proxy.",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Spec defines the behavior of a service. https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status",
    ["status"] = "Most recently observed status of the service. Populated by the system. Read-only. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Service _) {
    return map_Service;
}

internal static map<@string, @string> map_ServiceAccount = new map<@string, @string>{
    [""] = "ServiceAccount binds together: * a name, understood by users, and perhaps by peripheral systems, for an identity * a principal that can be authenticated and authorized * a set of secrets",
    ["metadata"] = "Standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["secrets"] = "Secrets is a list of the secrets in the same namespace that pods running using this ServiceAccount are allowed to use. Pods are only limited to this list if this service account has a \"kubernetes.io/enforce-mountable-secrets\" annotation set to \"true\". The \"kubernetes.io/enforce-mountable-secrets\" annotation is deprecated since v1.32. Prefer separate namespaces to isolate access to mounted secrets. This field should not be used to find auto-generated service account token secrets for use outside of pods. Instead, tokens can be requested directly using the TokenRequest API, or service account token secrets can be manually created. More info: https://kubernetes.io/docs/concepts/configuration/secret",
    ["imagePullSecrets"] = "ImagePullSecrets is a list of references to secrets in the same namespace to use for pulling any images in pods that reference this ServiceAccount. ImagePullSecrets are distinct from Secrets because Secrets can be mounted in the pod, but ImagePullSecrets are only accessed by the kubelet. More info: https://kubernetes.io/docs/concepts/containers/images/#specifying-imagepullsecrets-on-a-pod",
    ["automountServiceAccountToken"] = "AutomountServiceAccountToken indicates whether pods running as this service account should have an API token automatically mounted. Can be overridden at the pod level."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceAccount _) {
    return map_ServiceAccount;
}

internal static map<@string, @string> map_ServiceAccountList = new map<@string, @string>{
    [""] = "ServiceAccountList is a list of ServiceAccount objects",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of ServiceAccounts. More info: https://kubernetes.io/docs/tasks/configure-pod-container/configure-service-account/"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceAccountList _) {
    return map_ServiceAccountList;
}

internal static map<@string, @string> map_ServiceAccountTokenProjection = new map<@string, @string>{
    [""] = "ServiceAccountTokenProjection represents a projected service account token volume. This projection can be used to insert a service account token into the pods runtime filesystem for use against APIs (Kubernetes API Server or otherwise).",
    ["audience"] = "audience is the intended audience of the token. A recipient of a token must identify itself with an identifier specified in the audience of the token, and otherwise should reject the token. The audience defaults to the identifier of the apiserver.",
    ["expirationSeconds"] = "expirationSeconds is the requested duration of validity of the service account token. As the token approaches expiration, the kubelet volume plugin will proactively rotate the service account token. The kubelet will start trying to rotate the token if the token is older than 80 percent of its time to live or if the token is older than 24 hours.Defaults to 1 hour and must be at least 10 minutes.",
    ["path"] = "path is the path relative to the mount point of the file to project the token into.",
    ["user"] = "user is Optional: The owner UID of the created file. If specified, the item-level user field takes precedence over defaultUser. (Alpha) This field requires the AtomicWriteVolumeUserFields feature gate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceAccountTokenProjection _) {
    return map_ServiceAccountTokenProjection;
}

internal static map<@string, @string> map_ServiceList = new map<@string, @string>{
    [""] = "ServiceList holds a list of services.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds",
    ["items"] = "List of services"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceList _) {
    return map_ServiceList;
}

[GoLazy] partial class lazyᴛmap_ServicePort { internal static map<@string, @string> map_ServicePort = new map<@string, @string>{
    [""] = "ServicePort contains information on service's port.",
    ["name"] = "The name of this port within the service. This must be a DNS_LABEL. All ports within a ServiceSpec must have unique names. When considering the endpoints for a Service, this must match the 'name' field in the EndpointPort. Optional if only one ServicePort is defined on this service.",
    ["protocol"] = "The IP protocol for this port. Supports \"TCP\", \"UDP\", and \"SCTP\". Default is TCP.",
    ["appProtocol"] = "The application protocol for this port. This is used as a hint for implementations to offer richer behavior for protocols that they understand. This field follows standard Kubernetes label syntax. Valid values are either:\n\n* Un-prefixed protocol names - reserved for IANA standard service names (as per RFC-6335 and https://www.iana.org/assignments/service-names).\n\n* Kubernetes-defined prefixed names:\n  * 'kubernetes.io/h2c' - HTTP/2 prior knowledge over cleartext as described in https://www.rfc-editor.org/rfc/rfc9113.html#name-starting-http-2-with-prior-\n  * 'kubernetes.io/ws'  - WebSocket over cleartext as described in https://www.rfc-editor.org/rfc/rfc6455\n  * 'kubernetes.io/wss' - WebSocket over TLS as described in https://www.rfc-editor.org/rfc/rfc6455\n\n* Other protocols should use implementation-defined prefixed names such as mycompany.com/my-custom-protocol.",
    ["port"] = "The port that will be exposed by this service.",
    ["targetPort"] = "Number or name of the port to access on the pods targeted by the service. Number must be in the range 1 to 65535. Name must be an IANA_SVC_NAME. If this is a string, it will be looked up as a named port in the target Pod's container ports. If this is not specified, the value of the 'port' field is used (an identity map). This field is ignored for services with clusterIP=None, and should be omitted or set equal to the 'port' field. More info: https://kubernetes.io/docs/concepts/services-networking/service/#defining-a-service",
    ["nodePort"] = "The port on each node on which this service is exposed when type is NodePort or LoadBalancer.  Usually assigned by the system. If a value is specified, in-range, and not in use it will be used, otherwise the operation will fail.  If not specified, a port will be allocated if this Service requires one.  If this field is specified when creating a Service which does not need it, creation will fail. This field will be wiped when updating a Service to no longer need it (e.g. changing type from NodePort to ClusterIP). More info: https://kubernetes.io/docs/concepts/services-networking/service/#type-nodeport"
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServicePort _) {
    return map_ServicePort;
}

internal static map<@string, @string> map_ServiceProxyOptions = new map<@string, @string>{
    [""] = "ServiceProxyOptions is the query options to a Service's proxy call.",
    ["path"] = "Path is the part of URLs that include service endpoints, suffixes, and parameters to use for the current proxy request to service. For example, the whole request URL is http://localhost/api/v1/namespaces/kube-system/services/elasticsearch-logging/_search?q=user:kimchy. Path is _search?q=user:kimchy."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceProxyOptions _) {
    return map_ServiceProxyOptions;
}

[GoLazy] partial class lazyᴛmap_ServiceSpec { internal static map<@string, @string> map_ServiceSpec = new map<@string, @string>{
    [""] = "ServiceSpec describes the attributes that a user creates on a service.",
    ["ports"] = "The list of ports that are exposed by this service. More info: https://kubernetes.io/docs/concepts/services-networking/service/#virtual-ips-and-service-proxies",
    ["selector"] = "Route service traffic to pods with label keys and values matching this selector. If empty or not present, the service is assumed to have an external process managing its endpoints, which Kubernetes will not modify. Only applies to types ClusterIP, NodePort, and LoadBalancer. Ignored if type is ExternalName. More info: https://kubernetes.io/docs/concepts/services-networking/service/",
    ["clusterIP"] = "clusterIP is the IP address of the service and is usually assigned randomly. If an address is specified manually, is in-range (as per system configuration), and is not in use, it will be allocated to the service; otherwise creation of the service will fail. This field may not be changed through updates unless the type field is also being changed to ExternalName (which requires this field to be blank) or the type field is being changed from ExternalName (in which case this field may optionally be specified, as describe above).  Valid values are \"None\", empty string (\"\"), or a valid IP address. Setting this to \"None\" makes a \"headless service\" (no virtual IP), which is useful when direct endpoint connections are preferred and proxying is not required.  Only applies to types ClusterIP, NodePort, and LoadBalancer. If this field is specified when creating a Service of type ExternalName, creation will fail. This field will be wiped when updating a Service to type ExternalName. More info: https://kubernetes.io/docs/concepts/services-networking/service/#virtual-ips-and-service-proxies",
    ["clusterIPs"] = "ClusterIPs is a list of IP addresses assigned to this service, and are usually assigned randomly.  If an address is specified manually, is in-range (as per system configuration), and is not in use, it will be allocated to the service; otherwise creation of the service will fail. This field may not be changed through updates unless the type field is also being changed to ExternalName (which requires this field to be empty) or the type field is being changed from ExternalName (in which case this field may optionally be specified, as describe above).  Valid values are \"None\", empty string (\"\"), or a valid IP address.  Setting this to \"None\" makes a \"headless service\" (no virtual IP), which is useful when direct endpoint connections are preferred and proxying is not required.  Only applies to types ClusterIP, NodePort, and LoadBalancer. If this field is specified when creating a Service of type ExternalName, creation will fail. This field will be wiped when updating a Service to type ExternalName.  If this field is not specified, it will be initialized from the clusterIP field.  If this field is specified, clients must ensure that clusterIPs[0] and clusterIP have the same value.\n\nThis field may hold a maximum of two entries (dual-stack IPs, in either order). These IPs must correspond to the values of the ipFamilies field. Both clusterIPs and ipFamilies are governed by the ipFamilyPolicy field. More info: https://kubernetes.io/docs/concepts/services-networking/service/#virtual-ips-and-service-proxies",
    ["type"] = "type determines how the Service is exposed. Defaults to ClusterIP. Valid options are ExternalName, ClusterIP, NodePort, and LoadBalancer. \"ClusterIP\" allocates a cluster-internal IP address for load-balancing to endpoints. Endpoints are determined by the selector or if that is not specified, by manual construction of an Endpoints object or EndpointSlice objects. If clusterIP is \"None\", no virtual IP is allocated and the endpoints are published as a set of endpoints rather than a virtual IP. \"NodePort\" builds on ClusterIP and allocates a port on every node which routes to the same endpoints as the clusterIP. \"LoadBalancer\" builds on NodePort and creates an external load-balancer (if supported in the current cloud) which routes to the same endpoints as the clusterIP. \"ExternalName\" aliases this service to the specified externalName. Several other fields do not apply to ExternalName services. More info: https://kubernetes.io/docs/concepts/services-networking/service/#publishing-services-service-types",
    ["externalIPs"] = "externalIPs is a list of IP addresses for which nodes in the cluster will also accept traffic for this service.  These IPs are not managed by Kubernetes.  The user is responsible for ensuring that traffic arrives at a node with this IP.  A common example is external load-balancers that are not part of the Kubernetes system.",
    ["sessionAffinity"] = "Supports \"ClientIP\" and \"None\". Used to maintain session affinity. Enable client IP based session affinity. Must be ClientIP or None. Defaults to None. More info: https://kubernetes.io/docs/concepts/services-networking/service/#virtual-ips-and-service-proxies",
    ["loadBalancerIP"] = "Only applies to Service Type: LoadBalancer. This feature depends on whether the underlying cloud-provider supports specifying the loadBalancerIP when a load balancer is created. This field will be ignored if the cloud-provider does not support the feature. Deprecated: This field was under-specified and its meaning varies across implementations. Using it is non-portable and it may not support dual-stack. Users are encouraged to use implementation-specific annotations when available.",
    ["loadBalancerSourceRanges"] = "If specified and supported by the platform, this will restrict traffic through the cloud-provider load-balancer will be restricted to the specified client IPs. This field will be ignored if the cloud-provider does not support the feature.\" More info: https://kubernetes.io/docs/tasks/access-application-cluster/create-external-load-balancer/",
    ["externalName"] = "externalName is the external reference that discovery mechanisms will return as an alias for this service (e.g. a DNS CNAME record). No proxying will be involved.  Must be a lowercase RFC-1123 hostname (https://tools.ietf.org/html/rfc1123) and requires `type` to be \"ExternalName\".",
    ["externalTrafficPolicy"] = "externalTrafficPolicy describes how nodes distribute service traffic they receive on one of the Service's \"externally-facing\" addresses (NodePorts, ExternalIPs, and LoadBalancer IPs). If set to \"Local\", the proxy will configure the service in a way that assumes that external load balancers will take care of balancing the service traffic between nodes, and so each node will deliver traffic only to the node-local endpoints of the service, without masquerading the client source IP. (Traffic mistakenly sent to a node with no endpoints will be dropped.) The default value, \"Cluster\", uses the standard behavior of routing to all endpoints evenly (possibly modified by topology and other features). Note that traffic sent to an External IP or LoadBalancer IP from within the cluster will always get \"Cluster\" semantics, but clients sending to a NodePort from within the cluster may need to take traffic policy into account when picking a node.",
    ["healthCheckNodePort"] = "healthCheckNodePort specifies the healthcheck nodePort for the service. This only applies when type is set to LoadBalancer and externalTrafficPolicy is set to Local. If a value is specified, is in-range, and is not in use, it will be used.  If not specified, a value will be automatically allocated.  External systems (e.g. load-balancers) can use this port to determine if a given node holds endpoints for this service or not.  If this field is specified when creating a Service which does not need it, creation will fail. This field will be wiped when updating a Service to no longer need it (e.g. changing type). This field cannot be updated once set.",
    ["publishNotReadyAddresses"] = "publishNotReadyAddresses indicates that any agent which deals with endpoints for this Service should disregard any indications of ready/not-ready. The primary use case for setting this field is for a StatefulSet's Headless Service to propagate SRV DNS records for its Pods for the purpose of peer discovery. The Kubernetes controllers that generate Endpoints and EndpointSlice resources for Services interpret this to mean that all endpoints are considered \"ready\" even if the Pods themselves are not. Agents which consume only Kubernetes generated endpoints through the Endpoints or EndpointSlice resources can safely assume this behavior.",
    ["sessionAffinityConfig"] = "sessionAffinityConfig contains the configurations of session affinity.",
    ["ipFamilies"] = "IPFamilies is a list of IP families (e.g. IPv4, IPv6) assigned to this service. This field is usually assigned automatically based on cluster configuration and the ipFamilyPolicy field. If this field is specified manually, the requested family is available in the cluster, and ipFamilyPolicy allows it, it will be used; otherwise creation of the service will fail. This field is conditionally mutable: it allows for adding or removing a secondary IP family, but it does not allow changing the primary IP family of the Service. Valid values are \"IPv4\" and \"IPv6\".  This field only applies to Services of types ClusterIP, NodePort, and LoadBalancer, and does apply to \"headless\" services. This field will be wiped when updating a Service to type ExternalName.\n\nThis field may hold a maximum of two entries (dual-stack families, in either order).  These families must correspond to the values of the clusterIPs field, if specified. Both clusterIPs and ipFamilies are governed by the ipFamilyPolicy field.",
    ["ipFamilyPolicy"] = "IPFamilyPolicy represents the dual-stack-ness requested or required by this Service. If there is no value provided, then this field will be set to SingleStack. Services can be \"SingleStack\" (a single IP family), \"PreferDualStack\" (two IP families on dual-stack configured clusters or a single IP family on single-stack clusters), or \"RequireDualStack\" (two IP families on dual-stack configured clusters, otherwise fail). The ipFamilies and clusterIPs fields depend on the value of this field. This field will be wiped when updating a service to type ExternalName.",
    ["allocateLoadBalancerNodePorts"] = "allocateLoadBalancerNodePorts defines if NodePorts will be automatically allocated for services with type LoadBalancer.  Default is \"true\". It may be set to \"false\" if the cluster load-balancer does not rely on NodePorts.  If the caller requests specific NodePorts (by specifying a value), those requests will be respected, regardless of this field. This field may only be set for services with type LoadBalancer and will be cleared if the type is changed to any other type.",
    ["loadBalancerClass"] = "loadBalancerClass is the class of the load balancer implementation this Service belongs to. If specified, the value of this field must be a label-style identifier, with an optional prefix, e.g. \"internal-vip\" or \"example.com/internal-vip\". Unprefixed names are reserved for end-users. This field can only be set when the Service type is 'LoadBalancer'. If not set, the default load balancer implementation is used, today this is typically done through the cloud provider integration, but should apply for any default implementation. If set, it is assumed that a load balancer implementation is watching for Services with a matching class. Any default load balancer implementation (e.g. cloud providers) should ignore Services that set this field. This field can only be set when creating or updating a Service to type 'LoadBalancer'. Once set, it can not be changed. This field will be wiped when a service is updated to a non 'LoadBalancer' type.",
    ["internalTrafficPolicy"] = "InternalTrafficPolicy describes how nodes distribute service traffic they receive on the ClusterIP. If set to \"Local\", the proxy will assume that pods only want to talk to endpoints of the service on the same node as the pod, dropping the traffic if there are no local endpoints. The default value, \"Cluster\", uses the standard behavior of routing to all endpoints evenly (possibly modified by topology and other features).",
    ["trafficDistribution"] = "TrafficDistribution offers a way to express preferences for how traffic is distributed to Service endpoints. Implementations can use this field as a hint, but are not required to guarantee strict adherence. If the field is not set, the implementation will apply its default routing strategy. If set to \"PreferClose\", implementations should prioritize endpoints that are in the same zone."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceSpec _) {
    return map_ServiceSpec;
}

internal static map<@string, @string> map_ServiceStatus = new map<@string, @string>{
    [""] = "ServiceStatus represents the current status of a service.",
    ["loadBalancer"] = "LoadBalancer contains the current status of the load-balancer, if one is present.",
    ["conditions"] = "Current service state"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ServiceStatus _) {
    return map_ServiceStatus;
}

internal static map<@string, @string> map_SessionAffinityConfig = new map<@string, @string>{
    [""] = "SessionAffinityConfig represents the configurations of session affinity.",
    ["clientIP"] = "clientIP contains the configurations of Client IP based session affinity."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SessionAffinityConfig _) {
    return map_SessionAffinityConfig;
}

internal static map<@string, @string> map_SleepAction = new map<@string, @string>{
    [""] = "SleepAction describes a \"sleep\" action.",
    ["seconds"] = "Seconds is the number of seconds to sleep."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SleepAction _) {
    return map_SleepAction;
}

[GoLazy] partial class lazyᴛmap_StorageOSPersistentVolumeSource { internal static map<@string, @string> map_StorageOSPersistentVolumeSource = new map<@string, @string>{
    [""] = "Represents a StorageOS persistent volume resource.",
    ["volumeName"] = "volumeName is the human-readable name of the StorageOS volume.  Volume names are only unique within a namespace.",
    ["volumeNamespace"] = "volumeNamespace specifies the scope of the volume within StorageOS.  If no namespace is specified then the Pod's namespace will be used.  This allows the Kubernetes name scoping to be mirrored within StorageOS for tighter integration. Set VolumeName to any name to override the default behaviour. Set to \"default\" if you are not using namespaces within StorageOS. Namespaces that do not pre-exist within StorageOS will be created.",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified.",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["secretRef"] = "secretRef specifies the secret to use for obtaining the StorageOS API credentials.  If not specified, default values will be attempted."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageOSPersistentVolumeSource _) {
    return map_StorageOSPersistentVolumeSource;
}

[GoLazy] partial class lazyᴛmap_StorageOSVolumeSource { internal static map<@string, @string> map_StorageOSVolumeSource = new map<@string, @string>{
    [""] = "Represents a StorageOS persistent volume resource.",
    ["volumeName"] = "volumeName is the human-readable name of the StorageOS volume.  Volume names are only unique within a namespace.",
    ["volumeNamespace"] = "volumeNamespace specifies the scope of the volume within StorageOS.  If no namespace is specified then the Pod's namespace will be used.  This allows the Kubernetes name scoping to be mirrored within StorageOS for tighter integration. Set VolumeName to any name to override the default behaviour. Set to \"default\" if you are not using namespaces within StorageOS. Namespaces that do not pre-exist within StorageOS will be created.",
    ["fsType"] = "fsType is the filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified.",
    ["readOnly"] = "readOnly defaults to false (read/write). ReadOnly here will force the ReadOnly setting in VolumeMounts.",
    ["secretRef"] = "secretRef specifies the secret to use for obtaining the StorageOS API credentials.  If not specified, default values will be attempted."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageOSVolumeSource _) {
    return map_StorageOSVolumeSource;
}

internal static map<@string, @string> map_Sysctl = new map<@string, @string>{
    [""] = "Sysctl defines a kernel parameter to be set",
    ["name"] = "Name of a property to set",
    ["value"] = "Value of a property to set"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Sysctl _) {
    return map_Sysctl;
}

internal static map<@string, @string> map_TCPSocketAction = new map<@string, @string>{
    [""] = "TCPSocketAction describes an action based on opening a socket",
    ["port"] = "Number or name of the port to access on the container. Number must be in the range 1 to 65535. Name must be an IANA_SVC_NAME.",
    ["host"] = "Optional: Host name to connect to, defaults to the pod IP."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TCPSocketAction _) {
    return map_TCPSocketAction;
}

internal static map<@string, @string> map_Taint = new map<@string, @string>{
    [""] = "The node this Taint is attached to has the \"effect\" on any pod that does not tolerate the Taint.",
    ["key"] = "Required. The taint key to be applied to a node.",
    ["value"] = "The taint value corresponding to the taint key.",
    ["effect"] = "Required. The effect of the taint on pods that do not tolerate the taint. Valid effects are NoSchedule, PreferNoSchedule and NoExecute.",
    ["timeAdded"] = "TimeAdded represents the time at which the taint was added."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Taint _) {
    return map_Taint;
}

[GoLazy] partial class lazyᴛmap_Toleration { internal static map<@string, @string> map_Toleration = new map<@string, @string>{
    [""] = "The pod this Toleration is attached to tolerates any taint that matches the triple <key,value,effect> using the matching operator <operator>.",
    ["key"] = "Key is the taint key that the toleration applies to. Empty means match all taint keys. If the key is empty, operator must be Exists; this combination means to match all values and all keys.",
    ["operator"] = "Operator represents a key's relationship to the value. Valid operators are Exists, Equal, Lt, and Gt. Defaults to Equal. Exists is equivalent to wildcard for value, so that a pod can tolerate all taints of a particular category. Lt and Gt perform numeric comparisons (requires feature gate TaintTolerationComparisonOperators).",
    ["value"] = "Value is the taint value the toleration matches to. If the operator is Exists, the value should be empty, otherwise just a regular string.",
    ["effect"] = "Effect indicates the taint effect to match. Empty means match all taint effects. When specified, allowed values are NoSchedule, PreferNoSchedule and NoExecute.",
    ["tolerationSeconds"] = "TolerationSeconds represents the period of time the toleration (which must be of effect NoExecute, otherwise this field is ignored) tolerates the taint. By default, it is not set, which means tolerate the taint forever (do not evict). Zero and negative values will be treated as 0 (evict immediately) by the system."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Toleration _) {
    return map_Toleration;
}

internal static map<@string, @string> map_TopologySelectorLabelRequirement = new map<@string, @string>{
    [""] = "A topology selector requirement is a selector that matches given label. This is an alpha feature and may change in the future.",
    ["key"] = "The label key that the selector applies to.",
    ["values"] = "An array of string values. One value must match the label to be selected. Each entry in Values is ORed."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TopologySelectorLabelRequirement _) {
    return map_TopologySelectorLabelRequirement;
}

internal static map<@string, @string> map_TopologySelectorTerm = new map<@string, @string>{
    [""] = "A topology selector term represents the result of label queries. A null or empty topology selector term matches no objects. The requirements of them are ANDed. It provides a subset of functionality as NodeSelectorTerm. This is an alpha feature and may change in the future.",
    ["matchLabelExpressions"] = "A list of topology selector requirements by labels."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TopologySelectorTerm _) {
    return map_TopologySelectorTerm;
}

[GoLazy] partial class lazyᴛmap_TopologySpreadConstraint { internal static map<@string, @string> map_TopologySpreadConstraint = new map<@string, @string>{
    [""] = "TopologySpreadConstraint specifies how to spread matching pods among the given topology.",
    ["maxSkew"] = "MaxSkew describes the degree to which pods may be unevenly distributed. When `whenUnsatisfiable=DoNotSchedule`, it is the maximum permitted difference between the number of matching pods in the target topology and the global minimum. The global minimum is the minimum number of matching pods in an eligible domain or zero if the number of eligible domains is less than MinDomains. For example, in a 3-zone cluster, MaxSkew is set to 1, and pods with the same labelSelector spread as 2/2/1: In this case, the global minimum is 1. ",
    ["topologyKey"] = "TopologyKey is the key of node labels. Nodes that have a label with this key and identical values are considered to be in the same topology. We consider each <key, value> as a \"bucket\", and try to put balanced number of pods into each bucket. We define a domain as a particular instance of a topology. Also, we define an eligible domain as a domain whose nodes meet the requirements of nodeAffinityPolicy and nodeTaintsPolicy. e.g. If TopologyKey is \"kubernetes.io/hostname\", each Node is a domain of that topology. And, if TopologyKey is \"topology.kubernetes.io/zone\", each zone is a domain of that topology. It's a required field.",
    ["whenUnsatisfiable"] = "WhenUnsatisfiable indicates how to deal with a pod if it doesn't satisfy the spread constraint. - DoNotSchedule (default) tells the scheduler not to schedule it. - ScheduleAnyway tells the scheduler to schedule the pod in any location,\n  but giving higher precedence to topologies that would help reduce the\n  skew.\nA constraint is considered \"Unsatisfiable\" for an incoming pod if and only if every possible node assignment for that pod would violate \"MaxSkew\" on some topology. For example, in a 3-zone cluster, MaxSkew is set to 1, and pods with the same labelSelector spread as 3/1/1: ",
    ["labelSelector"] = "LabelSelector is used to find matching pods. Pods that match this label selector are counted to determine the number of pods in their corresponding topology domain.",
    ["minDomains"] = "MinDomains indicates a minimum number of eligible domains. When the number of eligible domains with matching topology keys is less than minDomains, Pod Topology Spread treats \"global minimum\" as 0, and then the calculation of Skew is performed. And when the number of eligible domains with matching topology keys equals or greater than minDomains, this value has no effect on scheduling. As a result, when the number of eligible domains is less than minDomains, scheduler won't schedule more than maxSkew Pods to those domains. If value is nil, the constraint behaves as if MinDomains is equal to 1. Valid values are integers greater than 0. When value is not nil, WhenUnsatisfiable must be DoNotSchedule.\n\nFor example, in a 3-zone cluster, MaxSkew is set to 2, MinDomains is set to 5 and pods with the same labelSelector spread as 2/2/2: ",
    ["nodeAffinityPolicy"] = "NodeAffinityPolicy indicates how we will treat Pod's nodeAffinity/nodeSelector when calculating pod topology spread skew. Options are: - Honor: only nodes matching nodeAffinity/nodeSelector are included in the calculations. - Ignore: nodeAffinity/nodeSelector are ignored. All nodes are included in the calculations.\n\nIf this value is nil, the behavior is equivalent to the Honor policy.",
    ["nodeTaintsPolicy"] = "NodeTaintsPolicy indicates how we will treat node taints when calculating pod topology spread skew. Options are: - Honor: nodes without taints, along with tainted nodes for which the incoming pod has a toleration, are included. - Ignore: node taints are ignored. All nodes are included.\n\nIf this value is nil, the behavior is equivalent to the Ignore policy.",
    ["matchLabelKeys"] = "MatchLabelKeys is a set of pod label keys to select the pods over which spreading will be calculated. The keys are used to lookup values from the incoming pod labels, those key-value labels are ANDed with labelSelector to select the group of existing pods over which spreading will be calculated for the incoming pod. The same key is forbidden to exist in both MatchLabelKeys and LabelSelector. MatchLabelKeys cannot be set when LabelSelector isn't set. Keys that don't exist in the incoming pod labels will be ignored. A null or empty list means only match against labelSelector.\n\nThis is a beta field and requires the MatchLabelKeysInPodTopologySpread feature gate to be enabled (enabled by default)."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TopologySpreadConstraint _) {
    return map_TopologySpreadConstraint;
}

internal static map<@string, @string> map_TypedLocalObjectReference = new map<@string, @string>{
    [""] = "TypedLocalObjectReference contains enough information to let you locate the typed referenced object inside the same namespace.",
    ["apiGroup"] = "APIGroup is the group for the resource being referenced. If APIGroup is not specified, the specified Kind must be in the core API group. For any other third-party types, APIGroup is required.",
    ["kind"] = "Kind is the type of resource being referenced",
    ["name"] = "Name is the name of resource being referenced"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TypedLocalObjectReference _) {
    return map_TypedLocalObjectReference;
}

internal static map<@string, @string> map_TypedObjectReference = new map<@string, @string>{
    [""] = "TypedObjectReference contains enough information to let you locate the typed referenced object",
    ["apiGroup"] = "APIGroup is the group for the resource being referenced. If APIGroup is not specified, the specified Kind must be in the core API group. For any other third-party types, APIGroup is required.",
    ["kind"] = "Kind is the type of resource being referenced",
    ["name"] = "Name is the name of resource being referenced",
    ["namespace"] = "Namespace is the namespace of resource being referenced Note that when a namespace is specified, a gateway.networking.k8s.io/ReferenceGrant object is required in the referent namespace to allow that namespace's owner to accept the reference. See the ReferenceGrant documentation for details. (Alpha) This field requires the CrossNamespaceVolumeDataSource feature gate to be enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TypedObjectReference _) {
    return map_TypedObjectReference;
}

internal static map<@string, @string> map_Volume = new map<@string, @string>{
    [""] = "Volume represents a named volume in a pod that may be accessed by any container in the pod.",
    ["name"] = "name of the volume. Must be a DNS_LABEL and unique within the pod. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Volume _) {
    return map_Volume;
}

internal static map<@string, @string> map_VolumeDevice = new map<@string, @string>{
    [""] = "volumeDevice describes a mapping of a raw block device within a container.",
    ["name"] = "name must match the name of a persistentVolumeClaim in the pod",
    ["devicePath"] = "devicePath is the path inside of the container that the device will be mapped to."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeDevice _) {
    return map_VolumeDevice;
}

internal static map<@string, @string> map_VolumeHealthCondition = new map<@string, @string>{
    [""] = "VolumeHealthCondition represents an adverse health condition reported for a volume.",
    ["status"] = "status is the machine-parseable health category. Possible values: - \"Inaccessible\": the volume cannot be accessed. - \"DataLoss\": data loss has been detected on the volume. - \"Degraded\": the volume is functioning with reduced capability.",
    ["reason"] = "reason is a brief CamelCase machine-parseable reason. Together with status it forms the unique identity of a condition entry. Maximum permitted length of a reason is 256 bytes.",
    ["message"] = "message is a human-readable description. Maximum permitted length of a message is 1024 bytes."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeHealthCondition _) {
    return map_VolumeHealthCondition;
}

internal static map<@string, @string> map_VolumeHealthStatus = new map<@string, @string>{
    [""] = "VolumeHealthStatus contains health information for a volume reported by the CSI controller plugin.",
    ["healthConditions"] = "conditions is the set of adverse conditions reported by the CSI controller plugin. An empty list means no adverse condition. At most 16 conditions may be reported.",
    ["lastTransitionTime"] = "lastTransitionTime is when the current set of conditions first appeared."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeHealthStatus _) {
    return map_VolumeHealthStatus;
}

[GoLazy] partial class lazyᴛmap_VolumeMount { internal static map<@string, @string> map_VolumeMount = new map<@string, @string>{
    [""] = "VolumeMount describes a mounting of a Volume within a container.",
    ["name"] = "This must match the Name of a Volume.",
    ["readOnly"] = "Mounted read-only if true, read-write otherwise (false or unspecified). Defaults to false.",
    ["recursiveReadOnly"] = "RecursiveReadOnly specifies whether read-only mounts should be handled recursively.\n\nIf ReadOnly is false, this field has no meaning and must be unspecified.\n\nIf ReadOnly is true, and this field is set to Disabled, the mount is not made recursively read-only.  If this field is set to IfPossible, the mount is made recursively read-only, if it is supported by the container runtime.  If this field is set to Enabled, the mount is made recursively read-only if it is supported by the container runtime, otherwise the pod will not be started and an error will be generated to indicate the reason.\n\nIf this field is set to IfPossible or Enabled, MountPropagation must be set to None (or be unspecified, which defaults to None).\n\nIf this field is not specified, it is treated as an equivalent of Disabled.",
    ["mountPath"] = "Path within the container at which the volume should be mounted.",
    ["subPath"] = "Path within the volume from which the container's volume should be mounted. Defaults to \"\" (volume's root).",
    ["mountPropagation"] = "mountPropagation determines how mounts are propagated from the host to container and the other way around. When not set, MountPropagationNone is used. This field is beta in 1.10. When RecursiveReadOnly is set to IfPossible or to Enabled, MountPropagation must be None or unspecified (which defaults to None).",
    ["subPathExpr"] = "Expanded path within the volume from which the container's volume should be mounted. Behaves similarly to SubPath but environment variable references $(VAR_NAME) are expanded using the container's environment. Defaults to \"\" (volume's root). SubPathExpr and SubPath are mutually exclusive.",
    ["bindMountOptions"] = "bindMountOptions is the list of additional bind mount options to apply when mounting this volume into the container. Allowed values are noexec, nodev, and nosuid. These are Linux mount options and have no effect on Windows nodes. This field is not supported with image volumes. This is an alpha field and requires enabling the VolumeBindMountOptions feature gate."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeMount _) {
    return map_VolumeMount;
}

[GoLazy] partial class lazyᴛmap_VolumeMountStatus { internal static map<@string, @string> map_VolumeMountStatus = new map<@string, @string>{
    [""] = "VolumeMountStatus shows status of volume mounts.",
    ["name"] = "Name corresponds to the name of the original VolumeMount.",
    ["mountPath"] = "MountPath corresponds to the original VolumeMount.",
    ["readOnly"] = "ReadOnly corresponds to the original VolumeMount.",
    ["recursiveReadOnly"] = "RecursiveReadOnly must be set to Disabled, Enabled, or unspecified (for non-readonly mounts). An IfPossible value in the original VolumeMount must be translated to Disabled or Enabled, depending on the mount result.",
    ["volumeStatus"] = "volumeStatus represents volume-type-specific status about the mounted volume."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeMountStatus _) {
    return map_VolumeMountStatus;
}

internal static map<@string, @string> map_VolumeNodeAffinity = new map<@string, @string>{
    [""] = "VolumeNodeAffinity defines constraints that limit what nodes this volume can be accessed from.",
    ["required"] = "required specifies hard node constraints that must be met."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeNodeAffinity _) {
    return map_VolumeNodeAffinity;
}

[GoLazy] partial class lazyᴛmap_VolumeProjection { internal static map<@string, @string> map_VolumeProjection = new map<@string, @string>{
    [""] = "Projection that may be projected along with other supported volume types. Exactly one of these fields must be set.",
    ["secret"] = "secret information about the secret data to project",
    ["downwardAPI"] = "downwardAPI information about the downwardAPI data to project",
    ["configMap"] = "configMap information about the configMap data to project",
    ["serviceAccountToken"] = "serviceAccountToken is information about the serviceAccountToken data to project",
    ["clusterTrustBundle"] = "ClusterTrustBundle allows a pod to access the `.spec.trustBundle` field of ClusterTrustBundle objects in an auto-updating file.\n\nAlpha, gated by the ClusterTrustBundleProjection feature gate.\n\nClusterTrustBundle objects can either be selected by name, or by the combination of signer name and a label selector.\n\nKubelet performs aggressive normalization of the PEM contents written into the pod filesystem.  Esoteric PEM features such as inter-block comments and block headers are stripped.  Certificates are deduplicated. The ordering of certificates within the file is arbitrary, and Kubelet may change the order over time.",
    ["podCertificate"] = "Projects an auto-rotating credential bundle (private key and certificate chain) that the pod can use either as a TLS client or server.\n\nKubelet generates a private key and uses it to send a PodCertificateRequest to the named signer.  Once the signer approves the request and issues a certificate chain, Kubelet writes the key and certificate chain to the pod filesystem.  The pod does not start until certificates have been issued for each podCertificate projected volume source in its spec.\n\nKubelet will begin trying to rotate the certificate at the time indicated by the signer using the PodCertificateRequest.Status.BeginRefreshAt timestamp.\n\nKubelet can write a single file, indicated by the credentialBundlePath field, or separate files, indicated by the keyPath and certificateChainPath fields.\n\nThe credential bundle is a single file in PEM format.  The first PEM entry is the private key (in PKCS#8 format), and the remaining PEM entries are the certificate chain issued by the signer (typically, signers will return their certificate chain in leaf-to-root order).\n\nPrefer using the credential bundle format, since your application code can read it atomically.  If you use keyPath and certificateChainPath, your application must make two separate file reads. If these coincide with a certificate rotation, it is possible that the private key and leaf certificate you read may not correspond to each other.  Your application will need to check for this condition, and re-read until they are consistent.\n\nThe named signer controls chooses the format of the certificate it issues; consult the signer implementation's documentation to learn how to use the certificates it issues."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeProjection _) {
    return map_VolumeProjection;
}

internal static map<@string, @string> map_VolumeResourceRequirements = new map<@string, @string>{
    [""] = "VolumeResourceRequirements describes the storage resource requirements for a volume.",
    ["limits"] = "Limits describes the maximum amount of compute resources allowed. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/",
    ["requests"] = "Requests describes the minimum amount of compute resources required. If Requests is omitted for a container, it defaults to Limits if that is explicitly specified, otherwise to an implementation-defined value. Requests cannot exceed Limits. More info: https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeResourceRequirements _) {
    return map_VolumeResourceRequirements;
}

[GoLazy] partial class lazyᴛmap_VolumeSource { internal static map<@string, @string> map_VolumeSource = new map<@string, @string>{
    [""] = "Represents the source of a volume to mount. Only one of its members may be specified.",
    ["hostPath"] = "hostPath represents a pre-existing file or directory on the host machine that is directly exposed to the container. This is generally used for system agents or other privileged things that are allowed to see the host machine. Most containers will NOT need this. More info: https://kubernetes.io/docs/concepts/storage/volumes#hostpath",
    ["emptyDir"] = "emptyDir represents a temporary directory that shares a pod's lifetime. More info: https://kubernetes.io/docs/concepts/storage/volumes#emptydir",
    ["gcePersistentDisk"] = "gcePersistentDisk represents a GCE Disk resource that is attached to a kubelet's host machine and then exposed to the pod. Deprecated: GCEPersistentDisk is deprecated. All operations for the in-tree gcePersistentDisk type are redirected to the pd.csi.storage.gke.io CSI driver. More info: https://kubernetes.io/docs/concepts/storage/volumes#gcepersistentdisk",
    ["awsElasticBlockStore"] = "awsElasticBlockStore represents an AWS Disk resource that is attached to a kubelet's host machine and then exposed to the pod. Deprecated: AWSElasticBlockStore is deprecated. All operations for the in-tree awsElasticBlockStore type are redirected to the ebs.csi.aws.com CSI driver. More info: https://kubernetes.io/docs/concepts/storage/volumes#awselasticblockstore",
    ["gitRepo"] = "gitRepo represents a git repository at a particular revision. Deprecated: GitRepo is deprecated. To provision a container with a git repo, mount an EmptyDir into an InitContainer that clones the repo using git, then mount the EmptyDir into the Pod's container.",
    ["secret"] = "secret represents a secret that should populate this volume. More info: https://kubernetes.io/docs/concepts/storage/volumes#secret",
    ["nfs"] = "nfs represents an NFS mount on the host that shares a pod's lifetime More info: https://kubernetes.io/docs/concepts/storage/volumes#nfs",
    ["iscsi"] = "iscsi represents an ISCSI Disk resource that is attached to a kubelet's host machine and then exposed to the pod. More info: https://kubernetes.io/docs/concepts/storage/volumes/#iscsi",
    ["glusterfs"] = "glusterfs represents a Glusterfs mount on the host that shares a pod's lifetime. Deprecated: Glusterfs is deprecated and the in-tree glusterfs type is no longer supported.",
    ["persistentVolumeClaim"] = "persistentVolumeClaimVolumeSource represents a reference to a PersistentVolumeClaim in the same namespace. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#persistentvolumeclaims",
    ["rbd"] = "rbd represents a Rados Block Device mount on the host that shares a pod's lifetime. Deprecated: RBD is deprecated and the in-tree rbd type is no longer supported.",
    ["flexVolume"] = "flexVolume represents a generic volume resource that is provisioned/attached using an exec based plugin. Deprecated: FlexVolume is deprecated. Consider using a CSIDriver instead.",
    ["cinder"] = "cinder represents a cinder volume attached and mounted on kubelets host machine. Deprecated: Cinder is deprecated. All operations for the in-tree cinder type are redirected to the cinder.csi.openstack.org CSI driver. More info: https://examples.k8s.io/mysql-cinder-pd/README.md",
    ["cephfs"] = "cephFS represents a Ceph FS mount on the host that shares a pod's lifetime. Deprecated: CephFS is deprecated and the in-tree cephfs type is no longer supported.",
    ["flocker"] = "flocker represents a Flocker volume attached to a kubelet's host machine. This depends on the Flocker control service being running. Deprecated: Flocker is deprecated and the in-tree flocker type is no longer supported.",
    ["downwardAPI"] = "downwardAPI represents downward API about the pod that should populate this volume",
    ["fc"] = "fc represents a Fibre Channel resource that is attached to a kubelet's host machine and then exposed to the pod.",
    ["azureFile"] = "azureFile represents an Azure File Service mount on the host and bind mount to the pod. Deprecated: AzureFile is deprecated. All operations for the in-tree azureFile type are redirected to the file.csi.azure.com CSI driver.",
    ["configMap"] = "configMap represents a configMap that should populate this volume",
    ["vsphereVolume"] = "vsphereVolume represents a vSphere volume attached and mounted on kubelets host machine. Deprecated: VsphereVolume is deprecated. All operations for the in-tree vsphereVolume type are redirected to the csi.vsphere.vmware.com CSI driver.",
    ["quobyte"] = "quobyte represents a Quobyte mount on the host that shares a pod's lifetime. Deprecated: Quobyte is deprecated and the in-tree quobyte type is no longer supported.",
    ["azureDisk"] = "azureDisk represents an Azure Data Disk mount on the host and bind mount to the pod. Deprecated: AzureDisk is deprecated. All operations for the in-tree azureDisk type are redirected to the disk.csi.azure.com CSI driver.",
    ["photonPersistentDisk"] = "photonPersistentDisk represents a PhotonController persistent disk attached and mounted on kubelets host machine. Deprecated: PhotonPersistentDisk is deprecated and the in-tree photonPersistentDisk type is no longer supported.",
    ["projected"] = "projected items for all in one resources secrets, configmaps, and downward API",
    ["portworxVolume"] = "portworxVolume represents a portworx volume attached and mounted on kubelets host machine. Deprecated: PortworxVolume is deprecated. All operations for the in-tree portworxVolume type are redirected to the pxd.portworx.com CSI driver.",
    ["scaleIO"] = "scaleIO represents a ScaleIO persistent volume attached and mounted on Kubernetes nodes. Deprecated: ScaleIO is deprecated and the in-tree scaleIO type is no longer supported.",
    ["storageos"] = "storageOS represents a StorageOS volume attached and mounted on Kubernetes nodes. Deprecated: StorageOS is deprecated and the in-tree storageos type is no longer supported.",
    ["csi"] = "csi (Container Storage Interface) represents ephemeral storage that is handled by certain external CSI drivers.",
    ["ephemeral"] = "ephemeral represents a volume that is handled by a cluster storage driver. The volume's lifecycle is tied to the pod that defines it - it will be created before the pod starts, and deleted when the pod is removed.\n\nUse this if: a) the volume is only needed while the pod runs, b) features of normal volumes like restoring from snapshot or capacity\n   tracking are needed,\nc) the storage driver is specified through a storage class, and d) the storage driver supports dynamic volume provisioning through\n   a PersistentVolumeClaim (see EphemeralVolumeSource for more\n   information on the connection between this volume type\n   and PersistentVolumeClaim).\n\nUse PersistentVolumeClaim or one of the vendor-specific APIs for volumes that persist for longer than the lifecycle of an individual pod.\n\nUse CSI for light-weight local ephemeral volumes if the CSI driver is meant to be used that way - see the documentation of the driver for more information.\n\nA pod can use both types of ephemeral volumes and persistent volumes at the same time.",
    ["image"] = "image represents an OCI object (a container image or artifact) pulled and mounted on the kubelet's host machine. The volume is resolved at pod startup depending on which PullPolicy value is provided:\n\n- Always: the kubelet always attempts to pull the reference. Container creation will fail If the pull fails. - Never: the kubelet never pulls the reference and only uses a local image or artifact. Container creation will fail if the reference isn't present. - IfNotPresent: the kubelet pulls if the reference isn't already present on disk. Container creation will fail if the reference isn't present and the pull fails.\n\nThe volume gets re-resolved if the pod gets deleted and recreated, which means that new remote content will become available on pod recreation. A failure to resolve or pull the image during pod startup will block containers from starting and may add significant latency. Failures will be retried using normal volume backoff and will be reported on the pod reason and message. The types of objects that may be mounted by this volume are defined by the container runtime implementation on a host machine and at minimum must include all valid types supported by the container image field. The OCI object gets mounted in a single directory (spec.containers[*].volumeMounts.mountPath) by merging the manifest layers in the same way as for container images. The volume will be mounted read-only (ro). Sub path mounts for containers are not supported (spec.containers[*].volumeMounts.subpath) before 1.33. The field spec.securityContext.fsGroupChangePolicy has no effect on this volume type."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeSource _) {
    return map_VolumeSource;
}

internal static map<@string, @string> map_VolumeStatus = new map<@string, @string>{
    [""] = "VolumeStatus represents the status of a mounted volume. At most one of its members must be specified.",
    ["image"] = "image represents an OCI object (a container image or artifact) pulled and mounted on the kubelet's host machine."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VolumeStatus _) {
    return map_VolumeStatus;
}

internal static map<@string, @string> map_VsphereVirtualDiskVolumeSource = new map<@string, @string>{
    [""] = "Represents a vSphere volume resource.",
    ["volumePath"] = "volumePath is the path that identifies vSphere volume vmdk",
    ["fsType"] = "fsType is filesystem type to mount. Must be a filesystem type supported by the host operating system. Ex. \"ext4\", \"xfs\", \"ntfs\". Implicitly inferred to be \"ext4\" if unspecified.",
    ["storagePolicyName"] = "storagePolicyName is the storage Policy Based Management (SPBM) profile name.",
    ["storagePolicyID"] = "storagePolicyID is the storage Policy Based Management (SPBM) profile ID associated with the StoragePolicyName."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ VsphereVirtualDiskVolumeSource _) {
    return map_VsphereVirtualDiskVolumeSource;
}

internal static map<@string, @string> map_WeightedPodAffinityTerm = new map<@string, @string>{
    [""] = "The weights of all of the matched WeightedPodAffinityTerm fields are added per-node to find the most preferred node(s)",
    ["weight"] = "weight associated with matching the corresponding podAffinityTerm, in the range 1-100.",
    ["podAffinityTerm"] = "Required. A pod affinity term, associated with the corresponding weight."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WeightedPodAffinityTerm _) {
    return map_WeightedPodAffinityTerm;
}

internal static map<@string, @string> map_WindowsSecurityContextOptions = new map<@string, @string>{
    [""] = "WindowsSecurityContextOptions contain Windows-specific options and credentials.",
    ["gmsaCredentialSpecName"] = "GMSACredentialSpecName is the name of the GMSA credential spec to use.",
    ["gmsaCredentialSpec"] = "GMSACredentialSpec is where the GMSA admission webhook (https://github.com/kubernetes-sigs/windows-gmsa) inlines the contents of the GMSA credential spec named by the GMSACredentialSpecName field.",
    ["runAsUserName"] = "The UserName in Windows to run the entrypoint of the container process. Defaults to the user specified in image metadata if unspecified. May also be set in PodSecurityContext. If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence.",
    ["hostProcess"] = "HostProcess determines if a container should be run as a 'Host Process' container. All of a Pod's containers must have the same effective HostProcess value (it is not allowed to have a mix of HostProcess containers and non-HostProcess containers). In addition, if HostProcess is true then HostNetwork must also be set to true."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WindowsSecurityContextOptions _) {
    return map_WindowsSecurityContextOptions;
}

} // end v1_package
