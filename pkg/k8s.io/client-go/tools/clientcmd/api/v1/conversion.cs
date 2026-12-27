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

namespace go.k8s.io.client_go.tools.clientcmd.api;

using fmt = fmt_package;
using sort = sort_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go.tools.clientcmd;

partial class v1_package {

public static error Convert_Slice_v1_NamedCluster_To_Map_string_To_Pointer_api_Cluster(ж<slice<NamedCluster>> Ꮡin, ж<map<@string, ж<api.Cluster>>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    foreach (var (_, vᴛ1) in range(@in)) {
        ref var curr = ref heap(new NamedCluster(), out var Ꮡcurr);
        curr = vᴛ1;

        var newCluster = api.NewCluster();
        var err = Convert_v1_Cluster_To_api_Cluster(Ꮡcurr.ᏑCluster, newCluster, s); if (err != nil) {
            return err;
        }
        if (@out == nil) {
            @out = new map<@string, ж<api.Cluster>>();
        }
        if ((@out)[curr.Name] == nil) {
            (@out)[curr.Name] = newCluster;
        } else {
            return fmt.Errorf("error converting *[]NamedCluster into *map[string]*api.Cluster: duplicate name \"%v\" in list: %v"u8, curr.Name, @in);
        }
    }
    return default;
}

public static error Convert_Map_string_To_Pointer_api_Cluster_To_Slice_v1_NamedCluster(ж<map<@string, ж<api.Cluster>>> Ꮡin, ж<slice<NamedCluster>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var allKeys = new slice<@string>(0, len(@in));
    foreach (var (key, _) in @in) {
        allKeys = append(allKeys, key);
    }
    sort.Strings(allKeys);

    foreach (var (_, key) in range(allKeys)) {
        var newCluster = (@in)[key];
        ref var oldCluster = ref heap<Cluster>(new Cluster(), out var ᏑoldCluster);
        var err = Convert_api_Cluster_To_v1_Cluster(newCluster, ᏑoldCluster, s); if (err != nil) {
            return err;
        }
        var namedCluster = new NamedCluster(key, oldCluster);
        @out = append(@out, namedCluster);
    }
    return default;
}

public static error Convert_Slice_v1_NamedAuthInfo_To_Map_string_To_Pointer_api_AuthInfo(ж<slice<NamedAuthInfo>> Ꮡin, ж<map<@string, ж<api.AuthInfo>>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    foreach (var (_, vᴛ1) in range(@in)) {
        ref var curr = ref heap(new NamedAuthInfo(), out var Ꮡcurr);
        curr = vᴛ1;

        var newAuthInfo = api.NewAuthInfo();
        var err = Convert_v1_AuthInfo_To_api_AuthInfo(Ꮡcurr.ᏑAuthInfo, newAuthInfo, s); if (err != nil) {
            return err;
        }
        if (@out == nil) {
            @out = new map<@string, ж<api.AuthInfo>>();
        }
        if ((@out)[curr.Name] == nil) {
            (@out)[curr.Name] = newAuthInfo;
        } else {
            return fmt.Errorf("error converting *[]NamedAuthInfo into *map[string]*api.AuthInfo: duplicate name \"%v\" in list: %v"u8, curr.Name, @in);
        }
    }
    return default;
}

public static error Convert_Map_string_To_Pointer_api_AuthInfo_To_Slice_v1_NamedAuthInfo(ж<map<@string, ж<api.AuthInfo>>> Ꮡin, ж<slice<NamedAuthInfo>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var allKeys = new slice<@string>(0, len(@in));
    foreach (var (key, _) in @in) {
        allKeys = append(allKeys, key);
    }
    sort.Strings(allKeys);

    foreach (var (_, key) in range(allKeys)) {
        var newAuthInfo = (@in)[key];
        ref var oldAuthInfo = ref heap<AuthInfo>(new AuthInfo(), out var ᏑoldAuthInfo);
        var err = Convert_api_AuthInfo_To_v1_AuthInfo(newAuthInfo, ᏑoldAuthInfo, s); if (err != nil) {
            return err;
        }
        var namedAuthInfo = new NamedAuthInfo(key, oldAuthInfo);
        @out = append(@out, namedAuthInfo);
    }
    return default;
}

public static error Convert_Slice_v1_NamedContext_To_Map_string_To_Pointer_api_Context(ж<slice<NamedContext>> Ꮡin, ж<map<@string, ж<api.Context>>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    foreach (var (_, vᴛ1) in range(@in)) {
        ref var curr = ref heap(new NamedContext(), out var Ꮡcurr);
        curr = vᴛ1;

        var newContext = api.NewContext();
        var err = Convert_v1_Context_To_api_Context(Ꮡcurr.ᏑContext, newContext, s); if (err != nil) {
            return err;
        }
        if (@out == nil) {
            @out = new map<@string, ж<api.Context>>();
        }
        if ((@out)[curr.Name] == nil) {
            (@out)[curr.Name] = newContext;
        } else {
            return fmt.Errorf("error converting *[]NamedContext into *map[string]*api.Context: duplicate name \"%v\" in list: %v"u8, curr.Name, @in);
        }
    }
    return default;
}

public static error Convert_Map_string_To_Pointer_api_Context_To_Slice_v1_NamedContext(ж<map<@string, ж<api.Context>>> Ꮡin, ж<slice<NamedContext>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var allKeys = new slice<@string>(0, len(@in));
    foreach (var (key, _) in @in) {
        allKeys = append(allKeys, key);
    }
    sort.Strings(allKeys);

    foreach (var (_, key) in range(allKeys)) {
        var newContext = (@in)[key];
        ref var oldContext = ref heap<Context>(new Context(), out var ᏑoldContext);
        var err = Convert_api_Context_To_v1_Context(newContext, ᏑoldContext, s); if (err != nil) {
            return err;
        }
        var namedContext = new NamedContext(key, oldContext);
        @out = append(@out, namedContext);
    }
    return default;
}

public static error Convert_Slice_v1_NamedExtension_To_Map_string_To_runtime_Object(ж<slice<NamedExtension>> Ꮡin, ж<map<@string, runtime.Object>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    foreach (var (_, vᴛ1) in range(@in)) {
        ref var curr = ref heap(new NamedExtension(), out var Ꮡcurr);
        curr = vᴛ1;

        ref var newExtension = ref heap<runtime.Object>(out var ᏑnewExtension);
        var err = runtime.Convert_runtime_RawExtension_To_runtime_Object(Ꮡcurr.ᏑExtension, ᏑnewExtension, s); if (err != nil) {
            return err;
        }
        if (@out == nil) {
            @out = new map<@string, runtime.Object>();
        }
        if ((@out)[curr.Name] == nil) {
            (@out)[curr.Name] = newExtension;
        } else {
            return fmt.Errorf("error converting *[]NamedExtension into *map[string]runtime.Object: duplicate name \"%v\" in list: %v"u8, curr.Name, @in);
        }
    }
    return default;
}

public static error Convert_Map_string_To_runtime_Object_To_Slice_v1_NamedExtension(ж<map<@string, runtime.Object>> Ꮡin, ж<slice<NamedExtension>> Ꮡout, conversion.Scope s) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    var allKeys = new slice<@string>(0, len(@in));
    foreach (var (key, _) in @in) {
        allKeys = append(allKeys, key);
    }
    sort.Strings(allKeys);

    foreach (var (_, key) in range(allKeys)) {
        ref var newExtension = ref heap<runtime.Object>((@in)[key], out var ᏑnewExtension);
        ref var oldExtension = ref heap<runtime.RawExtension>(new runtime.RawExtension(), out var ᏑoldExtension);
        var err = runtime.Convert_runtime_Object_To_runtime_RawExtension(ᏑnewExtension, ᏑoldExtension, s); if (err != nil) {
            return err;
        }
        var namedExtension = new NamedExtension(key, oldExtension);
        @out = append(@out, namedExtension);
    }
    return default;
}

} // end v1_package
