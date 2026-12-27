/*
Copyright 2016 The Kubernetes Authors.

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

partial struct FakeCustomStore {
    public Func<any, error> AddFunc;
    public Func<any, error> UpdateFunc;
    public Func<any, error> DeleteFunc;
    public Func<slice<any>> ListFunc;
    public Func<slice<@string>> ListKeysFunc;
    public Func<any, (any item, bool exists, error err)> GetFunc;
    public Func<@string, (any item, bool exists, error err)> GetByKeyFunc;
    public Func<slice<any>, @string, error> ReplaceFunc;
    public Func<error> ResyncFunc;
    public Action<@string> BookmarkFunc;
    public Func<@string> LastStoreSyncResourceVersionFunc;
}

internal static Store _ᴛ6ʗ = new FakeCustomStoreжStore(Ꮡ(new FakeCustomStore()));

internal static partial error Add⁔(/*this*/ ref FakeCustomStore f, any obj) {
    if (f.AddFunc != nil) {
        return f.AddFunc(obj);
    }
    return default;
}

internal static partial error Update⁔(/*this*/ ref FakeCustomStore f, any obj) {
    if (f.UpdateFunc != nil) {
        return f.UpdateFunc(obj);
    }
    return default;
}

internal static partial error Delete⁔(/*this*/ ref FakeCustomStore f, any obj) {
    if (f.DeleteFunc != nil) {
        return f.DeleteFunc(obj);
    }
    return default;
}

internal static partial slice<any> List⁔(/*this*/ ref FakeCustomStore f) {
    if (f.ListFunc != nil) {
        return f.ListFunc();
    }
    return default;
}

internal static partial slice<@string> ListKeys⁔(/*this*/ ref FakeCustomStore f) {
    if (f.ListKeysFunc != nil) {
        return f.ListKeysFunc();
    }
    return default;
}

internal static partial (any item, bool exists, error err) Get⁔(/*this*/ ref FakeCustomStore f, any obj) {
    if (f.GetFunc != nil) {
        return f.GetFunc(obj);
    }
    return (default, false, default);
}

internal static partial (any item, bool exists, error err) GetByKey⁔(/*this*/ ref FakeCustomStore f, @string key) {
    if (f.GetByKeyFunc != nil) {
        return f.GetByKeyFunc(key);
    }
    return (default, false, default);
}

internal static partial error Replace⁔(/*this*/ ref FakeCustomStore f, slice<any> list, @string resourceVersion) {
    if (f.ReplaceFunc != nil) {
        return f.ReplaceFunc(list, resourceVersion);
    }
    return default;
}

internal static partial error Resync⁔(/*this*/ ref FakeCustomStore f) {
    if (f.ResyncFunc != nil) {
        return f.ResyncFunc();
    }
    return default;
}

internal static partial void Bookmark⁔(/*this*/ ref FakeCustomStore f, @string rv) {
    if (f.BookmarkFunc != nil) {
        f.BookmarkFunc(rv);
    }
}

internal static partial @string LastStoreSyncResourceVersion⁔(/*this*/ ref FakeCustomStore f) {
    if (f.LastStoreSyncResourceVersionFunc != nil) {
        return f.LastStoreSyncResourceVersionFunc();
    }
    return "";
}

} // end cache_package
