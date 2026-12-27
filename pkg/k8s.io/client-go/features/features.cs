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

namespace go.k8s.io.client_go;

using context = context_package;
using atomic = go.sync.atomic_package;
using utilruntime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using version = go.k8s.io.apimachinery.pkg.util.version_package;
using go.k8s.io.apimachinery.pkg.util;
using go.sync;

partial class features_package {

public static readonly prerelease Alpha = "ALPHA"u8;
public static readonly prerelease Beta = "BETA"u8;
public static readonly prerelease GA = ""u8;
public static readonly prerelease Deprecated = "DEPRECATED"u8;

public partial struct prerelease /*@string*/;

partial struct Feature /*@string*/;

partial struct FeatureSpec {
    public bool Default;
    public bool LockToDefault;
    public prerelease PreRelease;
    public ж<version.Version> Version;
}

partial struct VersionedSpecs /*[]FeatureSpec*/;

partial interface Gates {
    bool Enabled(Feature key);
}

partial interface Registry {
    error Add(map<Feature, FeatureSpec> _);
}

partial interface VersionedRegistry {
    error AddVersioned(map<Feature, VersionedSpecs> @in);
}

public static Gates FeatureGates() {
    return featureGates.Load()._<ж<featureGatesWrapper>>().Gates;
}

public static partial error AddFeaturesToExistingFeatureGates(Registry registry) {
    return registry.Add(unversionedFeatureGates(defaultVersionedKubernetesFeatureGates));
}

public static partial error AddVersionedFeaturesToExistingFeatureGates(VersionedRegistry registry) {
    return registry.AddVersioned(defaultVersionedKubernetesFeatureGates);
}

public static void ReplaceFeatureGates(Gates newFeatureGates) {
    if (replaceFeatureGatesWithWarningIndicator(newFeatureGates)) {
        utilruntime.HandleErrorWithContext(context.TODO(), default, "The default feature gates implementation has already been used and now it's being overwritten. This might lead to unexpected behaviour. Check your initialization order.");
    }
}

internal static bool replaceFeatureGatesWithWarningIndicator(Gates newFeatureGates) {
    var shouldProduceWarning = false;

    var (defaultFeatureGates, ok) = FeatureGates()._<ж<envVarFeatureGates>>(ᐧ); if (ok) {
        if (defaultFeatureGates.hasAlreadyReadEnvVar()) {
            shouldProduceWarning = true;
        }
    }
    var wrappedFeatureGates = Ꮡ(new featureGatesWrapper(newFeatureGates));
    featureGates.Store(wrappedFeatureGates.OrTypedNil());

    return shouldProduceWarning;
}

internal static map<Feature, FeatureSpec> unversionedFeatureGates(map<Feature, VersionedSpecs> featureGates) {
    var unversioned = new map<Feature, FeatureSpec>{};
    foreach (var (feature, specs) in featureGates) {
        if (len(specs) == 0) {
            continue;
        }
        var latestSpec = specs[len(specs) - 1];
        latestSpec.Version = default;
        unversioned[feature] = latestSpec;
    }
    return unversioned;
}

internal static void init() {
    var envVarGates = newEnvVarFeatureGates(unversionedFeatureGates(defaultVersionedKubernetesFeatureGates));

    var wrappedFeatureGates = Ꮡ(new featureGatesWrapper(new envVarFeatureGatesжGates(envVarGates)));
    featureGates.Store(wrappedFeatureGates.OrTypedNil());
}

partial struct featureGatesWrapper {
    /*embed*/ public Gates Gates;
}

internal static ж<atomic.Value> featureGates = Ꮡ(new atomic.Value());

} // end features_package
