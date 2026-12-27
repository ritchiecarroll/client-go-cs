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

namespace go.k8s.io.api.admission;

using authenticationv1 = global::go.k8s.io.api.authentication.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1beta1_package {

partial struct AdmissionReview {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public ж<AdmissionRequest> Request; /*`json:"request,omitempty" protobuf:"bytes,1,opt,name=request"`*/
    public ж<AdmissionResponse> Response; /*`json:"response,omitempty" protobuf:"bytes,2,opt,name=response"`*/
}

partial struct AdmissionRequest {
    public types.UID UID; /*`json:"uid" protobuf:"bytes,1,opt,name=uid"`*/
    public metav1.GroupVersionKind Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
    public metav1.GroupVersionResource Resource; /*`json:"resource" protobuf:"bytes,3,opt,name=resource"`*/
    public @string SubResource; /*`json:"subResource,omitempty" protobuf:"bytes,4,opt,name=subResource"`*/
    public ж<metav1.GroupVersionKind> RequestKind; /*`json:"requestKind,omitempty" protobuf:"bytes,13,opt,name=requestKind"`*/
    public ж<metav1.GroupVersionResource> RequestResource; /*`json:"requestResource,omitempty" protobuf:"bytes,14,opt,name=requestResource"`*/
    public @string RequestSubResource; /*`json:"requestSubResource,omitempty" protobuf:"bytes,15,opt,name=requestSubResource"`*/
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,5,opt,name=name"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,6,opt,name=namespace"`*/
    public Operation Operation; /*`json:"operation" protobuf:"bytes,7,opt,name=operation"`*/
    public authenticationv1.UserInfo UserInfo; /*`json:"userInfo" protobuf:"bytes,8,opt,name=userInfo"`*/
    public runtime.RawExtension Object; /*`json:"object,omitempty" protobuf:"bytes,9,opt,name=object"`*/
    public runtime.RawExtension OldObject; /*`json:"oldObject,omitempty" protobuf:"bytes,10,opt,name=oldObject"`*/
    public ж<bool> DryRun; /*`json:"dryRun,omitempty" protobuf:"varint,11,opt,name=dryRun"`*/
    public runtime.RawExtension Options; /*`json:"options,omitempty" protobuf:"bytes,12,opt,name=options"`*/
}

partial struct AdmissionResponse {
    public types.UID UID; /*`json:"uid" protobuf:"bytes,1,opt,name=uid"`*/
    public bool Allowed; /*`json:"allowed" protobuf:"varint,2,opt,name=allowed"`*/
    public ж<metav1.Status> Result; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
    public slice<byte> Patch; /*`json:"patch,omitempty" protobuf:"bytes,4,opt,name=patch"`*/
    public ж<PatchType> PatchType; /*`json:"patchType,omitempty" protobuf:"bytes,5,opt,name=patchType"`*/
    public map<@string, @string> AuditAnnotations; /*`json:"auditAnnotations,omitempty" protobuf:"bytes,6,opt,name=auditAnnotations"`*/
    public slice<@string> Warnings; /*`json:"warnings,omitempty" protobuf:"bytes,7,rep,name=warnings"`*/
}

partial struct PatchType /*@string*/;

public static readonly PatchType PatchTypeJSONPatch = "JSONPatch"u8;

partial struct Operation /*@string*/;

public static readonly Operation Create = "CREATE"u8;
public static readonly Operation Update = "UPDATE"u8;
public static readonly Operation Delete = "DELETE"u8;
public static readonly Operation Connect = "CONNECT"u8;

} // end v1beta1_package
