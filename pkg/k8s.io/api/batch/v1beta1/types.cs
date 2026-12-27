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

namespace go.k8s.io.api.batch;

using batchv1 = global::go.k8s.io.api.batch.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct JobTemplateSpec {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public batchv1.JobSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct CronJob {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public CronJobSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public CronJobStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct CronJobList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<CronJob> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct CronJobSpec {
    public @string Schedule; /*`json:"schedule" protobuf:"bytes,1,opt,name=schedule"`*/
    public ж<@string> TimeZone; /*`json:"timeZone,omitempty" protobuf:"bytes,8,opt,name=timeZone"`*/
    public ж<int64> StartingDeadlineSeconds; /*`json:"startingDeadlineSeconds,omitempty" protobuf:"varint,2,opt,name=startingDeadlineSeconds"`*/
    public ConcurrencyPolicy ConcurrencyPolicy; /*`json:"concurrencyPolicy,omitempty" protobuf:"bytes,3,opt,name=concurrencyPolicy,casttype=ConcurrencyPolicy"`*/
    public ж<bool> Suspend; /*`json:"suspend,omitempty" protobuf:"varint,4,opt,name=suspend"`*/
    public JobTemplateSpec JobTemplate; /*`json:"jobTemplate" protobuf:"bytes,5,opt,name=jobTemplate"`*/
    public ж<int32> SuccessfulJobsHistoryLimit; /*`json:"successfulJobsHistoryLimit,omitempty" protobuf:"varint,6,opt,name=successfulJobsHistoryLimit"`*/
    public ж<int32> FailedJobsHistoryLimit; /*`json:"failedJobsHistoryLimit,omitempty" protobuf:"varint,7,opt,name=failedJobsHistoryLimit"`*/
}

partial struct ConcurrencyPolicy /*@string*/;

public static readonly ConcurrencyPolicy AllowConcurrent = "Allow"u8;
public static readonly ConcurrencyPolicy ForbidConcurrent = "Forbid"u8;
public static readonly ConcurrencyPolicy ReplaceConcurrent = "Replace"u8;

partial struct CronJobStatus {
    public slice<v1.ObjectReference> Active; /*`json:"active,omitempty" protobuf:"bytes,1,rep,name=active"`*/
    public ж<metav1.Time> LastScheduleTime; /*`json:"lastScheduleTime,omitempty" protobuf:"bytes,4,opt,name=lastScheduleTime"`*/
    public ж<metav1.Time> LastSuccessfulTime; /*`json:"lastSuccessfulTime,omitempty" protobuf:"bytes,5,opt,name=lastSuccessfulTime"`*/
}

} // end v1beta1_package
