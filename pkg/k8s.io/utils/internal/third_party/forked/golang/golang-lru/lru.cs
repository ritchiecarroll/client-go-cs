/*
Copyright 2013 Google Inc.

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

global using Key = object;

namespace go.k8s.io.utils.@internal.third_party.forked.golang.golang_lru;

using list = container.list_package;
using container;

partial class golang_lru_package {

partial struct Cache {
    public nint MaxEntries;
    public Action<Key, any> OnEvicted;
    internal ж<list.List> ll;
    internal map<any, ж<list.Element>> cache;
}

partial struct entry {
    internal Key key;
    internal any value;
}

public static ж<Cache> New(nint maxEntries) {
    return Ꮡ(new Cache(
        MaxEntries: maxEntries,
        ll: list.New(),
        cache: new map<any, ж<list.Element>>()
    ));
}

internal static void Add⁔(/*this*/ ref Cache c, Key key, any value) {
    if (c.cache == nil) {
        c.cache = new map<any, ж<list.Element>>();
        c.ll = list.New();
    }
    var (ee, ok) = c.cache[key, ꟷ]; if (ok) {
        c.ll.MoveToFront(ee);
        (~ee).Value._<ж<entry>>().value = value;
        return;
    }
    var ele = c.ll.PushFront(Ꮡ(new entry(key, value)));
    c.cache[key] = ele;
    if (c.MaxEntries != 0 && c.ll.Len() > c.MaxEntries) {
        c.RemoveOldest();
    }
}

internal static (any value, bool ok) Get⁔(/*this*/ ref Cache c, Key key) {
    any value = default;
    bool ok = default;

    if (c.cache == nil) {
        return (value, ok);
    }
    var (ele, hit) = c.cache[key, ꟷ]; if (hit) {
        c.ll.MoveToFront(ele);
        return ((~ele).Value._<ж<entry>>().value, true);
    }
    return (value, ok);
}

internal static void Remove⁔(/*this*/ ref Cache c, Key key) {
    if (c.cache == nil) {
        return;
    }
    var (ele, hit) = c.cache[key, ꟷ]; if (hit) {
        c.removeElement(ele);
    }
}

internal static void RemoveOldest⁔(/*this*/ ref Cache c) {
    if (c.cache == nil) {
        return;
    }
    var ele = c.ll.Back();
    if (ele != nil) {
        c.removeElement(ele);
    }
}

internal static partial void removeElement⁔(/*this*/ ref Cache c, ж<list.Element> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    c.ll.Remove(Ꮡe);
    var kv = e.Value._<ж<entry>>();
    delete(c.cache, kv.key);
    if (c.OnEvicted != nil) {
        c.OnEvicted(kv.key, kv.value);
    }
}

internal static nint Len⁔(/*this*/ ref Cache c) {
    if (c.cache == nil) {
        return 0;
    }
    return c.ll.Len();
}

internal static void Clear⁔(/*this*/ ref Cache c) {
    if (c.OnEvicted != nil) {
        foreach (var (_, e) in c.cache) {
            var kv = (~e).Value._<ж<entry>>();
            c.OnEvicted(kv.key, kv.value);
        }
    }
    c.ll = default;
    c.cache = default;
}

} // end golang_lru_package
