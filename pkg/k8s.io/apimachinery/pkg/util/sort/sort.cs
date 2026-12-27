/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using heap = container.heap_package;
using fmt = fmt_package;
using sort = go.sort_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using container;
using go;
using go.k8s.io.apimachinery.pkg.util;

partial class sort_package {

public static slice<@string> MergePreservingRelativeOrder(slice<slice<@string>> inputLists) {
    if (len(inputLists) == 0) {
        return default;
    }

    var graph = new map<@string, ж<graphNode>>();
    foreach (var (_, list) in range(inputLists)) {
        foreach (var (i, item) in range(list)) {
            var node = getOrCreateNode(graph, item);

            if (i < len(list) - 1) {
                @string nextItem = list[i + 1];
                var nextNode = getOrCreateNode(graph, nextItem);

                if (!node.outEdges.Has(nextItem)) {
                    node.outEdges.Insert(nextItem);
                    nextNode.inDegree++;
                }
            }
        }
    }

    var allItems = sets.New<@string>();
    foreach (var (name, _) in graph) {
        allItems.Insert(name);
    }
    foreach (var (_, list) in range(inputLists)) {
        if (len(list) == allItems.Len() && isUnique(list)) {
            return list;
        }
    }

    var (result, err) = topologicalSort(graph);
    if (err != nil) {
        var items = new slice<@string>(0, len(graph));
        foreach (var (name, _) in graph) {
            items = append(items, name);
        }
        sort.Strings(items);
        return items;
    }

    return result;
}

internal static ж<graphNode> getOrCreateNode(map<@string, ж<graphNode>> graph, @string name) {
    if (graph[name] == nil) {
        graph[name] = Ꮡ(new graphNode(
            outEdges: sets.New<@string>(),
            inDegree: 0
        ));
    }
    return graph[name];
}

internal static bool isUnique(slice<@string> list) {
    var seen = new map<@string, bool>(len(list));
    foreach (var (_, item) in range(list)) {
        if (seen[item]) {
            return false;
        }
        seen[item] = true;
    }
    return true;
}

internal static (slice<@string>, error) topologicalSort(map<@string, ж<graphNode>> graph) {
    var pq = Ꮡ(new stringMinHeap(new @string[]{}.slice()));
    heap.Init(new stringMinHeapжInterface(pq));

    foreach (var (name, node) in graph) {
        if (node.inDegree == 0) {
            heap.Push(new stringMinHeapжInterface(pq), name);
        }
    }

    var result = new slice<@string>(0, len(graph));

    while (pq.Len() > 0) {
        @string current = heap.Pop(new stringMinHeapжInterface(pq))._<@string>();
        result = append(result, current);

        var currentNode = graph[current];

        foreach (var (neighbor, _) in currentNode.outEdges) {
            var neighborNode = graph[neighbor];
            neighborNode.inDegree--;

            if (neighborNode.inDegree == 0) {
                heap.Push(new stringMinHeapжInterface(pq), neighbor);
            }
        }
    }

    if (len(result) != len(graph)) {
        return (default, fmt.Errorf("cycle detected in precedence graph: sorted %d items but graph has %d items"u8, len(result), len(graph)));
    }

    return (result, default);
}

partial struct graphNode {
    internal sets.Set<@string> outEdges;
    internal nint inDegree;
}

partial struct stringMinHeap /*[]@string*/;

internal static nint Len⁔(/*this*/ stringMinHeap h) { return len(h); }
internal static bool Less⁔(/*this*/ stringMinHeap h, nint i, nint j) { return h[i] < h[j]; }
internal static void Swap⁔(/*this*/ stringMinHeap h, nint i, nint j) { (h[i], h[j]) = (h[j], h[i]); }
internal static void Push⁔(/*this*/ ref stringMinHeap h, any x) {
    h = append(h, x._<@string>());
}
internal static any Pop⁔(/*this*/ ref stringMinHeap h) {
    var old = h;
    nint n = len(old);
    @string x = old[n - 1];
    h = old.slice(0, n - 1);
    return x;
}

} // end sort_package
