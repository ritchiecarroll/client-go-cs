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

namespace go.k8s.io.client_go.applyconfigurations.imagepolicy;

using ꓸꓸꓸжImageReviewContainerSpecApplyConfiguration = variadic<ж<v1alpha1_package.ImageReviewContainerSpecApplyConfiguration>>;

partial class v1alpha1_package {

partial struct ImageReviewSpecApplyConfiguration {
    public slice<ImageReviewContainerSpecApplyConfiguration> Containers; /*`json:"containers,omitempty"`*/
    public map<@string, @string> Annotations; /*`json:"annotations,omitempty"`*/
    public ж<@string> Namespace; /*`json:"namespace,omitempty"`*/
}

public static ж<ImageReviewSpecApplyConfiguration> ImageReviewSpec() {
    return Ꮡ(new ImageReviewSpecApplyConfiguration());
}

internal static ж<ImageReviewSpecApplyConfiguration> WithContainers⁔(/*this*/ ж<ImageReviewSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжImageReviewContainerSpecApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithContainers");
        }
        b.Containers = append(b.Containers, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ImageReviewSpecApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ImageReviewSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Annotations == nil && len(entries) > 0) {
        b.Annotations = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Annotations[k] = v;
    }
    return Ꮡb;
}

internal static ж<ImageReviewSpecApplyConfiguration> WithNamespace⁔(/*this*/ ж<ImageReviewSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Namespace = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
