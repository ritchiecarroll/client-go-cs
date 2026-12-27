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

namespace go.k8s.io.client_go.features;

using fmt = fmt_package;
using strings = strings_package;
using sync = sync_package;
using testing = go.testing_package;
using clientfeatures = go.k8s.io.client_go.features_package;
using features = go.k8s.io.client_go.features_package;
using go;
using go.k8s.io.client_go;

partial class testing_package {

internal static readonly ж<sync.Mutex> ᏑoverriddenFeaturesLock = new StaticBox<sync.Mutex>(default(sync.Mutex));
internal static ref sync.Mutex overriddenFeaturesLock => ref ((StaticBox<sync.Mutex>)ᏑoverriddenFeaturesLock).ValueSlot;
internal static map<clientfeatures.Feature, @string> overriddenFeatures;

internal static void init() {
    overriddenFeatures = new map<clientfeatures.Feature, @string>{};
}

partial interface featureGatesSetter :
    clientfeatures.Gates
{
    error Set(clientfeatures.Feature _Δp0, bool _Δp1);
}

partial interface featureGatesSetterForTesting :
    featureGatesSetter
{
    error SetForTesting(clientfeatures.Feature _Δp0, bool _Δp1);
}

public static partial void SetFeatureDuringTest(testing.TB tb, clientfeatures.Feature feature, bool featureValue) {
    var err = setFeatureDuringTestInternal(tb, feature, featureValue); if (err != nil) {
        tb.Fatal(err);
    }
}

internal static error setFeatureDuringTestInternal(testing.TB tb, clientfeatures.Feature feature, bool featureValue) { GoFrame ᒐ = default; try {
    ᏑoverriddenFeaturesLock.Lock();
    defer(ᏑoverriddenFeaturesLock.Unlock, ref ᒐ);

    var currentFeatureGates = clientfeatures.FeatureGates();
    var (featureGates, ok) = currentFeatureGates._<featureGatesSetter>(ᐧ);
    if (!ok) {
        throw panic(fmt.Errorf("clientfeatures.FeatureGates(): %T does not implement featureGatesSetter interface"u8, currentFeatureGates));
    }

    var originalFeatureValue = featureGates.Enabled(feature);
    var (overridingTestName, okΔ1) = overriddenFeatures[feature, ꟷ]; if (okΔ1) {
        if (!sameTestOrSubtest(tb, overridingTestName)) {
            return fmt.Errorf("client-go feature %q is currently overridden by %q test and cannot be also modified by %q"u8, feature, overridingTestName, tb.Name());
        }
    }

    var featureGatesʗ1 = featureGates;
    [GoFunc("setFeatureDuringTestInternal.func1")] error setFeature(clientfeatures.Feature featureΔ1, bool featureValueΔ1) {
        var (testSetter, okΔ2) = featureGatesʗ1._<featureGatesSetterForTesting>(ᐧ); if (okΔ2) {
            return testSetter.SetForTesting(featureΔ1, featureValueΔ1);
        }
        return featureGatesʗ1.Set(featureΔ1, featureValueΔ1);
    }

    {
        var err = setFeature(feature, featureValue); if (err != nil) {
            return err;
        }
    }

    var evalᴛ1 = tb.Name();
    overriddenFeatures[feature] = evalᴛ1;

    var setFeatureʗ1 = setFeature;
    tb.Cleanup([GoFunc("setFeatureDuringTestInternal.func2")] () => { GoFrame ᒐ = default; try {
        ᏑoverriddenFeaturesLock.Lock();
        defer(ᏑoverriddenFeaturesLock.Unlock, ref ᒐ);
        delete(overriddenFeatures, feature);
        var err = setFeatureʗ1(feature, originalFeatureValue); if (err != nil) {
            tb.Errorf("failed restoring client-go feature: %v to its original value: %v, err: %v", feature, originalFeatureValue, err);
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial bool sameTestOrSubtest(testing.TB tb, @string testName) {
    return tb.Name() == testName || strings.HasPrefix(tb.Name(), testName + "/"u8);
}

} // end testing_package
