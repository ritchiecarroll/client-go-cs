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

namespace go.k8s.io.client_go.tools;

partial class cache_package {

partial struct UndeltaStore {
    /*embed*/ public Store Store;
    public Action<slice<any>> PushFunc;
}

// Go method set entry for the promoted 'Store.Bookmark()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static void Bookmark⁔(/*this*/ UndeltaStore recvᴛ, @string rv) => recvᴛ.Store.Bookmark(rv);

// Go method set entry for the promoted 'Store.Get()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static (any, bool, error) Get⁔(/*this*/ UndeltaStore recvᴛ, any obj) => recvᴛ.Store.Get(obj);

// Go method set entry for the promoted 'Store.GetByKey()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static (any, bool, error) GetByKey⁔(/*this*/ UndeltaStore recvᴛ, @string key) => recvᴛ.Store.GetByKey(key);

// Go method set entry for the promoted 'Store.LastStoreSyncResourceVersion()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static @string LastStoreSyncResourceVersion⁔(/*this*/ UndeltaStore recvᴛ) => recvᴛ.Store.LastStoreSyncResourceVersion();

// Go method set entry for the promoted 'Store.List()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static slice<any> List⁔(/*this*/ UndeltaStore recvᴛ) => recvᴛ.Store.List();

// Go method set entry for the promoted 'Store.ListKeys()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static slice<@string> ListKeys⁔(/*this*/ UndeltaStore recvᴛ) => recvᴛ.Store.ListKeys();

// Go method set entry for the promoted 'Store.Resync()' - provided ONLY by the embedded
// interface field in *UndeltaStore's method set; see the pointer-only satisfaction record.
internal static error Resync⁔(/*this*/ UndeltaStore recvᴛ) => recvᴛ.Store.Resync();

internal static Store _ᴛ22ʗ = new UndeltaStoreжStore(Ꮡ(new UndeltaStore()));

internal static partial error Add⁔(/*this*/ ref UndeltaStore u, any obj) {
    var err = u.Store.Add(obj); if (err != nil) {
        return err;
    }
    u.PushFunc(u.Store.List());
    return default;
}

internal static partial error Update⁔(/*this*/ ref UndeltaStore u, any obj) {
    var err = u.Store.Update(obj); if (err != nil) {
        return err;
    }
    u.PushFunc(u.Store.List());
    return default;
}

internal static partial error Delete⁔(/*this*/ ref UndeltaStore u, any obj) {
    var err = u.Store.Delete(obj); if (err != nil) {
        return err;
    }
    u.PushFunc(u.Store.List());
    return default;
}

internal static partial error Replace⁔(/*this*/ ref UndeltaStore u, slice<any> list, @string resourceVersion) {
    var err = u.Store.Replace(list, resourceVersion); if (err != nil) {
        return err;
    }
    u.PushFunc(u.Store.List());
    return default;
}

public static ж<UndeltaStore> NewUndeltaStore(Action<slice<any>> pushFunc, KeyFunc keyFunc) {
    return Ꮡ(new UndeltaStore(
        Store: NewStore(keyFunc),
        PushFunc: pushFunc
    ));
}

} // end cache_package
