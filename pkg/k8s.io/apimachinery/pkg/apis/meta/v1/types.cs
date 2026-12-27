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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using fmt = fmt_package;
using strings = strings_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

partial struct TypeMeta {
    public @string Kind; /*`json:"kind,omitempty" protobuf:"bytes,1,opt,name=kind"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,2,opt,name=apiVersion"`*/
}

partial struct ListMeta {
    public @string SelfLink; /*`json:"selfLink,omitempty" protobuf:"bytes,1,opt,name=selfLink"`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,2,opt,name=resourceVersion"`*/
    public @string Continue; /*`json:"continue,omitempty" protobuf:"bytes,3,opt,name=continue"`*/
    public ж<int64> RemainingItemCount; /*`json:"remainingItemCount,omitempty" protobuf:"bytes,4,opt,name=remainingItemCount"`*/
    public ж<ShardInfo> ShardInfo; /*`json:"shardInfo,omitempty" protobuf:"bytes,5,opt,name=shardInfo"`*/
}

partial struct ShardInfo {
    public @string Selector; /*`json:"selector" protobuf:"bytes,1,opt,name=selector"`*/
}

public static readonly @string ObjectNameField = "metadata.name"u8;

public static readonly @string FinalizerOrphanDependents = "orphan"u8;
public static readonly @string FinalizerDeleteDependents = "foregroundDeletion"u8;

partial struct ObjectMeta {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public @string GenerateName; /*`json:"generateName,omitempty" protobuf:"bytes,2,opt,name=generateName"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,3,opt,name=namespace"`*/
    public @string SelfLink; /*`json:"selfLink,omitempty" protobuf:"bytes,4,opt,name=selfLink"`*/
    public types.UID UID; /*`json:"uid,omitempty" protobuf:"bytes,5,opt,name=uid,casttype=k8s.io/kubernetes/pkg/types.UID"`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,6,opt,name=resourceVersion"`*/
    public int64 Generation; /*`json:"generation,omitempty" protobuf:"varint,7,opt,name=generation"`*/
    public Time CreationTimestamp; /*`json:"creationTimestamp,omitempty,omitzero" protobuf:"bytes,8,opt,name=creationTimestamp"`*/
    public ж<Time> DeletionTimestamp; /*`json:"deletionTimestamp,omitempty" protobuf:"bytes,9,opt,name=deletionTimestamp"`*/
    public ж<int64> DeletionGracePeriodSeconds; /*`json:"deletionGracePeriodSeconds,omitempty" protobuf:"varint,10,opt,name=deletionGracePeriodSeconds"`*/
    public map<@string, @string> Labels; /*`json:"labels,omitempty" protobuf:"bytes,11,rep,name=labels"`*/
    public map<@string, @string> Annotations; /*`json:"annotations,omitempty" protobuf:"bytes,12,rep,name=annotations"`*/
    public slice<OwnerReference> OwnerReferences; /*`json:"ownerReferences,omitempty" patchStrategy:"merge" patchMergeKey:"uid" protobuf:"bytes,13,rep,name=ownerReferences"`*/
    public slice<@string> Finalizers; /*`json:"finalizers,omitempty" patchStrategy:"merge" protobuf:"bytes,14,rep,name=finalizers"`*/
    public slice<ManagedFieldsEntry> ManagedFields; /*`json:"managedFields,omitempty" protobuf:"bytes,17,rep,name=managedFields"`*/
}

public static readonly @string NamespaceDefault = "default"u8;
public static readonly @string NamespaceAll = ""u8;
public static readonly @string NamespaceNone = ""u8;
public static readonly @string NamespaceSystem = "kube-system"u8;
public static readonly @string NamespacePublic = "kube-public"u8;

partial struct OwnerReference {
    public @string APIVersion; /*`json:"apiVersion" protobuf:"bytes,5,opt,name=apiVersion"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,1,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
    public types.UID UID; /*`json:"uid" protobuf:"bytes,4,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
    public ж<bool> Controller; /*`json:"controller,omitempty" protobuf:"varint,6,opt,name=controller"`*/
    public ж<bool> BlockOwnerDeletion; /*`json:"blockOwnerDeletion,omitempty" protobuf:"varint,7,opt,name=blockOwnerDeletion"`*/
}

partial struct ListOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public @string LabelSelector; /*`json:"labelSelector,omitempty" protobuf:"bytes,1,opt,name=labelSelector"`*/
    public @string FieldSelector; /*`json:"fieldSelector,omitempty" protobuf:"bytes,2,opt,name=fieldSelector"`*/
    public bool Watch; /*`json:"watch,omitempty" protobuf:"varint,3,opt,name=watch"`*/
    public bool AllowWatchBookmarks; /*`json:"allowWatchBookmarks,omitempty" protobuf:"varint,9,opt,name=allowWatchBookmarks"`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,4,opt,name=resourceVersion"`*/
    public ResourceVersionMatch ResourceVersionMatch; /*`json:"resourceVersionMatch,omitempty" protobuf:"bytes,10,opt,name=resourceVersionMatch,casttype=ResourceVersionMatch"`*/
    public ж<int64> TimeoutSeconds; /*`json:"timeoutSeconds,omitempty" protobuf:"varint,5,opt,name=timeoutSeconds"`*/
    public int64 Limit; /*`json:"limit,omitempty" protobuf:"varint,7,opt,name=limit"`*/
    public @string Continue; /*`json:"continue,omitempty" protobuf:"bytes,8,opt,name=continue"`*/
    public ж<bool> SendInitialEvents; /*`json:"sendInitialEvents,omitempty" protobuf:"varint,11,opt,name=sendInitialEvents"`*/
    public @string ShardSelector; /*`json:"shardSelector,omitempty" protobuf:"bytes,15,opt,name=shardSelector"`*/
}

public static readonly @string InitialEventsAnnotationKey = "k8s.io/initial-events-end"u8;

partial struct ResourceVersionMatch /*@string*/;

public static readonly ResourceVersionMatch ResourceVersionMatchNotOlderThan = "NotOlderThan"u8;
public static readonly ResourceVersionMatch ResourceVersionMatchExact = "Exact"u8;

partial struct GetOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,1,opt,name=resourceVersion"`*/
}

partial struct DeletionPropagation /*@string*/;

public static readonly DeletionPropagation DeletePropagationOrphan = "Orphan"u8;
public static readonly DeletionPropagation DeletePropagationBackground = "Background"u8;
public static readonly DeletionPropagation DeletePropagationForeground = "Foreground"u8;

public static readonly @string DryRunAll = "All"u8;

partial struct DeleteOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public ж<int64> GracePeriodSeconds; /*`json:"gracePeriodSeconds,omitempty" protobuf:"varint,1,opt,name=gracePeriodSeconds"`*/
    public ж<Preconditions> Preconditions; /*`json:"preconditions,omitempty" protobuf:"bytes,2,opt,name=preconditions"`*/
    public ж<bool> OrphanDependents; /*`json:"orphanDependents,omitempty" protobuf:"varint,3,opt,name=orphanDependents"`*/
    public ж<DeletionPropagation> PropagationPolicy; /*`json:"propagationPolicy,omitempty" protobuf:"varint,4,opt,name=propagationPolicy"`*/
    public slice<@string> DryRun; /*`json:"dryRun,omitempty" protobuf:"bytes,5,rep,name=dryRun"`*/
    public ж<bool> IgnoreStoreReadErrorWithClusterBreakingPotential; /*`json:"ignoreStoreReadErrorWithClusterBreakingPotential,omitempty" protobuf:"varint,6,opt,name=ignoreStoreReadErrorWithClusterBreakingPotential"`*/
}

public static readonly @string FieldValidationIgnore = "Ignore"u8;
public static readonly @string FieldValidationWarn = "Warn"u8;
public static readonly @string FieldValidationStrict = "Strict"u8;

partial struct CreateOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public slice<@string> DryRun; /*`json:"dryRun,omitempty" protobuf:"bytes,1,rep,name=dryRun"`*/
    public @string FieldManager; /*`json:"fieldManager,omitempty" protobuf:"bytes,3,name=fieldManager"`*/
    public @string FieldValidation; /*`json:"fieldValidation,omitempty" protobuf:"bytes,4,name=fieldValidation"`*/
}

partial struct PatchOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public slice<@string> DryRun; /*`json:"dryRun,omitempty" protobuf:"bytes,1,rep,name=dryRun"`*/
    public ж<bool> Force; /*`json:"force,omitempty" protobuf:"varint,2,opt,name=force"`*/
    public @string FieldManager; /*`json:"fieldManager,omitempty" protobuf:"bytes,3,name=fieldManager"`*/
    public @string FieldValidation; /*`json:"fieldValidation,omitempty" protobuf:"bytes,4,name=fieldValidation"`*/
}

partial struct ApplyOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public slice<@string> DryRun; /*`json:"dryRun,omitempty" protobuf:"bytes,1,rep,name=dryRun"`*/
    public bool Force; /*`json:"force" protobuf:"varint,2,opt,name=force"`*/
    public @string FieldManager; /*`json:"fieldManager" protobuf:"bytes,3,name=fieldManager"`*/
}

internal static PatchOptions ToPatchOptions⁔(/*this*/ ApplyOptions oʗp) {
    ref var o = ref heap(oʗp, out var Ꮡo);

    return new PatchOptions(DryRun: o.DryRun, Force: Ꮡo.ᏑForce, FieldManager: o.FieldManager);
}

partial struct UpdateOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public slice<@string> DryRun; /*`json:"dryRun,omitempty" protobuf:"bytes,1,rep,name=dryRun"`*/
    public @string FieldManager; /*`json:"fieldManager,omitempty" protobuf:"bytes,2,name=fieldManager"`*/
    public @string FieldValidation; /*`json:"fieldValidation,omitempty" protobuf:"bytes,3,name=fieldValidation"`*/
}

partial struct Preconditions {
    public ж<types.UID> UID; /*`json:"uid,omitempty" protobuf:"bytes,1,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
    public ж<@string> ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,2,opt,name=resourceVersion"`*/
}

partial struct Status {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public @string ΔStatus; /*`json:"status,omitempty" protobuf:"bytes,2,opt,name=status"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
    public StatusReason Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason,casttype=StatusReason"`*/
    public ж<StatusDetails> Details; /*`json:"details,omitempty" protobuf:"bytes,5,opt,name=details"`*/
    public int32 Code; /*`json:"code,omitempty" protobuf:"varint,6,opt,name=code"`*/
}

partial struct StatusDetails {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public @string Group; /*`json:"group,omitempty" protobuf:"bytes,2,opt,name=group"`*/
    public @string Kind; /*`json:"kind,omitempty" protobuf:"bytes,3,opt,name=kind"`*/
    public types.UID UID; /*`json:"uid,omitempty" protobuf:"bytes,6,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
    public slice<StatusCause> Causes; /*`json:"causes,omitempty" protobuf:"bytes,4,rep,name=causes"`*/
    public int32 RetryAfterSeconds; /*`json:"retryAfterSeconds,omitempty" protobuf:"varint,5,opt,name=retryAfterSeconds"`*/
}

public static readonly @string StatusSuccess = "Success"u8;
public static readonly @string StatusFailure = "Failure"u8;

partial struct StatusReason /*@string*/;

public static readonly StatusReason StatusReasonUnknown = ""u8;
public static readonly StatusReason StatusReasonUnauthorized = "Unauthorized"u8;
public static readonly StatusReason StatusReasonForbidden = "Forbidden"u8;
public static readonly StatusReason StatusReasonNotFound = "NotFound"u8;
public static readonly StatusReason StatusReasonAlreadyExists = "AlreadyExists"u8;
public static readonly StatusReason StatusReasonConflict = "Conflict"u8;
public static readonly StatusReason StatusReasonGone = "Gone"u8;
public static readonly StatusReason StatusReasonInvalid = "Invalid"u8;
public static readonly StatusReason StatusReasonServerTimeout = "ServerTimeout"u8;
public static readonly StatusReason StatusReasonStoreReadError = "StorageReadError"u8;
public static readonly StatusReason StatusReasonTimeout = "Timeout"u8;
public static readonly StatusReason StatusReasonTooManyRequests = "TooManyRequests"u8;
public static readonly StatusReason StatusReasonBadRequest = "BadRequest"u8;
public static readonly StatusReason StatusReasonMethodNotAllowed = "MethodNotAllowed"u8;
public static readonly StatusReason StatusReasonNotAcceptable = "NotAcceptable"u8;
public static readonly StatusReason StatusReasonRequestEntityTooLarge = "RequestEntityTooLarge"u8;
public static readonly StatusReason StatusReasonUnsupportedMediaType = "UnsupportedMediaType"u8;
public static readonly StatusReason StatusReasonInternalError = "InternalError"u8;
public static readonly StatusReason StatusReasonExpired = "Expired"u8;
public static readonly StatusReason StatusReasonServiceUnavailable = "ServiceUnavailable"u8;

partial struct StatusCause {
    public CauseType Type; /*`json:"reason,omitempty" protobuf:"bytes,1,opt,name=reason,casttype=CauseType"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,2,opt,name=message"`*/
    public @string Field; /*`json:"field,omitempty" protobuf:"bytes,3,opt,name=field"`*/
}

partial struct CauseType /*@string*/;

public static readonly CauseType CauseTypeFieldValueNotFound = "FieldValueNotFound"u8;
public static readonly CauseType CauseTypeFieldValueRequired = "FieldValueRequired"u8;
public static readonly CauseType CauseTypeFieldValueDuplicate = "FieldValueDuplicate"u8;
public static readonly CauseType CauseTypeFieldValueInvalid = "FieldValueInvalid"u8;
public static readonly CauseType CauseTypeFieldValueNotSupported = "FieldValueNotSupported"u8;
public static readonly CauseType CauseTypeForbidden = "FieldValueForbidden"u8;
public static readonly CauseType CauseTypeTooLong = "FieldValueTooLong"u8;
public static readonly CauseType CauseTypeTooMany = "FieldValueTooMany"u8;
public static readonly CauseType CauseTypeInternal = "InternalError"u8;
public static readonly CauseType CauseTypeTypeInvalid = "FieldValueTypeInvalid"u8;
public static readonly CauseType CauseTypeUnexpectedServerResponse = "UnexpectedServerResponse"u8;
public static readonly CauseType CauseTypeFieldManagerConflict = "FieldManagerConflict"u8;
public static readonly CauseType CauseTypeResourceVersionTooLarge = "ResourceVersionTooLarge"u8;

partial struct List {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<runtime.RawExtension> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct APIVersions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public slice<@string> Versions; /*`json:"versions" protobuf:"bytes,1,rep,name=versions"`*/
    public slice<ServerAddressByClientCIDR> ServerAddressByClientCIDRs; /*`json:"serverAddressByClientCIDRs" protobuf:"bytes,2,rep,name=serverAddressByClientCIDRs"`*/
}

partial struct APIGroupList {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public slice<APIGroup> Groups; /*`json:"groups" protobuf:"bytes,1,rep,name=groups"`*/
}

partial struct APIGroup {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public slice<GroupVersionForDiscovery> Versions; /*`json:"versions" protobuf:"bytes,2,rep,name=versions"`*/
    public GroupVersionForDiscovery PreferredVersion; /*`json:"preferredVersion,omitempty" protobuf:"bytes,3,opt,name=preferredVersion"`*/
    public slice<ServerAddressByClientCIDR> ServerAddressByClientCIDRs; /*`json:"serverAddressByClientCIDRs,omitempty" protobuf:"bytes,4,rep,name=serverAddressByClientCIDRs"`*/
}

partial struct ServerAddressByClientCIDR {
    public @string ClientCIDR; /*`json:"clientCIDR" protobuf:"bytes,1,opt,name=clientCIDR"`*/
    public @string ServerAddress; /*`json:"serverAddress" protobuf:"bytes,2,opt,name=serverAddress"`*/
}

partial struct GroupVersionForDiscovery {
    public @string GroupVersion; /*`json:"groupVersion" protobuf:"bytes,1,opt,name=groupVersion"`*/
    public @string Version; /*`json:"version" protobuf:"bytes,2,opt,name=version"`*/
}

partial struct APIResource {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string SingularName; /*`json:"singularName" protobuf:"bytes,6,opt,name=singularName"`*/
    public bool Namespaced; /*`json:"namespaced" protobuf:"varint,2,opt,name=namespaced"`*/
    public @string Group; /*`json:"group,omitempty" protobuf:"bytes,8,opt,name=group"`*/
    public @string Version; /*`json:"version,omitempty" protobuf:"bytes,9,opt,name=version"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,3,opt,name=kind"`*/
    public Verbs Verbs; /*`json:"verbs" protobuf:"bytes,4,opt,name=verbs"`*/
    public slice<@string> ShortNames; /*`json:"shortNames,omitempty" protobuf:"bytes,5,rep,name=shortNames"`*/
    public slice<@string> Categories; /*`json:"categories,omitempty" protobuf:"bytes,7,rep,name=categories"`*/
    public @string StorageVersionHash; /*`json:"storageVersionHash,omitempty" protobuf:"bytes,10,opt,name=storageVersionHash"`*/
}

partial struct Verbs /*[]@string*/;

internal static @string String⁔(/*this*/ Verbs vs) {
    return fmt.Sprintf("%v"u8, (slice<@string>)vs);
}

partial struct APIResourceList {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public @string GroupVersion; /*`json:"groupVersion" protobuf:"bytes,1,opt,name=groupVersion"`*/
    public slice<APIResource> APIResources; /*`json:"resources" protobuf:"bytes,2,rep,name=resources"`*/
}

partial struct RootPaths {
    public slice<@string> Paths; /*`json:"paths" protobuf:"bytes,1,rep,name=paths"`*/
}

public static @string LabelSelectorQueryParam(@string version) {
    return "labelSelector";
}

public static @string FieldSelectorQueryParam(@string version) {
    return "fieldSelector";
}

internal static @string String⁔(/*this*/ APIVersions apiVersions) {
    return strings.Join(apiVersions.Versions, ",");
}

internal static @string GoString⁔(/*this*/ APIVersions apiVersions) {
    return apiVersions.String();
}

partial struct Patch {
}

partial struct LabelSelector {
    public map<@string, @string> MatchLabels; /*`json:"matchLabels,omitempty" protobuf:"bytes,1,rep,name=matchLabels"`*/
    public slice<LabelSelectorRequirement> MatchExpressions; /*`json:"matchExpressions,omitempty" protobuf:"bytes,2,rep,name=matchExpressions"`*/
}

partial struct LabelSelectorRequirement {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public LabelSelectorOperator Operator; /*`json:"operator" protobuf:"bytes,2,opt,name=operator,casttype=LabelSelectorOperator"`*/
    public slice<@string> Values; /*`json:"values,omitempty" protobuf:"bytes,3,rep,name=values"`*/
}

partial struct LabelSelectorOperator /*@string*/;

public static readonly LabelSelectorOperator LabelSelectorOpIn = "In"u8;
public static readonly LabelSelectorOperator LabelSelectorOpNotIn = "NotIn"u8;
public static readonly LabelSelectorOperator LabelSelectorOpExists = "Exists"u8;
public static readonly LabelSelectorOperator LabelSelectorOpDoesNotExist = "DoesNotExist"u8;

partial struct FieldSelectorRequirement {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public FieldSelectorOperator Operator; /*`json:"operator" protobuf:"bytes,2,opt,name=operator,casttype=FieldSelectorOperator"`*/
    public slice<@string> Values; /*`json:"values,omitempty" protobuf:"bytes,3,rep,name=values"`*/
}

partial struct FieldSelectorOperator /*@string*/;

public static readonly FieldSelectorOperator FieldSelectorOpIn = "In"u8;
public static readonly FieldSelectorOperator FieldSelectorOpNotIn = "NotIn"u8;
public static readonly FieldSelectorOperator FieldSelectorOpExists = "Exists"u8;
public static readonly FieldSelectorOperator FieldSelectorOpDoesNotExist = "DoesNotExist"u8;

partial struct ManagedFieldsEntry {
    public @string Manager; /*`json:"manager,omitempty" protobuf:"bytes,1,opt,name=manager"`*/
    public ManagedFieldsOperationType Operation; /*`json:"operation,omitempty" protobuf:"bytes,2,opt,name=operation,casttype=ManagedFieldsOperationType"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,3,opt,name=apiVersion"`*/
    public ж<Time> Time; /*`json:"time,omitempty" protobuf:"bytes,4,opt,name=time"`*/
    public @string FieldsType; /*`json:"fieldsType,omitempty" protobuf:"bytes,6,opt,name=fieldsType"`*/
    public ж<FieldsV1> FieldsV1; /*`json:"fieldsV1,omitempty" protobuf:"bytes,7,opt,name=fieldsV1"`*/
    public @string Subresource; /*`json:"subresource,omitempty" protobuf:"bytes,8,opt,name=subresource"`*/
}

partial struct ManagedFieldsOperationType /*@string*/;

public static readonly ManagedFieldsOperationType ManagedFieldsOperationApply = "Apply"u8;
public static readonly ManagedFieldsOperationType ManagedFieldsOperationUpdate = "Update"u8;

partial struct Table {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public ListMeta ListMeta; /*`json:"metadata,omitempty"`*/
    public slice<TableColumnDefinition> ColumnDefinitions; /*`json:"columnDefinitions"`*/
    public slice<TableRow> Rows; /*`json:"rows"`*/
}

partial struct TableColumnDefinition {
    public @string Name; /*`json:"name"`*/
    public @string Type; /*`json:"type"`*/
    public @string Format; /*`json:"format"`*/
    public @string Description; /*`json:"description"`*/
    public int32 Priority; /*`json:"priority"`*/
}

partial struct TableRow {
    public slice<any> Cells; /*`json:"cells"`*/
    public slice<TableRowCondition> Conditions; /*`json:"conditions,omitempty"`*/
    public runtime.RawExtension Object; /*`json:"object,omitempty"`*/
}

partial struct TableRowCondition {
    public RowConditionType Type; /*`json:"type"`*/
    public ConditionStatus Status; /*`json:"status"`*/
    public @string Reason; /*`json:"reason,omitempty"`*/
    public @string Message; /*`json:"message,omitempty"`*/
}

partial struct RowConditionType /*@string*/;

public static readonly RowConditionType RowCompleted = "Completed"u8;

partial struct ConditionStatus /*@string*/;

public static readonly ConditionStatus ConditionTrue = "True"u8;
public static readonly ConditionStatus ConditionFalse = "False"u8;
public static readonly ConditionStatus ConditionUnknown = "Unknown"u8;

partial struct IncludeObjectPolicy /*@string*/;

public static readonly IncludeObjectPolicy IncludeNone = "None"u8;
public static readonly IncludeObjectPolicy IncludeMetadata = "Metadata"u8;
public static readonly IncludeObjectPolicy IncludeObject = "Object"u8;

partial struct TableOptions {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    public bool NoHeaders; /*`json:"-"`*/
    public IncludeObjectPolicy IncludeObject; /*`json:"includeObject,omitempty" protobuf:"bytes,1,opt,name=includeObject,casttype=IncludeObjectPolicy"`*/
}

partial struct PartialObjectMetadata {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
}

partial struct PartialObjectMetadataList {
    /*embed*/ public TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PartialObjectMetadata> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Condition {
    public @string Type; /*`json:"type" protobuf:"bytes,1,opt,name=type"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,3,opt,name=observedGeneration"`*/
    public Time LastTransitionTime; /*`json:"lastTransitionTime" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message" protobuf:"bytes,6,opt,name=message"`*/
}

} // end v1_package
