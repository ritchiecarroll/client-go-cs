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

namespace go.k8s.io.api.authentication;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.api.authentication;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectReview> Ꮡin, ж<SelfSubjectReview> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<SelfSubjectReview> DeepCopy⁔(/*this*/ ж<SelfSubjectReview> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectReview>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SelfSubjectReview> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SelfSubjectReviewжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SelfSubjectReviewStatus> Ꮡin, ж<SelfSubjectReviewStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑUserInfo.DeepCopyInto(Ꮡout.ᏑUserInfo);
    return;
}

internal static ж<SelfSubjectReviewStatus> DeepCopy⁔(/*this*/ ж<SelfSubjectReviewStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SelfSubjectReviewStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha1_package
