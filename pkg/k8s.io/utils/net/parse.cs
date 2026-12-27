/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using forkednet = go.k8s.io.utils.@internal.third_party.forked.golang.net_package;

partial class net_package {

public static readonly ж<Func<@string, netꓸIP>> ᏑParseIPSloppy = new StaticBox<Func<@string, netꓸIP>>(forkednet.ParseIP);
public static ref Func<@string, netꓸIP> ParseIPSloppy => ref ((StaticBox<Func<@string, netꓸIP>>)ᏑParseIPSloppy).ValueSlot;

public static readonly ж<Func<@string, (netꓸIP, ж<netꓸIPNet>, error)>> ᏑParseCIDRSloppy = new StaticBox<Func<@string, (netꓸIP, ж<netꓸIPNet>, error)>>(forkednet.ParseCIDR);
public static ref Func<@string, (netꓸIP, ж<netꓸIPNet>, error)> ParseCIDRSloppy => ref ((StaticBox<Func<@string, (netꓸIP, ж<netꓸIPNet>, error)>>)ᏑParseCIDRSloppy).ValueSlot;

} // end net_package
