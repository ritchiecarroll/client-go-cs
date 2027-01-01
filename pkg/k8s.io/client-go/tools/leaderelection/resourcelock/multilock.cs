/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.leaderelection;

using bytes = bytes_package;
using context = context_package;
using json = encoding.json_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using encoding;

partial class resourcelock_package {

public static readonly @string UnknownLeader = "leaderelection.k8s.io/unknown"u8;

partial struct MultiLock {
    public Interface Primary;
    public Interface Secondary;
}

internal static partial (ж<LeaderElectionRecord>, slice<byte>, error) Get⁔(/*this*/ ref MultiLock ml, context.Context ctx) {
    var (primary, primaryRaw, err) = ml.Primary.Get(ctx);
    if (err != nil) {
        return (default, default, err);
    }

    (var secondary, var secondaryRaw, err) = ml.Secondary.Get(ctx);
    if (err != nil) {
        if (apierrors.IsNotFound(err) && ((ml.Identity()) is var evalᴛ1 && primary.HolderIdentity != evalᴛ1)) {
            return (primary, primaryRaw, default);
        }
        return (default, default, err);
    }

    if (primary.HolderIdentity != secondary.HolderIdentity) {
        primary.HolderIdentity = UnknownLeader;
        (primaryRaw, err) = json.Marshal(primary.OrTypedNil());
        if (err != nil) {
            return (default, default, err);
        }
    }
    return (primary, ConcatRawRecord(primaryRaw, secondaryRaw), default);
}

internal static partial error Create⁔(/*this*/ ref MultiLock ml, context.Context ctx, LeaderElectionRecord ler) {
    var err = ml.Primary.Create(ctx, ler);
    if (err != nil && !apierrors.IsAlreadyExists(err)) {
        return err;
    }
    return ml.Secondary.Create(ctx, ler);
}

internal static partial error Update⁔(/*this*/ ref MultiLock ml, context.Context ctx, LeaderElectionRecord ler) {
    var err = ml.Primary.Update(ctx, ler);
    if (err != nil) {
        return err;
    }
    (_, _, err) = ml.Secondary.Get(ctx);
    if (err != nil && apierrors.IsNotFound(err)) {
        return ml.Secondary.Create(ctx, ler);
    }
    return ml.Secondary.Update(ctx, ler);
}

internal static partial void RecordEvent⁔(/*this*/ ref MultiLock ml, @string s) {
    ml.Primary.RecordEvent(s);
    ml.Secondary.RecordEvent(s);
}

internal static partial @string Describe⁔(/*this*/ ref MultiLock ml) {
    return ml.Primary.Describe();
}

internal static partial @string Identity⁔(/*this*/ ref MultiLock ml) {
    return ml.Primary.Identity();
}

public static slice<byte> ConcatRawRecord(slice<byte> primaryRaw, slice<byte> secondaryRaw) {
    return bytes.Join([primaryRaw, secondaryRaw], slice<byte>(","u8));
}

} // end resourcelock_package
