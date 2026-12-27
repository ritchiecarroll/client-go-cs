/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

partial class version_package {

partial struct Info {
    public @string Major; /*`json:"major"`*/
    public @string Minor; /*`json:"minor"`*/
    public @string EmulationMajor; /*`json:"emulationMajor,omitempty"`*/
    public @string EmulationMinor; /*`json:"emulationMinor,omitempty"`*/
    public @string MinCompatibilityMajor; /*`json:"minCompatibilityMajor,omitempty"`*/
    public @string MinCompatibilityMinor; /*`json:"minCompatibilityMinor,omitempty"`*/
    public @string GitVersion; /*`json:"gitVersion"`*/
    public @string GitCommit; /*`json:"gitCommit"`*/
    public @string GitTreeState; /*`json:"gitTreeState"`*/
    public @string BuildDate; /*`json:"buildDate"`*/
    public @string GoVersion; /*`json:"goVersion"`*/
    public @string Compiler; /*`json:"compiler"`*/
    public @string Platform; /*`json:"platform"`*/
}

internal static @string String⁔(/*this*/ Info info) {
    return info.GitVersion;
}

} // end version_package
