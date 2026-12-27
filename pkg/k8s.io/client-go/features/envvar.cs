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

using fmt = fmt_package;
using os = os_package;
using strconv = strconv_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using naming = go.k8s.io.apimachinery.pkg.util.naming_package;
using utilruntime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using klog = go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.klog.v2;
using go.sync;
using logr = github.com.go_logr.logr_package;

partial class features_package {

internal static slice<@string> internalPackages = ["k8s.io/client-go/features/envvar.go"];

internal static Gates _ᴛ1ʗ = new envVarFeatureGatesжGates(Ꮡ(new envVarFeatureGates()));

internal static ж<envVarFeatureGates> newEnvVarFeatureGates(map<Feature, FeatureSpec> features) {
    var known = new map<Feature, FeatureSpec>{};
    foreach (var (name, spec) in features) {
        known[name] = spec;
    }

    var fg = Ꮡ(new envVarFeatureGates(
        callSiteName: naming.GetNameFromCallsite(internalPackages.ꓸꓸꓸ),
        known: known
    ));
    fg.ᏑenabledViaEnvVar.Store(new map<Feature, bool>{});
    fg.enabledViaSetMethod = new map<Feature, bool>{};

    return fg;
}

partial struct envVarFeatureGates {
    internal @string callSiteName;
    internal sync.Once readEnvVarsOnce;
    internal map<Feature, FeatureSpec> known;
    internal atomic.Value enabledViaEnvVar;
    internal sync.RWMutex lockEnabledViaSetMethod;
    internal map<Feature, bool> enabledViaSetMethod;
    internal atomic.Bool readEnvVars;
}

internal static bool Enabled⁔(/*this*/ ж<envVarFeatureGates> Ꮡf, Feature key) {
    ref var f = ref Ꮡf.DerefOrNull();

    {
        var (v, ok) = Ꮡf.wasFeatureEnabledViaSetMethod(key); if (ok) {
            if (!Ꮡf.hasAlreadyReadEnvVar()) {
                _ = Ꮡf.getEnabledMapFromEnvVar();
            }
            return v;
        }
    }
    {
        var (v, ok) = Ꮡf.getEnabledMapFromEnvVar()[key, ꟷ]; if (ok) {
            return v;
        }
    }
    {
        var (v, ok) = f.known[key, ꟷ]; if (ok) {
            return v.Default;
        }
    }
    throw panic(fmt.Errorf("feature %q is not registered in FeatureGates %q"u8, key, f.callSiteName));
}

internal static error Set⁔(/*this*/ ж<envVarFeatureGates> Ꮡf, Feature featureName, bool featureValue) {
    return Ꮡf.set(featureName, featureValue, false);
}

internal static error SetForTesting⁔(/*this*/ ж<envVarFeatureGates> Ꮡf, Feature featureName, bool featureValue) {
    return Ꮡf.set(featureName, featureValue, true);
}

internal static error set⁔(/*this*/ ж<envVarFeatureGates> Ꮡf, Feature featureName, bool featureValue, bool allowChangingLockedFeatures) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    var (feature, ok) = f.known[featureName, ꟷ];
    if (!ok) {
        return fmt.Errorf("feature %q is not registered in FeatureGates %q"u8, featureName, f.callSiteName);
    }
    if (!allowChangingLockedFeatures) {
        if (feature.LockToDefault && feature.Default != featureValue) {
            return fmt.Errorf("cannot set feature gate %q to %v, feature is locked to %v"u8, featureName, featureValue, feature.Default);
        }
    }

    Ꮡf.ᏑlockEnabledViaSetMethod.Lock();
    /* defer f.lockEnabledViaSetMethod.Unlock() */ ᒐd1 = true;
    f.enabledViaSetMethod[featureName] = featureValue;

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.ᏑlockEnabledViaSetMethod.Unlock(); ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object featureˢ = (@string)"feature"u8;
internal static readonly object enabledˢ = (@string)"enabled"u8;

internal static map<Feature, bool> getEnabledMapFromEnvVar⁔(/*this*/ ж<envVarFeatureGates> Ꮡf) {
    Ꮡf.ᏑreadEnvVarsOnce.Do([GoFunc("(*envVarFeatureGates).getEnabledMapFromEnvVar.func1")] () => {
        var logger = klog.Background();

        var featureGatesState = new map<Feature, bool>{};
        foreach (var (feature, featureSpec) in Ꮡf.Value.known) {
            var (featureState, featureStateSet) = os.LookupEnv(fmt.Sprintf("KUBE_FEATURE_%s"u8, feature));
            if (!featureStateSet) {
                continue;
            }
            var (boolVal, boolErr) = strconv.ParseBool(featureState);
            switch (ᐧ) {
            case {} when boolErr != nil: {
                utilruntime.HandleErrorWithLogger(logger, boolErr, "Could not set feature gate", "feature", feature, "desiredState", featureState);
                break;
            }
            case {} when featureSpec.LockToDefault: {
                if (boolVal != featureSpec.Default) {
                    utilruntime.HandleErrorWithLogger(logger, default, "Could not set feature gate, feature is locked", "feature", feature, "desiredState", featureState, "lockedState", featureSpec.Default);
                    break;
                }
                featureGatesState[feature] = featureSpec.Default;
                break;
            }
            default: {
                featureGatesState[feature] = boolVal;
                break;
            }}

        }
        Ꮡf.ᏑenabledViaEnvVar.Store(featureGatesState);
        Ꮡf.ᏑreadEnvVars.Store(true);

        foreach (var (feature, featureSpec) in Ꮡf.Value.known) {
            var (featureState, ok) = featureGatesState[feature, ꟷ]; if (ok) {
                logger.V(1).Info("Feature gate updated state", featureˢ, feature, enabledˢ, featureState);
                continue;
            }
            logger.V(1).Info("Feature gate default state", featureˢ, feature, enabledˢ, featureSpec.Default);
        }
    });
    return Ꮡf.ᏑenabledViaEnvVar.Load()._<map<Feature, bool>>();
}

internal static (bool, bool) wasFeatureEnabledViaSetMethod⁔(/*this*/ ж<envVarFeatureGates> Ꮡf, Feature key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.ᏑlockEnabledViaSetMethod.RLock();
    /* defer f.lockEnabledViaSetMethod.RUnlock() */ ᒐd1 = true;

    var (value, found) = f.enabledViaSetMethod[key, ꟷ];
    return (value, found);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.ᏑlockEnabledViaSetMethod.RUnlock(); ᒐ.Run(); } }

internal static bool hasAlreadyReadEnvVar⁔(/*this*/ ж<envVarFeatureGates> Ꮡf) {
    return Ꮡf.ᏑreadEnvVars.Load();
}

} // end features_package
