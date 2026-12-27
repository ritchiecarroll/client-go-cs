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

namespace go.k8s.io.client_go.tools.clientcmd.api;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

public static error RegisterDefaults(ж<runtime.Scheme> Ꮡscheme) {
    ref var scheme = ref Ꮡscheme.DerefOrNull();

    scheme.AddTypeDefaultingFunc(new ConfigжObject(Ꮡ(new Config())), [GoFunc("RegisterDefaults.func1")] (any obj) => {
        SetObjectDefaults_Config(obj._<ж<Config>>());
    });
    return default;
}

public static void SetObjectDefaults_Config(ж<Config> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    foreach (var i in range(len(@in.AuthInfos))) {
        var a = Ꮡ(@in.AuthInfos, i);
        if (a.AuthInfo.Exec != nil) {
            SetDefaults_ExecConfig(a.AuthInfo.Exec);
        }
    }
}

} // end v1_package
