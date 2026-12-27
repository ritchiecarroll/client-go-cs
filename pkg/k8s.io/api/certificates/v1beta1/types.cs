/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.api.certificates;

using fmt = fmt_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1beta1_package {

partial struct CertificateSigningRequest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public CertificateSigningRequestSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public CertificateSigningRequestStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct CertificateSigningRequestSpec {
    public slice<byte> Request; /*`json:"request" protobuf:"bytes,1,opt,name=request"`*/
    public ж<@string> SignerName; /*`json:"signerName,omitempty" protobuf:"bytes,7,opt,name=signerName"`*/
    public ж<int32> ExpirationSeconds; /*`json:"expirationSeconds,omitempty" protobuf:"varint,8,opt,name=expirationSeconds"`*/
    public slice<KeyUsage> Usages; /*`json:"usages,omitempty" protobuf:"bytes,5,opt,name=usages"`*/
    public @string Username; /*`json:"username,omitempty" protobuf:"bytes,2,opt,name=username"`*/
    public @string UID; /*`json:"uid,omitempty" protobuf:"bytes,3,opt,name=uid"`*/
    public slice<@string> Groups; /*`json:"groups,omitempty" protobuf:"bytes,4,rep,name=groups"`*/
    public map<@string, ExtraValue> Extra; /*`json:"extra,omitempty" protobuf:"bytes,6,rep,name=extra"`*/
}

public static readonly @string KubeAPIServerClientSignerName = "kubernetes.io/kube-apiserver-client"u8;
public static readonly @string KubeAPIServerClientKubeletSignerName = "kubernetes.io/kube-apiserver-client-kubelet"u8;
public static readonly @string KubeletServingSignerName = "kubernetes.io/kubelet-serving"u8;
public static readonly @string LegacyUnknownSignerName = "kubernetes.io/legacy-unknown"u8;

partial struct ExtraValue /*[]@string*/;

internal static @string String⁔(/*this*/ ExtraValue t) {
    return fmt.Sprintf("%v"u8, (slice<@string>)t);
}

partial struct CertificateSigningRequestStatus {
    public slice<CertificateSigningRequestCondition> Conditions; /*`json:"conditions,omitempty" protobuf:"bytes,1,rep,name=conditions"`*/
    public slice<byte> Certificate; /*`json:"certificate,omitempty" protobuf:"bytes,2,opt,name=certificate"`*/
}

partial struct RequestConditionType /*@string*/;

public static readonly RequestConditionType CertificateApproved = "Approved"u8;
public static readonly RequestConditionType CertificateDenied = "Denied"u8;
public static readonly RequestConditionType CertificateFailed = "Failed"u8;

partial struct CertificateSigningRequestCondition {
    public RequestConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=RequestConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,6,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,2,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
    public metav1.Time LastUpdateTime; /*`json:"lastUpdateTime,omitempty" protobuf:"bytes,4,opt,name=lastUpdateTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,5,opt,name=lastTransitionTime"`*/
}

partial struct CertificateSigningRequestList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<CertificateSigningRequest> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct KeyUsage /*@string*/;

public static readonly KeyUsage UsageSigning = "signing"u8;
public static readonly KeyUsage UsageDigitalSignature = "digital signature"u8;
public static readonly KeyUsage UsageContentCommitment = "content commitment"u8;
public static readonly KeyUsage UsageKeyEncipherment = "key encipherment"u8;
public static readonly KeyUsage UsageKeyAgreement = "key agreement"u8;
public static readonly KeyUsage UsageDataEncipherment = "data encipherment"u8;
public static readonly KeyUsage UsageCertSign = "cert sign"u8;
public static readonly KeyUsage UsageCRLSign = "crl sign"u8;
public static readonly KeyUsage UsageEncipherOnly = "encipher only"u8;
public static readonly KeyUsage UsageDecipherOnly = "decipher only"u8;
public static readonly KeyUsage UsageAny = "any"u8;
public static readonly KeyUsage UsageServerAuth = "server auth"u8;
public static readonly KeyUsage UsageClientAuth = "client auth"u8;
public static readonly KeyUsage UsageCodeSigning = "code signing"u8;
public static readonly KeyUsage UsageEmailProtection = "email protection"u8;
public static readonly KeyUsage UsageSMIME = "s/mime"u8;
public static readonly KeyUsage UsageIPsecEndSystem = "ipsec end system"u8;
public static readonly KeyUsage UsageIPsecTunnel = "ipsec tunnel"u8;
public static readonly KeyUsage UsageIPsecUser = "ipsec user"u8;
public static readonly KeyUsage UsageTimestamping = "timestamping"u8;
public static readonly KeyUsage UsageOCSPSigning = "ocsp signing"u8;
public static readonly KeyUsage UsageMicrosoftSGC = "microsoft sgc"u8;
public static readonly KeyUsage UsageNetscapeSGC = "netscape sgc"u8;

partial struct ClusterTrustBundle {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ClusterTrustBundleSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct ClusterTrustBundleSpec {
    public @string SignerName; /*`json:"signerName,omitempty" protobuf:"bytes,1,opt,name=signerName"`*/
    public @string TrustBundle; /*`json:"trustBundle" protobuf:"bytes,2,opt,name=trustBundle"`*/
}

partial struct ClusterTrustBundleList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ClusterTrustBundle> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct PodCertificateRequest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PodCertificateRequestSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public PodCertificateRequestStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PodCertificateRequestSpec {
    public @string SignerName; /*`json:"signerName" protobuf:"bytes,1,opt,name=signerName"`*/
    public @string PodName; /*`json:"podName" protobuf:"bytes,2,opt,name=podName"`*/
    public types.UID PodUID; /*`json:"podUID" protobuf:"bytes,3,opt,name=podUID"`*/
    public @string ServiceAccountName; /*`json:"serviceAccountName" protobuf:"bytes,4,opt,name=serviceAccountName"`*/
    public types.UID ServiceAccountUID; /*`json:"serviceAccountUID" protobuf:"bytes,5,opt,name=serviceAccountUID"`*/
    public types.NodeName NodeName; /*`json:"nodeName" protobuf:"bytes,6,opt,name=nodeName"`*/
    public types.UID NodeUID; /*`json:"nodeUID" protobuf:"bytes,7,opt,name=nodeUID"`*/
    public ж<int32> MaxExpirationSeconds; /*`json:"maxExpirationSeconds,omitempty" protobuf:"varint,8,opt,name=maxExpirationSeconds"`*/
    public slice<byte> PKIXPublicKey; /*`json:"pkixPublicKey" protobuf:"bytes,9,opt,name=pkixPublicKey"`*/
    public slice<byte> ProofOfPossession; /*`json:"proofOfPossession" protobuf:"bytes,10,opt,name=proofOfPossession"`*/
    public slice<byte> StubPKCS10Request; /*`json:"stubPKCS10Request" protobuf:"bytes,12,opt,name=stubPKCS10Request"`*/
    public map<@string, @string> UnverifiedUserAnnotations; /*`json:"unverifiedUserAnnotations,omitempty" protobuf:"bytes,11,opt,name=unverifiedUserAnnotations"`*/
}

partial struct PodCertificateRequestStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
    public @string CertificateChain; /*`json:"certificateChain,omitempty" protobuf:"bytes,2,opt,name=certificateChain"`*/
    public ж<metav1.Time> NotBefore; /*`json:"notBefore,omitempty" protobuf:"bytes,4,opt,name=notBefore"`*/
    public ж<metav1.Time> BeginRefreshAt; /*`json:"beginRefreshAt,omitempty" protobuf:"bytes,5,opt,name=beginRefreshAt"`*/
    public ж<metav1.Time> NotAfter; /*`json:"notAfter,omitempty" protobuf:"bytes,6,opt,name=notAfter"`*/
}

public static readonly @string PodCertificateRequestConditionTypeDenied = "Denied"u8;
public static readonly @string PodCertificateRequestConditionTypeFailed = "Failed"u8;
public static readonly @string PodCertificateRequestConditionTypeIssued = "Issued"u8;

public static readonly @string PodCertificateRequestConditionUnsupportedKeyType = "UnsupportedKeyType"u8;
public static readonly @string PodCertificateRequestConditionInvalidUserConfig = "InvalidUnverifiedUserAnnotations"u8;

partial struct PodCertificateRequestList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PodCertificateRequest> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1beta1_package
