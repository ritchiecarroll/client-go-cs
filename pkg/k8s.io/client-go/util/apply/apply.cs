/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

using fmt = fmt_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor.direct_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using features = global::go.k8s.io.client_go.features_package;
using rest = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;

partial class apply_package {

public static partial (ж<rest.Request>, error) NewRequest(rest.Interface client, any applyConfiguration) {
    types.PatchType pt = types.ApplyYAMLPatchType;
    var marshal = json.Marshal;

    if (features.FeatureGates().Enabled(features.ClientsAllowCBOR) && features.FeatureGates().Enabled(features.ClientsPreferCBOR)) {
        pt = types.ApplyCBORPatchType;
        marshal = cbor.Marshal;
    }

    var (body, err) = marshal(applyConfiguration);
    if (err != nil) {
        return (default, fmt.Errorf("failed to marshal apply configuration: %w"u8, err));
    }

    return (client.Patch(pt).Body(body), default);
}

} // end apply_package
