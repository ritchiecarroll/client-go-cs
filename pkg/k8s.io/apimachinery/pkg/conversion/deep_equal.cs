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

using reflect = go.k8s.io.apimachinery.third_party.forked.golang.reflect_package;
using go.k8s.io.apimachinery.third_party.forked.golang;
using ꓸꓸꓸany = variadic<any>;

partial class conversion_package {

partial struct Equalities {
    /*embed*/ public go.k8s.io.apimachinery.third_party.forked.golang.reflect_package.Equalities ΔEqualities;
}

public static Equalities EqualitiesOrDie(params ꓸꓸꓸany funcsʗp) {
    var funcs = funcsʗp;

    var e = new Equalities(new reflect.Equalities(new map<global::go.reflect_package.Type, global::go.reflect_package.Value>{}));
    var err = e.ΔEqualities.AddFuncs(funcs.ꓸꓸꓸ); if (err != nil) {
        throw panic(err);
    }
    return e;
}

internal static Equalities Copy⁔(/*this*/ Equalities e) {
    var result = new Equalities(new reflect.Equalities(new map<global::go.reflect_package.Type, global::go.reflect_package.Value>{}));

    foreach (var (key, value) in e.ΔEqualities) {
        result.ΔEqualities[key] = value;
    }

    return result;
}

} // end conversion_package
