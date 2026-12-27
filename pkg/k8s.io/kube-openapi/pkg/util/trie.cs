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

namespace go.k8s.io.kube_openapi.pkg;

partial class util_package {

partial struct Trie {
    internal map<byte, ж<Trie>> children;
    internal bool wordTail;
    internal @string word;
}

public static Trie NewTrie(slice<@string> list) {
    ref var ret = ref heap<Trie>(new Trie(
        children: new map<byte, ж<Trie>>(),
        wordTail: false
    ), out var Ꮡret);
    foreach (var (_, v) in range(list)) {
        Ꮡret.Add(v);
    }
    return ret;
}

internal static void Add⁔(/*this*/ ж<Trie> Ꮡt, @string v) {
    var root = Ꮡt;
    foreach (var (_, b) in range(slice<byte>(v))) {
        var (child, exists) = root.children[b, ꟷ];
        if (!exists) {
            child = Ꮡ(new Trie(
                children: new map<byte, ж<Trie>>(),
                wordTail: false
            ));
            root.children[b] = child;
        }
        root = child;
    }
    root.wordTail = true;
    root.word = v;
}

internal static bool HasPrefix⁔(/*this*/ ж<Trie> Ꮡt, @string v) {
    var (_, has) = Ꮡt.GetPrefix(v);
    return has;
}

internal static (@string, bool) GetPrefix⁔(/*this*/ ж<Trie> Ꮡt, @string v) {
    var root = Ꮡt;
    if (root.wordTail) {
        return (root.word, true);
    }
    foreach (var (_, b) in range(slice<byte>(v))) {
        var (child, exists) = root.children[b, ꟷ];
        if (!exists) {
            return ("", false);
        }
        if (child.wordTail) {
            return (child.word, true);
        }
        root = child;
    }
    return ("", false);
}

} // end util_package
