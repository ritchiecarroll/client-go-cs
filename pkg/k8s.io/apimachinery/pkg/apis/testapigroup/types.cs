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

namespace go.k8s.io.apimachinery.pkg.apis;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class testapigroup_package {

partial struct ConditionStatus /*@string*/;

partial struct CarpConditionType /*@string*/;

partial struct CarpPhase /*@string*/;

partial struct RestartPolicy /*@string*/;

partial struct Carp {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta;
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta;
    public CarpSpec Spec;
    public CarpStatus Status;
}

partial struct CarpStatus {
    public CarpPhase Phase;
    public slice<CarpCondition> Conditions;
    public @string Message;
    public @string Reason;
    public @string HostIP;
    public @string CarpIP;
    public ж<metav1.Time> StartTime;
    public slice<CarpInfo> Infos;
}

partial struct CarpCondition {
    public CarpConditionType Type;
    public ConditionStatus Status;
    public metav1.Time LastProbeTime;
    public metav1.Time LastTransitionTime;
    public @string Reason;
    public @string Message;
}

partial struct CarpInfo {
    public int64 A;
    public @string B;
    public ж<@string> C;
    public @string Data;
}

partial struct CarpSpec {
    public RestartPolicy RestartPolicy;
    public ж<int64> TerminationGracePeriodSeconds;
    public ж<int64> ActiveDeadlineSeconds;
    public map<@string, @string> NodeSelector;
    public @string ServiceAccountName;
    public @string NodeName;
    public @string Hostname;
    public @string Subdomain;
    public @string SchedulerName;
}

partial struct CarpList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta;
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta;
    public slice<Carp> Items;
}

} // end testapigroup_package
