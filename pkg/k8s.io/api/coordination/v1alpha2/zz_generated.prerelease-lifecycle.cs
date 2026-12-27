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

namespace go.k8s.io.api.coordination;

partial class v1alpha2_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref LeaseCandidate @in) {
    return (1, 32);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref LeaseCandidate @in) {
    return (1, 35);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref LeaseCandidate @in) {
    return (1, 38);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref LeaseCandidateList @in) {
    return (1, 32);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref LeaseCandidateList @in) {
    return (1, 35);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref LeaseCandidateList @in) {
    return (1, 38);
}

} // end v1alpha2_package
