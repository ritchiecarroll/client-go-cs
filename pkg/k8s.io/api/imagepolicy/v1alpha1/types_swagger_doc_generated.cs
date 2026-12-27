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

namespace go.k8s.io.api.imagepolicy;

partial class v1alpha1_package {

internal static map<@string, @string> map_ImageReview = new map<@string, @string>{
    [""] = "ImageReview checks if the set of images in a pod are allowed.",
    ["metadata"] = "metadata is the standard object's metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec holds information about the pod being evaluated",
    ["status"] = "status is filled in by the backend and indicates whether the pod should be allowed."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ImageReview _) {
    return map_ImageReview;
}

internal static map<@string, @string> map_ImageReviewContainerSpec = new map<@string, @string>{
    [""] = "ImageReviewContainerSpec is a description of a container within the pod creation request.",
    ["image"] = "image can be in the form image:tag or image@SHA:012345679abcdef."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ImageReviewContainerSpec _) {
    return map_ImageReviewContainerSpec;
}

internal static map<@string, @string> map_ImageReviewSpec = new map<@string, @string>{
    [""] = "ImageReviewSpec is a description of the pod creation request.",
    ["containers"] = "containers is a list of a subset of the information in each container of the Pod being created.",
    ["annotations"] = "annotations is a list of key-value pairs extracted from the Pod's annotations. It only includes keys which match the pattern `*.image-policy.k8s.io/*`. It is up to each webhook backend to determine how to interpret these annotations, if at all.",
    ["namespace"] = "namespace is the namespace the pod is being created in."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ImageReviewSpec _) {
    return map_ImageReviewSpec;
}

internal static map<@string, @string> map_ImageReviewStatus = new map<@string, @string>{
    [""] = "ImageReviewStatus is the result of the review for the pod creation request.",
    ["allowed"] = "allowed indicates that all images were allowed to be run.",
    ["reason"] = "reason should be empty unless Allowed is false in which case it may contain a short description of what is wrong.  Kubernetes may truncate excessively long errors when displaying to the user.",
    ["auditAnnotations"] = "auditAnnotations will be added to the attributes object of the admission controller request using 'AddAnnotation'.  The keys should be prefix-less (i.e., the admission controller will add an appropriate prefix)."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ ImageReviewStatus _) {
    return map_ImageReviewStatus;
}

} // end v1alpha1_package
