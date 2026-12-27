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

using version = go.k8s.io.apimachinery.pkg.util.version_package;
using go.k8s.io.apimachinery.pkg.util;

partial class features_package {

public static readonly Feature AtomicFIFO = "AtomicFIFO"u8;
public static readonly Feature ClientsAllowCARotation = "ClientsAllowCARotation"u8;
public static readonly Feature ClientsAllowCBOR = "ClientsAllowCBOR"u8;
public static readonly Feature ClientsAllowTLSCacheGC = "ClientsAllowTLSCacheGC"u8;
public static readonly Feature ClientsPreferCBOR = "ClientsPreferCBOR"u8;
public static readonly Feature InOrderInformers = "InOrderInformers"u8;
public static readonly Feature InOrderInformersBatchProcess = "InOrderInformersBatchProcess"u8;
public static readonly Feature InformerResourceVersion = "InformerResourceVersion"u8;
public static readonly Feature UnlockWhileProcessingFIFO = "UnlockWhileProcessingFIFO"u8;
public static readonly Feature WatchListClient = "WatchListClient"u8;

internal static map<Feature, VersionedSpecs> defaultVersionedKubernetesFeatureGates;
internal static void initᴛdefaultVersionedKubernetesFeatureGates() { defaultVersionedKubernetesFeatureGates = new map<Feature, VersionedSpecs>{
    [AtomicFIFO] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.36"), Default: true, PreRelease: Beta)]),
    [ClientsAllowCARotation] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.36"), Default: true, PreRelease: Beta)]),
    [ClientsAllowCBOR] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.32"), Default: false, PreRelease: Alpha)]),
    [ClientsAllowTLSCacheGC] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.36"), Default: true, PreRelease: Beta)]),
    [ClientsPreferCBOR] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.32"), Default: false, PreRelease: Alpha)]),
    [InOrderInformers] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.33"), Default: true, PreRelease: Beta),
        new(Version: version.MustParse("1.36"), Default: true, PreRelease: GA, LockToDefault: true)]),
    [InOrderInformersBatchProcess] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.35"), Default: true, PreRelease: Beta)]),
    [InformerResourceVersion] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.30"), Default: false, PreRelease: Alpha),
        new(Version: version.MustParse("1.35"), Default: true, PreRelease: GA)]),
    [UnlockWhileProcessingFIFO] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.36"), Default: true, PreRelease: Beta)]),
    [WatchListClient] = slice<FeatureSpec>([
        new(Version: version.MustParse("1.30"), Default: false, PreRelease: Beta),
        new(Version: version.MustParse("1.35"), Default: true, PreRelease: Beta)])
}; }

} // end features_package
