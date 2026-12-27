/*
Copyright 2015 The Kubernetes Authors.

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

partial class runtime_package {

partial struct SchemeBuilder /*[]Func<ж<Scheme>, error>*/;

internal static error AddToScheme⁔(/*this*/ ref SchemeBuilder sb, ж<Scheme> s) {
    foreach (var (_, f) in range<Func<ж<Scheme>, error>>(sb)) {
        var err = f(s); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static void Register⁔(/*this*/ ref SchemeBuilder sb, params variadic<Func<ж<Scheme>, error>> funcsʗp) {
    var funcs = funcsʗp.sslice();

    foreach (var (_, f) in range(funcs)) {
        sb = append(sb, f);
    }
}

public static SchemeBuilder NewSchemeBuilder(params variadic<Func<ж<Scheme>, error>> funcsʗp) {
    var funcs = funcsʗp;

    SchemeBuilder sb = default;
    sb.Register(funcs.ꓸꓸꓸ);
    return sb;
}

} // end runtime_package
