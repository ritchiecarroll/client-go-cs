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

namespace go.k8s.io.client_go.tools;

using json = encoding.json_package;
using os = os_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using encoding;
using fs = global::go.io.fs_package;
using rest = global::go.k8s.io.client_go.rest_package;

partial class auth_package {

partial struct Info {
    public @string User;
    public @string Password; /*`datapolicy:"password"`*/
    public @string CAFile;
    public @string CertFile;
    public @string KeyFile;
    public @string BearerToken; /*`datapolicy:"token"`*/
    public ж<bool> Insecure;
}

public static (ж<Info>, error) LoadFromFile(@string path) {
    ref var info = ref heap(new Info(), out var Ꮡinfo);
    var (_, errΔ1) = os.Stat(path); if (os.IsNotExist(errΔ1)) {
        return (default, errΔ1);
    }
    var (data, err) = os.ReadFile(path);
    if (err != nil) {
        return (default, err);
    }
    err = json.Unmarshal(data, Ꮡinfo);
    if (err != nil) {
        return (default, err);
    }
    return (Ꮡinfo, err);
}

internal static (restclient.Config, error) MergeWithConfig⁔(/*this*/ Info info, restclient.Config c) {
    restclient.Config config = c;
    config.Username = info.User;
    config.Password = info.Password;
    config.CAFile = info.CAFile;
    config.CertFile = info.CertFile;
    config.KeyFile = info.KeyFile;
    config.BearerToken = info.BearerToken;
    if (info.Insecure != nil) {
        config.Insecure = info.Insecure.Value;
    }
    return (config, default);
}

internal static bool Complete⁔(/*this*/ Info info) {
    return len(info.User) > 0 || len(info.CertFile) > 0 || len(info.BearerToken) > 0;
}

} // end auth_package
