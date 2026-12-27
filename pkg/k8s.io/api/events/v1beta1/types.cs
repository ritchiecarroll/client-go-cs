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

namespace go.k8s.io.api.events;

using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct Event {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata" protobuf:"bytes,1,opt,name=metadata"`*/
    public metav1.MicroTime EventTime; /*`json:"eventTime" protobuf:"bytes,2,opt,name=eventTime"`*/
    public ж<EventSeries> Series; /*`json:"series,omitempty" protobuf:"bytes,3,opt,name=series"`*/
    public @string ReportingController; /*`json:"reportingController,omitempty" protobuf:"bytes,4,opt,name=reportingController"`*/
    public @string ReportingInstance; /*`json:"reportingInstance,omitempty" protobuf:"bytes,5,opt,name=reportingInstance"`*/
    public @string Action; /*`json:"action,omitempty" protobuf:"bytes,6,name=action"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,7,name=reason"`*/
    public corev1.ObjectReference Regarding; /*`json:"regarding,omitempty" protobuf:"bytes,8,opt,name=regarding"`*/
    public ж<corev1.ObjectReference> Related; /*`json:"related,omitempty" protobuf:"bytes,9,opt,name=related"`*/
    public @string Note; /*`json:"note,omitempty" protobuf:"bytes,10,opt,name=note"`*/
    public @string Type; /*`json:"type,omitempty" protobuf:"bytes,11,opt,name=type"`*/
    public corev1.EventSource DeprecatedSource; /*`json:"deprecatedSource,omitempty" protobuf:"bytes,12,opt,name=deprecatedSource"`*/
    public metav1.Time DeprecatedFirstTimestamp; /*`json:"deprecatedFirstTimestamp,omitempty" protobuf:"bytes,13,opt,name=deprecatedFirstTimestamp"`*/
    public metav1.Time DeprecatedLastTimestamp; /*`json:"deprecatedLastTimestamp,omitempty" protobuf:"bytes,14,opt,name=deprecatedLastTimestamp"`*/
    public int32 DeprecatedCount; /*`json:"deprecatedCount,omitempty" protobuf:"varint,15,opt,name=deprecatedCount"`*/
}

partial struct EventSeries {
    public int32 Count; /*`json:"count" protobuf:"varint,1,opt,name=count"`*/
    public metav1.MicroTime LastObservedTime; /*`json:"lastObservedTime" protobuf:"bytes,2,opt,name=lastObservedTime"`*/
}

partial struct EventList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Event> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1beta1_package
